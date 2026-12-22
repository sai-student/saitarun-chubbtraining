//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace ConsoleApp1
//{
//    internal class Library
//    {
//        private int availableBooks=50;
//        public int AvailableBooks
//        {
//            get
//            {
//                return availableBooks;
//            }
            
//        }
//        public void AddBooks(int quantity)
//        {
//            if (quantity > 0)
//            {
//                availableBooks += quantity;
//                Console.WriteLine($"{quantity   } books added. Total available books: {availableBooks}");
//            }
//            else
//            {
//                Console.WriteLine("Invalid count. Please enter a positive number.");
//            }
//        }
//        public void BorrowBooks(int quantity)
//        {
//            if (quantity > 0 && quantity <= availableBooks)
//            {
//                availableBooks -= quantity;
//                Console.WriteLine($"{quantity} books borrowed. Total available books: {availableBooks}");
//            }
//            else
//            {
//                Console.WriteLine("Invalid count or not enough books available.");
//            }
//        }
//    }
//}
