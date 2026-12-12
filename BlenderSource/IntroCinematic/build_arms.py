# Wayne'in kolları: köşeli, az poligonlu eller (bütün pozlar), ceket kolu ve bilek. Giriş, oyun sonu ve oynanış.
# Arka planda: blender --background --python build_arms.py -- <proje> [önizleme klasörü]
# Çıktı: Assets/Models/IntroCinematic/IC_Arms.fbx ve Textures/IC_Arms.png (tek doku, 4x3 hücre).
#
# Koordinatlar Unity'deki el çerçevesinde yazılır (U), Blender'a (x, z, y) olarak çevrilir;
# MeshGO'nun 180° düzeltmesiyle Unity'de aynen (x, y, z) olur.
# Sağ el: +Z parmak yönü, +Y başparmak tarafı, avuç -X'e bakar. Orijin = kavrama merkezi; bilek (0.020, 0, -0.118).
# Kol parçaları: pivot proksimal eklemde, +Z boyunca. Ölçüler ArmRig'deki UpperLen / ForeLen / WristLocal ile aynı.
# 12 Aralık 2026: eski kutu avuç + boru parmaklar yerine; poz tanımları aynı, "Fener" ve "Cakmak" oynanış için eklendi.
import bpy, bmesh, math, random, sys, os
from mathutils import Vector as V, Matrix
argv=sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
PROJECT=argv[0] if argv else os.path.abspath(os.path.join(os.path.dirname(__file__),"..",".."))
PREVIEW=argv[1] if len(argv)>1 else None
MODELS=os.path.join(PROJECT,"Assets","Models","IntroCinematic"); CELL,COLS,ROWS=144,4,3
random.seed(3); HTRI=620
bpy.ops.wm.read_factory_settings(use_empty=True)
S=bpy.context.scene
B=lambda p: V((p[0],p[2],p[1]))          # Unity -> Blender
import numpy as np
from mathutils.bvhtree import BVHTree
from mathutils import noise
BAY=[[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]]
def ao(bvh,p,n,dist,k=40):
    h=0; t=n.orthogonal().normalized(); b=n.cross(t)
    for i in range(k):
        u=(i+.5)/k; a=i*2.39996; rr=math.sqrt(u); d=(t*math.cos(a)+b*math.sin(a))*rr+n*math.sqrt(1-u)
        q=bvh.ray_cast(p+n*.0012,d,dist)
        if q[0] is not None: h+=1-q[3]/dist
    return 1-h/k
ATLAS=np.zeros((ROWS*CELL,COLS*CELL,4),np.float32); cells=[0]
def bake(o,shade,bvh,lv=20):
    """her pikselin 3B yerine göre boyanmış, az renkli, iri pikselli doku"""
    size=CELL; me=o.data; uv=me.uv_layers.active.data; img=np.zeros((size,size,4),np.float32); done=np.zeros((size,size),bool)
    for f in me.polygons:
        li=list(f.loop_indices)
        for q in range(1,len(li)-1):
            T=[li[0],li[q],li[q+1]]; U=[uv[i].uv*size for i in T]; P=[me.vertices[me.loops[i].vertex_index].co for i in T]
            x0,x1=int(min(u.x for u in U))-1,int(max(u.x for u in U))+2; y0,y1=int(min(u.y for u in U))-1,int(max(u.y for u in U))+2
            D=(U[1].x-U[0].x)*(U[2].y-U[0].y)-(U[2].x-U[0].x)*(U[1].y-U[0].y)
            if abs(D)<1e-9: continue
            for y in range(max(0,y0),min(size,y1)):
                for x in range(max(0,x0),min(size,x1)):
                    px,py=x+.5,y+.5
                    a=((U[1].x-px)*(U[2].y-py)-(U[2].x-px)*(U[1].y-py))/D; b=((U[2].x-px)*(U[0].y-py)-(U[0].x-px)*(U[2].y-py))/D; c=1-a-b
                    m=min(a,b,c)
                    if m<-.6 or (m<-.001 and done[y,x]): continue
                    if m>=-.001: done[y,x]=True
                    elif img[y,x,3]>0: continue
                    a,b,c=max(a,0),max(b,0),max(c,0); t=a+b+c
                    p=(P[0]*a+P[1]*b+P[2]*c)/t; col=shade(p,f.normal,bvh); th=(BAY[y%4][x%4]/16-.47)/lv*.6
                    g=[min(1,max(0,math.floor((v**(1/2.2)+th)*lv+.5)/lv)) for v in col]; img[y,x]=(*g,1)
    n=cells[0]; cells[0]+=1; cx,cy=n%COLS,n//COLS
    ATLAS[cy*CELL:(cy+1)*CELL,cx*CELL:(cx+1)*CELL]=img
    for l in uv: l.uv=((l.uv.x+cx)/COLS,(l.uv.y+cy)/ROWS)
    me.materials.clear(); me.materials.append(MAT["IC_Sleeve" if "Arm" in o.name or "arm" in o.name else "IC_Skin"])
    for f in me.polygons: f.material_index=0; f.use_smooth=False
def unwrap(o):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=math.radians(66),island_margin=.02); bpy.ops.object.mode_set(mode='OBJECT')
MAT={n:bpy.data.materials.new(n) for n in ("IC_Skin","IC_Sleeve")}
G=lambda d,s: math.exp(-(d/s)**2)
mixc=lambda a,b,t: tuple(x+(y-x)*t for x,y in zip(a,b))
# --- pozlar (build_arms.py ile aynı)
FINGERS=[(0.029,1.00,-0.012),(0.009,1.08,-0.008),(-0.011,1.00,-0.012),(-0.030,0.82,-0.020)]
PHALANX=(0.045,0.027,0.021); THUMB_BASE=(0.018,0.030,-0.092)
HOLD=[(73,52,48),(79,56,48),(73,52,48),(58,40,44)]
GRIP=(50,75,55)
POSES={   # ad: (her parmak için bükülme, başparmak noktaları)
 "Grip":([GRIP]*4,[THUMB_BASE,(-0.008,0.052,-0.055),(-0.026,0.050,-0.025),(-0.036,0.040,-0.004)]),
 "Relax":([(22,30,22),(25,34,25),(28,38,26),(32,42,30)],[THUMB_BASE,(-0.002,0.058,-0.060),(-0.014,0.064,-0.032),(-0.022,0.060,-0.010)]),
 # r=0.021 silindiri sarar, eksen el yerelinde (-0.018, y, -0.032)
 "Hold":(HOLD,[THUMB_BASE,(-0.0064,0.046,-0.0639),(-0.044,0.054,-0.0539),(-0.0515,0.050,-0.0261)]),
 # işaret parmağı ile başparmak arasında anahtar; diğer üçü fener tutmaya devam eder
 "Pinch":([(40,45,25),HOLD[1],HOLD[2],HOLD[3]],[THUMB_BASE,(0.010,0.055,-0.050),(-0.010,0.060,0.000),(-0.022,0.054,0.024)]),
 "Open":([(4,6,4),(3,5,4),(4,6,5),(6,8,6)],[THUMB_BASE,(0.006,0.062,-0.068),(0.002,0.078,-0.044),(0.000,0.088,-0.022)]),
 # oynanış, eldeki fener (r=0.0175): Hold'un sıkısı
 "Fener":([(76,55,52),(82,59,52),(76,55,52),(62,44,48)],[THUMB_BASE,(-0.004,0.046,-0.0615),(-0.0375,0.052,-0.0545),(-0.0455,0.047,-0.0275)]),
 # oynanış, çakmak: 6 x 2.4 cm gövde, x -0.024..0, z -0.038..0.022; parmaklar arkadan sarar, başparmak önde
 "Cakmak":([(15,70,45),(13,72,45),(16,70,46),(24,74,44)],[THUMB_BASE,(-0.012,0.044,-0.062),(-0.034,0.040,-0.036),(-0.0355,0.030,-0.012)]),
}
def fpts(y,L,kz,bends):
    p=V((0.020,y,kz)); pts=[p.copy()]; th=0
    for ln,b in zip(PHALANX,bends):
        th+=math.radians(b); p=p+V((-math.sin(th),0,math.cos(th)))*ln*L; pts.append(p.copy())
    return pts
def cone(bm,a,b,ra,rb,seg=16,flat=1.0,axis=None):
    # uçları küre kapaklı konik kapsül; flat: axis yönünde basıklık
    d=(b-a); L=d.length; z=d.normalized(); ref=axis or (V((0,1,0)) if abs(z.y)<.9 else V((1,0,0)))
    u=(ref-z*ref.dot(z)).normalized(); v=z.cross(u); prof=[]
    for i in range(6): t=math.pi/2*(1-i/5); prof.append((-ra*math.sin(t),ra*math.cos(t)))
    for i in range(6): t=math.pi/2*i/5; prof.append((L+rb*math.sin(t),rb*math.cos(t)))
    R=[[bm.verts.new(a+z*h+(u*math.cos(2*math.pi*k/seg)*flat+v*math.sin(2*math.pi*k/seg))*max(r,1e-5)) for k in range(seg)] for h,r in prof]
    for p,q in zip(R,R[1:]):
        for k in range(seg): bm.faces.new((p[k],p[(k+1)%seg],q[(k+1)%seg],q[k]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
def ell(bm,c,r,rot=None):
    m=Matrix.Translation(c)@((rot or Matrix.Identity(3)).to_4x4())@Matrix.Diagonal((*r,1)); bmesh.ops.create_uvsphere(bm,u_segments=20,v_segments=12,radius=1,matrix=m)
def hand(pose):
    bends,th=POSES[pose]; bm=bmesh.new(); nails=[]
    X=V((1,0,0))
    wr=V((.0205,0,-.118))
    for (y,L,kz),b in zip(FINGERS,bends):
        P=fpts(y,L,kz,b); R=[.0103,.0094,.0084,.0072]
        for i in range(3):
            a,c=P[i],P[i+1]; e=c if i<2 else c-(c-a).normalized()*.0045
            cone(bm,a,e,R[i]*.95,R[i+1]*.97)
            dirn=(c-a).normalized(); back=V((dirn.z,0,-dirn.x))   # elin sırtı tarafı
            if i: ell(bm,a+back*.0012,(R[i]*1.0,R[i]*.98,R[i]*1.0))   # boğum
            ell(bm,(a+c)/2-back*.002,(R[i]*.86,R[i]*.86,R[i]*.86))      # parmak eti
        a,c=P[2],P[3]; d=(c-a).normalized(); back=V((d.z,0,-d.x)); nails.append((c-d*.007+back*.0062,d,back,.0058*(.9 if L<.9 else 1),.0075))
        # tarak kemiği + boğum
        base=V((.0195,y*.62,-.1)); cone(bm,base,P[0],.0125,.0112); ell(bm,P[0]+V((.0035,0,.001)),(.0095,.0098,.0105))
        cone(bm,base+V((.0075,0,.02)),P[0]+V((.006,0,-.006)),.0042,.0042)                                  # tendon
    # avuç dolgusu, başparmak ve serçe yastıkları, bilek
    ell(bm,V((.016,0,-.062)),(.0155,.037,.048)); ell(bm,V((.017,0,-.03)),(.0135,.037,.02))
    ell(bm,V((.006,-.026,-.072)),(.0145,.0145,.033))
    T=[V(t) for t in th]
    cone(bm,V((.016,.018,-.1)),T[1],.0175,.0128); ell(bm,(V(T[0])*.5+T[1]*.5)+V((-.002,-.006,0)),(.0165,.0165,.024))
    cone(bm,T[1],T[2],.0122,.0104); ell(bm,T[1],(.0128,.0128,.0128)); d=(T[3]-T[2]).normalized(); cone(bm,T[2],T[3]-d*.005,.0108,.0088); ell(bm,T[2],(.0112,)*3)
    # başparmak tırnağı: bükülme düzleminin dış tarafı
    w=(T[2]-T[1]); bk=(w-d*w.dot(d)); bk=bk.normalized() if bk.length>1e-4 else V((0,1,0)); bk=(bk+V((0,.5,0))); bk=(bk-d*bk.dot(d)).normalized()
    nails.append((T[3]-d*.0065+bk*.0078,d,bk,.0075,.0092))
    cone(bm,V((.0205,0,-.175)),V((.0205,0,-.1)),.0265,.0255,seg=24,flat=.72,axis=V((1,0,0))) if False else None
    for i in range(6): ell(bm,V((.0205,0,-.172+.014*i)),(.0195,.0268+.0008*i,.014))
    ell(bm,V((.033,-.018,-.135)),(.007,.0075,.009))                                                       # bilek çıkıntısı
    me=bpy.data.meshes.new("h"); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free()
    o=bpy.data.objects.new("Hand_R_"+pose,me); S.collection.objects.link(o); bpy.context.view_layer.objects.active=o; o.select_set(True)
    m=o.modifiers.new("r",'REMESH'); m.mode='VOXEL'; m.voxel_size=.0010
    m=o.modifiers.new("s",'SMOOTH'); m.factor=.5; m.iterations=7
    m=o.modifiers.new("d",'DECIMATE'); m.ratio=.5
    for x in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=x.name)
    tr=sum(len(p.vertices)-2 for p in o.data.polygons); hb=bmesh.new(); hb.from_mesh(o.data); bvh=BVHTree.FromBMesh(hb); hb.free()
    m=o.modifiers.new("d",'DECIMATE'); m.ratio=HTRI/tr; bpy.ops.object.modifier_apply(modifier="d")
    unwrap(o); joints=[]
    for (y,L,kz),b in zip(FINGERS,bends):
        P=fpts(y,L,kz,b); dd=[(P[i+1]-P[i]).normalized() for i in range(3)]
        joints+=[(P[0]+V((.011,0,0)),dd[0],.010),(P[1]+V((dd[1].z,0,-dd[1].x))*.009,dd[1],.008),(P[2]+V((dd[2].z,0,-dd[2].x))*.008,dd[2],.0065)]
    joints.append((T[1],(T[2]-T[1]).normalized(),.011)); joints.append((T[2],(T[3]-T[2]).normalized(),.010))
    def shade(p,n,bvh):
        c=(.36,.195,.125); k=noise.fractal(p*32,1,2,2); c=mixc(c,(.27,.15,.098),min(1,max(0,.4+k*.7)))
        for q,d,w in joints:
            e=(p-q).length; c=mixc(c,(.40,.15,.10),.38*G(e,w))                        # kızarmış boğum
            if e<w*1.25 and abs(math.sin((p-q).dot(d)*900))>.9: c=mixc(c,(.12,.065,.045),.45)   # deri çizgisi
        g=noise.fractal(p*48+V((7,3,1)),1,2,3)                                         # kir
        c=mixc(c,(.09,.062,.042),.42*min(1,max(0,(g-.14)*4)))
        for q,d,bk,w,l in nails:
            e=p-(q-d*.0025); a=e.dot(d.cross(bk))/w; t=e.dot(d)/l; rr=a*a+t*t
            if n.dot(bk)>.25 and e.dot(bk)>-.006 and rr<1.5:
                c=(.47,.36,.25) if rr<.85 else (.07,.04,.03)                             # tırnak, kirli kenar
                if rr<.85 and t>.6: c=(.16,.12,.08)
        a=ao(bvh,p,n,.035); s=.22+.78*a**1.5; return tuple(v*s for v in c)
    bake(o,shade,bvh,26); return o
def sleeve(name,L,r0,r1,cuff):
    # kumaş kol: +Z boyunca; dirsekte ve manşette yığılan kırışıklar
    bm=bmesh.new(); N=10; M=15; R=[]; z0=-.03; z1=L-(.002 if cuff else -.03)
    for j in range(M+1):
        t=j/M; z=z0+(z1-z0)*t; row=[]
        for k in range(N):
            a=2*math.pi*k/N; r=r0+(r1-r0)*t
            if not cuff: r*=math.sqrt(max(.0,1-max(0,(-z)/.032)**2))*.999+.001 if z<0 else 1
            else: r*=math.sqrt(max(0,1-max(0,(-z)/.032)**2)) if z<0 else 1
            near=math.exp(-((z-.02)/.06)**2)+ .9*math.exp(-((z-(L-.07))/.045)**2)
            w=math.sin(j*2.3+1.6*math.sin(a+.6)+.9*math.sin(2*a+j))
            r+=(.0016+.0034*near)*w; r+=.0016*math.sin(2*a+z*17)
            if cuff:
                c=(z-(L-.058))
                if c>0: r=r1+.0022+.0006*math.sin(3*a+1)      # manşet
                if 0<c<.004: r-=.0020*(1-c/.004)
                if z>L-.0165: r-=.0012
            row.append(bm.verts.new(V((r*math.cos(a)*.93,r*math.sin(a),z))))
        R.append(row)
    for p,q in zip(R,R[1:]):
        for k in range(N): bm.faces.new((p[k],p[(k+1)%N],q[(k+1)%N],q[k]))
    bm.faces.new(R[0][::-1])
    if cuff:  # içe kıvrım
        I=[bm.verts.new(V((v.co.x*.88,v.co.y*.88,v.co.z))) for v in R[-1]]; J=[bm.verts.new(V((v.co.x*.84,v.co.y*.84,L-.06))) for v in R[-1]]
        for p,q in ((R[-1],I),(I,J)):
            for k in range(N): bm.faces.new((p[k],p[(k+1)%N],q[(k+1)%N],q[k]))
        bm.faces.new(J)
    else: bm.faces.new(R[-1])
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces)
    for f in bm.faces: f.smooth=True
    me=bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o=bpy.data.objects.new(name,me); S.collection.objects.link(o); unwrap(o)
    hb=bmesh.new(); hb.from_mesh(me); bvh=BVHTree.FromBMesh(hb); hb.free()
    def shade(p,n,bvh):
        a=math.atan2(p.y,p.x); k=noise.fractal(p*28,1,2,4); c=mixc((.034,.042,.058),(.018,.021,.027),min(1,max(0,.4+k)))
        if (int(a*18+50)+int(p.z*520+90))%2: c=tuple(v*1.22 for v in c)                      # dokuma
        c=mixc(c,(.075,.062,.045),.5*max(0,min(1,(noise.fractal(p*60+V((4,4,4)),1,2,3)-.1)*3)))   # çamur/toz
        if abs(a-2.2)<.05: c=tuple(v*.35 for v in c)                                         # dikiş
        if cuff:
            e=L-.002-p.z
            if .044<e<.048: c=tuple(v*.3 for v in c)
            if 0<=e<.004 and p.xy.length>r1: c=(.10,.098,.092)                                  # yıpranmış kenar
            for zz in (L-.030,L-.046):
                q=((a+1.05)*r1)**2+(p.z-zz)**2
                if q<.0052**2: c=(.11,.095,.07)
                elif q<.0068**2: c=(.006,.006,.007)
        s=.3+.7*ao(bvh,p,n,.04,28)**1.3; s*=1+3.2*max(-.2,min(.2,(p.xy.length-(r0+(r1-r0)*max(0,p.z)/L))/.02)); return tuple(max(0,v*s) for v in c)
    bake(o,shade,bvh,28); return o

def wrist():
    """kolluk ile elin arasını kapatan deri yuvarlağı; birim çap (Unity küresi gibi), JointSize ile ölçeklenir"""
    bm=bmesh.new(); bmesh.ops.create_uvsphere(bm,u_segments=9,v_segments=6,radius=.5); me=bpy.data.meshes.new("Wrist"); bm.to_mesh(me); bm.free()
    o=bpy.data.objects.new("Wrist",me); S.collection.objects.link(o); unwrap(o)
    def shade(p,n,bvh): return mixc((.30,.165,.107),(.2,.115,.075),min(1,max(0,.45+noise.fractal(p*3,1,2,2)*.7)))
    bake(o,shade,None,26); return o
def to_blender(o,mirror=False):
    for v in o.data.vertices: v.co=V((-v.co.x if mirror else v.co.x,v.co.z,v.co.y))
    if not mirror: o.data.flip_normals()
objs=[]
for pose in POSES:
    o=hand(pose); objs.append(o)
    if pose not in ("Fener","Cakmak"):
        l=o.copy(); l.data=o.data.copy(); l.name="Hand_L_"+pose; S.collection.objects.link(l); to_blender(l,True); objs.append(l)
    to_blender(o); print("EL",pose,sum(len(p.vertices)-2 for p in o.data.polygons))
for o in (sleeve("Forearm",.31,.044,.0365,True),sleeve("UpperArm",.34,.053,.046,False),wrist()): to_blender(o); objs.append(o)
im=bpy.data.images.new("IC_Arms",COLS*CELL,ROWS*CELL); im.pixels=ATLAS.ravel().tolist(); im.filepath_raw=os.path.join(MODELS,"Textures","IC_Arms.png") if not PREVIEW else os.path.join(PREVIEW,"IC_Arms.png"); im.file_format='PNG'; im.save()
bpy.ops.object.select_all(action='DESELECT')
for o in objs: o.data.name=o.name; o.select_set(True)
bpy.context.view_layer.objects.active=objs[0]
bpy.ops.export_scene.fbx(filepath=os.path.join(PREVIEW or MODELS,"IC_Arms.fbx"),use_selection=True,object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',bake_space_transform=True,
    axis_forward='-Z',axis_up='Y',mesh_smooth_type='FACE',add_leaf_bones=False,bake_anim=False,path_mode='STRIP')
if PREVIEW:
    for m in MAT.values():
        m.use_nodes=True; nt=m.node_tree; b=next(n for n in nt.nodes if n.type=='BSDF_PRINCIPLED'); t=nt.nodes.new("ShaderNodeTexImage"); t.image=im; t.interpolation='Closest'; nt.links.new(t.outputs[0],b.inputs["Base Color"]); b.inputs["Roughness"].default_value=.95
    bpy.ops.mesh.primitive_cube_add(size=1,location=(0,0,0)); k=bpy.context.object; k.scale=(.024,.06,.1); k.location=(-.012,-.008,.032)
    R=[o for o in objs if "_R_" in o.name]; L=[o for o in objs if "_L_" in o.name]
    for i,o in enumerate(R): o.location=((i%7)*.2,0,0); o.rotation_euler=(0,0,0)
    ci=[o.name for o in R].index("Hand_R_Cakmak"); k.location.x+=ci*.2
    copies=[]
    for i,o in enumerate(R): c=o.copy(); c.location=(i*.2,0,-.24); c.rotation_euler=(0,0,math.pi); S.collection.objects.link(c)
    k2=k.copy(); k2.location=(ci*.2+.012,.008,-.24+.032); S.collection.objects.link(k2)
    for i,o in enumerate(L): o.location=(i*.2,0,-.48)
    for i,n in enumerate(("Forearm","UpperArm","Wrist")): bpy.data.objects[n].location=(1.1+i*.13,-.1,-.5); 
    bpy.data.objects["Wrist"].scale=(.06,)*3
    S.render.engine='CYCLES'; S.cycles.samples=32; S.cycles.device='CPU'; S.view_settings.view_transform='Standard'
    w=bpy.data.worlds.new("w"); S.world=w; w.use_nodes=True; w.node_tree.nodes["Background"].inputs[0].default_value=(.4,.4,.45,1)
    cam=bpy.data.objects.new("c",bpy.data.cameras.new("c")); S.collection.objects.link(cam); S.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=1.5
    t=V((.62,0,-.22)); cam.location=t+V((-1.6,-.8,.9)); cam.location=t+V((-.9,-1.6,.8)); cam.rotation_euler=(t-cam.location).to_track_quat('-Z','Y').to_euler()
    l=bpy.data.objects.new("l",bpy.data.lights.new("l",'SUN')); l.data.energy=3; l.rotation_euler=(.6,-.4,.2); S.collection.objects.link(l)
    S.render.resolution_x=1500; S.render.resolution_y=820; S.render.filepath=os.path.join(PREVIEW,"pozlar.png"); bpy.ops.render.render(write_still=True)
