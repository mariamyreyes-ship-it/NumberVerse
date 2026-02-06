# NumberVerse
Una sola App, todos los numeros

#NumberVerse# 
Una aplicación de consola en C# para operar con distintos tipos numéricos usando genéricos y delegados

#Descripción del proyecto#
NumberVerse es una aplicación de consola desarrollada en C# que permite trabajar con diferentes tipos de datos numéricos (`int`, `float`, `double`, `decimal`) dentro de un mismo programa.

El objetivo principal del proyecto es demostrar el uso correcto de genéricos y delegados, cumpliendo con la restricción del lenguaje C# de que los tipos genéricos se definen en tiempo de compilación.
Por esta razón, el usuario **elige el tipo de dato al inicio del programa**, y a partir de esa elección el sistema crea y utiliza una lista genérica del tipo seleccionado.

#Objetivos#
- Aplicar clases genéricas en C#
- Utilizar delegados para definir operaciones matemáticas
- Reutilizar lógica sin duplicar código
- Manejar errores comunes de ejecución
- Permitir al usuario interactuar únicamente mediante menús

#Funcionamiento#
1. El programa muestra un menú inicial donde el usuario elige el tipo de número:
   - `int`
   - `float`
   - `double`
   - `decimal`
2. Según la opción seleccionada, se crea una lista genérica del tipo elegido
3. El usuario puede:
   - Agregar números a la lista
   - Realizar operaciones matemáticas (suma, resta, multiplicación, división)
4. Todas las operaciones se ejecutan usando la misma clase genérica y delegados

#Delegado utilizado#
```csharp
public delegate T OperacionMatematica<T>(T a, T b);
