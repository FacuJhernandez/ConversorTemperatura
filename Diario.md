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



