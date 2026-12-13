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