//Verilən ədədin cüt olub olmadığını yoxlayan method yazın. Return type: bool.
//Console.WriteLine("Ededi daxil edin: ");
//int eded = int.Parse(Console.ReadLine());
//CutEded(eded);


//static void CutEded(int reqem)
//{
//    if (reqem == 0)
//    {
//        Console.WriteLine("ededi duzgun daxil edin");
//    }
//    else if (reqem % 2 == 0)
//    {
//        Console.WriteLine("eded cutdur");
//    }
//    else
//        Console.WriteLine("eded tekdir");


//}



//Fahrenheit ilə verilmiş dəyəri Celsius-a çevirən method yazın. Kəsr ədəd daxil etmək olsun.


//Console.Write("Fahrenheit dərəcəsini daxil edin: ");
//double f = double.Parse(Console.ReadLine());
//Console.WriteLine($"Celsius: {FahrenheitToCelsius(f)} °C");

//static double FahrenheitToCelsius(double f)
//{
//    double celci = (f - 32) * 5 / 9;
//    return celci;
//}



//Verilmiş ədədin faktorialını hesablayan method yazın.

//Console.WriteLine("eded daxil edin: ");
//int eded = int.Parse(Console.ReadLine());
//Console.WriteLine(Faktorial(eded));



//static long Faktorial(int n)
//{
//    long fakt = 1;
//    for (int i = 1; i <= n; i++)
//    {
//        fakt *= i;
//    }
//    return fakt;
//}





//Verilmiş ədədin sadə ədəd olub olmadığını yoxlayan method yazın. Return type: bool.

//Console.WriteLine("ededi daxil edin: ");
//int eded = int.Parse(Console.ReadLine());
//Console.WriteLine(SadeEdedmi(eded));
//static bool SadeEdedmi(int n)
//{
//    if (n <= 1)
//        return false;

//    for (int i = 2; i <= Math.Sqrt(n); i++)
//    {
//        if (n % i == 0)
//            return false;
//    }
//    return true;
//}



//Verilmiş massivdəki ədədlərin ədədi ortasını ekrana çap edən method yazın.

//int[] arr = { 1, 2, 3, 2 };
//EdediOrta(arr);
//static void EdediOrta(int[] arr)
//{
//    double cem = 0;

//    foreach (int a in arr)
//        cem += a;

//    double orta = cem / arr.Length;
//    Console.WriteLine($"Ədədi orta: {orta}");
//}


//Verilmiş massivdəki sadə ədədləri ekrana çap edən method yazın.
//int[] arr = { 3, 4, 5, 6, 7, 8, 9, 11 };
//SadeEdedleriCapEt(arr);

//static void SadeEdedleriCapEt(int[] arr)
//{
//    foreach (int a in arr)
//    {
//        if (SadeEdedmi(a))
//            Console.Write(a + " ");
//    }
//    Console.WriteLine();
//}


//static bool SadeEdedmi(int n)
//{
//    if (n <= 1)
//        return false;

//    for (int i = 2; i <= Math.Sqrt(n); i++)
//    {
//        if (n % i == 0)
//            return false;
//    }
//    return true;
//}



//Calculator methodu yaradın, 3 parametr qəbul edir: number1, number2, operator (+, -, *, /). Operatora uyğun nəticəni qaytarsın.

//Console.Write("Birinci ədədi daxil edin: ");
//double number1 = double.Parse(Console.ReadLine());

//Console.Write("İkinci ədədi daxil edin: ");
//double number2 = double.Parse(Console.ReadLine());

//Console.Write("Operatoru daxil edin (+, -, *, /): ");
//char op = Console.ReadLine()[0];

//double netice = Calculator(number1, number2, op);

//Console.WriteLine("Nəticə: " + netice);


//static double Calculator(double number1, double number2, string operation)
//{
//    if (operation == "+")
//        return number1 + number2;
//    else if (operation == "-")
//        return number1 - number2;
//    else if (operation == "*")
//        return number1 * number2;
//    else if (operation == "/")
//    {
//        if (number2 != 0)
//            return number1 / number2;
//        else
//        {
//            Console.WriteLine("0-a bölmək olmaz!");
//            return 0;
//        }
//    }
//    else
//    {
//        Console.WriteLine("Yanlış operator daxil etdiniz!");
//        return 0;
//    }
//}
