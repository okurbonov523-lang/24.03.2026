
// using System.Linq;
// using System.Net.Http.Headers;
// using day_2;


// var employees = new List<Employee>()
// {
//     new Employee()
//     {
//         Id = 1,
//         FirstName = "Alijon",
//         LastName = "Zabirov",
//         Age = 24,
//         PhoneNumber = "881667007",
//         Salary = 4000
//     },
//     new Employee()
//     {
//         Id = 2,
//         FirstName = "Nurullo",
//         LastName = "Sulaymonov",
//         Age = 30,
//         PhoneNumber = "908765432",
//         Salary = 8000
//     },
//     new Employee()
//     {
//         Id = 3,
//         FirstName = "Shodmon",
//         LastName = "Inoyatzoda",
//         Age = 26,
//         PhoneNumber = "987009988",
//         Salary = 7800
//     },
// };
// List<Employee> moreEmployees = new List<Employee>()
// {
//       new Employee()
//     {
//         Id = 4,
//         FirstName = "Yahyo",
//         LastName = "Murodow",
//         Age = 17,
//         PhoneNumber = "900563332",
//         Salary = 10000
//     },
//      new Employee()
//     {
//         Id = 5,
//         FirstName = "Ardasher",
//         LastName = "Inoyatzoda",
//         Age = 23,
//         PhoneNumber = "987009988",
//         Salary = 5000
//     },
// };
// employees.AddRange(moreEmployees);
// System.Console.WriteLine("==================");
// foreach (var b in employees)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("======================");
// var sortsalary = employees.OrderBy(u => u.Salary);
// foreach (var b in sortsalary)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("===========================");
// var removeCount = employees.RemoveAll(x => x.Age < 25);
// System.Console.WriteLine($"{removeCount}");
// var sortsalaryAfterRemove = employees.OrderBy(u => u.Salary);

// foreach (var b in sortsalaryAfterRemove)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("====================");
// var findMax = employees.FindAll(x => x.Salary >= 5000);
// foreach (var b in findMax)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("========================");
// var removebyId = employees.FirstOrDefault(x => x.Id == 3);
// employees.Remove(removebyId);
// foreach (var b in employees)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("========================");
// bool hasJura = employees.Exists(x => x.FirstName == "Jura");
// if (!hasJura)
// {
//     Employee newEmp = new Employee();
//     newEmp.Id = 6;
//     newEmp.FirstName = "Jura";
//     newEmp.LastName = "Juraew";
//     newEmp.Age = 25;
//     newEmp.PhoneNumber = "881667007";
//     newEmp.Salary = 4010;

//     employees.Insert(1, newEmp);
// }
// else
// {
//     System.Console.WriteLine("ALready exist!");
// }

// foreach (var b in employees)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }

// System.Console.WriteLine("========================");
// List<Employee> employees1 = new List<Employee>()
// {
//       new Employee()
//     {
//         Id = 7,
//         FirstName = "Sami",
//         LastName = "Karimov",
//         Age = 28,
//         PhoneNumber = "777777777",
//         Salary = 6500
//     },
//     new Employee()
//     {
//         Id = 8,
//         FirstName = "Rustam",
//         LastName = "Rahimov",
//         Age = 32,
//         PhoneNumber = "888888888",
//         Salary = 7200
//     },
//     new Employee()
//     {
//         Id = 9,
//         FirstName = "Dilorom",
//         LastName = "Saidova",
//         Age = 26,
//         PhoneNumber = "999999999",
//         Salary = 5800
//     }
// };
// employees.InsertRange(2, employees1);
// foreach (var b in employees)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }
// System.Console.WriteLine("=====================");
// var newOrderByDesc = employees.OrderByDescending(e => e.Salary);
// foreach (var b in newOrderByDesc)
// {
//     System.Console.WriteLine($"{b.Id}. {b.FirstName} {b.LastName} - {b.Salary}.");
// }


// ======================== Home-Task ======================

// using System;
// using System.Collections.Generic;

// var numbers = new List<int>() { 1, 2, 3, 2, 5, 2 };
// var numbersA = new List<int>() { 1, 2, 3, 4, 5 };
// var numbersB = new List<int>() { 2, 3, 5 };
// var letters = new List<string>() { "A", "B", "C", "D" };
// var values = new List<int>() { 10, 20, 30, 40, 50 };
// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
// var clearList = new List<int>() { 1, 2, 3 };
// var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
// var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
// var shuffleList = new List<int>() { 1, 2, 3, 4, 5 };

// Console.WriteLine("========== TASK 1 ==========");
// int lastIndex = numbers.LastIndexOf(2);
// Console.WriteLine(lastIndex);
// Console.WriteLine();

// Console.WriteLine("========== TASK 2 ==========");
// bool containsAll = true;
// for (int i = 0; i < numbersB.Count; i++)
// {
//     if (!numbersA.Contains(numbersB[i]))
//     {
//         containsAll = false;
//         break;
//     }
// }
// Console.WriteLine(containsAll);
// Console.WriteLine();

// Console.WriteLine("========== TASK 3 ==========");
// letters.Reverse();
// Console.Write("[");
// for (int i = 0; i < letters.Count; i++)
// {
//     Console.Write("\"" + letters[i] + "\"");
//     if (i < letters.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");
// Console.WriteLine();

// Console.WriteLine("========== TASK 4 ==========");
// Console.WriteLine("Before clear: " + (clearList.Count == 0));
// clearList.Clear();
// Console.WriteLine("After clear: " + (clearList.Count == 0));
// Console.WriteLine();

// Console.WriteLine("========== TASK 5 ==========");
// var sublist = values.GetRange(1, 3);
// Console.Write("[");
// for (int i = 0; i < sublist.Count; i++)
// {
//     Console.Write(sublist[i]);
//     if (i < sublist.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");
// Console.WriteLine();

// Console.WriteLine("========== TASK 6 ==========");
// mixedNumbers.Sort();
// Console.Write("Ascending:  [");
// for (int i = 0; i < mixedNumbers.Count; i++)
// {
//     Console.Write(mixedNumbers[i]);
//     if (i < mixedNumbers.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");

// mixedNumbers.Sort();
// mixedNumbers.Reverse();
// Console.Write("Descending: [");
// for (int i = 0; i < mixedNumbers.Count; i++)
// {
//     Console.Write(mixedNumbers[i]);
//     if (i < mixedNumbers.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");
// Console.WriteLine();

// Console.WriteLine("========== TASK 7 ==========");
// Console.WriteLine("Before: " + clearList.Count);
// clearList.Clear();
// Console.WriteLine("After: " + clearList.Count);
// Console.WriteLine();

// Console.WriteLine("========== TASK 8 ==========");
// int min = minMaxList[0];
// int max = minMaxList[0];
// for (int i = 1; i < minMaxList.Count; i++)
// {
//     if (minMaxList[i] < min) min = minMaxList[i];
//     if (minMaxList[i] > max) max = minMaxList[i];
// }
// Console.WriteLine("Min: " + min);
// Console.WriteLine("Max: " + max);
// Console.WriteLine();

// Console.WriteLine("========== TASK 9 ==========");
// for (int i = conditionList.Count - 1; i >= 0; i--)
// {
//     if (conditionList[i] % 2 == 0)
//     {
//         conditionList.RemoveAt(i);
//     }
// }
// Console.Write("[");
// for (int i = 0; i < conditionList.Count; i++)
// {
//     Console.Write(conditionList[i]);
//     if (i < conditionList.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");
// Console.WriteLine();

// Console.WriteLine("========== TASK 10 ==========");
// Random rnd = new Random();
// for (int i = shuffleList.Count - 1; i > 0; i--)
// {
//     int j = rnd.Next(i + 1);
//     int temp = shuffleList[i];
//     shuffleList[i] = shuffleList[j];
//     shuffleList[j] = temp;
// }
// Console.Write("[");
// for (int i = 0; i < shuffleList.Count; i++)
// {
//     Console.Write(shuffleList[i]);
//     if (i < shuffleList.Count - 1) Console.Write(", ");
// }
// Console.WriteLine("]");