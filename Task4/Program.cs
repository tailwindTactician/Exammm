PersonRecord p1 = new("Ali", 17);
Console.WriteLine(p1.IsAdult());
System.Console.WriteLine("----------------");
PersonRecord p2 = p1 with { Age = 20 };
Console.WriteLine(p2);