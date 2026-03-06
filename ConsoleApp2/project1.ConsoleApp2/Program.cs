//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Hello, World!");
//        }
//    }
//}
#region Task1
// 1.int tipindən bir array olur içində müsbət və mənfi ədədlər olur
// elə bir method yazın ki, bu array-i parametr olaraq qəbul etsin
// və qəbul etdiyi array-in əvvəlcədən assign olunması məcburi olsun
// daha sonra içindəki mənfi ədədləri müsbətə çevirib həmin array-i geriyə qaytarsın

//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {

//        static void Main(string[] args)
//        {
//            int[] num = { -12, 23, -32, -34 };
//            int[]result= NewValue(num);
//            foreach(int item in num)
//            {
//                Console.WriteLine(item);
//            }
//        }
//        public static int[] NewValue (int[] array)
//        {
//            for (int i = 0; i < array.Length; i++)
//            {
//                if(array[i]< 0)
//                {
//                    array[i] = -array[i];
//                }
//            }
//            return array;
//        }
//    }
//}
#endregion
#region Task2 
//2.Repeat deyə bir method olsun və iki parametr qəbul etsin biri "word"
//digəri "count" yəni bu şəkildə "Repeat(string word, int count)" bu
//method göndərilən word-ü göndərilən count qədər yan-yana yazdırıb geri qaytarsın. Məsələn:
//Repeat("Ha!") //Ha!
//Repeat("Ha!", 2) //Ha!Ha!
//Repeat("Ha!", 3) //Ha!Ha!Ha!
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine(Repeat("Ha!"));
//            Console.WriteLine(Repeat("Ha!", 2));
//            Console.WriteLine(Repeat("Ha!", 3));
//        }
//        public static string Repeat(string word, int count = 1)
//        {
//            string result = "";
//            for (int i = 0; i < count; i++)
//            {
//                result += word;
//            }
//            return result;
//        }
//    }
//}
#endregion
#region Task3
//3.Verilmiş stringin içərisindəki təkrarlanan karakterləri silin.
//using System.Diagnostics.Tracing;

//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//       static void Main()
//        {
//            string text = "Rashad Taghizada";
//            string myresult=NewText(text);
//            Console.WriteLine("This is the last version of the Full name: "+myresult);

//        }
//       public static string NewText(string word)
//        {
//            string result = "";
//            foreach (var item in word)
//            {
//                if (!result.Contains(item))
//                {
//                    result += item;
//                }
//            }
//            return result;
//        }
//    }
//}
#endregion
#region Task4
//4.Verilmiş string bir mətnin içərisindəki boşluqlara qədər olan sözdəri ayrılıqda yazın.
//using System.Threading.Channels;
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            string text = "lorem, doler, ipsum";
//            string[] words=text.Split(' ');
//            Console.WriteLine("Words list");
//            foreach (var item in words)
//            {
//                Console.WriteLine(item);
//            }
//        }
//    }
//}
#endregion
#region Task5?
//5.Verilmiş strigin ilk 4 hərfini ekrana yazdırın.
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            string text = "Rashad Taghizada";
//            string result = text.Substring(0,4);
//            Console.WriteLine(result);
//        }
//    }
//}
#endregion
#region Task6?
//6.Verilmiş email dəyərinin domain hissəni qaytaran metod
//(test@code.edu.az email-i daxil edilsə code.edu.az hiss'sini qaytarmalıdır)

#endregion
#region Task7
//7.Verilmiş yazının yalnız hərflərdən ibarət olub olmadığını tapan metod
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        public static void Main()
//        {
//            string text1 = "Thisis_acodE";
//            Console.WriteLine(OnlyLetter(text1));    
//        }

//        public static bool OnlyLetter(string text)
//        {
//            if (string.IsNullOrEmpty(text)) return false;
//            foreach (char c in text)
//            {
//                bool bigLetter = (c >= 'A' && c <= 'Z');
//                bool lowLetter = (c >= 'a' && c <= 'z');
//                if (!(bigLetter || lowLetter))
//                {
//                    return false; 
//                }
//            }

//            return true; 
//        }
//    }
//}
#endregion
#region Task8
//8.Verilmiş yazının ilk hərfini böyük qalanlarını kiçik edib qaytaran
//metod(Misaçün "saLAm nEceSen" yazısı daxil edilsə metoddan "Salam necesen" return olmalıdır
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main()
//        {
//            string oldText = "rAShad tAgHIZADA";
//            string result = NewText(oldText);
//            Console.WriteLine( oldText);
//            Console.WriteLine( result);
//        }
//        public static string NewText(string text)
//        {
//            string firstPart = text.Substring(0, 1).ToUpper();
//            string restPart = text.Substring(1).ToLower();
//            return firstPart + restPart;
//        }
//    }
//}
#endregion
#region Task9
//9.Verilmiş fullnamelər siyahısından name-lər siyahısı düzəldən
//metod(ad soyadlar siyahısındaki adları kəsib yeni bir arraye doldurub qaytarmalıdır)
//namespace project1.ConsoleApp2
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string[] fullNames= { "Rashad Taghizada", "Omar Aliyev" };
//            string[] namesOnly = NewNames (fullNames);
//            foreach (string name in namesOnly)
//            {
//                Console.WriteLine(name);
//            }
//        }
//        public static string[] NewNames(string[] fullNames)
//        {
//            string[]result= new string[fullNames.Length];
//            for (int i=0; i<fullNames.Length; i++)
//            {
//                string fullName=fullNames[i];
//                string[]names=fullName.Split(' ');
//                string firstName = names[0];
//                result[i]=firstName;
//            }
//            return result;
//        }
//    }
//}
#endregion