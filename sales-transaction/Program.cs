// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using System;
using System.Collections.Generic;
class SalesTransaction {
 public string Name { get; set; }
 public double SalesAmount { get; set; }
 public double Commission { get; private set; }
 public readonly double Rate;
 public SalesTransaction(string name, double salesAmount, double rate) {
 Name = name; SalesAmount = salesAmount; Rate = rate; Commission = salesAmount * rate;
 }
 public SalesTransaction(string name, double salesAmount) : this(name, salesAmount, 0) { }
 public SalesTransaction(string name) : this(name, 0, 0) { }
 public double GetRate() { return Rate; }
 public static SalesTransaction operator +(SalesTransaction st1, SalesTransaction st2) {
 string combinedName = $"{st1.Name} & {st2.Name}";
 double combinedSales = st1.SalesAmount + st2.SalesAmount;
 return new SalesTransaction(combinedName, combinedSales, 0);
 }
 public override string ToString() {
 return $"{Name} had sales totaling {SalesAmount:C}. Commission rate is {Rate}; commission value {Commission}.";
 }
}
class Program {
 static void Main() {
 SalesTransaction st1 = new SalesTransaction("Miller", 2000, .2);
 SalesTransaction st2 = new SalesTransaction("James", 4000, .0);
 SalesTransaction st3 = new SalesTransaction("Sunny", 0);
 Console.WriteLine(st1); Console.WriteLine(st2); Console.WriteLine(st3);
 double totalSales = st1.SalesAmount + st2.SalesAmount + st3.SalesAmount;
 Console.WriteLine($"\nTotal Sales: {totalSales:C}");
 }
}
