// ===== 07 - 模块 =====
// 运行: 取消注释 Program.fs 中 Modules.run

// F# 的 module 相当于 C# 的 static class + namespace 合体
// - 同级文件的 module 自动可见
// - 跨项目用 NuGet 包共享（和 C# 一样）

module MathUtils
let add a b = a + b
let sub a b = a - b
