"""Audit of the 500 kHz mesh guide, 2026-12-22: reach by Longley-Rice (area mode). Needs itmlogic. Audit only."""
import math,sys
from itmlogic.misc.qerfi import qerfi
from itmlogic.preparatory_subroutines.qlra import qlra
from itmlogic.lrprop import lrprop
from itmlogic.statistics.avar import avar
def loss(km,hb,hm,dh,kst):
    p=dict(fmhz=914.2,hg=[hb,hm],dh=dh,ipol=1,ens0=301,eps=15,sgm=.005,klimx=5,mdvarx=3,gma=157e-9,kwx=0,lvar=0)
    p['wn']=p['fmhz']/47.7; p['ens']=p['ens0']; p['gme']=p['gma']*(1-.04665*math.exp(p['ens']/179.3))
    zq=complex(p['eps'],376.62*p['sgm']/p['wn']); p['zgnd']=math.sqrt(zq.real-1)/zq
    p=qlra(list(kst),p); p['lvar']=max(1,p['lvar']); p=lrprop(km*1000,p)
    z=qerfi([.5])[0]
    r=avar(z,z,z,p); a=r[0] if isinstance(r,tuple) else r
    return 32.45+20*math.log10(914.2*km)+a
def rng(hb,hm,dh,kst,allowed):
    last=0; km=.5
    while km<80:
        if loss(km,hb,hm,dh,kst)<=allowed: last=km
        elif last: break
        km+=.25
    return last/1.609344
for hb in (30.48,45.72,60.96):
  for hm,g,k in ((1.5,0,(1,0)),(9,2,(1,1))):
    A=17+g+126.5-20
    print(round(hb/.3048),'ft', 'hand' if g==0 else 'roof', {dh:round(rng(hb,hm,dh,k,A),1) for dh in (10,30,60)},'with 15 dB trees/houses',{dh:round(rng(hb,hm,dh,k,A-15),1) for dh in (10,30)})
print('noisy +10dB, 100ft roof open', round(rng(30.48,9,10,(1,1),17+2+126.5-30),1),'hand open',round(rng(30.48,1.5,10,(1,0),17+126.5-30),1))
