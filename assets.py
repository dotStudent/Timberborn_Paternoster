"""Original unit-block geometry. Field numbers from the installed TimbermeshDTO."""
from struct import pack
import zlib
from math import cos, sin, tau


def varint(n):
    n &= (1 << 64) - 1
    data = bytearray()
    while n > 127:
        data.append((n & 127) | 128)
        n >>= 7
    data.append(n)
    return bytes(data)


def field(i, v):
    if isinstance(v, int):
        return varint(i * 8) + varint(v)
    if isinstance(v, float):
        return varint(i * 8 + 5) + pack('<f', v)
    if isinstance(v, str):
        v = v.encode()
    return varint(i * 8 + 2) + varint(len(v)) + v


def frame(finished, levels=1):
    def structure(box):
        height = levels if finished else .25
        for x in (.035, 1.965):
            for z in (.070, .930):
                box((x, height/2, z), (.065, height, .135))
            if finished:
                box((x, height/2, .5), (.044, height, .055), 1)
                for level in range(levels):
                    box((x, level+.50, .5), (.058, .06, .89))
        for z in (.011, .989):
            box((1, height-.04, z), (1.98, .075, .020))
        for x in (.5, 1.5):
            if not finished:
                box((x, .055, .5), (.82,.09,.78), 1)
                continue
            # Two matching thresholds with direction marks on the fascia.
            for level in range(1,levels+1):
                direction = 1 if x < 1 else -1
                for face in (-1, 1):
                    box((x, level-.035, .5+face*.46), (.68,.07,.08), 1)
                    box((x, level-.10, .5+face*.455), (.28,.18,.060))
                    for side in (-1, 1):
                        box((x+side*.048, level-.10, .5+face*.492),
                            (.14,.036,.014), 1, -side*direction*tau/9)
        if levels>1:
            box((1,.004,.5),(1.92,.008,.80))
    return timbermesh('Paternoster',structure)


def cabin():
    def platform(box):
        # Local origin at the deck centre, both long sides open.
        for i in range(6):
            box((0,-.023,-.35+i*.14),(.84,.046,.138),1)
        for x in (-.31,.31):
            box((x,-.054,0),(.085,.018,.78))
        for side in (-1,1):
            x = side*.383
            for z in (-.31,.31):
                box((x,.145,z),(.054,.31,.05))
            box((x,.285,0),(.064,.055,.68),1)
            # Opposite corners, same offsets as Circuit.Pin* in the runtime.
            y=-.022 if side>0 else -.043
            box((side*.385,y,side*.387),(.071,.044,.080))
            box((side*.385,y,side*.440),(.032,.032,.075),1)
    return timbermesh('Cabin',platform)


def wheel():
    def pulley(box):
        for i in range(28):
            angle = tau*i/28
            box((.421*cos(angle),.421*sin(angle),0),(.072,.099,.042),0,angle)
            if i%2==0:
                box((.425*cos(angle),.425*sin(angle),0),(.030,.030,.053),1,angle)
        for i in range(4):
            box((0,0,0),(.806,.052,.034),1,i*tau/8)
        box((0,0,0),(.155,.155,.044))
        box((0,0,0),(.083,.083,.054),1)
    return timbermesh('ReturnWheel',pulley)


def link():
    def joint(box):
        # Unit length along +Y. The animated mesh joins consecutive pin centres.
        box((0,.50,0),(.041,.95,.026),1)
        box((0,0,0),(.058,.30,.043))
        box((0,0,0),(.027,.16,.054),1)
    return timbermesh('ChainLink',joint)


def bearing():
    def bracket(box):
        # The rear bracket is rotated 180 degrees about the vertical axis.
        box((-.385,0,.039),(1.98,.057,.018))
        box((0,0,.039),(.184,.148,.019),1)
        box((0,0,.024),(.065,.065,.051))
        for side in (-1,1):
            box((side*.065,0,.046),(.022,.022,.008))
    return timbermesh('Bearing',bracket)


def timbermesh(name, draw):
    attributes = {'position': [], 'normal': [], 'tangent': [], 'color': [], 'uv0': []}
    indices = [[], []]

    def box(center, size, material=0, angle=0):
        def rotate(vector):
            x,y,z = vector
            return (x*cos(angle)-y*sin(angle),x*sin(angle)+y*cos(angle),z)
        for axis in range(3):
            u, v = (axis + 1) % 3, (axis + 2) % 3
            for sign in (-1, 1):
                first = len(attributes['position']) // 3
                for a, b in ((0, 0), (1, 0), (1, 1), (0, 1)):
                    normal, tangent = [0]*3, [0]*3
                    normal[axis], tangent[u] = sign, sign
                    corner = normal.copy()
                    corner[u], corner[v] = sign * (2*a-1), 2*b-1
                    offset = rotate([s*k/2 for s,k in zip(size,corner)])
                    attributes['position'].extend(c+d for c,d in zip(center,offset))
                    attributes['normal'].extend(rotate(normal))
                    attributes['tangent'].extend((*rotate(tangent),1))
                    attributes['color'].extend([1]*4)
                    attributes['uv0'].extend([a, b])
                indices[material].extend(first+i for i in (0,1,2,0,2,3))

    draw(box)
    n = len(attributes['position']) // 3
    node = field(1,-1) + field(2,name) + field(3,b'')
    node += field(4,field(4,1.0)) + field(5,b''.join(field(i,1.0) for i in (1,2,3)))
    node += field(6,n)
    for name, values in attributes.items():
        data = pack('<%df' % len(values), *values)
        prop = field(1,name) + field(2,4) + field(3,len(values)//n) + field(4,data)
        node += field(7,prop)
    for faces, material in zip(indices, ('BaseWoodCommon', 'BaseWoodCommon_Amber')):
        mesh = field(1,b''.join(map(varint,faces))) + field(2,material)
        node += field(8,mesh)
    return zlib.compress(field(3,node))


def icon():
    def chunk(tag, data):
        return pack('>I',len(data)) + tag + data + pack('>I',zlib.crc32(tag+data))
    def pixel(x,y):
        if 5 <= x <= 90 and 7 <= y <= 88:
            if x < 12 or x > 83 or abs(x-47.5) < 3 or y < 14 or y > 81:
                return bytes((188,118,62,255))
            if x > 48:
                x, y = 95-x, 95-y
            if (abs(x-28) < 4 and 27 <= y <= 62) or (21 <= y <= 34 and abs(x-28) <= y-21):
                return bytes((255,235,174,255))
            if 67 <= y <= 72 and 15 <= x <= 41:
                return bytes((131,195,186,255))
            return bytes((48,51,55,255))
        return bytes(4)
    rows = b''.join(bytes(1)+b''.join(pixel(x,y) for x in range(96)) for y in range(96))
    return (b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR',pack('>IIBBBBB',96,96,8,6,0,0,0))
            + chunk(b'IDAT',zlib.compress(rows)) + chunk(b'IEND',b''))
