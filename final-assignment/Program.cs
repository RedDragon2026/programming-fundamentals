// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using System;
class Friend {
 public string Name { get; set; }
 public string BirthCity { get; set; }
 public string Month { get; set; }
 public int Day { get; set; }
 public int Year { get; set; }
 public Friend(string name, string birthCity, string month, int day, int year) {
 Name = name; BirthCity = birthCity; Month = month; Day = day; Year = year;
 }
 public override string ToString() { return $"{Name}    {BirthCity}    {Month}/{Day}/{Year}"; }
}
class Program {
 static void Main() {
 Friend[] friends = new Friend[3];
 for (int i = 0; i < 3; i++) {
 Console.Write($"Enter your friend's name: ");
 string name = Console.ReadLine();
 Console.Write($"Enter {name}'s birth city: ");
 string birthCity = Console.ReadLine();
 string month;
 while (true) {
 Console.Write($"Enter {name}'s birth month: ");
 month = Console.ReadLine();
 if (!string.IsNullOrWhiteSpace(month)) break;
 Console.WriteLine("Please enter a valid month.");
 }
 int day;
 while (true) {
 Console.Write($"Enter {name}'s birth day: ");
 if (int.TryParse(Console.ReadLine(), out day) && day >= 1 && day <= 31) break;
 Console.WriteLine("Please enter a valid day (1-31).");
 }
 int year;
 while (true) {
 Console.Write($"Enter {name}'s birth year: ");
 if (int.TryParse(Console.ReadLine(), out year) && year >= 1900 && year <= DateTime.Now.Year) break;
 Console.WriteLine("Please enter a valid year (1900-" + DateTime.Now.Year + ").");
 }
 friends[i] = new Friend(name, birthCity, month, day, year);
 }
 Array.Sort(friends, (a, b) => string.Compare(a.Name, b.Name));
 Console.WriteLine("\nSorted relatives:");
 foreach (var friend in friends) Console.WriteLine(friend.ToString());
 }
}
