// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using static System.Console;
class AirBnBVacation {
 private static double CalcNightlyRate(int nights) {
 if (nights == 1 || nights == 2) return 160;
 else if (nights == 3 || nights == 4) return 150;
 else if (nights == 5 || nights == 6) return 140;
 else return 130;
 }
 static void Main() {
 Write("How many nights is your stay? ");
 int nights = int.Parse(ReadLine());
 double nightlyRate = CalcNightlyRate(nights);
 double totalPrice = nights * nightlyRate;
 WriteLine("\nNights: {0}", nights);
 WriteLine("Price per Night: {0:C}", nightlyRate);
 WriteLine("Total Price: {0:C}", totalPrice);
 }
}
