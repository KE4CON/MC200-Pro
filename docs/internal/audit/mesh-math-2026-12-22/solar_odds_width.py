"""Audit of the 500 kHz mesh guide, 2026-12-22: solar over 25 years, drive-test odds, collisions, signal width, geometry.
Audit only; not used by the program. Needs numpy and scipy, and NASA POWER daily data for 41.9 N, 87.7 W, 2001-2025
(ALLSKY_SFC_SW_DWN, T2M_MAX, T2M_MIN, JSON). Run: python solar_odds_width.py nasa.json"""
import json,math,sys
import numpy as np
from scipy import stats
rng=np.random.default_rng(1)
# --- solar: day-by-day, 25 years
d=json.load(open(sys.argv[1]))['properties']['parameter']
days=sorted(d['T2M_MAX']); sun=np.array([d['ALLSKY_SFC_SW_DWN'][k] for k in days]); tx=np.array([d['T2M_MAX'][k] for k in days]); tn=np.array([d['T2M_MIN'][k] for k in days])
bad=(sun<-90)|(tx<-90); print('days',len(days),'bad',bad.sum()); sun=np.where(bad,1.0,sun)
mon=np.array([int(k[4:6]) for k in days])
V=[2.4545,2.9755,2.9801,2.7019,2.3866,2.399,2.5469,2.783,3.2654,3.1236,2.7869,2.2858]
H=[sun[mon==m].mean() for m in range(1,13)]; print('horizontal means',np.round(H,2))
vert=sun*np.array([V[m-1]/H[m-1] for m in mon])
def longest(mask):
  best=cur=0;end=0
  for i,x in enumerate(mask):
    cur=cur+1 if x else 0
    if cur>best: best,end=cur,i
  return best,days[end]
print('longest run high<=0C',longest(tx<=0),'high<=-? 5C',longest(tx<=5),'min temp',tn.min(),'Jan mean of low',tn[mon==1].mean())
def sim(pw,ah,use_mA,eff,cold,usable=.7,tmin=0):
  cap=ah*3.7*usable; use=use_mA*3.7*24/1000; s=cap; mn=cap; dead=0
  for i in range(len(days)):
    g=pw*vert[i]*eff if (not cold or tx[i]>tmin) else 0
    s=min(cap,s-use+g)
    if s<=0: s=0; dead+=1
    mn=min(mn,s)
  return round(100*mn/cap),dead
for ma in (10,15,20):
  for pw,ah in ((6,10),(6,20),(10,20),(10,30),(6,30)):
    print(ma,'mA panel',pw,'W',ah,'Ah | any-temp',sim(pw,ah,ma,.5,False),'| no charge below freezing',sim(pw,ah,ma,.5,True), '| eff .3',sim(pw,ah,ma,.3,True))
# --- delivery statistics
def cp(k,n,a=.05): return (0 if k==0 else stats.beta.ppf(a/2,k,n-k+1), 1 if k==n else stats.beta.ppf(1-a/2,k+1,n-k))
for k in range(20,12,-1): print(k,[round(100*x) for x in cp(k,20)],'bayes',[round(100*x) for x in stats.beta.ppf([.025,.975],k+.5,20.5-k)])
for p in (.7,.8,.85,.9,.95,.98): q=stats.binom.sf(17,20,p); print('true',p,'pass one way',round(q,3),'both',round(q*q,3), 'sim',(rng.binomial(20,p,200000)>=18).mean())
# --- busy channel: simulate
def aloha(G,T=1.,n=400000):
  t=np.cumsum(rng.exponential(T/G,n)); gap=np.diff(t); return 1-((gap[1:]>T)&(gap[:-1]>T)).mean()
print('collision at 10% load: sim',aloha(.1),'formula',1-math.exp(-.2))
# --- width of the real signal: build LoRa symbols, measure 6 dB width like the lab (100 kHz filter)
def width(sf,bw,rbw):
  fs=4e6; N=2**sf; os=int(fs/bw); n=N*os; k=np.arange(n); out=[]
  for _ in range(60 if sf>9 else 300):
    s=rng.integers(N); f=((s*os+k)%n)/n*bw-bw/2; out.append(np.exp(2j*np.pi*np.cumsum(f)/fs))
  x=np.concatenate(out); L=1<<14; seg=x[:len(x)//L*L].reshape(-1,L)*np.hanning(L); P=(abs(np.fft.fftshift(np.fft.fft(seg,axis=1),axes=1))**2).mean(0)
  fr=(np.arange(L)-L/2)*fs/L; g=np.exp(-4*np.log(2)*(np.arange(-3*rbw,3*rbw,fs/L)/rbw)**2); P=np.convolve(P,g/g.sum(),'same')
  a=fr[P>=P.max()/4]; psd=P/P.sum()
  c=int(round(3000/(fs/L))); return (a[-1]-a[0])/1e3, max(np.convolve(psd,np.ones(c),'same'))
for sf,bw in ((11,500e3),(10,500e3),(7,62.5e3)):
  for r in (100e3,10e3):
    w,pk=width(sf,bw,r); print('SF',sf,bw/1e3,'filter',r/1e3,'-> 6 dB width kHz',round(w,1),'peak 3kHz share dB',round(10*math.log10(pk),1),'=> dBm/3kHz at 15 dBm',round(15+10*math.log10(pk),1))
# --- geometry
R=6371e3*4/3
for h in (30.48,):
  print('exact horizon mi',2*math.sqrt((R+h)**2-R*R)/1609.344)
D=16093.4; lam=299792458/914.2e6
from scipy.optimize import brentq
r=brentq(lambda r:2*math.sqrt((D/2)**2+r*r)-D-lam/2,0,200); print('fresnel by path difference ft: full',r/.3048,'60%',.6*r/.3048,'bulge ft',((D/2)**2/2/R)/.3048)
print('RF exposure mW/cm2 at 20cm: approval',39.81*2/(4*math.pi*400),'ours',31.6*2/(4*math.pi*400))
print('15.249 mW',(.05*3)**2/30*1000)
