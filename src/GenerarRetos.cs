using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;

var bank = new List<Retos>();
var programs = new HashSet<string>();
for (int n = 12; n < 268; n++)
{
    int total = n, i = 0;
    while (i < 6)
    {
        i++;
        if (i % 2 == 0) total -= i;
        else total += i * 2;
    }
    Output("Ciclos y condicionales", "Balance alternado", $$"""
        int total = {{n}}, i = 0;
        while (i < 6)
        {
            i++;
            if (i % 2 == 0) total -= i;
            else total += i * 2;
        }
        Console.WriteLine(total);
        """, total, "Se suma 2 × (1 + 3 + 5) y se resta 2 + 4 + 6. El incremento ocurre al inicio.");

    total = n;
    for (i = 1; i <= 3; i++)
        for (int j = i; j <= 3; j++)
            total += i + j;
    Output("Ciclos anidados", "La matriz triangular", $$"""
        int total = {{n}};
        for (int i = 1; i <= 3; i++)
            for (int j = i; j <= 3; j++)
                total += i + j;
        Console.WriteLine(total);
        """, total, "El ciclo interior empieza en i. Sus tres recorridos aportan 9, 9 y 6.");

    int steps = n % 3 + 3;
    total = n;
    for (i = 0; i < steps; i++)
    {
        switch (i % 3)
        {
            case 0: total += i + 1; break;
            case 1: total -= i; break;
            default: total *= 2; break;
        }
    }
    Output("For y switch", "Estaciones de control", $$"""
        int total = {{n}};
        for (int i = 0; i < {{steps}}; i++)
        {
            switch (i % 3)
            {
                case 0: total += i + 1; break;
                case 1: total -= i; break;
                default: total *= 2; break;
            }
        }
        Console.WriteLine(total);
        """, total, "El caso se vuelve a elegir en cada vuelta con i % 3. Cada break sale del switch y el for continúa.");

    total = n;
    i = 1;
    while (i <= 4)
    {
        total += i;
        i += 2;
    }
    Output("While", "Contador de dos en dos", $$"""
        int total = {{n}}, i = 1;
        while (i <= 4)
        {
            total += i;
            i += 2;
        }
        Console.WriteLine(total);
        """, total, "i toma 1 y 3. Cuando llega a 5, la condición es falsa y el acumulador ya no cambia.");

    int a = 2 * n + 1;
    int b = a / 2;
    double c = a / 2;
    double d = a / 2.0;
    Output("Conversión y aritmética", "Media unidad perdida", $$"""
        int a = {{a}};
        int b = a / 2;
        double c = a / 2;
        double d = a / 2.0;
        Console.WriteLine((int)((d - c) * 10) + b);
        """, (int)((d - c) * 10) + b, "La asignación a double no cambia una división entre dos int. Solo d conserva el 0,5.");

    total = n;
    int option = n % 3;
    switch (option)
    {
        case 0: total += 5; break;
        case 1: total *= 2; break;
        default: total -= 3; break;
    }
    Output("Switch", "El panel del campamento", $$"""
        int total = {{n}};
        int opcion = total % 3;
        switch (opcion)
        {
            case 0: total += 5; break;
            case 1: total *= 2; break;
            default: total -= 3; break;
        }
        Console.WriteLine(total);
        """, total, "Primero se calcula el residuo. Solo se ejecuta el caso correspondiente, o default si el residuo es 2.");

    total = n;
    for (i = 1; i <= 9; i++)
    {
        if (i % 3 == 0) continue;
        if (i == 7) break;
        total += i;
    }
    Output("Ciclos", "Saltos en la ruta", $$"""
        int total = {{n}};
        for (int i = 1; i <= 9; i++)
        {
            if (i % 3 == 0) continue;
            if (i == 7) break;
            total += i;
        }
        Console.WriteLine(total);
        """, total, "continue salta 3 y 6. break detiene el ciclo en 7. Solo se suman 1, 2, 4 y 5.");

    total = n;
    i = 8;
    do { total += i; i--; } while (i > 8);
    Output("Ciclos", "Una vuelta garantizada", $$"""
        int total = {{n}}, i = 8;
        do
        {
            total += i;
            i--;
        } while (i > 8);
        Console.WriteLine(total);
        """, total, "En do-while se ejecuta el cuerpo antes de probar la condición. Se suma 8 una sola vez.");

    total = n;
    for (i = 0; i < 5; i++) total = total / 2 + i;
    Output("Ciclos y división", "Reducciones sucesivas", $$"""
        int total = {{n}};
        for (int i = 0; i < 5; i++)
            total = total / 2 + i;
        Console.WriteLine(total);
        """, total, "Cada vuelta usa el total de la vuelta anterior y descarta la fracción de la división antes de sumar i.");

    total = n;
    for (i = 0; i < 4; i++)
        if (i % 2 == 0) total += i;
        else total *= 2;
    Output("Condicionales", "Actualización en dos ramas", $$"""
        int total = {{n}};
        for (int i = 0; i < 4; i++)
            if (i % 2 == 0) total += i;
            else total *= 2;
        Console.WriteLine(total);
        """, total, "Se aplican estas operaciones en orden: sumar 0, duplicar, sumar 2 y duplicar.");

    Add("Detectar error", "Inicialización", "La rama sin asignación", $$"""
        int puntos;
        int nivel = {{n}};
        if (nivel > {{n}})
            puntos = 20;
        Console.WriteLine(puntos);
        """, "int puntos = 0;", ["int puntos;", "int puntos = 20;", "int puntos = nivel;"],
        "El compilador exige que puntos se asigne en todos los caminos. Inicializarlo en cero proporciona el valor pedido.",
        "¿Qué primera línea garantiza que se pueda imprimir cero si no se cumple la condición?");

    Add("Detectar error", "Condicionales", "La rama inalcanzable", $$"""
        int puntos = {{n}};
        if (puntos >= 10)
            Console.WriteLine("Regular");
        else if (puntos >= 20)
            Console.WriteLine("Experto");
        """, "Evaluar primero puntos >= 20",
        ["Cambiar >= por > en ambos límites", "Evaluar primero puntos >= 0", "Quitar else y conservar ambos if"],
        "De mayor a menor, el primer rango que coincide imprime una sola categoría.",
        "¿Qué cambio permite imprimir solo Experto con 20 o más y solo Regular entre 10 y 19?");

    Add("Detectar error", "Ciclos", "El límite que falta", $$"""
        int inicial = {{n}};
        int limite = inicial + 4;
        int total = 0;
        for (int i = inicial; i < limite; i++)
            total += i;
        Console.WriteLine(total);
        """, "i <= limite", ["i < limite - 1", "i <= limite + 1", "i == limite"],
        "La comparación <= incluye el último valor. El incremento de uno mantiene el recorrido sin saltos.",
        "¿Qué condición suma todos los enteros desde inicial hasta limite, incluidos ambos?");

    Add("Completar código", "Ciclos", "Validar ambos límites", $$"""
        int nivel = {{n}};
        while (/* condición */)
        {
            nivel = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine("Nivel válido");
        """, "nivel < 20 || nivel > 50", ["nivel < 20 && nivel > 50", "nivel >= 20 && nivel <= 50", "nivel <= 20 || nivel >= 50"],
        "Para repetir la lectura basta con incumplir cualquiera de los dos límites. Se aceptan 20 y 50.",
        "¿Qué condición hace que se repita la lectura mientras el nivel esté fuera del intervalo de 20 a 50 inclusive?");

    Add("Completar código", "Aritmética", "Agrupar y redondear hacia arriba", $$"""
        int piezas = {{n}};
        int capacidad = 7;
        int cajas = /* expresión */;
        Console.WriteLine(cajas);
        """, "(piezas + capacidad - 1) / capacidad",
        ["piezas / capacidad", "piezas / capacidad + 1", "(piezas + capacidad) / capacidad"],
        "Sumar capacidad menos uno antes de dividir añade una caja solo si hay piezas sobrantes.",
        "¿Qué expresión calcula la cantidad mínima de cajas para cualquier cantidad positiva, incluso si la división es exacta?");

    Add("Detectar error", "Conversiones", "Promedio con parte decimal", $$"""
        int total = {{n * 2 + 1}};
        int cantidad = 2;
        double promedio = total / cantidad;
        Console.WriteLine(promedio);
        """, "(double)total / cantidad", ["(double)(total / cantidad)", "total / cantidad", "total / cantidad * 1.0"],
        "Convertir total antes de dividir obliga a realizar una división con punto flotante.",
        "¿Qué expresión conserva la parte decimal del promedio?");
    total = n;
    int limit = n % 4 + 4;
    for (i = limit; i > 0; i -= 2)
        total = total - i + 1;
    Output("For", "Cuenta regresiva por saltos", $$"""
        int total = {{n}};
        int limite = {{limit}};
        for (int i = limite; i > 0; i -= 2)
            total = total - i + 1;
        Console.WriteLine(total);
        """, total, "El contador baja de dos en dos. En cada vuelta se resta el contador y se suma uno.");

    total = n;
    i = 1;
    do
    {
        total += i * 2;
        i++;
    } while (i <= n % 5 + 2);
    Output("Do-while", "Señales en el túnel", $$"""
        int total = {{n}}, i = 1;
        do
        {
            total += i * 2;
            i++;
        } while (i <= {{n % 5 + 2}});
        Console.WriteLine(total);
        """, total,
        "Se suma dos veces el valor de i antes de aumentarlo. El último valor sumado es el límite mostrado.");

    total = n;
    i = 1;
    while (i <= 4)
    {
        if (total % 2 == 0) total /= 2;
        else total += i;
        i++;
    }
    Output("While e if", "Paridad cambiante", $$"""
        int total = {{n}}, i = 1;
        while (i <= 4)
        {
            if (total % 2 == 0) total /= 2;
            else total += i;
            i++;
        }
        Console.WriteLine(total);
        """, total, "La paridad se vuelve a comprobar con el total actualizado en cada vuelta.");

    total = n;
    int weight = 1;
    for (i = 1; i <= 3; i++)
    {
        weight += i;
        total += weight * i;
    }
    Output("For con acumuladores", "Pesos acumulados", $$"""
        int total = {{n}}, peso = 1;
        for (int i = 1; i <= 3; i++)
        {
            peso += i;
            total += peso * i;
        }
        Console.WriteLine(total);
        """, total, "peso queda en 2, 4 y 7. Los aportes al total son 2, 8 y 21.");

    Add("Detectar error", "While", "El contador retrocede", $$"""
        int i = 1;
        int limite = {{n}};
        while (i <= limite)
        {
            Console.WriteLine(i);
            i--;
        }
        """, "i++;", ["i -= 2;", "i += 2;", "i = limite + 1;"],
        "Sumar uno permite imprimir todos los enteros hasta el límite y salir en la siguiente vuelta.",
        "¿Qué instrucción reemplaza i-- para imprimir todos los enteros de 1 a limite y terminar?");

    Add("Completar código", "Do-while", "Cuando vuelve la alerta", $$"""
        int energia = {{n}};
        do
        {
            energia -= 3;
        } while (/* condición */);
        Console.WriteLine(energia);
        """, "energia > 10", ["energia < 10", "energia >= 10", "energia == 10"],
        "Hay que salir en cuanto la energía sea 10 o menos. La condición de repetición debe ser estricta.",
        "¿Qué condición hace que el ciclo se detenga en cuanto la energía sea 10 o menos?");

    Add("Detectar error", "Switch", "El caso que sigue de largo", $$"""
        int opcion = {{n}} % 3;
        int puntos = 0;
        switch (opcion)
        {
            case 0:
                puntos = 2;
            case 1:
                puntos = 4;
                break;
            default:
                puntos = 8;
                break;
        }
        Console.WriteLine(puntos);
        """, "Agregar break; al final del case 0", ["Quitar el break; de case 1", "Cambiar puntos = 2 por puntos += 2", "Mover default antes de case 0"],
        "C# exige una salida explícita de un caso con instrucciones. break termina el switch sin ejecutar otro caso.",
        "¿Cómo haces que el programa compile y conserve el puntaje asignado a cada opción?");

    Add("Completar código", "While e if", "Acumulador de pares", $$"""
        int total = {{n}}, i = 1;
        while (i <= 8)
        {
            // Falta la condición del if
            if (/* condición */)
                total += i;
            i++;
        }
        Console.WriteLine(total);
        """, "i % 2 == 0", ["i % 2 == 1", "i / 2 == 0", "total % 2 == 0"],
        "Un número es par si el residuo al dividirlo entre dos es cero. Se prueba i en cada vuelta.",
        "¿Qué condición agrega al total solo los pares de 1 a 8?");

}

if (bank.Count != 6144) throw new InvalidOperationException("Tamaño del banco incorrecto.");
var json = JsonSerializer.Serialize(bank, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
File.WriteAllText(args[0], "// Generado por GenerarRetos.cs\n globalThis.questionBank = " + json + ";\n");
Console.WriteLine($"{bank.Count} retos únicos y cuatro opciones distintas por reto.");

void Output(string topic, string title, string code, int answer, string explain)
{
    string Text(int number) => number.ToString(CultureInfo.InvariantCulture);
    Add("Salida", topic, title, code, Text(answer), [Text(answer - 3), Text(answer + 2), Text(answer + 5)], explain,
        "¿Qué imprime la última instrucción?");
}

void Add(string type, string topic, string title, string code, string answer, string[] wrong, string explain, string prompt)
{
    string[] choices = [answer, ..wrong];
    if (choices.Distinct().Count() != 4 || !programs.Add(code))
        throw new InvalidOperationException($"Reto duplicado o ambiguo: {title}");
    bank.Add(new Retos(type, topic, title, code, answer, choices, explain, prompt, bank.Count));
}

record Retos(string Type, string Topic, string Title, string Code, string Answer, string[] Choices,
    string Explanation, string Prompt, int Id);



