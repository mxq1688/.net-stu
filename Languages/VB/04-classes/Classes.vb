' ===== 04 - 类 =====
' 运行: 取消注释 Program.vb 中 Classes.Run

Module Classes
    Class Animal
        Public Property Name As String
        Public Property Age As Integer

        Public Sub New(name As String, age As Integer)
            Me.Name = name
            Me.Age = age
        End Sub

        Public Overridable Sub Bark()
            Console.WriteLine($"{Name}: 叫一声！")
        End Sub
    End Class

    Class Dog : Inherits Animal
        Public Sub New(name As String, age As Integer)
            MyBase.New(name, age)
        End Sub
        Public Overrides Sub Bark()
            Console.WriteLine($"{Name}: 汪汪！")
        End Sub
    End Class

    Class Cat : Inherits Animal
        Public Sub New(name As String, age As Integer)
            MyBase.New(name, age)
        End Sub
        Public Overrides Sub Bark()
            Console.WriteLine($"{Name}: 喵！")
        End Sub
    End Class

    Sub Run()
        Console.WriteLine("=== 04 - 类 =====\n")

        Console.WriteLine("--- 类 ---")
        Dim dog As New Dog("旺财", 3)
        dog.Bark()

        Console.WriteLine("\n--- 继承 ---")
        Dim cat As New Cat("咪咪", 2)
        cat.Bark()

        Console.WriteLine("\n--- 多态 ---")
        Dim animals As New List(Of Animal) From {
            New Dog("小黑", 1),
            New Cat("小花", 4)
        }
        For Each a In animals
            a.Bark()
        Next
    End Sub
End Module
