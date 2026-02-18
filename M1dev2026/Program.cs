// See https://aka.ms/new-console-template for more information

// Console.WriteLine("Hello, World!");

// create : 
// create calculator : 2 numbers input, and throw response 

using System;


class Program {
   static void Main() {
      Console.WriteLine("Enter a math operation ");
      string input = Console.ReadLine();
      string[] parts = input.Split(' ');
      
      
      
      if (parts.Length != 3) {
         Console.WriteLine("Invalid format. Please use: number operation number (ex '5 + 3')");
         return;
      }
      
      char operation = parts[1][0];
      int a = int.Parse(parts[0]);
      int b = int.Parse(parts[2]);
      int result = 0;

      switch (operation) {
         case '+':
            result = a + b;
            break;
         case '-':
            result = a - b;
            break;
         case '*':
            result = a * b;
            break;
         case '/':
            if (b == 0) {
               Console.WriteLine("Error: Division by zero is not allowed.");
               return;
            }
            result = a / b;
            break;
         default:
            Console.WriteLine("Invalid operation. Supported operations: +, -, *, /");
            return;
      } 
      
      Console.WriteLine("Result: " + result);
   }
}