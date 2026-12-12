# Korkuluğun yüzü (12 Aralık): tarladaki korkuluğun (farm_details.fbx / Scarecrow) kafasına geçen çuval, düğme gözler,
# dikişli ağız ve boyun ipi. Korkuluğun yerel ölçüsünde modellenir (ön -Y, yukarı +Z), aynı konuma konur.
# Çalıştırma: blender --background --python build_scarecrow_face.py -- "<proje klasörü>"
import bpy, bmesh, math, random, sys
from mathutils import Vector, Matrix
PROJ=sys.argv[sys.argv.index("--")+1].rstrip("/\\")+"/"
FARM=PROJ+"Assets/Models/Farm/"
random.seed(7)
bpy.ops.wm.read_factory_settings(use_empty=True)

def mat(name,col,rough=.9,tex=None):
    m=bpy.data.materials.new(name); m.use_nodes=True; b=next(n for n in m.node_tree.nodes if n.type=='BSDF_PRINCIPLED')
    b.inputs["Base Color"].default_value=(*col,1); b.inputs["Roughness"].default_value=rough; b.inputs["Specular IOR Level"].default_value=0 if rough>=1 else .4
    if tex:
        t=m.node_tree.nodes.new("ShaderNodeTexImage"); t.image=bpy.data.images.load(tex); t.interpolation='Closest'
        m.node_tree.links.new(t.outputs[0],b.inputs["Base Color"])
    return m
sack=mat("Yuz_Cuval",(.3,.22,.12),.95,FARM+"burlap.png")
dark=mat("Yuz_Koyu",(.006,.005,.005),.35)
hole=mat("Yuz_Oyuk",(.004,.003,.003),1)
thread=mat("Yuz_Iplik",(.12,.085,.05),.9)
g=lambda x,s: math.exp(-(x/s)**2)
EYES=[(-.078,2.3,.033),(.074,2.279,.028)]
# çuval yüzeyi: th=0 ön (-Y)
prof=[(2.045,.1),(2.06,.092),(2.08,.112),(2.11,.155),(2.15,.18),(2.19,.192),(2.23,.2),(2.28,.206),(2.32,.203),(2.36,.192),(2.4,.172)]
def prad(z):
    for (a,ra),(b,rb) in zip(prof,prof[1:]):
        if a<=z<=b: return ra+(rb-ra)*(z-a)/(b-a)
    return prof[0][1] if z<prof[0][0] else prof[-1][1]
def surf(th,z):
    r=prad(z); x=r*math.sin(th); f=max(0,math.cos(th))
    for ex,ez,er in EYES: r-=.016*f*g(x-ex,.05)*g(z-ez,.042)        # göz çukuru
    r+=.022*f*g(z-2.352,.02)*g(x,.14)                               # kaş
    r+=.016*f*g(x-.0,.03)*g(z-2.235,.04)                             # burun izi
    r-=.010*f*g(z-mouthz(x),.012)*g(x,.11)                           # ağız oluğu
    r+=.010*g(z-2.13,.03)*max(0,math.sin(th+.5))                     # sağa sarkma
    r+=.0045*math.sin(th*9+z*31)*(1 if z>2.07 else 2)                # kırışık
    return Vector((r*math.sin(th),-r*math.cos(th),z))
def mouthz(x): return 2.166-.25*x*x+.09*x+.003*math.sin(x*40)
def on(x,z,lift=0):
    th=0
    for _ in range(12):
        p=surf(th,z); th+=(x-p.x)/max(.05,abs(p.y))
    p=surf(th,z); n=Vector((p.x,p.y,0)).normalized(); return p+n*lift,n
bm=bmesh.new(); uv=bm.loops.layers.uv.new("UVMap")
N=36; zs=[p[0] for p in prof]; zs=sorted(set(zs+[2.14,2.18,2.22,2.26,2.3,2.34,2.38]))
rings=[]
for j,z in enumerate(zs):
    rings.append([bm.verts.new(surf(2*math.pi*i/N,z+(random.uniform(-.012,.012) if j==0 else 0))) for i in range(N)])
for j in range(len(zs)-1):
    for i in range(N):
        k=(i+1)%N; f=bm.faces.new((rings[j][i],rings[j][k],rings[j+1][k],rings[j+1][i])); f.material_index=0; f.smooth=True
        for l,(a,b) in zip(f.loops,((i,j),(i+1,j),(i+1,j+1),(i,j+1))): l[uv].uv=(a/N*5,(zs[b]-1.96)*3.8)
def tube(a,b,r,mi,seg=5):
    d=b-a; 
    if d.length<1e-5:return
    q=d.to_track_quat('Z','Y').to_matrix()
    A=[];B=[]
    for s in range(seg):
        o=q@Vector((r*math.cos(2*math.pi*s/seg),r*math.sin(2*math.pi*s/seg),0)); A.append(bm.verts.new(a+o));B.append(bm.verts.new(b+o))
    for s in range(seg):
        t=(s+1)%seg; bm.faces.new((A[s],A[t],B[t],B[s])).material_index=mi
    bm.faces.new(A[::-1]).material_index=mi; bm.faces.new(B).material_index=mi
def button(x,z,r,rot):
    c,n=on(x,z,.015); q=n.to_track_quat('Z','Y').to_matrix()@Matrix.Rotation(rot,3,'Z')
    pr=[(0,r*.97),(.006,r),(.011,r*.9),(.008,r*.74)]; R=[]
    for h,rr in pr: R.append([bm.verts.new(c+q@Vector((rr*math.cos(2*math.pi*s/14),rr*math.sin(2*math.pi*s/14),h))) for s in range(14)])
    for a,b in zip(R,R[1:]):
        for s in range(14): bm.faces.new((a[s],a[(s+1)%14],b[(s+1)%14],b[s])).material_index=1
    bm.faces.new(R[-1]).material_index=1
    for a in (math.pi/4,-math.pi/4):  # X dikiş
        d=Vector((math.cos(a),math.sin(a),0))*r*.42; tube(c+q@(d+Vector((0,0,.0105))),c+q@(-d+Vector((0,0,.0105))),.0024,2)
def patch(cx,cz,rx,rz,jit,drip=0,seg=22,lift=.006):
    # kumaşa yapışık koyu, kenarı düzensiz leke/oyuk
    ph=random.uniform(0,6); rr=[1+jit*(math.sin(3*t+ph)+.7*math.sin(7*t+2*ph)) for t in [2*math.pi*q/seg for q in range(seg)]]
    R=[]
    for fr in (1,.6,.3):
        R.append([bm.verts.new(on(cx+rx*fr*rr[q]*math.cos(2*math.pi*q/seg), cz+rz*fr*rr[q]*math.sin(2*math.pi*q/seg)-(drip*fr*max(0,-math.sin(2*math.pi*q/seg))**6),lift)[0]) for q in range(seg)])
    for a,b in zip(R,R[1:]):
        for q in range(seg): bm.faces.new((a[q],a[(q+1)%seg],b[(q+1)%seg],b[q])).material_index=3
    bm.faces.new(R[-1]).material_index=3
for (x,z,r),dr in zip(EYES,(.03,.012)): patch(x,z-.003,r*1.55,r*1.4,.07,dr)
for k,(x,z,r) in enumerate(EYES): button(x,z,r,.3 if k else -.15)
# ağız: koyu yarık + düzensiz dikişler
pts=[on(x,mouthz(x),.0012)[0] for x in [-.138+.276*i/20 for i in range(21)]]
W=[]
for i in range(21):
    x=-.138+.276*i/20; h=.0025+.0085*math.sin(math.pi*i/20)**.6*(1+.35*math.sin(i*1.9)); mz=mouthz(x)
    W.append((bm.verts.new(on(x,mz-h,.006)[0]),bm.verts.new(on(x,mz+h,.006)[0])))
for (a,b),(c,d) in zip(W,W[1:]): bm.faces.new((a,c,d,b)).material_index=3
x=-.126
while x<.13:
    h=random.uniform(.019,.031); s=random.uniform(-.007,.007); mz=mouthz(x)
    P=[on(x+s*t,mz+h*t,.009 if abs(t)<.9 else 0)[0] for t in (-1,-.5,0,.5,1)]
    for a,b in zip(P,P[1:]): tube(a,b,.0029,2)
    x+=random.uniform(.021,.03)
# alından inen dikiş yeri
zz=[2.395-.012*i for i in range(8)]
for i,z in enumerate(zz):
    a,_=on(.022+.004*math.sin(i)-.012,z-.004,.002); b,_=on(.022+.012,z+.004,.002); tube(a,b,.002,2)
# boyun ipi
for off in (0,.011):
    R=[]
    for i in range(24):
        th=2*math.pi*i/24; p=surf(th,2.062+off); R.append(p+Vector((p.x,p.y,0)).normalized()*.005)
    for a,b in zip(R,R[1:]+R[:1]): tube(a,b,.006,2)
a,_=on(.03,2.065,.012)
tube(a,a+Vector((.012,-.012,-.07)),.0045,2); tube(a,a+Vector((-.02,-.01,-.055)),.0045,2)
bm.normal_update(); me=bpy.data.meshes.new("Korkuluk_Yuz"); bm.to_mesh(me); bm.free()
ob=bpy.data.objects.new("Korkuluk_Yuz",me); bpy.context.collection.objects.link(ob)
for m in (sack,dark,thread,hole): me.materials.append(m)
print("TRIS",sum(len(p.vertices)-2 for p in me.polygons))
bpy.ops.export_scene.fbx(filepath=FARM+"Korkuluk_Yuz.fbx",object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',mesh_smooth_type='FACE',path_mode='STRIP',add_leaf_bones=False,bake_anim=False)
