using System.Reflection;
class Program
{
    static void Main(string[] args)
    {
        while (true) 
        {
            Console.Write("Scrie numarul exercitiului:");
            string ex = Console.ReadLine();
            string EX = $"ex{ex}";
            MethodInfo method = typeof(Program).GetMethod(EX,BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (method != null)
            {
                method.Invoke(null, null);
            }
            else
            {
                Console.WriteLine("That exercise doesn't exist.");
            }
        }
    }
    static void ex1()
    {
        Console.WriteLine("pentru ecuatia Ax+B introduceti:\n A = ");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine(" B = ");
        int b = int.Parse(Console.ReadLine());
        double X = -b / a;
        Console.WriteLine($"x = {X}");
    }
    static void ex2()
    {
        Console.WriteLine("pentru ecuatia de gradul doi Ax^2 + Bx + C introduceti:\n A = ");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine(" B = ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine(" C = ");
        int c = int.Parse(Console.ReadLine());
        double delta = b * b - 4 * a * c;
        Console.WriteLine($"delta = {delta}");
        double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
        double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
        if (delta < 0)
        {
            Console.WriteLine("Ecuatia nu are solutii reale.");
        }
        else if (delta == 0)
        {
            Console.WriteLine($"Ecuatia are o singura solutie reala: x = {x1}");
        }
        else
        {
            Console.WriteLine($"Ecuatia are doua solutii reale: x1 = {x1} si x2 = {x2}");
        }
    }
    static void ex3()
    {
        Console.WriteLine("pentru a afla daca n se divide cu k introduceti:\n n = ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(" k = ");
        int k = int.Parse(Console.ReadLine());
        if (n % k == 0)
        {
            Console.WriteLine("n se divide cu k.");
        }
        else
        {
            Console.WriteLine("n nu se divide cu k.");
        }
    }
    static void ex4()
    {
        Console.Write("pentru a afla daca un an este bisect introduceti:\n y = ");
        int an = int.Parse(Console.ReadLine());
        if ((an % 4 == 0 && an % 100 != 0) || (an % 400 == 0))
        {
            Console.WriteLine($"Anul {an} este un an bisect.");
        }
        else
        {
            Console.WriteLine($"Anul {an} nu este bisect.");
        }
    }
    static void ex5()
    {
        Console.Write("Introduceți numărul: ");
        long numar;
        try {  numar = long.Parse(Console.ReadLine()); }
                catch  
        {
            Console.WriteLine("nu ai scris un numar.");
            return;
        }
        string numarStr = numar.ToString();

        Console.Write("Introduceți k (poziția cifrei de la sfârșit): ");
        int k = int.Parse(Console.ReadLine());
        if (k <= 0 || k > numarStr.Length)
        {
            Console.WriteLine("k este în afara limitelor numărului.");
        }
        else
        {
            char cifra = numarStr[numarStr.Length - k];
            Console.WriteLine($"Cifra a {k}-a de la sfârșitul numărului este: {cifra}");
        }
    }
    static void ex6()
    {
        Console.WriteLine("Pentru a afla daca A, B, C pot fi lungimile unui triunghi introduceti A, B, C ");
        string raspuns = Console.ReadLine();
        string[] ABC = raspuns.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (ABC.Length == 3)
        {
            int A = int.Parse(ABC[0]);
            int B = int.Parse(ABC[1]);
            int C = int.Parse(ABC[2]);
            int Ipotenuza = A;
            if (B > Ipotenuza) Ipotenuza = B;
            if (C > Ipotenuza) Ipotenuza = C;
            if (A + B + C - Ipotenuza > Ipotenuza && A < 0 && B < 0 && C < 0) { Console.WriteLine("A, B, C nu pot fi laturile unui triunghi"); }
            else { Console.WriteLine("A, B, C pot fi laturile unui triunghi"); }
        }
        else { Console.WriteLine("nu ai introdus lungimea celor 3 laturi"); }
    }
    static void ex7()
    {
        Console.Write("pentru a inversa A si B introdu\nA = "); 
        int A = int.Parse(Console.ReadLine());
        Console.Write("B = ");
        int B = int.Parse(Console.ReadLine());
        (A,B)=(B,A);
        Console.WriteLine($"A = {A}, B = {B}");
    }
    static void ex8()
    {
        Console.Write("pentru a inversa A si B introdu\nA = ");
        int A = int.Parse(Console.ReadLine());
        Console.Write("B = ");
        int B = int.Parse(Console.ReadLine());
        (A, B) = (B, A);
        Console.WriteLine($"A = {A}, B = {B}");

    }
    static void ex9()
    {
        
        Console.Write("Pentru a afla divizorii unui numar\nN = ");
        int N = int.Parse(Console.ReadLine());
        for (int i = 1; i <= N; i++)
        {
            if (N % i == 0) { Console.Write($"{i}; "); }
        }
    }
    static void ex10()
    {
        Console.Write("Pentru a afla daca un numa este prim\nN = ");
        int N = int.Parse(Console.ReadLine());
        bool NRePrim=true;
        if (N < 2)
        {
            NRePrim = false;
        }
        else 
        {
            for(int i = 2; i * i<= N; i++)
            {
                if (N % i == 0) { NRePrim = false; break; }
            }
        }
        if (NRePrim) { Console.WriteLine($"{N} este un nr prim"); }
        else { Console.WriteLine("numarul introdus nu este prim"); }
    }
    static void ex11()
    {
        Console.Write("scrie un nr\nN = ");
        string numar = Console.ReadLine();
        string invers = "";
        for (int i = numar.Length - 1; i >= 0; i--) 
        {
            invers += numar[i];
        }
        Console.WriteLine($"{invers}");
    }
    static void ex12()
    {
        Console.Write("pentru a afla daca X se imparte la un numar intre A si B\nA =  ");
        int A = int.Parse(Console.ReadLine());
        Console.Write("B = ");
        int B = int.Parse(Console.ReadLine());
        Console.Write("X = ");
        int X = int.Parse(Console.ReadLine());
        if (A > B) { (A, B) = (B, A); }
        string NrCareSeImpart = " ";
        for (int i = A; i <= B; i++)
        {
            if ((X % i) == 0) {NrCareSeImpart =NrCareSeImpart +i+", ";}
            
        }
        Console.WriteLine($"numerele divizibile cu {X} dintre {A} si {B} sunt {NrCareSeImpart}");
    } 
    static void ex13()
    {
        Console.Write("pentru a afla cati ani bisecti exista intre doi ani introdu \nprimul an = ");
        int an1 = int.Parse(Console.ReadLine());
        Console.Write("al doilea an");
        int an2 = int.Parse(Console.ReadLine());
        int aniB = 0;
        if (an1 > an2) { (an1, an2) = (an2, an1); }
        for (int i = an1; i <= an2; i++)
            {
            if ((i % 4 == 0 && i % 100 != 0) || (i % 400 == 0))
            {
                aniB ++;
            }
        }
        Console.WriteLine($"numarul de ani bisecti intre {an1} si {an2} este {aniB}");
    }
    static void ex14()
    {
        Console.Write("pentru a afla daca un numar este palindrom");
        int X=int.Parse(Console.ReadLine());

        int original = X;
        int intors=0;
        while (X > 0)
        {
            int nr = X % 10;
            intors = intors * 10 + nr;
            X/=10;
        }
        if (original == intors)
        {
            Console.WriteLine($"{original} este palindrom");
        }
        else { Console.WriteLine($"{original} nu este palindrom"); }
                   
    }
    static void ex15()
    {
        Console.Write("pentru a organiza 3 numere in ordine crescatoare\nnumarul 1 = ");
        int nr1 = int.Parse(Console.ReadLine());
        Console.Write("numarul 2 = ");
        int nr2 = int.Parse(Console.ReadLine());
        Console.Write("numarul 3 = ");
        int nr3 = int.Parse(Console.ReadLine());
        if (nr1 > nr2) { (nr1, nr2) = (nr2, nr1); }
        if (nr2 > nr3) { (nr2, nr3) = (nr3, nr2); }
        if (nr1 > nr2) { (nr1, nr2) = (nr2, nr1); }
        Console.WriteLine($"numerele ordonate crescator sunt: {nr1}, {nr2}, {nr3}");
    }
    static void ex16()
    {
        Console.WriteLine("pentru a organiza o multime de 5 numere in ordine crescatoare introdu 5 numere despartite de \",\"sau \' \'");
        string x = Console.ReadLine();
        int[] numere = Array.ConvertAll(x.Split(new char[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries), int.Parse);
        int stocare;
        for (int i = 0; i < numere.Length-1; i++)
        {
            for (int j = i; j < numere.Length-1; j++)
            {
                if (numere[i] > numere[j + 1])
                {
                    stocare = numere[j + 1];
                    numere[j+1]= numere[i];
                    numere[i]= stocare;
                }
            }
        }
        Console.WriteLine(string.Join(' ',numere));
    }
    static void ex17()
    {
        Console.Write("introdu 2 numere\n X = ");
        int X = int.Parse(Console.ReadLine());
        Console.Write("Y = ");
        int Y = int.Parse(Console.ReadLine());
        int X2 = X;
        int Y2 = Y;
        while (Y2 != 0)
        {
            int rest = X2 % Y2;
            X2 =Y2;
            Y2= rest;
        }
        Console.WriteLine($"cel mai mare divizor comun este {Math.Abs(X2)}");
        Console.WriteLine($"cel mai mic multiplu comun este {Math.Abs(X * Y) / X2}");
    }
    static void ex18()
    {
        Console.Write("pentru a descomune un numar \n N = ");
        int numar = int.Parse(Console.ReadLine());
        int divizor=2;
        int putere = 0;
        while (numar > 1)
        {
            if (numar % divizor == 0)
            {
                numar = numar / divizor;
                putere++;
            }
            if (numar % divizor > 0) 
            {
                if (putere > 0) { Console.Write($"{divizor}^{putere}*"); }
                divizor++;
                putere = 0;
            }
        }
        Console.Write("\b \b");
    }
    static void ex19()
    {
        Console.Write("pentru a determina daca un numar e format doar cu 2 cifre care se pot repeta\nN = ");
        int NR = int.Parse(Console.ReadLine());
        string numar = Convert.ToString(NR);
        int caracter=0;
        bool pain= true;//=(
        for (int i = 0; i < numar.Length; i++)
        {
            if (numar[i] != numar[caracter] && caracter==0) { caracter = i; } 
            if (numar[i] == numar[0] || numar[i] == numar[caracter])
            {
               pain = true;
            }
            else { pain = false; break; }
        }
        if (pain == false) { Console.Write("numarul nu este format din doua cifre"); }
        else{Console.Write($"numarul dat e format din {numar[0]} si {numar[caracter]}"); }
    }
    static void ex20()
    {
        Console.Write("pentru a imparti M la N\nM = ");
        float M = float.Parse(Console.ReadLine());
        Console.Write("N = ");
        float N = float.Parse(Console.ReadLine());
        string impartire = (M / N).ToString();
        int Nustiu = 0;
        char repetitiv = impartire[impartire.Length - 1];
        for (int i = impartire.Length - 1; i > 1; i--)
        {
            if (impartire[i] == repetitiv)
            {
                impartire = impartire.Substring(0,impartire.Length-1);
                Nustiu++;
            }
        }
        if (Nustiu > 2) { Console.WriteLine($"{impartire}({repetitiv})"); } else { Console.WriteLine(impartire); }  
    }
    static void ex21()
    {
        Console.WriteLine("incearca sa gasesti un numar intre 1 si 1024\nscrie un semn > < = urmat de un numar");
        int numar= 0;

        Random r = new Random();
        int random = r.Next(1, 1024);
        while (numar != random)
        {
            string intrebare = Console.ReadLine();
            string semn_numar = intrebare.Replace(" ", "");
            char semn = semn_numar[0];
            numar = int.Parse(semn_numar.Substring(1));
            if (semn == '>') 
            {
                if (numar > random) Console.WriteLine("adevarat");
                else Console.WriteLine("fals");
            }
            else if (semn == '<') 
            {
                if (numar < random) Console.WriteLine("adevarat");
                else Console.WriteLine("fals");
            }
            else if (semn == '=') 
            {
                if (numar == random) Console.WriteLine($"ai ghicit numarul, acesta era {random}");
                else Console.WriteLine("fals");
            }
            else { Console.WriteLine("nu ai introdus un semn bun"); }
        }
    }
}