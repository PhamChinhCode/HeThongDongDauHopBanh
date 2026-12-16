"""Bộ sinh khối LAD dạng SimaticML (TIA Portal V16) cho TIA Openness.

Mô tả mạch bằng các hàm nhỏ:
  điều kiện: NO(op), NC(op), P(op, bit), N(op, bit), CMP(op, kiểu, a, b), SER(...), PAR(...)
  tác động:  COIL(op), RCOIL(op), SCOIL(op), MOVE(src, *dsts), ADD/MUL/DIV(kiểu, a, b, out),
             TON(instance, pt), BOX(tên, phiên bản, instance, chân...), CALL(tên, kiểu khối, instance)
  Tác động có thể nối tiếp qua ENO: MOVE(...).then(MOVE(...))
Toán hạng: chuỗi "DB_PC.CMD_START" hoặc "START" (biến toàn cục), "#x" (biến cục bộ của FB),
  số nguyên/thực (hằng), TC("T#1S") (hằng có kiểu), GC("Local~Pulse_2") (hằng hệ thống).
"""
from xml.sax.saxutils import escape

NS_IF = "http://www.siemens.com/automation/Openness/SW/Interface/v4"
NS_FLG = "http://www.siemens.com/automation/Openness/SW/NetworkSource/FlgNet/v4"


class TC:
    def __init__(self, v): self.v = v


class GC:
    def __init__(self, v): self.v = v


class Lit:
    def __init__(self, v, t): self.v, self.t = v, t


# ---------------------------------------------------------------- điều kiện
class Cond:
    pass


class NO(Cond):
    def __init__(self, op, neg=False): self.op, self.neg = op, neg


def NC(op): return NO(op, True)


class P(Cond):
    def __init__(self, op, bit, kind="PContact"): self.op, self.bit, self.kind = op, bit, kind


def N(op, bit): return P(op, bit, "NContact")


class CMP(Cond):
    def __init__(self, op, typ, a, b): self.cmp, self.typ, self.a, self.b = op, typ, a, b


def EQ(a, b, t="Int"): return CMP("Eq", t, a, b)
def NE(a, b, t="Int"): return CMP("Ne", t, a, b)
def GT(a, b, t="Int"): return CMP("Gt", t, a, b)
def GE(a, b, t="Int"): return CMP("Ge", t, a, b)
def LT(a, b, t="Int"): return CMP("Lt", t, a, b)


class SER(Cond):
    def __init__(self, *items): self.items = items


class PAR(Cond):
    def __init__(self, *items): self.items = items


# ---------------------------------------------------------------- tác động
class Act:
    def __init__(self):
        self.next = []

    def then(self, *acts):
        self.next.extend(acts)
        return self


class COIL(Act):
    def __init__(self, op, kind="Coil"):
        super().__init__(); self.op, self.kind = op, kind


def RCOIL(op): return COIL(op, "RCoil")
def SCOIL(op): return COIL(op, "SCoil")


class BOXACT(Act):
    """Hộp có chân en/eno (Move, Add, Mul, Div, lệnh thư viện, lời gọi khối)."""

    def __init__(self, xml_head, inputs, outputs, en="en", eno="eno", call=None):
        super().__init__()
        self.xml_head, self.inputs, self.outputs = xml_head, inputs, outputs
        self.en, self.eno, self.call = en, eno, call


def MOVE(src, *dsts):
    head = ('Part Name="Move"', '<TemplateValue Name="Card" Type="Cardinality">%d</TemplateValue>' % len(dsts))
    return BOXACT(head, [("in", src)], [("out%d" % (i + 1), d) for i, d in enumerate(dsts)])


def _arith(name, typ, a, b, out, card=True):
    tv = ('<TemplateValue Name="Card" Type="Cardinality">2</TemplateValue>' if card else "") + \
         '<TemplateValue Name="SrcType" Type="Type">%s</TemplateValue>' % typ
    return BOXACT(('Part Name="%s"' % name, tv), [("in1", a), ("in2", b)], [("out", out)])


def ADD(typ, a, b, out): return _arith("Add", typ, a, b, out)
def MUL(typ, a, b, out): return _arith("Mul", typ, a, b, out)
def DIV(typ, a, b, out): return _arith("Div", typ, a, b, out, card=False)


def TON(inst, pt):
    """Bộ định thời TON, chân IN nối với mạch, PT là toán hạng. inst: 'DB.bien' hoặc '#bien'."""
    a = BOXACT(('Part Name="TON" Version="1.0"', '<TemplateValue Name="time_type" Type="Type">Time</TemplateValue>'),
               [("PT", pt)], [], en="IN", eno="Q")
    a.instance = inst
    a.open_outs = ["ET"]
    return a


# Chân ra của các lệnh thư viện; chân nào không dùng được nối OpenCon (TIA bắt buộc khi nhập)
OUT_PINS = {
    "CTRL_PWM": ["BUSY", "STATUS"],
    "MC_Power": ["Status", "Busy", "Error", "ErrorID", "ErrorInfo"],
    "MC_Reset": ["Done", "Busy", "Error", "ErrorID", "ErrorInfo"],
    "MC_MoveVelocity": ["InVelocity", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo"],
    "MC_Halt": ["Done", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo"],
    "MC_MoveRelative": ["Done", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo"],
    "MC_Home": ["Done", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo", "ReferenceMarkPosition"],
    "MC_MoveAbsolute": ["Done", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo"],
    "MC_MoveJog": ["InVelocity", "Busy", "CommandAborted", "Error", "ErrorID", "ErrorInfo"],
}


IN_PINS = {
    "CTRL_PWM": ["PWM", "ENABLE"],
    "MC_Power": ["Axis", "Enable", "StartMode", "StopMode"],
    "MC_Reset": ["Axis", "Execute", "Restart"],
    "MC_MoveVelocity": ["Axis", "Execute", "Velocity", "Direction", "Current", "PositionControlled"],
    "MC_Halt": ["Axis", "Execute"],
    "MC_MoveRelative": ["Axis", "Execute", "Distance", "Velocity"],
    "MC_Home": ["Axis", "Execute", "Position", "Mode"],
    "MC_MoveAbsolute": ["Axis", "Execute", "Position", "Velocity", "Direction"],
    "MC_MoveJog": ["Axis", "JogForward", "JogBackward", "Velocity", "PositionControlled"],
}


def BOX(name, version, inst, inputs=(), outputs=()):
    a = BOXACT(('Part Name="%s" Version="%s"' % (name, version), ""), list(inputs), list(outputs))
    a.instance = inst
    used = {p for p, _ in outputs}
    a.open_outs = [p for p in OUT_PINS.get(name, []) if p not in used]
    given = {p for p, _ in inputs}
    a.open_ins = [p for p in IN_PINS.get(name, []) if p not in given]
    return a


def CALL(name, btype="FC", inst=None):
    a = BOXACT(None, [], [], call=(name, btype))
    a.instance = inst
    return a


# ---------------------------------------------------------------- dựng network
class Net:
    def __init__(self, src):
        self.srcs = list(src)   # danh sách (loại, uid, chân) : ("rail",) | ("pin", uid, name)
        self.dsts = []


class Builder:
    def __init__(self):
        self.uid = 20
        self.parts = []
        self.wires = []   # [(nguồn, [đích])]
        self.nets = []

    def nid(self):
        self.uid += 1
        return self.uid

    # --- toán hạng
    def access(self, op):
        u = self.nid()
        if isinstance(op, bool):
            x = '<Access Scope="LiteralConstant" UId="%d"><Constant><ConstantType>Bool</ConstantType><ConstantValue>%s</ConstantValue></Constant></Access>' % (u, "TRUE" if op else "FALSE")
        elif isinstance(op, Lit):
            x = '<Access Scope="LiteralConstant" UId="%d"><Constant><ConstantType>%s</ConstantType><ConstantValue>%s</ConstantValue></Constant></Access>' % (u, op.t, op.v)
        elif isinstance(op, int):
            x = '<Access Scope="LiteralConstant" UId="%d"><Constant><ConstantType>Int</ConstantType><ConstantValue>%d</ConstantValue></Constant></Access>' % (u, op)
        elif isinstance(op, float):
            x = '<Access Scope="LiteralConstant" UId="%d"><Constant><ConstantType>Real</ConstantType><ConstantValue>%s</ConstantValue></Constant></Access>' % (u, repr(op))
        elif isinstance(op, TC):
            x = '<Access Scope="TypedConstant" UId="%d"><Constant><ConstantValue>%s</ConstantValue></Constant></Access>' % (u, op.v)
        elif isinstance(op, GC):
            x = '<Access Scope="GlobalConstant" UId="%d"><Constant Name="%s" /></Access>' % (u, escape(op.v))
        else:
            scope = "LocalVariable" if op.startswith("#") else "GlobalVariable"
            comps = "".join('<Component Name="%s" />' % escape(c) for c in op.lstrip("#").split("."))
            x = '<Access Scope="%s" UId="%d"><Symbol>%s</Symbol></Access>' % (scope, u, comps)
        self.parts.append(x)
        return u

    def instance_xml(self, inst):
        u = self.nid()
        scope = "LocalVariable" if inst.startswith("#") else "GlobalVariable"
        comps = "".join('<Component Name="%s" />' % c for c in inst.lstrip("#").split("."))
        return '<Instance Scope="%s" UId="%d">%s</Instance>' % (scope, u, comps)

    def wire_in(self, op, uid, pin):
        a = self.access(op)
        self.wires.append((("ident", a), [("pin", uid, pin)]))

    def wire_out(self, uid, pin, op):
        a = self.access(op)
        self.wires.append((("pin", uid, pin), [("ident", a)]))

    def connect(self, net, uid, pin):
        net.dsts.append(("pin", uid, pin))

    def new_net(self, uid, pin):
        n = Net([("pin", uid, pin)])
        self.nets.append(n)
        return n

    # --- điều kiện: trả về net đầu ra
    def cond(self, c, net):
        if isinstance(c, NO):
            u = self.nid()
            self.parts.append('<Part Name="Contact" UId="%d">%s</Part>' % (u, '<Negated Name="operand" />' if c.neg else ""))
            self.connect(net, u, "in")
            self.wire_in(c.op, u, "operand")
            return self.new_net(u, "out")
        if isinstance(c, P):
            u = self.nid()
            self.parts.append('<Part Name="%s" UId="%d" />' % (c.kind, u))
            self.connect(net, u, "pre")
            self.wire_in(c.op, u, "operand")
            self.wire_in(c.bit, u, "bit")
            return self.new_net(u, "out")
        if isinstance(c, CMP):
            u = self.nid()
            self.parts.append('<Part Name="%s" UId="%d"><TemplateValue Name="SrcType" Type="Type">%s</TemplateValue></Part>' % (c.cmp, u, c.typ))
            self.connect(net, u, "pre")
            self.wire_in(c.a, u, "in1")
            self.wire_in(c.b, u, "in2")
            return self.new_net(u, "out")
        if isinstance(c, SER):
            for it in c.items:
                net = self.cond(it, net)
            return net
        if isinstance(c, PAR):
            outs = [self.cond(it, net) for it in c.items]
            u = self.nid()
            self.parts.append('<Part Name="O" UId="%d"><TemplateValue Name="Card" Type="Cardinality">%d</TemplateValue></Part>' % (u, len(outs)))
            for i, o in enumerate(outs):
                self.connect(o, u, "in%d" % (i + 1))
            return self.new_net(u, "out")
        raise TypeError(c)

    # --- tác động
    def act(self, a, net):
        if isinstance(a, COIL):
            u = self.nid()
            self.parts.append('<Part Name="%s" UId="%d" />' % (a.kind, u))
            self.connect(net, u, "in")
            self.wire_in(a.op, u, "operand")
            return
        u = self.nid()
        if a.call:
            name, btype = a.call
            inst = self.instance_xml(a.instance) if a.instance else ""
            self.parts.append('<Call UId="%d"><CallInfo Name="%s" BlockType="%s">%s</CallInfo></Call>' % (u, name, btype, inst))
        else:
            head, tv = a.xml_head
            inst = self.instance_xml(a.instance) if getattr(a, "instance", None) else ""
            dis = ' DisabledENO="true"' if (not a.next and a.eno == "eno" and head.startswith('Part Name="Move"')) else ""
            self.parts.append('<%s UId="%d"%s>%s%s</Part>' % (head, u, dis, inst, tv))
        self.connect(net, u, a.en)
        for pin, op in a.inputs:
            self.wire_in(op, u, pin)
        for pin, op in a.outputs:
            self.wire_out(u, pin, op)
        for pin in getattr(a, "open_ins", []):
            self.wires.append((("open", self.nid()), [("pin", u, pin)]))
        for pin in getattr(a, "open_outs", []):
            self.wires.append((("pin", u, pin), [("open", self.nid())]))
        if a.next:
            out = self.new_net(u, a.eno)
            for nx in a.next:
                self.act(nx, out)

    def build(self, cond, acts):
        rail = Net([("rail",)])
        self.nets.append(rail)
        net = self.cond(cond, rail) if cond is not None else rail
        for a in acts:
            self.act(a, net)
        for n in self.nets:
            if n.dsts:
                self.wires.append((n.srcs[0], n.dsts))
        return self.xml()

    def xml(self):
        def con(c):
            if c[0] == "rail":
                return "<Powerrail />"
            if c[0] == "ident":
                return '<IdentCon UId="%d" />' % c[1]
            if c[0] == "open":
                return '<OpenCon UId="%d" />' % c[1]
            return '<NameCon UId="%d" Name="%s" />' % (c[1], c[2])
        ws = []
        for src, dsts in self.wires:
            u = self.nid()
            ws.append('<Wire UId="%d">%s%s</Wire>' % (u, con(src), "".join(con(d) for d in dsts)))
        return '<FlgNet xmlns="%s"><Parts>%s</Parts><Wires>%s</Wires></FlgNet>' % (NS_FLG, "".join(self.parts), "".join(ws))


# ---------------------------------------------------------------- khối
class Doc:
    def __init__(self):
        self.id = 0

    def nid(self):
        self.id += 1
        return "%X" % self.id

    def mtext(self, comp, text):
        i, j = self.nid(), self.nid()
        return ('<MultilingualText ID="%s" CompositionName="%s"><ObjectList><MultilingualTextItem ID="%s" CompositionName="Items">'
                '<AttributeList><Culture>en-US</Culture><Text>%s</Text></AttributeList></MultilingualTextItem></ObjectList></MultilingualText>') % (i, comp, j, escape(text))


def member(name, dtype, comment="", start=None, version=None):
    v = ' Version="%s"' % version if version else ""
    c = '<Comment><MultiLanguageText Lang="en-US">%s</MultiLanguageText></Comment>' % escape(comment) if comment else ""
    s = "<StartValue>%s</StartValue>" % start if start is not None else ""
    return '<Member Name="%s" Datatype="%s"%s>%s%s</Member>' % (name, dtype, v, c, s)


def code_block(kind, name, number, title, networks, sections):
    """kind: FC | FB | OB. networks: [(tiêu đề, điều kiện, [tác động])]. sections: {tên: [member xml]}."""
    d = Doc()
    secs = "".join('<Section Name="%s">%s</Section>' % (k, "".join(v)) if v else '<Section Name="%s" />' % k
                   for k, v in sections)
    units = []
    for t, c, acts in networks:
        flg = Builder().build(c, acts)
        cid = d.nid()
        units.append('<SW.Blocks.CompileUnit ID="%s" CompositionName="CompileUnits"><AttributeList><NetworkSource>%s</NetworkSource>'
                     '<ProgrammingLanguage>LAD</ProgrammingLanguage></AttributeList><ObjectList>%s%s</ObjectList></SW.Blocks.CompileUnit>'
                     % (cid, flg, d.mtext("Comment", ""), d.mtext("Title", t)))
    tag = {"FC": "SW.Blocks.FC", "FB": "SW.Blocks.FB", "OB": "SW.Blocks.OB"}[kind]
    extra = "<SecondaryType>ProgramCycle</SecondaryType>" if kind == "OB" else ""
    return ('<?xml version="1.0" encoding="utf-8"?><Document><Engineering version="V16" /><%s ID="0"><AttributeList>'
            '<Interface><Sections xmlns="%s">%s</Sections></Interface><MemoryLayout>Optimized</MemoryLayout><Name>%s</Name>'
            '<Number>%d</Number><ProgrammingLanguage>LAD</ProgrammingLanguage>%s</AttributeList><ObjectList>%s%s%s</ObjectList></%s></Document>'
            % (tag, NS_IF, secs, name, number, extra, d.mtext("Comment", ""), "".join(units), d.mtext("Title", title), tag))


def instance_db(name, number, fb_name, fb_xml):
    """DB instance cho FB do mình sinh: chép phần Interface của FB."""
    import re
    iface = re.search(r"<Interface>.*?</Interface>", fb_xml, re.S).group(0)
    iface = re.sub(r'<Section Name="(Temp|Constant)"( />|>.*?</Section>)', "", iface)
    d = Doc()
    return ('<?xml version="1.0" encoding="utf-8"?><Document><Engineering version="V16" /><SW.Blocks.InstanceDB ID="0"><AttributeList>'
            '<InstanceOfName>%s</InstanceOfName><InstanceOfType>FB</InstanceOfType>%s'
            '<Name>%s</Name><Number>%d</Number><ProgrammingLanguage>DB</ProgrammingLanguage>'
            '</AttributeList><ObjectList>%s%s</ObjectList></SW.Blocks.InstanceDB></Document>'
            % (fb_name, iface, name, number, d.mtext("Comment", ""), d.mtext("Title", "")))


def global_db(name, number, title, members):
    d = Doc()
    return ('<?xml version="1.0" encoding="utf-8"?><Document><Engineering version="V16" /><SW.Blocks.GlobalDB ID="0"><AttributeList>'
            '<Interface><Sections xmlns="%s"><Section Name="Static">%s</Section></Sections></Interface>'
            '<MemoryLayout>Optimized</MemoryLayout><Name>%s</Name><Number>%d</Number><ProgrammingLanguage>DB</ProgrammingLanguage>'
            '</AttributeList><ObjectList>%s%s</ObjectList></SW.Blocks.GlobalDB></Document>'
            % (NS_IF, "".join(members), name, number, d.mtext("Comment", ""), d.mtext("Title", title)))


FC_SECTIONS = [("Input", []), ("Output", []), ("InOut", []), ("Temp", []), ("Constant", []),
               ("Return", ['<Member Name="Ret_Val" Datatype="Void" />'])]
