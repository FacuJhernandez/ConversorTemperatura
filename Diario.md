# Clase 1
## Subtítulo
- Se aprendio la diferencia entre el runtime y SDK
**negrita** y `código`

# Clase 2
## Subtítulo
- Se aprendio como estaba compuesto un proyecto en .net con soluciones
**negrita** y `código`

## Tarjetas de repaso: clase 2

**¿Qué diferencia hay entre `dotnet sln add` y `dotnet add reference`?**
Con `dotnet sln add` se modifica el `.slnx` y se agrega una línea `<Project>`: sirve para anotar el proyecto en la solución.
Con `dotnet add <proyecto> reference <otro>` se modifica el `.csproj` del primer proyecto y se agrega un `ProjectReference`: sirve para que ese proyecto use las clases `public` del otro. No permite ciclos.

**¿Cuál es la diferencia entre `public` e `internal`?**
Una clase sin modificador es `internal`: solo se ve dentro de su ensamblado. `public` permite que se use desde otro proyecto. Aunque los métodos sean `public`, si la clase es `internal` tampoco se ven desde afuera.

**¿Qué es una solución y qué no hace?**
La solución es un archivo que agrupa varios proyectos relacionados, como un índice de proyectos. No tiene código ni genera nada, y no configura los proyectos: solo los agrupa.




# Clase 3
## Subtítulo
-Se aprende a usar git y reeverlo
**negrita** y `código`



# Clase 4
## Subtítulo
- Se aprendio que es Nuget, como implemetar paquetes en el proyecto

## Tarjetas de repaso: clase 4 (NuGet)

**¿Qué hace `dotnet package add` y dónde se guarda el paquete?**
Agrega un `PackageReference` al `.csproj` del proyecto. Al compilar, NuGet baja el paquete a la caché global (`~/.nuget/packages/<paquete>/<versión>`), compartida por todos mis proyectos. Por eso a Git solo llega el cambio del `.csproj`.

**¿Por qué Spectre.Console va en App y no en Core?**
Core tiene las reglas de negocio (la lógica) y App se encarga de cómo mostrar la información. Core no tiene que saber cómo se muestran los datos, así que el paquete para dibujar tablas en la consola va en App.

**¿Qué es NuGet?**
Es el gestor de paquetes de .NET, como Maven en Java. Descarga los paquetes de nuget.org, maneja sus versiones y resuelve sus dependencias.


# Clase 5
## Integrador y autoevaluación

Hice la tarea integradora: creé una solución desde cero con dos proyectos (PropinasCore y PropinasApp) para calcular propinas, con Spectre.Console para la tabla, y la subí a GitHub con README: https://github.com/FacuJhernandez/CalculadoraPropina

Lo que aprendí:
- `dotnet new -n Nombre` ya crea la carpeta: no hay que crearla a mano.
- El nombre de un método tiene que decir exactamente lo que devuelve.
- Reutilizar métodos en vez de repetir la fórmula (CalcularTotal usa CalcularPropina).
- Leer todos los requisitos antes de dar algo por terminado.

Reforzar IL/JIT, Maven, `internal` y typosquatting (tarjetas abajo).

## Tarjetas de repaso: clase 5 (integrador y autoevaluación)

**¿Qué tiene adentro un .dll y qué hace el CLR con eso al ejecutar?**
El .dll tiene código intermedio (IL) + metadatos, no código de máquina. Al ejecutar el programa, el CLR compila el IL a código de máquina sobre la marcha: eso se llama JIT. Es como el bytecode de Java con la JVM.

**¿Qué diferencia hay entre `dotnet sln add` y `dotnet reference add`, comparado con Maven?**
`sln add` es como `<modules>` en el pom padre: agrupa los proyectos. `reference add` es como `<dependency>`: conecta el código de un proyecto con otro (y modifica el .csproj).

**¿Qué pasa si saco el `public` de una clase de Core y la uso desde App?**
No compila: el error dice que la clase es inaccesible por su nivel de protección. Sin modificador, una clase es `internal` por defecto, o sea que solo es visible dentro de su propio ensamblado (Core).

**¿Qué es el typosquatting y cómo lo evito?**
Son paquetes maliciosos con nombres parecidos a los populares, que esperan que me equivoque al escribir el nombre. Lo evito copiando el nombre o el comando desde nuget.org o la documentación oficial, y mirando las descargas y si el autor está verificado.


# Clase 6
## Tipos y conversiones

Vi cómo se estructura un programa con top-level statements, los tipos básicos, `var` y las formas de convertir entre tipos. Hice un ejercicio para repartir un gasto entre varias personas: https://github.com/FacuJhernandez/FundamentosCSharp

Lo que aprendí:
- Convertir los datos una sola vez, al principio.
- Probar con más de un caso: con uno solo, un código mal puede parecer bien.

## Tarjetas de repaso: clase 6 (tipos y conversiones)

**¿Cuándo uso `double` y cuándo `decimal`, y por qué?**
`decimal` para plata, porque guarda exactos números como 0,1. `double` para medidas o cálculos científicos, porque es más rápido pero aproxima: `0.1 + 0.2 == 0.3` da False.

**¿Cuánto da `7 / 2` y cómo hago para que dé 3,5?**
Da 3, porque `int / int` da `int` y corta los decimales. Para que dé 3,5, uno de los dos tiene que ser `double`: `7 / 2.0` o `(double)7 / 2`.

**¿Qué diferencia hay entre una conversión implícita, un cast y `Parse`?**
Implícita: C# la hace sola porque el destino admite cualquier valor del origen (`int` a `decimal`). Cast: la escribo yo y acepto que puedo perder datos (`(int)3.9` da 3). `Parse`: convierte un texto en número (`int.Parse("42")`).

**¿`var` hace que una variable pueda cambiar de tipo?**
No. El compilador deduce el tipo según el valor que le pongo, y queda fijo. `var edad = 30;` es `int` para siempre.