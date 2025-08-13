//Transformation[Projection]Operators
//1:Select Product Name
using LINQ;
using System.Collections;
//using System.Threading;
////Fluent Syntax
//var Product = ListGenerator.ProductsList.Select(P => P.ProductName);
//foreach(var product in Product)
//{
//    Console.WriteLine(product);
//}
//Console.WriteLine("-------------------------------------------");
////Query syntax
//var Product1 = from P in ListGenerator.ProductsList
//               select P.ProductName;
//foreach(var product in Product1)
//{
//    Console.WriteLine(product);
//}
////onsole.WriteLine(Product1);
//Console.WriteLine("************************************************");
////2:Select Customer Name
//var Customer = ListGenerator.CustomersList.Select(P => P.CustomerName);
//foreach(var customer in Customer)
//{
//    Console.WriteLine(customer);
//}
//Console.WriteLine("--------------------------");
////Query Syntax
//var Customer1 = from P in ListGenerator.CustomersList
//                select P.CustomerName;
//foreach(var customer1 in Customer1)
//{
//    Console.WriteLine(customer1);
//}
//Console.WriteLine("*******************************");
////3:Select Customer Orders
//var Result = ListGenerator.CustomersList.SelectMany(P => P.Orders); //علشان انا جايلي data اكتر من مصدر
//foreach(var result in Result)
//{
//    Console.WriteLine(result);
//}
////Query syntax
//var Result1 = from P in ListGenerator.CustomersList
//              from O in P.Orders
//              select O;

//foreach (var result in Result1)
//{
//    Console.WriteLine(result); // Or Console.WriteLine(result.OrderID); depending on what you want
//}
//Console.WriteLine("---------------------------------");
////4:select Product Id and Product Name
//var Result4 = ListGenerator.ProductsList
//    .Select(P => new Products
//    {
//        Id = P.ProductID,
//        ProductName = P.ProductName
//    })
//    .ToList();
//foreach(var result in Result4)
//{
//    Console.WriteLine($"Item is : {result.Id} , Name is : {result.ProductName}");
//}
////
//var Result5 = from P in ListGenerator.ProductsList
//              select new { 
//              P.ProductID,
//              P.ProductName
//              };
//foreach(var item in Result5)
//{
//    Console.WriteLine(item);
//}
//// Select Products in Stock and Apply Discount 10% on its Price
//var Stock = ListGenerator.ProductsList
//    .Where(P => P.UnitsInStock > 0)
//    .Select(P => new
//    {
//        ID = P.ProductID,
//        Name = P.ProductName,
//        OldPrice = P.UnitPrice,
//        NewPrice = P.UnitPrice - (P.UnitPrice * 0.1M)
//    });
//foreach (var item in Stock)
//{
//    Console.WriteLine(item);
//}
////
//var Stock2 = from P in ListGenerator.ProductsList
//             select new {
//                 ID = P.ProductID,
//                 Name = P.ProductName,
//                 OldPrice = P.UnitPrice,
//                 NewPrice = P.UnitPrice - (P.UnitPrice * 0.1M)

//             };
//foreach(var item in Stock2)
//{
//    Console.WriteLine(item);
//}
////
////var q = ListGenerator.ProductsList.Select(P =>new Products { Id = P.ProductID, ProductName = P.ProductName }).ToList();
////foreach(var item in q)
////{
////    Console.WriteLine(item);
////}
//////
////var q1 = from P in ListGenerator.ProductsList
////         select new {
////             Id=P.ProductID,
////             Name=P.ProductName
////         };
////foreach(var item in q1)
////{
////    Console.WriteLine(item);
////}
////Assignment transformation operators 
////1:Return a sequence of just the names of a list of products.
//var sequence = ListGenerator.ProductsList.Select(P => P.ProductName);
//foreach(var item in sequence)
//{
//    Console.WriteLine(item);
//}
////
//var sequence2 = ListGenerator.ProductsList.Select(P => new Products{ProductName= P.ProductName.ToLower(),Pname=P.ProductName.ToUpper() }).ToList();
//foreach(var item in sequence2)
//{
//    Console.WriteLine($"Item is :{item.ProductName} PName is : {item.Pname}");
//}
//// Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
//var property = ListGenerator.ProductsList.Select(P => new { 
//    P.ProductID,
//    P.ProductName,
//    P.UnitPrice
//});
//foreach(var item in property)
//{
//    Console.WriteLine(item);
//}
////
//int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
//for(int i = 0; i < Arr.Length; i++)
//{
//    if (Arr[i] == i)
//    {
//        Console.WriteLine($"This index match ${i} of {Arr[i]}");
//    }
//}
////Aelect all orders where the order total is less than 500.00.
//var Total = ListGenerator.CustomersList.Where(P => P.Orders.Length < 500.00)
//    .SelectMany(P => P.Orders);
//foreach(var item in Total)
//{
//    Console.WriteLine(item);
//}
////Select all orders where the order was made in 1998 or later.
//var Date = ListGenerator.CustomersList.Where(P => P.Orders.Length < 1998).SelectMany(P => P.Orders);
//foreach(var item in Date)
//{
//    Console.WriteLine(item);
//}
////
//var Compare = ListGenerator.ProductsList.OrderBy(P => P.UnitPrice);
//foreach (var item in Compare)
//{
//    Console.WriteLine(item);
//}
////
//var Compare1 = from P in ListGenerator.ProductsList
//               orderby P.UnitPrice
//               select P;
//foreach(var item in Compare1)
//{
//    Console.WriteLine(item);
//}
////
//var Co = ListGenerator.ProductsList.OrderByDescending(P => P.UnitPrice);
//foreach(var item in Co)
//{
//    Console.WriteLine(item);
//}
////
//var Co1 = from P in ListGenerator.ProductsList
//          orderby P.UnitPrice descending
//          select P;
//foreach(var item in Co1)
//{
//    Console.WriteLine(item);
//}
////
//var es = ListGenerator.ProductsList.OrderBy(P=>P.UnitPrice).Where(P=>P.UnitsInStock>0);
//foreach(var item in es)
//{
//    Console.WriteLine(item);
//}
////Sort a list of Product By name
//var Sort = ListGenerator.ProductsList.OrderBy(P => P.ProductName);
//foreach (var item in Sort)
//{
//    Console.WriteLine(item);

//}
//// Sort a list of products by units in stock from highest to lowest.
//var sort = ListGenerator.ProductsList.OrderByDescending(P => P.UnitPrice);
//foreach(var item in sort)
//{
//    Console.WriteLine(item);
//}
////
//string[] Arr1 = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
//String[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

//var Array = Arr1.OrderBy(P => P.Length).ThenBy(P=>P).ToList();
//foreach(var item in Array)
//{
//    Console.WriteLine(item);
//}
////
//var Array1 = Arr2.OrderBy(P => P.Length).ThenBy(P => StringComparer.OrdinalIgnoreCase);
//foreach(var item in Array1)
//{
//    Console.WriteLine(item);
//}
////
//var Sort3 = ListGenerator.ProductsList.OrderByDescending(P => P.Category).ThenByDescending(P => P.UnitPrice);
//foreach(var item in Sort3)
//{
//    Console.WriteLine(item);
//}
////
//var Sort4 = ListGenerator.ProductsList.OrderBy(P => P.ProductName.Length).ThenByDescending(P => StringComparer.OrdinalIgnoreCase);
//foreach(var item in Sort4)
//{
//    Console.WriteLine(item);
//}
//Element Operator
var Result9 = ListGenerator.ProductsList.First();
Console.WriteLine(Result9);
//
var Result90 = ListGenerator.ProductsList.Last();
Console.WriteLine(Result90);
//
List<Product> Test = new List<Product>();
//var Result98 = Test.First();
//Console.WriteLine(Result98 ?.ProductName ?? "No Found");
////
//var Resulty = Test.Last();
//Console.WriteLine(Resulty?.ProductName ?? "No Found"); //no elements no found
//
var Index = ListGenerator.ProductsList.ElementAt(0);
Console.WriteLine(Index);
//
//var Index1 = Test.ElementAt(0);
//Console.WriteLine(Index);
//Console.WriteLine(Index1?.ProductName ?? "No Found");
//
var Index2 = ListGenerator.ProductsList.ElementAtOrDefault(0);
Console.WriteLine(Index2);
// 
Console.WriteLine("_______________________________");
//var iNDEX4 = Test.ElementAtOrDefault(0);
//Console.WriteLine(iNDEX4);
//Console.WriteLine(iNDEX4?.ProductName ?? "-1");
////
////var we = ListGenerator.ProductsList.Single();
////Console.WriteLine(we);
////Console.WriteLine(we?.ProductName ?? "There more than one element have same index");
//var we = ListGenerator.ProductsList.SingleOrDefault();
//Console.WriteLine(we);
//Console.WriteLine(we?.ProductName ?? "-1");
//
//var TR = (from P in ListGenerator.ProductsList
//             where P.UnitsInStock == 0
//             select new
//             {
//                 P.ProductID,
//                 P.ProductName
//             }).FirstOrDefault();
//Console.WriteLine(TR);
////Assignment Element Operator question1 
//var Stockj = ListGenerator.ProductsList.First(P=>P.UnitsInStock>0);
//Console.WriteLine(Stockj);
//// Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
//List<Product> TestProduct = new List<Product>();
//var qwe = ListGenerator.ProductsList.FirstOrDefault(P => P.UnitPrice > 1000);
//Console.WriteLine(qwe);
//var qwer = TestProduct.FirstOrDefault(P => P.UnitPrice > 1000);
//Console.WriteLine(qwer?.UnitPrice ?? null); //no match
////3:
//int[] Arr11 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
//var Second = Arr11.Where(P=>P>5)
//    .Skip(1)
//    .FirstOrDefault();
//Console.WriteLine(Second);
//
var Result = ListGenerator.ProductsList.Count();
Console.WriteLine(Result);
//
var Max = ListGenerator.ProductsList.Max();
Console.WriteLine(Max);
//
var Min = ListGenerator.ProductsList.Min(P => P.ProductName.Length);
Console.WriteLine(Min);
//
var Sum = ListGenerator.ProductsList.Sum(P => P.UnitPrice);
Console.WriteLine(Sum);
//
var Average = ListGenerator.ProductsList.Average(P => P.UnitPrice);
Console.WriteLine(Average);
//
string[] Names = { "Aya", "Omar", "Amr", "Mahmoud" };
var Name = Names.Aggregate((str1, str3) => $"{str1}{str3}");
Console.WriteLine(Name);
//LINQ Categories
List<Product> a = ListGenerator.ProductsList.Where(P => P.UnitsInStock == 0).ToList();
//
Product[] b = ListGenerator.ProductsList.Where(P => P.UnitsInStock == 0).ToArray();
//
Dictionary<long, Product> result = ListGenerator.ProductsList.Where(P => P.UnitsInStock == 0).ToDictionary(P => P.ProductID);
foreach (var item in result)
{
    Console.WriteLine(item);
}
//
HashSet<Product> hashset = ListGenerator.ProductsList.Where(P => P.UnitsInStock == 0).ToHashSet();
foreach (var item in hashset)
{
    Console.WriteLine(item);
}
//
ArrayList obj = new ArrayList() {
    "Rana",
    "Ahmed",
    'R',
    1
};
var OFF = obj.OfType<string>();
Console.WriteLine(OFF); //"Rana Ahmed";
//Generation Operators
var Enum = Enumerable.Range(1, 100).ToList();
foreach (var item in Enum)
{
    Console.WriteLine(item);
}
//
var Repeat = Enumerable.Repeat(new Product(), 100);
foreach (var item in Repeat)
{
    Console.WriteLine(item);
}
//
var arrayProduct = Enumerable.Empty<Product>().ToArray();

