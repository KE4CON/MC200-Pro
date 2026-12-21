// SPDX-License-Identifier: AGPL-3.0-only
using MC200.Engine.Radios;
using Xunit.Abstractions;

namespace MC200.Engine.Tests;

public class HamlibTests(ITestOutputHelper output)
{
    // Lines laid out exactly as Hamlib's rigctl -l prints them: number, maker, model, version, rating (12 wide),
    // macro (tests/rigctl_parse.c, 4.5.4 to 4.7.2; confirmed against Ubuntu's Hamlib 4.6.5 on the Linux CI host,
    // see RealLines). Values from Hamlib 4.7.2: include/hamlib/riglist.h, rigs/icom/ic7300.c, rigs/kenwood/tmd710.c,
    // rigs/yaesu/ft991.c, rigs/dummy/dummy.c.
    private static string Line(int id, string maker, string model, string version, string macro, string status) =>
        $"{id,6}  {maker,-23}{model,-24}{version,-16}{status,-12}{macro}";

    // Copied verbatim from "rigctl -l" of Ubuntu's libhamlib-utils 4.6.5 in the CI log of PR #56, 2026-12-21.
    private static readonly string RealLines = string.Join('\n',
        "  1035  Yaesu                  FT-991                  20241118.18     Stable      RIG_MODEL_FT991",
        "  2034  Kenwood                TM-D710(G)              20250515.6      Stable      RIG_MODEL_TMD710",
        "  3073  Icom                   IC-7300                 20250517.14     Stable      RIG_MODEL_IC7300",
        "  3085  Icom                   IC-705                  20250517.11     Stable      RIG_MODEL_IC705");

    private const string Header = " Rig #  Mfg                    Model                   Version         Status      Macro";

    private static readonly string Sample = string.Join('\n',
        Header,
        Line(1, "Hamlib", "Dummy", "20221128.0", "RIG_MODEL_DUMMY", "Stable"),
        Line(2, "Hamlib", "NET rigctl", "20221128.0", "RIG_MODEL_NETRIGCTL", "Stable"),
        Line(1035, "Yaesu", "FT-991", "20250517.15", "RIG_MODEL_FT991", "Stable"),
        Line(1036, "Yaesu", "FT-891", "20250517.15", "RIG_MODEL_FT891", "Stable"),
        Line(2034, "Kenwood", "TM-D710(G)", "20250517.6", "RIG_MODEL_TMD710", "Stable"),
        Line(3073, "Icom", "IC-7300", "20250517.14", "RIG_MODEL_IC7300", "Stable"),
        Line(3085, "Icom", "IC-705", "20250517.11", "RIG_MODEL_IC705", "Stable"),
        Line(3094, "Icom", "IC-7300MK2", "20250517.14", "RIG_MODEL_IC7300MK2", "Beta"),
        "") + "\r\n";

    [Fact]
    public void Reads_real_radios_and_skips_the_header_and_Hamlibs_software_radios()
    {
        var rigs = HamlibRigList.Parse(Sample);
        Assert.Equal([1035, 1036, 2034, 3073, 3085, 3094], rigs.Select(r => r.Model));
        Assert.Equal(new HamlibRig(2034, "Kenwood", "TM-D710(G)", HamlibStatus.Stable), rigs[2]);
        Assert.Equal(new HamlibRig(3094, "Icom", "IC-7300MK2", HamlibStatus.Beta), rigs[5]);
    }

    [Fact]
    public void The_fixed_Icoms_match_Hamlibs_model_numbers()
    {
        var rigs = HamlibRigList.Parse(Sample);
        foreach (var fixedRadio in RadioCatalog.FixedRadios)
        {
            var rig = Assert.Single(rigs, r => r.Model == fixedRadio.HamlibModel);
            Assert.Equal(fixedRadio.Model, rig.Name);
            Assert.Equal(fixedRadio.Maker, rig.Maker);
        }
    }

    [Theory]
    [InlineData("Stable", HamlibStatus.Stable, "Hamlib says: well tested")]
    [InlineData("Beta", HamlibStatus.Beta, "Hamlib says: mostly works, still being tested")]
    [InlineData("Alpha", HamlibStatus.Alpha, "Hamlib says: early support, may not work")]
    [InlineData("Untested", HamlibStatus.Untested, "Hamlib says: not tested")]
    [InlineData("Buggy", HamlibStatus.Buggy, "Hamlib says: known problems")]
    [InlineData("", HamlibStatus.Unknown, "Hamlib gives no rating")]
    [InlineData("5", HamlibStatus.Unknown, "Hamlib gives no rating")]
    [InlineData("Stablish", HamlibStatus.Unknown, "Hamlib gives no rating")]
    public void Ratings_are_read_and_put_in_plain_words(string word, HamlibStatus status, string words)
    {
        var rig = Assert.Single(HamlibRigList.Parse(Line(1035, "Yaesu", "FT-991", "20250517.15", "RIG_MODEL_FT991", word)));
        Assert.Equal(status, rig.Status);
        Assert.Equal(words, rig.StatusInWords);
    }

    /// <summary>Regression (P10): the first reader expected the rating after the macro and read every real rating as unknown.</summary>
    [Fact]
    public void Real_rigctl_lines_are_read_with_their_ratings()
    {
        Assert.Equal(
            [new HamlibRig(1035, "Yaesu", "FT-991", HamlibStatus.Stable), new HamlibRig(2034, "Kenwood", "TM-D710(G)", HamlibStatus.Stable),
             new HamlibRig(3073, "Icom", "IC-7300", HamlibStatus.Stable), new HamlibRig(3085, "Icom", "IC-705", HamlibStatus.Stable)],
            HamlibRigList.Parse(RealLines));
    }

    [Fact]
    public void The_sample_helper_lays_lines_out_like_the_real_rigctl()
    {
        Assert.Equal(RealLines.Split('\n')[2], Line(3073, "Icom", "IC-7300", "20250517.14", "RIG_MODEL_IC7300", "Stable"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("rigctl: command not found")]
    [InlineData("Do not use Misc as mfg_name")]
    public void Nothing_usable_gives_an_empty_list(string? text) => Assert.Empty(HamlibRigList.Parse(text));

    [Theory]
    [InlineData("ft991")]
    [InlineData("FT-991")]
    [InlineData("yaesu ft 991")]
    [InlineData("991")]
    [InlineData("  Ft 991 ")]
    public void Search_ignores_case_spaces_and_dashes(string typed)
    {
        var found = HamlibRigList.Search(HamlibRigList.Parse(Sample), typed);
        Assert.Equal(1035, Assert.Single(found).Model);
    }

    [Fact]
    public void Search_puts_names_that_start_with_the_text_first()
    {
        HamlibRig[] rigs = [new(4001, "Maker", "XFT-1", HamlibStatus.Stable), new(4002, "Maker", "FT-2", HamlibStatus.Stable)];
        Assert.Equal([4002, 4001], HamlibRigList.Search(rigs, "ft").Select(r => r.Model));
        Assert.Equal([3073, 3094], HamlibRigList.Search(HamlibRigList.Parse(Sample), "7300").Select(r => r.Model));
        Assert.Equal([3073, 3085, 3094], HamlibRigList.Search(HamlibRigList.Parse(Sample), "icom").Select(r => r.Model));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" - ")]
    public void Empty_search_finds_nothing(string? typed) => Assert.Empty(HamlibRigList.Search(HamlibRigList.Parse(Sample), typed));

    [Fact]
    public void A_picked_rig_becomes_a_tunable_Hamlib_choice()
    {
        var choice = HamlibRigList.Parse(Sample)[0].ToChoice();
        Assert.Equal(new RadioChoice(RadioSource.Hamlib, "Yaesu", "FT-991", 1035), choice);
        Assert.True(choice.CanBeTunedByHamlib);
        Assert.Equal("Yaesu FT-991", choice.DisplayName);
    }

    [Fact]
    public async Task Missing_rigctl_gives_a_plain_message_not_a_crash()
    {
        var source = new RigctlRigSource("mc200-no-such-program-" + Guid.NewGuid().ToString("N"));
        var result = await source.ReadAsync(CancellationToken.None);
        Assert.Empty(result.Rigs);
        Assert.Equal(RigctlRigSource.NotInstalled, result.Problem);
    }

    /// <summary>
    /// Reads the real "rigctl -l" wherever Hamlib is installed. CI installs it on Linux and sets MC200_EXPECT_RIGCTL=1,
    /// so there the real list must be read; on a computer without Hamlib the plain "not installed" message must come back.
    /// </summary>
    [Fact]
    public async Task The_real_rigctl_list_is_read_where_Hamlib_is_installed()
    {
        var result = await new RigctlRigSource().ReadAsync(CancellationToken.None);
        var expected = Environment.GetEnvironmentVariable("MC200_EXPECT_RIGCTL") == "1";
        if (!expected && result.Problem == RigctlRigSource.NotInstalled)
        {
            Assert.Empty(result.Rigs);
            return;
        }

        Assert.Null(result.Problem);
        Assert.True(result.Rigs.Count > 100, $"Only {result.Rigs.Count} radios read.");
        Assert.All(result.Rigs, r => Assert.True(r.Model >= HamlibRigList.FirstRealRadioModel));
        Assert.Equal(new HamlibRig(RadioCatalog.HamlibIc7300, "Icom", "IC-7300", HamlibStatus.Stable),
            Assert.Single(result.Rigs, r => r.Model == RadioCatalog.HamlibIc7300));
        Assert.Equal("IC-705", Assert.Single(result.Rigs, r => r.Model == RadioCatalog.HamlibIc705).Name);
        Assert.Equal("TM-D710(G)", Assert.Single(result.Rigs, r => r.Model == 2034).Name);
        Assert.Equal(new HamlibRig(RadioCatalog.HamlibFt891, "Yaesu", "FT-891", HamlibStatus.Stable),
            Assert.Single(result.Rigs, r => r.Model == RadioCatalog.HamlibFt891));
        Assert.Contains(result.Rigs, r => r.Status != HamlibStatus.Unknown);
        var mk2 = result.Rigs.FirstOrDefault(r => r.Model == RadioCatalog.HamlibIc7300Mk2);
        output.WriteLine($"rigctl -l: {result.Rigs.Count} radios; IC-7300MK2 {(mk2 is null ? "not in this Hamlib" : mk2.Status.ToString())}; "
                         + $"rated: {string.Join(", ", result.Rigs.GroupBy(r => r.Status).Select(g => g.Key + " " + g.Count()))}");
    }
}
