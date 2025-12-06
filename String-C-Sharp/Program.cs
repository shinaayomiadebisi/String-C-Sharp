// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

var hello = "Hello";
Console.WriteLine(hello);

var letterE = hello[1];
Console.WriteLine(letterE);

var length = hello.Length;
Console.WriteLine(length);

var lengthOfWorld = "World".Length;
Console.WriteLine(lengthOfWorld);

Console.WriteLine("--------------------- Ask for user information ---------------------");
Console.WriteLine("Enter first name: ");
var firstName = Console.ReadLine();
Console.WriteLine("Enter last name: ");
var lastName= Console.ReadLine();
// Hello John Doe
Console.WriteLine("--------------------- Say hello using Write and WriteLine ---------------------");
Console.Write("Hello ");
Console.Write(firstName);
Console.Write(" ");
Console.WriteLine(lastName);

Console.WriteLine("--------------------- Say hello using + operator ---------------------");
Console.WriteLine("Hello " + firstName + " " + lastName);

Console.WriteLine("--------------------- Say hello using string.Concat method ---------------------");
Console.WriteLine(string.Concat("Hello ", firstName," ", lastName));

Console.WriteLine("--------------------- Say hello using interpolation ---------------------");
Console.WriteLine($"Hello {firstName} {lastName}!");

Console.WriteLine("---------------------------------------------------");
Console.WriteLine("----------------- String Methods -----------------");

var helloWorld = "        Hello    World!    World     ";
Console.WriteLine($"Use ToUpper() method==> {helloWorld.ToUpper()}.");
Console.WriteLine($"Use ToLower() method==> {helloWorld.ToLower()}.");
Console.WriteLine($"Use Trim() method==> {helloWorld.Trim()}.");
Console.WriteLine($"Use TrimStart() method==> {helloWorld.TrimStart()}.");
Console.WriteLine($"Use TrimEnd() method==> {helloWorld.TrimEnd()}.");

Console.WriteLine($"The index of World is: {helloWorld.IndexOf("World")}");
Console.WriteLine($"The last index of World is: {helloWorld.LastIndexOf("World")}");

Console.WriteLine($"Use Substring Method with startIndex ==> {helloWorld.Substring(10)}");
Console.WriteLine($"Use Substring Method with startIndex and length ==> {helloWorld.Substring(10, 6)}");

Console.WriteLine($"Replace all World with Universe==> {helloWorld.Replace("World", "Universe")}");
Console.WriteLine($"Replace all World with Universe==> {helloWorld.Replace("WORLD", "Universe", StringComparison.OrdinalIgnoreCase)}");

Console.WriteLine("---------------------------------------------------");
Console.WriteLine("----------------- Escape Characters -----------------");

var message = "This is a message from \"Visual Studio Code\"";
Console.WriteLine(message);

message = "This is a message from\n \"Visual Studio Code\"";
Console.WriteLine(message);

message = "This is a message from\t \"Visual Studio Code\"";
Console.WriteLine(message);

message = "This is a message from\b \"Visual Studio Code\"";
Console.WriteLine(message);

message = "This is a message from\\ \"Visual Studio Code\"";
Console.WriteLine(message);

message = "This is a message from 'Visual Studio Code'";
Console.WriteLine(message);