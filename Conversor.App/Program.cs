
using Conversor.Core;

ConversorTemperatura conversor= new ConversorTemperatura();
double resultado= conversor.CelsiusAFahrenheit(0);
Console.WriteLine("OºC = " + resultado + " ºF");
double resultado2= conversor.CelsiusAFahrenheit(100);
Console.WriteLine("100ºC = " + resultado2 + " ºF");
double resultado3= conversor.FahrenheitACelsius(98.6);
Console.WriteLine("98.6ºF = " + resultado3 + " ºC");