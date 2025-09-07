using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        #region basic algoritma
        // //basic if
        // var age = 25;
        // if (age >= 18)
        // {
        //     Console.WriteLine("anda dewasa");

        // }

        // //if-else
        // if (age >= 65)
        // {
        //     Console.WriteLine("senior citizen");
        // }
        // else if (age >= 18)
        // {
        //     Console.WriteLine("Adult");
        // }
        // else
        // {
        //     Console.WriteLine("minor");
        // }

        // //nested if staetment
        // var score = 85;
        // var hasExtraCredit = true;
        // if (score >= 60)
        // {
        //     if (hasExtraCredit)
        //     {
        //         if (score >= 80)
        //         {
        //             Console.WriteLine("Grade: A");
        //         }
        //         else
        //         {
        //             Console.WriteLine("Grade: B");
        //         }
        //     }
        //     else
        //     {
        //         Console.WriteLine("Grade: C");
        //     }
        // }
        // else
        // {
        //     Console.WriteLine("Grade: D");
        // }


        // //switch case statement
        // var grade = "";
        // switch (grade)
        // {
        //     case "A":
        //         Console.WriteLine("Excelent");
        //         break;
        //     case "B":
        //         Console.WriteLine("Goof Job");
        //         break;
        //     case "C":
        //         Console.WriteLine("Average");
        //         break;
        //     default:
        //         Console.WriteLine("Invalid Grade");
        //         break;
        // }

        // //multiple case labels
        // var dayNumber = 7;
        // switch (dayNumber)
        // {
        //     case 1:
        //     case 2:
        //     case 3:
        //     case 5:
        //         Console.WriteLine("weekday");
        //         break;
        //     case 6:
        //     case 7:
        //         Console.WriteLine("weekend");
        //         break;
        //     default:
        //         Console.WriteLine("invalid day");
        //         break;
        // }

        // Loop (for loop, while, do-while, foreach)

        //basic loop
        // for (var i = 0; i < 5; i++)
        // {
        //     Console.WriteLine($"Iteration : {i}");
        // }

        // // loop multiple variable
        // for (int i = 0, j = 10; i < j; i++, j--)
        // {
        //     Console.WriteLine($"i = {i}, j = {j}");

        // }

        // //while loop
        // var counter = 0;
        // while (counter < 5)
        // {
        //     Console.WriteLine($"Iteration : {counter}");
        //     counter++;
        // }

        //while input validation example
        // string input;
        // while (true)
        // {
        //     Console.Write("enter 'exit' to quit: ");
        //     input = Console.ReadLine();
        //     if (input.ToLower() == "exit")
        //         break;
        //     Console.WriteLine($"you entered: {input}");

        // }

        //loop do-while
        // execute at least once
        // int attempts = 0;
        // do
        // {
        //     Console.WriteLine("enter password");
        //     string password = Console.ReadLine();
        //     attempts++;

        //     if (password.ToLower() == "rahasia123")
        //     {
        //         Console.WriteLine("Accces granted");
        //         break;
        //     }
        //     else
        //     {
        //         Console.WriteLine("Accces denied");
        //     }

        // } while (attempts < 3);

        // int choice;
        // do
        // {
        //     Console.WriteLine("Menu: ");
        //     Console.WriteLine("1. Option 1");
        //     Console.WriteLine("2. Option 2");
        //     Console.WriteLine("0. exit");
        //     Console.WriteLine("Choice: ");

        //     int.TryParse(Console.ReadLine(), out choice);

        //     switch (choice)
        //     {
        //         case 1:
        //             Console.WriteLine("option 1 selected");
        //             break;
        //         case 2:
        //             Console.WriteLine("option 2 selected");
        //             break;
        //     }

        // } while (choice != 0);

        // //foreeach loop

        // //array iteration
        // int[] numbers = { 1, 2, 3, 4, 5 };
        // foreach (var item in numbers)
        // {
        //     Console.WriteLine($"number: {item}");
        // }

        // //string iteration
        // var text = "hello world";
        // foreach (var item in text)
        // {
        //     Console.WriteLine($"number: {item}");
        // }

        // //collection iteration
        // var names = new List<string> { "alice, bob, charlie" };
        // foreach (var item in names)
        // {
        //     Console.WriteLine($"number: {item}");
        // }

        #endregion

        #region exercise
        //kalkulator
        // Console.WriteLine("==== kalkulator sederhana ===");
        // Console.WriteLine("Masukan Angka Pertama : ");
        // double angka1 = Convert.ToDouble(Console.ReadLine());

        // Console.WriteLine("Masukan Angka Kedua : ");
        // double angka2 = Convert.ToDouble(Console.ReadLine());

        // Console.WriteLine("Pilih Operasi (+, -, *, /, %)");
        // string op = Console.ReadLine();

        // double hasil = 0;

        // switch (op)
        // {
        //     case "+":
        //         hasil = angka1 + angka2;
        //         break;
        //     case "-":
        //         hasil = angka1 - angka2;
        //         break;
        //     case "*":
        //         hasil = angka1 * angka2;
        //         break;
        //     case "/":
        //         if (angka2 != 0)
        //             hasil = angka1 / angka2;
        //         else
        //             Console.WriteLine("error pembagian: pembagian dengan no tidak bisa");
        //         break;
        //     case "%":
        //         hasil = angka1 % angka2;
        //         break;

        //     default:
        //         Console.WriteLine("invalid operator");
        //         break;
        // }
        // Console.WriteLine($"hasil: {hasil}");


        #endregion
        #region method
        // SyaHello("bowo");
        // var result = AddNumbers(2, 2);
        // Console.WriteLine(result);
        // PrintMessage();
        // PrintMessage("hello world");

        //var calculator = new Calculator();
        // calculator.Add(2, 2, 3);
        #endregion
        #region List & dictionary
        // var students = new List<string>() { "alice", "bob", "charlie", "diana" };

        // //menambah elemen 
        // students.Add("Eve");
        // students.Insert(1, "Frank"); // insert di index 1

        // //cara mengakses elemen
        // Console.WriteLine($"Student pertama: {students[0]}");
        // Console.WriteLine($"Jumlah Student: {students.Count}");

        // //menghapus elemen
        // students.Remove("charlie");
        // students.RemoveAt(0); // remove berdsarkan index

        // //mencari elemn
        // bool hasAlice = students.Contains("alice");
        // int indexOfbob = students.IndexOf("bob");

        // for (int i = 0; i < students.Count; i++)
        // {
        //     Console.WriteLine($"{i + 1}. {students[i]}");
        // }

        // var studentStartwith = students.Where(s => s.StartsWith("a")).ToList();
        // var orderStudent = students.OrderBy(s => s).ToList();

        //Dictionary
        // var age = new Dictionary<string, int>();
        // age["alice"] = 20;
        // age["alice"] = 25;
        // age["bob"] = 30;

        // Console.WriteLine(age["alice"]);
        // foreach (var item in age)
        // {
        //     Console.WriteLine($"{item.Key}: {item.Value}");
        // }
        #endregion
        #region class & Object

        // var student1 = new Student("alice", 25, "123");
        // student1.SetGpa(3.5);
        // student1.DisplayInfo();

        // Console.WriteLine("===================");

        // var student2 = new Student("bob", 21, "113");
        // student2.SetGpa(3.8);
        // student2.DisplayInfo();

        #endregion
        #region Inheritance

        // var dog = new Dog("Buddy", 3, "Golden Retriever");
        // Console.WriteLine("====== Dog Info ======");
        // dog.DisplayInfo();
        // dog.MakeSound();
        // dog.Fetch();
        // dog.Sleep(); //method dari parent class 

        #endregion
        #region Pholymorpism

        var employee = new List<Employee>();
        employee.Add(new Employee("John Doe", 101, 50000));
    

        #endregion
    }

    //method static
    public static void SyaHello(string name)
    {
        Console.WriteLine($"Hello {name}");
    }

    //method dengan return value
    private static int AddNumbers(int a, int b)
    {
        return a + b
;
    }

    //method dengan parameter default
    private static void PrintMessage(string msg = "default messages")
    {
        Console.WriteLine(msg);
    }


}