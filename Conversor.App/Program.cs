
using Conversor.Core;
using Spectre.Console;

ConversorTemperatura conversor= new ConversorTemperatura();

var tabla = new Table();
tabla.AddColumn("Celsius");
tabla.AddColumn("Fahrenheit");
tabla.AddRow("0ºC",conversor.CelsiusAFahrenheit(0).ToString());
tabla.AddRow("20ºC",conversor.CelsiusAFahrenheit(20).ToString());
tabla.AddRow("40ºC",conversor.CelsiusAFahrenheit(40).ToString());
tabla.AddRow("60ºC",conversor.CelsiusAFahrenheit(60).ToString());
tabla.AddRow("100ºC",conversor.CelsiusAFahrenheit(100).ToString());

AnsiConsole.Write(tabla);