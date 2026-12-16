// Công cụ dòng lệnh dùng TIA Openness V16 để đọc, xuất, nhập khối và biên dịch.
// Biên dịch: build_tool.bat. Chạy: TiaTool.exe <lệnh> ...
//   info   <plc>                    liệt kê khối, tag, đối tượng công nghệ
//   export <plc> <khối> <file.xml>  xuất một khối ra XML
//   import <plc> <file.xml>...      nhập (ghi đè) các khối từ XML
//   delete <plc> <khối>             xóa một khối
//   compile <plc>                   biên dịch phần mềm, in thông báo lỗi
//   save                            lưu dự án
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

static class Program
{
    const string ApiDir = @"C:\Program Files\Siemens\Automation\Portal V16\PublicAPI\V16";
    const string BinApiDir = @"C:\Program Files\Siemens\Automation\Portal V16\Bin\PublicAPI";

    static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        try { return Run(args); }
        catch (Exception ex) { Console.Error.WriteLine("LOI: " + ex); return 1; }
    }

    static Assembly Resolve(object sender, ResolveEventArgs e)
    {
        string name = new AssemblyName(e.Name).Name + ".dll";
        foreach (string dir in new[] { ApiDir, BinApiDir })
        {
            string p = Path.Combine(dir, name);
            if (File.Exists(p)) return Assembly.LoadFrom(p);
        }
        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Run(string[] args)
    {
        return Tia.Run(args);
    }
}

static class Tia
{
    public static int Run(string[] args)
    {
        if (args.Length == 0) { Console.WriteLine("Thiếu lệnh"); return 2; }
        var procs = Siemens.Engineering.TiaPortal.GetProcesses();
        if (procs.Count == 0) { Console.WriteLine("Không thấy TIA Portal đang chạy"); return 2; }
        using (var tia = procs[0].Attach())
        {
            var proj = tia.Projects.First();
            string cmd = args[0].ToLowerInvariant();
            if (cmd == "save") { proj.Save(); Console.WriteLine("Đã lưu dự án"); return 0; }
            var plc = FindPlc(proj, args[1]);
            if (plc == null) { Console.WriteLine("Không thấy PLC " + args[1]); return 2; }
            switch (cmd)
            {
                case "info": Info(plc); return 0;
                case "export":
                    {
                        var b = FindBlock(plc.BlockGroup, args[2]);
                        if (b == null) { Console.WriteLine("Không thấy khối " + args[2]); return 2; }
                        var fi = new FileInfo(args[3]);
                        if (fi.Exists) fi.Delete();
                        b.Export(fi, Siemens.Engineering.ExportOptions.WithDefaults);
                        Console.WriteLine("Đã xuất " + b.Name + " -> " + fi.FullName);
                        return 0;
                    }
                case "import":
                    for (int i = 2; i < args.Length; i++)
                    {
                        var fi = new FileInfo(args[i]);
                        var list = plc.BlockGroup.Blocks.Import(fi, Siemens.Engineering.ImportOptions.Override);
                        foreach (var b in list) Console.WriteLine("Đã nhập " + b.Name + " [" + b.Number + "] từ " + fi.Name);
                    }
                    return 0;
                case "delete":
                    {
                        var b = FindBlock(plc.BlockGroup, args[2]);
                        if (b == null) { Console.WriteLine("Không thấy khối " + args[2]); return 0; }
                        b.Delete();
                        Console.WriteLine("Đã xóa " + args[2]);
                        return 0;
                    }
                case "createidb":
                    {
                        // createidb <plc> <tên DB> <số> <tên FB>
                        var old = FindBlock(plc.BlockGroup, args[2]);
                        if (old != null) old.Delete();
                        var db = plc.BlockGroup.Blocks.CreateInstanceDB(args[2], false, int.Parse(args[3]), args[4]);
                        Console.WriteLine("Đã tạo " + db.Name + " [" + db.Number + "] cho " + args[4]);
                        return 0;
                    }
                case "compile":
                    {
                        var comp = plc.GetService<Siemens.Engineering.Compiler.ICompilable>();
                        var r = comp.Compile();
                        Console.WriteLine("Kết quả: " + r.State + ", lỗi " + r.ErrorCount + ", cảnh báo " + r.WarningCount);
                        PrintMsgs(r.Messages, 0);
                        return r.ErrorCount == 0 ? 0 : 3;
                    }
            }
            Console.WriteLine("Lệnh không rõ: " + cmd);
            return 2;
        }
    }

    static Siemens.Engineering.SW.PlcSoftware FindPlc(Siemens.Engineering.Project proj, string name)
    {
        foreach (var d in proj.Devices)
            foreach (var di in AllItems(d.DeviceItems))
            {
                var sc = di.GetService<Siemens.Engineering.HW.Features.SoftwareContainer>();
                if (sc == null) continue;
                var plc = sc.Software as Siemens.Engineering.SW.PlcSoftware;
                if (plc != null && (plc.Name == name || di.Name == name)) return plc;
            }
        return null;
    }

    static IEnumerable<Siemens.Engineering.HW.DeviceItem> AllItems(Siemens.Engineering.HW.DeviceItemComposition items)
    {
        foreach (var di in items)
        {
            yield return di;
            foreach (var c in AllItems(di.DeviceItems)) yield return c;
        }
    }

    static Siemens.Engineering.SW.Blocks.PlcBlock FindBlock(Siemens.Engineering.SW.Blocks.PlcBlockGroup g, string name)
    {
        foreach (var b in g.Blocks) if (b.Name == name) return b;
        foreach (var sub in g.Groups)
        {
            var r = FindBlock(sub, name);
            if (r != null) return r;
        }
        return null;
    }

    static void ListBlocks(Siemens.Engineering.SW.Blocks.PlcBlockGroup g, string indent)
    {
        foreach (var b in g.Blocks)
            Console.WriteLine(indent + b.GetType().Name + " " + b.Name + " [" + b.Number + "] " + b.ProgrammingLanguage + " consistent=" + b.IsConsistent);
        foreach (var sub in g.Groups)
        {
            Console.WriteLine(indent + "+ " + sub.Name);
            ListBlocks(sub, indent + "  ");
        }
    }

    static void Info(Siemens.Engineering.SW.PlcSoftware plc)
    {
        Console.WriteLine("== Khối của " + plc.Name);
        ListBlocks(plc.BlockGroup, "  ");
        Console.WriteLine("== Khối hệ thống");
        foreach (var sg in plc.BlockGroup.SystemBlockGroups) ListSys(sg, "  ");
        Console.WriteLine("== Tag");
        foreach (var t in plc.TagTableGroup.TagTables)
            foreach (var tag in t.Tags)
                Console.WriteLine("  " + t.Name + ": " + tag.Name + " " + tag.DataTypeName + " " + tag.LogicalAddress);
        Console.WriteLine("== Hằng hệ thống");
        foreach (var t in plc.TagTableGroup.TagTables)
            foreach (var c in t.SystemConstants)
                Console.WriteLine("  " + c.Name + " " + c.DataTypeName + " " + c.Value);
        Console.WriteLine("== Đối tượng công nghệ");
        foreach (var to in plc.TechnologicalObjectGroup.TechnologicalObjects)
            Console.WriteLine("  " + to.Name + " [" + to.Number + "]");
    }

    static void ListSys(Siemens.Engineering.SW.Blocks.PlcSystemBlockGroup g, string indent)
    {
        foreach (var b in g.Blocks)
            Console.WriteLine(indent + b.Name + " [" + b.Number + "] " + b.GetAttribute("HeaderVersion"));
        foreach (var sub in g.Groups) ListSys(sub, indent + "  ");
    }

    static void PrintMsgs(Siemens.Engineering.Compiler.CompilerResultMessageComposition msgs, int depth)
    {
        foreach (var m in msgs)
        {
            if (m.State != Siemens.Engineering.Compiler.CompilerResultState.Success || depth < 2)
                Console.WriteLine(new string(' ', depth * 2) + "[" + m.State + "] " + m.Path + " | " + m.Description);
            PrintMsgs(m.Messages, depth + 1);
        }
    }
}
