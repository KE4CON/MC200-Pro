import FreeCAD as A, Part,csv,math
V=A.Vector
def box(x,y,z,w,h,d):return Part.makeBox(w,h,d,V(x,y,z))
B={r[0]:list(map(float,r[1:])) for r in list(csv.reader(open('E65.csv')))[1:]}
items=[box(*v) for k,v in B.items() if v[2]<60]
lid=box(0,0,62.5,316,236,2.5)
for k,v in B.items():
 if k.startswith(('channel','bridge','pivot')):
  lid=lid.cut(box(*v))
for i in range(5):lid=lid.cut(box(202,22+6*i,62,38,3,4))
for x in [48,268]:
 items.extend([Part.makeCylinder(14,32,V(x-16,40,74),V(1,0,0)),box(x-8,54,60,16,177,2.5)])
items+=[lid,box(56,215,60,204,16,2.5),box(14,226,65,14,10,7),box(288,226,65,14,10,7)]
stand=[box(x-6,40,63,12,190,6) for x in [48,268]]+[box(54,217,63,208,13,6)]
# Barrel proxies contain the roots. Check rear skin outside the barrel zones.
for a in range(91):
 parts=[]
 for s in stand:
  p=s.copy();p.rotate(V(0,40,74),V(1,0,0),a);parts.append(p)
  assert p.BoundBox.ZMin>62.49
  if p.BoundBox.ZMin<65:assert p.common(lid).Volume<1e-6
 if a in (0,60):
  name='E65-'+str(a)+'.step';Part.makeCompound(items+parts).exportStep(name);assert Part.read(name).isValid()
print('PASS')
