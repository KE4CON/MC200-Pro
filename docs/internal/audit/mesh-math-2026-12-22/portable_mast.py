import sys; sys.path.insert(0,'docs/mesh-network-guide'); sys.path.insert(0,'docs/internal/audit/mesh-math-2026-12-22')
import io,contextlib
with contextlib.redirect_stdout(io.StringIO()): import longley_rice as itm
import radio_math as M
A=17+126.5-20
for ft in (6,10,20,30,40):
    h=ft*.3048
    print(ft,'ft LR open',round(itm.rng(h,1.5,10,(0,0),A),2),'LR +15dB town',round(itm.rng(h,1.5,10,(0,0),A-15),2),'+25dB',round(itm.rng(h,1.5,10,(0,0),A-25),2),'Egli',round(M.egli_range_miles(h,1.5),2))
# handheld direct: no repeater gain, both 1.5 m, 0 dBi
import math
for n,g in(('handheld to handheld',0),):
    al=15+g+126.5-20
    print(n,'LR open',round(itm.rng(1.5,1.5,10,(0,0),al),2),'town',round(itm.rng(1.5,1.5,10,(0,0),al-15),2),'Egli',round(10**((al-(20*math.log10(914.2)-20*math.log10(1.5)+76.3-10*math.log10(1.5)))/40)/1.609344,2),'plane earth',round(10**((al+20*math.log10(1.5*1.5))/40)/1609.344,2))
