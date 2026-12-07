// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using System;
class CreditTest {
 static void Main() {
 Console.Write("Please enter your credit score: ");
 int creditScore = int.Parse(Console.ReadLine());
 Console.Write("Please enter your down payment amount: ");
 int downPayment = int.Parse(Console.ReadLine());
 if ((creditScore >= 675 && downPayment >= 35000) || (creditScore < 675 && downPayment >= 85000))
 Console.WriteLine("Credit Approved");
 else Console.WriteLine("Credit Rejected");
 }
}
