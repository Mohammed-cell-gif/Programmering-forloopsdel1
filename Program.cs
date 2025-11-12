//int tal = 0;
//for (tal = 0; tal <= 20; tal++)
//{
//    Console.WriteLine(tal);
//}

Console.WriteLine("Skriv ett nummer mellan 1 och 100");
for(int tal=int.Parse(Console.ReadLine());tal>0 && tal<101; tal++ )
{
  Console.WriteLine(tal);
}

