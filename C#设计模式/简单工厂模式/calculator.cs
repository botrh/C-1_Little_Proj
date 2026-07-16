using System;

/// <summary>
/// 计算器原初写法与修订写法
/// </summary>
/// <remarks>
/// 类名要采用帕斯卡命名法.
/// </remarks>
class Program
{
    /// <remarks>
    /// 方法名要采用帕斯卡命名法.
    /// </remarks>
    static void Main(string[] args)
    {
        Console.Write("请输入数字A: ");
        // string A = Console.ReadLine();
        string strNubmberA = Console.ReadLine();
        Console.Write("请选择运算符号（+、-、*、/）：");
        // string B = Console.ReadLine();
        string strOperate = Console.ReadLine();
        Console.Write("请输入数字B: ");
        // string C = Console.ReadLine();
        string strNumberB = Console.ReadLine();

        // string D = "";
        string strResult = "";

        // if (B == "+")
        // {
        //     D = Convert.ToString(Convert.ToDouble(A) + Convert.ToDouble(C));
        // }
        // if(B == "-")
        // {
        //     D = Convert.ToString(Convert.ToDouble(A) - Convert.ToDouble(C));
        // }
        // if(B == "*")
        // {
        //     D = Convert.ToString(Convert.ToDouble(A) * Convert.ToDouble(C));
        // }
        // if(B == "/")
        // {
        //     D = Convert.ToString(Convert.ToDouble(A) / Convert.ToDouble(C));
        // }

        switch (strOperate)
        {
            case "+":

            case "-":
            case "*":
            case "/":

        }

        // Console.WriteLine("结果是：" + D);
        Console.WriteLine("结果是：" + strResult);
        Console.ReadLine();
    }
}
