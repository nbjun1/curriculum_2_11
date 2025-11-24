using System;

namespace curriculum_2_11;
class Program
{
    static void Main(string[] args)
    {

        Console.Write("①");
        var num = int.Parse(Console.ReadLine());
        if (num % 2 == 0)
        {
            Console.WriteLine("偶数です");
        }
        else
        {
            Console.WriteLine("奇数です");
        }

        Console.Write("②");
        var day = int.Parse(Console.ReadLine());
        switch (day)
        {
            case 1:
                Console.WriteLine("月曜日");
                break;
            case 2:
                Console.WriteLine("火曜日");
                break;
            case 3:
                Console.WriteLine("水曜日");
                break;
            case 4:
                Console.WriteLine("木曜日");
                break;
            case 5:
                Console.WriteLine("金曜日");
                break;
            case 6:
                Console.WriteLine("土曜日");
                break;
            case 7:
                Console.WriteLine("日曜日");
                break;
            default:
                Console.WriteLine("不正な入力です");
                break;
        }

        Console.Write("③");
        var age = int.Parse(Console.ReadLine());
        var occupation = Console.ReadLine();
        if (age >= 18 && occupation == "学生")
        {
            Console.WriteLine("年齢: " + age + ", 学生: true");
            Console.WriteLine("学生割引が適用されます");
        }

        Console.Write("④");
        var loginId = Console.ReadLine();
        var passWord = Console.ReadLine();
        if (loginId == "admin" && passWord == "password123")
        {
            Console.WriteLine("ログイン成功");
        }
        else
        {
            Console.WriteLine("ログイン失敗");
        }

        Console.Write("⑤");
        var score = int.Parse(Console.ReadLine());
        var evaluation = (score >= 80 && score <= 100) ? "優秀" :
                         (score >= 60 && score < 80) ? "合格" :
                          "不合格";

        Console.WriteLine("点数: " + score);
        Console.WriteLine(evaluation);
        // テスト用の変更
    }
}