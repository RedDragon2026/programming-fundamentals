// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using static System.Console;
class AirBnBVacation {
 private static int[] rates = { 160, 150, 140, 130 };
 private static double CalcNightlyRate(int nights) {
 if (nights < 1) return 0;
 else if (nights <= 2) return rates[0];
 else if (nights <= 4) return rates[1];
 else if (nights <= 6) return rates[2];
 else return rates[3];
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
