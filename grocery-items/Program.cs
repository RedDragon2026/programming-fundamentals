// Original academic coursework by Francisco Padilla (2024). Administrative comments omitted.
using System;
using System.Collections.Generic;
class GroceryItems {
 static Dictionary<int, (string productName, string arrivalDay, string productType)> groceryCatalog = new Dictionary<int, (string, string, string)> {
 { 100, ("Strawberry", "Monday", "Fruit Produce") },
 { 200, ("Chicken", "Tuesday", "Meat Products") },
 { 300, ("Bread", "Wednesday", "Baking Goods") },
 { 400, ("Milk", "Thursday", "Dairy Products") }
 };
 public static string GetCode(int productNumber) {
 if (groceryCatalog.ContainsKey(productNumber)) {
 var details = groceryCatalog[productNumber];
 return $"Product # {productNumber}, {details.productName} ({details.productType}), Scheduled to arrive on: {details.arrivalDay}";
 } else return $"Product Number {productNumber} not found.";
 }
 public static string GetCode(string productCode) {
 foreach (var item in groceryCatalog) {
 if (item.Value.productName.Equals(productCode, StringComparison.OrdinalIgnoreCase))
 return $"Product # {item.Key}, {item.Value.productName} ({item.Value.productType}), Arrival Day: {item.Value.arrivalDay}";
 }
 return $"Product Code \"{productCode}\" not found.";
 }
 static void Main() {
 Console.WriteLine("Enter a Product Number or Product Code >>");
 string userInput = Console.ReadLine();
 if (int.TryParse(userInput, out int productNumber)) Console.WriteLine(GetCode(productNumber));
 else Console.WriteLine(GetCode(userInput));
 }
}
