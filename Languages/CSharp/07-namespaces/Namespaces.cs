// ===== 07 - 命名空间 =====
// 运行: 取消注释 Program.cs 中 Namespaces.Run()

// .NET 里"模块"的概念对应 Python 的 modules，但更接近命名空间 (namespace) + 程序集 (assembly)
// - namespace: 逻辑分组（代码组织）
// - assembly: 物理分组（.dll 文件）
// - NuGet 包: 发布/共享的单元

namespace CSharp.Syntax
{
    public static class Namespaces
    {
        public static void Run()
        {
            Console.WriteLine("=== 07 - 命名空间 =====\n");

            // ===== 1. using 导入 =====
            Console.WriteLine("--- using ---");
            // using 别名指令必须放在文件顶部，不能写在方法内
            // using MyPoint = CSharp.Syntax.Point;   // 给类型起别名避免冲突
            var p = new Point(1, 2);
            Console.WriteLine($"Point: {p}");

            // ===== 2. 命名空间嵌套 =====
            Console.WriteLine("\n--- 嵌套命名空间 ---");
            var calc = new MathTools.BasicCalculator();
            Console.WriteLine($"3 + 5 = {calc.Add(3, 5)}");

            // ===== 3. NuGet 包 =====
            Console.WriteLine("\n--- NuGet ---");
            Console.WriteLine("NuGet 是 .NET 的包管理器，类似 Python 的 pip：");
            Console.WriteLine("  dotnet add package Newtonsoft.Json      # 安装");
            Console.WriteLine("  dotnet remove package Newtonsoft.Json    # 卸载");
            Console.WriteLine("  dotnet list package                      # 列出已装");
            Console.WriteLine("  dotnet restore                           # 还原所有依赖");

            // 实际使用示例（用内置的 System.Text.Json）
            string json = "{\"name\":\"Tom\",\"age\":25}";
            var doc = System.Text.Json.JsonDocument.Parse(json);
            Console.WriteLine($"解析 JSON: name={doc.RootElement.GetProperty("name")}");
        }
    }
}

// ---- 嵌套命名空间示例 ----
namespace MathTools
{
    public class BasicCalculator
    {
        public int Add(int a, int b) => a + b;
        public int Sub(int a, int b) => a - b;
    }

    namespace Advanced
    {
        public class ScientificCalculator : BasicCalculator
        {
            public double Power(double a, double b) => Math.Pow(a, b);
        }
    }
}
