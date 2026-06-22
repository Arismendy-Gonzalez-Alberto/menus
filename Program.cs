using System;

namespace EjerciciosConsola
{
    class Program
    {
        static void Main(string[] args)
        {
            bool salir = false;
            do
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Categoría A - Condicionales");
                Console.WriteLine("2. Categoría B - Cálculos matemáticos");
                Console.WriteLine("3. Categoría C - Bucles y repeticiones");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": MenuCondicionales(); break;
                    case "2": MenuMatematicas(); break;
                    case "3": MenuBucles(); break;
                    case "4": salir = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            } while (!salir);
        }

        // ========================== SUBMENÚS ==========================

        static void MenuCondicionales()
        {
            bool volver = false;
            do
            {
                Console.Clear();
                Console.WriteLine("=== CATEGORÍA A - CONDICIONALES ===");
                Console.WriteLine(" 1. Salario con horas extras");
                Console.WriteLine(" 2. Descuento por sueldo");
                Console.WriteLine(" 3. Descuento por monto");
                Console.WriteLine(" 4. Segundos a minutos");
                Console.WriteLine(" 5. Conversión minutos a días, horas, minutos");
                Console.WriteLine(" 6. Salario simple");
                Console.WriteLine(" 7. Factura con IVA");
                Console.WriteLine(" 8. Primera vocal leída");
                Console.WriteLine(" 9. Determinar parte fraccionaria");
                Console.WriteLine("10. Ecuación cuadrática");
                Console.WriteLine("11. Promedio de dos notas");
                Console.WriteLine("12. Claves de fiesta");
                Console.WriteLine(" 0. Volver al menú principal");
                Console.Write("Seleccione: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": Ejercicio01(); break;
                    case "2": Ejercicio02(); break;
                    case "3": Ejercicio03(); break;
                    case "4": Ejercicio04(); break;
                    case "5": Ejercicio05(); break;
                    case "6": Ejercicio08(); break;
                    case "7": Ejercicio11(); break;
                    case "8": Ejercicio18(); break;
                    case "9": Ejercicio19(); break;
                    case "10": Ejercicio20(); break;
                    case "11": Ejercicio30(); break;
                    case "12": Ejercicio32(); break;
                    case "0": volver = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            } while (!volver);
        }

        static void MenuMatematicas()
        {
            bool volver = false;
            do
            {
                Console.Clear();
                Console.WriteLine("=== CATEGORÍA B - CÁLCULOS MATEMÁTICOS ===");
                Console.WriteLine("13. Factorial");
                Console.WriteLine("14. Media de 100 números");
                Console.WriteLine("15. Suma y producto de pares (20‑400)");
                Console.WriteLine("16. Área de triángulo (Herón)");
                Console.WriteLine("17. Hipotenusa");
                Console.WriteLine("18. Longitud, área y volumen");
                Console.WriteLine("19. Suma de serie desde 8 hasta N");
                Console.WriteLine(" 0. Volver al menú principal");
                Console.Write("Seleccione: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "13": Ejercicio13(); break;
                    case "14": Ejercicio14(); break;
                    case "15": Ejercicio15(); break;
                    case "16": Ejercicio24(); break;
                    case "17": Ejercicio25(); break;
                    case "18": Ejercicio26(); break;
                    case "19": Ejercicio28(); break;
                    case "0": volver = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            } while (!volver);
        }

        static void MenuBucles()
        {
            bool volver = false;
            do
            {
                Console.Clear();
                Console.WriteLine("=== CATEGORÍA C - BUCLES Y REPETICIONES ===");
                Console.WriteLine("20. Suma de los N primeros números naturales");
                Console.WriteLine("21. Suma de salarios de varios trabajadores");
                Console.WriteLine("22. Notas (aprobados/desaprobados)");
                Console.WriteLine("23. Suma de dígitos");
                Console.WriteLine("24. Contar pares, impares, positivos, negativos");
                Console.WriteLine("25. Operaciones básicas (10 procesos)");
                Console.WriteLine("26. Cubo y raíz cuadrada (hasta 0)");
                Console.WriteLine("27. Operaciones básicas hasta cero");
                Console.WriteLine("28. Consumos de restaurant (130)");
                Console.WriteLine("29. Egresos de caja");
                Console.WriteLine("30. Clasificar deportes (400 personas)");
                Console.WriteLine(" 0. Volver al menú principal");
                Console.Write("Seleccione: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "20": Ejercicio06(); break;
                    case "21": Ejercicio07(); break;
                    case "22": Ejercicio09(); break;
                    case "23": Ejercicio10(); break;
                    case "24": Ejercicio12(); break;
                    case "25": Ejercicio21(); break;
                    case "26": Ejercicio22(); break;
                    case "27": Ejercicio23(); break;
                    case "28": Ejercicio27(); break;
                    case "29": Ejercicio29(); break;
                    case "30": Ejercicio31(); break;
                    case "0": volver = true; break;
                    default:
                        Console.WriteLine("Opción no válida. Presione una tecla...");
                        Console.ReadKey();
                        break;
                }
            } while (!volver);
        }

        // ========================== EJERCICIOS ==========================

        // ---- Ejercicio 01: Salario con horas extras ----
        static void Ejercicio01()
        {
            Console.Clear();
            Console.WriteLine("--- Salario con horas extras ---");
            double tarifa, horastrabajadas, horasextra, salario, tarifaextra;
            Console.Write("Ingrese horas trabajadas: ");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.Write("Ingrese tarifa: ");
            tarifa = double.Parse(Console.ReadLine());
            if (horastrabajadas <= 40 && horastrabajadas >= 0)
            {
                salario = horastrabajadas * tarifa;
                Console.WriteLine("El salario es: " + salario);
            }
            else if (horastrabajadas > 40)
            {
                horasextra = horastrabajadas - 40;
                tarifaextra = tarifa + 0.5 * tarifa;
                salario = horasextra * tarifaextra + 40 * tarifa;
                Console.WriteLine("El salario es: " + salario);
            }
            else
                Console.WriteLine("Las horas trabajadas no pueden ser negativas");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 02: Descuento por sueldo ----
        static void Ejercicio02()
        {
            Console.Clear();
            Console.WriteLine("--- Descuento por sueldo ---");
            double sueldo, sueldoneto, descuento;
            Console.Write("Ingrese el sueldo: ");
            sueldo = double.Parse(Console.ReadLine());
            if (sueldo <= 1000 && sueldo >= 0)
            {
                descuento = sueldo * 0.1;
                sueldoneto = sueldo - descuento;
                Console.WriteLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
            }
            else if (sueldo <= 2000 && sueldo >= 0)
            {
                descuento = (sueldo - 1000) * 0.05 + (1000 * 0.1);
                sueldoneto = sueldo - descuento;
                Console.WriteLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
            }
            else if (sueldo > 2000)
            {
                descuento = (sueldo - 2000) * 0.03 + (1000 * 0.05) + (1000 * 0.10);
                sueldoneto = sueldo - descuento;
                Console.WriteLine($"El descuento es: {descuento} y el sueldo neto es: {sueldoneto}");
            }
            else
                Console.WriteLine("Error: el sueldo no puede ser negativo");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 03: Descuento por monto (completado) ----
        static void Ejercicio03()
        {
            Console.Clear();
            Console.WriteLine("--- Descuento por monto ---");
            double monto, descuento;
            Console.Write("Ingrese el monto: ");
            monto = double.Parse(Console.ReadLine());
            if (monto > 100)
            {
                descuento = monto * 0.10;
                Console.WriteLine($"El monto {monto} tiene un descuento del 10% → {descuento}");
            }
            else if (monto > 0 && monto <= 100)
            {
                descuento = monto * 0.02;
                Console.WriteLine($"El monto {monto} tiene un descuento del 2% → {descuento}");
            }
            else
                Console.WriteLine("Error: el monto no puede ser negativo");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 04: Segundos a minutos ----
        static void Ejercicio04()
        {
            Console.Clear();
            Console.WriteLine("--- Segundos a minutos ---");
            int tiemposegundos, minutos, segundosrestantes;
            Console.Write("Ingrese el tiempo en segundos: ");
            tiemposegundos = int.Parse(Console.ReadLine());
            if (tiemposegundos < 60 && tiemposegundos > 0)
            {
                segundosrestantes = 60 - tiemposegundos;
                Console.WriteLine($"Le falta {segundosrestantes} segundos para convertirse en minuto");
            }
            else if (tiemposegundos >= 60)
            {
                minutos = (tiemposegundos - (tiemposegundos % 60)) / 60;
                segundosrestantes = tiemposegundos % 60;
                Console.WriteLine($"Equivale a {minutos} minutos y le faltan {segundosrestantes} segundos para el siguiente minuto");
            }
            else
                Console.WriteLine("La cantidad de segundos debe ser un número positivo");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 05: Conversión minutos a días, horas, minutos ----
        static void Ejercicio05()
        {
            Console.Clear();
            Console.WriteLine("--- Conversión de minutos a días, horas y minutos ---");
            int tiempoMinutos, dias, horas, minutos;
            Console.Write("Ingrese un tiempo en minutos: ");
            tiempoMinutos = int.Parse(Console.ReadLine());
            if (tiempoMinutos >= 0)
            {
                dias = tiempoMinutos / 1440;
                int resto = tiempoMinutos % 1440;
                horas = resto / 60;
                minutos = resto % 60;
                Console.WriteLine($"Equivale a {dias} días con {horas} horas y {minutos} minutos");
            }
            else
                Console.WriteLine("El tiempo no puede ser negativo");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 06: Suma de los N primeros números naturales ----
        static void Ejercicio06()
        {
            Console.Clear();
            Console.WriteLine("--- Suma de los N primeros números naturales ---");
            int n, suma = 0;
            Console.Write("Ingrese el número N: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 1; i <= n; i++)
            {
                suma += i;
                Console.WriteLine($"n{i}: {i}");
            }
            Console.WriteLine($"\nLa suma de la serie es: {suma}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 07: Suma de salarios de varios trabajadores ----
        static void Ejercicio07()
        {
            Console.Clear();
            Console.WriteLine("--- Suma de salarios de varios trabajadores ---");
            int cantidad;
            double horas, tarifa, salario, sumaSalarios = 0;
            Console.Write("Ingrese la cantidad de trabajadores: ");
            cantidad = int.Parse(Console.ReadLine());
            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine($"\nTrabajador {i}:");
                Console.Write("Horas trabajadas: ");
                horas = double.Parse(Console.ReadLine());
                Console.Write("Tarifa: ");
                tarifa = double.Parse(Console.ReadLine());
                salario = horas * tarifa;
                sumaSalarios += salario;
            }
            Console.WriteLine($"\nLa suma de los salarios es: {sumaSalarios}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 08: Salario simple ----
        static void Ejercicio08()
        {
            Console.Clear();
            Console.WriteLine("--- Salario simple ---");
            double horastrabajadas, tarifa, salario;
            Console.Write("Ingrese horas trabajadas: ");
            horastrabajadas = double.Parse(Console.ReadLine());
            Console.Write("Ingrese tarifa: ");
            tarifa = double.Parse(Console.ReadLine());
            salario = horastrabajadas * tarifa;
            Console.WriteLine($"El salario del trabajador es: {salario}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 09: Notas (aprobados/desaprobados) ----
        static void Ejercicio09()
        {
            Console.Clear();
            Console.WriteLine("--- Notas (aprobados/desaprobados) ---");
            double nota, acumuladas = 0, acumuladasApro = 0, acumuladasDesapro = 0;
            int ca = 0, cd = 0;
            string resp;
            do
            {
                Console.Write("Introduzca la nota: ");
                nota = double.Parse(Console.ReadLine());
                Console.Write("¿Desea ingresar otra nota? (si/no): ");
                resp = Console.ReadLine().ToLower();
                if (nota <= 10.5 && nota >= 0)
                {
                    cd++;
                    acumuladasDesapro += nota;
                }
                else if (nota > 10.5 && nota < 20)
                {
                    ca++;
                    acumuladasApro += nota;
                }
                acumuladas += nota;
            } while (resp == "si");

            double promedioAprobadas = (ca > 0) ? Math.Round(acumuladasApro / ca, 1) : 0;
            double promedioDesaprobadas = (cd > 0) ? Math.Round(acumuladasDesapro / cd, 1) : 0;
            double promedio = Math.Round(acumuladas / (ca + cd), 1);

            Console.WriteLine($"\nCantidad de notas desaprobadas: {cd}");
            Console.WriteLine($"Cantidad de notas aprobadas: {ca}");
            Console.WriteLine($"Promedio de aprobadas: {promedioAprobadas}");
            Console.WriteLine($"Promedio de desaprobadas: {promedioDesaprobadas}");
            Console.WriteLine($"Promedio final: {promedio}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 10: Suma de dígitos ----
        static void Ejercicio10()
        {
            Console.Clear();
            Console.WriteLine("--- Suma de dígitos ---");
            int numero, suma = 0, residuo;
            Console.Write("Ingrese un número: ");
            numero = int.Parse(Console.ReadLine());
            int temp = numero;
            do
            {
                residuo = temp % 10;
                suma += residuo;
                temp = (temp - residuo) / 10;
            } while (temp != 0);
            Console.WriteLine($"La suma de los dígitos es: {suma}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 11: Factura con IVA ----
        static void Ejercicio11()
        {
            Console.Clear();
            Console.WriteLine("--- Factura con IVA ---");
            double precio, numeroArticulos, precioventa, descuento, preciobruto, iva, totalpagar;
            Console.Write("Ingrese el precio: ");
            precio = double.Parse(Console.ReadLine());
            Console.Write("Ingrese número de artículos: ");
            numeroArticulos = double.Parse(Console.ReadLine());
            precioventa = precio * numeroArticulos;
            iva = Math.Round(precioventa * 0.15, 2);
            preciobruto = precioventa + iva;
            if (preciobruto >= 50)
                descuento = Math.Round((preciobruto * 5) / 100, 2);
            else
                descuento = 0;
            totalpagar = preciobruto - descuento;
            Console.WriteLine("\n--- Datos de la factura ---");
            Console.WriteLine($"Precio de venta: {precioventa}");
            Console.WriteLine($"IVA: {iva}");
            Console.WriteLine($"Precio bruto: {preciobruto}");
            Console.WriteLine($"Descuento: {descuento}");
            Console.WriteLine($"Total a pagar: {totalpagar}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 12: Contar pares, impares, positivos, negativos ----
        static void Ejercicio12()
        {
            Console.Clear();
            Console.WriteLine("--- Contar pares, impares, positivos, negativos ---");
            int x, numero, positivos = 0, negativos = 0, pares = 0, impares = 0;
            for (x = 1; x <= 50; x++)
            {
                Console.Write($"Ingrese {x}º número: ");
                numero = int.Parse(Console.ReadLine());
                if (numero % 2 == 0)
                    pares++;
                else
                    impares++;
                if (numero > 0)
                    positivos++;
                else
                    negativos++;
            }
            Console.WriteLine($"\nCantidad de pares: {pares}");
            Console.WriteLine($"Cantidad de impares: {impares}");
            Console.WriteLine($"Cantidad de negativos: {negativos}");
            Console.WriteLine($"Cantidad de positivos: {positivos}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 13: Factorial ----
        static void Ejercicio13()
        {
            Console.Clear();
            Console.WriteLine("--- Factorial de un número ---");
            int n;
            long factorial = 1;
            Console.Write("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());
            for (int i = 2; i <= n; i++)
                factorial *= i;
            Console.WriteLine($"Factorial: {n}! = {factorial}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 14: Media de 100 números ----
        static void Ejercicio14()
        {
            Console.Clear();
            Console.WriteLine("--- Media de 100 números ---");
            double suma = 0, numero;
            for (int x = 1; x <= 100; x++)
            {
                Console.Write($"Ingrese {x}º número: ");
                numero = double.Parse(Console.ReadLine());
                suma += numero;
            }
            double media = Math.Round(suma / 100, 2);
            Console.WriteLine($"La media de los 100 números es: {media}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 15: Suma y producto de pares (20-400) ----
        static void Ejercicio15()
        {
            Console.Clear();
            Console.WriteLine("--- Suma y producto de pares (20 a 400) ---");
            int suma = 0, producto = 1;
            for (int x = 20; x <= 400; x += 2)
            {
                suma += x;
                producto *= x;
            }
            Console.WriteLine("Rango: números pares del 20 al 400");
            Console.WriteLine($"La suma es: {suma}");
            Console.WriteLine($"El producto es: {producto}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 18: Primera vocal leída ----
        static void Ejercicio18()
        {
            Console.Clear();
            Console.WriteLine("--- Primera vocal leída ---");
            string caracter;
            int x = 1;
            do
            {
                Console.Write("Ingrese un carácter: ");
                caracter = Console.ReadLine();
                if (caracter.Equals("a") || caracter.Equals("e") || caracter.Equals("i") ||
                    caracter.Equals("o") || caracter.Equals("u"))
                    x = 0;
            } while (x == 1);
            Console.WriteLine($"La primera vocal ingresada fue: {caracter}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 19: Determinar parte fraccionaria ----
        static void Ejercicio19()
        {
            Console.Clear();
            Console.WriteLine("--- Determinar parte fraccionaria ---");
            double numero, pf;
            Console.Write("Ingrese un número: ");
            numero = double.Parse(Console.ReadLine());
            pf = Math.Truncate(numero);
            if (numero == pf)
                Console.WriteLine("No tiene parte fraccionaria");
            else
                Console.WriteLine("Tiene parte fraccionaria");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 20: Ecuación cuadrática ----
        static void Ejercicio20()
        {
            Console.Clear();
            Console.WriteLine("--- Ecuación cuadrática ---");
            double coefA, coefB, coefC, disc, s1, s2, s3, raiz1, raiz2, raizimal, raizima2;
            Console.WriteLine("Dada la ecuación aX² + bx + c = 0, ingrese los coeficientes:");
            Console.Write("a: ");
            coefA = double.Parse(Console.ReadLine());
            Console.Write("b: ");
            coefB = double.Parse(Console.ReadLine());
            Console.Write("c: ");
            coefC = double.Parse(Console.ReadLine());
            disc = Math.Pow(coefB, 2) - 4 * coefA * coefC;
            if (coefA == 0)
                Console.WriteLine("Esta no es una ecuación cuadrática (a debe ser diferente de 0)");
            else if (disc > 0)
            {
                s1 = Math.Round((-coefB + Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                s2 = Math.Round((-coefB - Math.Pow(disc, 0.5)) / (2 * coefA), 2);
                Console.WriteLine($"Discriminante positivo. Soluciones: x1 = {s1}, x2 = {s2}");
            }
            else if (disc == 0)
            {
                s3 = Math.Round(-coefB / (2 * coefA), 2);
                Console.WriteLine($"Discriminante cero. Solución única: x = {s3}");
            }
            else
            {
                raiz1 = Math.Round(-coefB / (2 * coefA), 3);
                raizimal = Math.Round(Math.Sqrt(-disc) / (2 * coefA), 4);
                raiz2 = raiz1;
                raizima2 = -raizimal;
                Console.WriteLine($"Discriminante negativo. Raíces imaginarias: x1 = {raiz1} + i({raizimal}), x2 = {raiz2} + i({raizima2})");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 21: Operaciones básicas (10 procesos) ----
        static void Ejercicio21()
        {
            Console.Clear();
            Console.WriteLine("--- Operaciones básicas (10 procesos) ---");
            double num1, num2;
            for (int c = 1; c <= 10; c++)
            {
                Console.WriteLine($"PROCESO N°{c}:");
                Console.Write("Ingrese primer número: ");
                num1 = double.Parse(Console.ReadLine());
                Console.Write("Ingrese segundo número: ");
                num2 = double.Parse(Console.ReadLine());
                double suma = num1 + num2;
                double resta = num1 - num2;
                double multiplicacion = num1 * num2;
                double division = Math.Round(num1 / num2, 2);
                Console.WriteLine($"Suma: {suma}");
                Console.WriteLine($"Resta: {resta}");
                Console.WriteLine($"Multiplicación: {multiplicacion}");
                Console.WriteLine($"División: {division}");
                Console.WriteLine();
            }
            Console.WriteLine("FINAL DEL PROCESO");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 22: Cubo y raíz (hasta 0) ----
        static void Ejercicio22()
        {
            Console.Clear();
            Console.WriteLine("--- Cubo y raíz cuadrada (hasta 0) ---");
            double numero;
            int proceso = 0;
            do
            {
                proceso++;
                Console.WriteLine($"PROCESO N°{proceso}:");
                Console.Write("Ingrese un número (0 para terminar): ");
                numero = double.Parse(Console.ReadLine());
                if (numero != 0)
                {
                    double cubo = Math.Pow(numero, 3);
                    double raiz = Math.Round(Math.Sqrt(numero), 2);
                    Console.WriteLine($"Cubo: {cubo}");
                    Console.WriteLine($"Raíz cuadrada: {raiz}");
                    Console.WriteLine();
                }
            } while (numero != 0);
            Console.WriteLine("FINAL DEL PROCESO");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 23: Operaciones básicas hasta cero ----
        static void Ejercicio23()
        {
            Console.Clear();
            Console.WriteLine("--- Operaciones básicas hasta cero ---");
            double num1, num2;
            int proceso = 0;
            do
            {
                proceso++;
                Console.WriteLine($"PROCESO N°{proceso}:");
                Console.Write("Ingrese primer número (0 para terminar): ");
                num1 = double.Parse(Console.ReadLine());
                if (num1 != 0)
                {
                    Console.Write("Ingrese segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    double suma = num1 + num2;
                    double resta = num1 - num2;
                    double multiplicacion = num1 * num2;
                    double division = Math.Round(num1 / num2, 2);
                    Console.WriteLine($"Suma: {suma}");
                    Console.WriteLine($"Resta: {resta}");
                    Console.WriteLine($"Multiplicación: {multiplicacion}");
                    Console.WriteLine($"División: {division}");
                    Console.WriteLine();
                }
            } while (num1 != 0);
            Console.WriteLine("FINAL DEL PROCESO");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 24: Área de triángulo (Herón) ----
        static void Ejercicio24()
        {
            Console.Clear();
            Console.WriteLine("--- Área de triángulo (fórmula de Herón) ---");
            double ladoa, ladob, ladoc, sm, areatriangulo;
            Console.Write("Ingrese lado A: ");
            ladoa = double.Parse(Console.ReadLine());
            Console.Write("Ingrese lado B: ");
            ladob = double.Parse(Console.ReadLine());
            Console.Write("Ingrese lado C: ");
            ladoc = double.Parse(Console.ReadLine());
            sm = (ladoa + ladob + ladoc) / 2;
            areatriangulo = Math.Round(Math.Sqrt(sm * (sm - ladoa) * (sm - ladob) * (sm - ladoc)), 2);
            Console.WriteLine($"El área del triángulo es: {areatriangulo}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 25: Hipotenusa ----
        static void Ejercicio25()
        {
            Console.Clear();
            Console.WriteLine("--- Hipotenusa (Teorema de Pitágoras) ---");
            double catetoa, catetob, hipotenusa;
            Console.Write("Ingrese primer cateto: ");
            catetoa = double.Parse(Console.ReadLine());
            Console.Write("Ingrese segundo cateto: ");
            catetob = double.Parse(Console.ReadLine());
            hipotenusa = Math.Round(Math.Sqrt(Math.Pow(catetoa, 2) + Math.Pow(catetob, 2)), 2);
            Console.WriteLine($"La hipotenusa es: {hipotenusa}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 26: Longitud, área y volumen ----
        static void Ejercicio26()
        {
            Console.Clear();
            Console.WriteLine("--- Longitud, área y volumen ---");
            double pi = 3.14, radio, area, volumen, longitud;
            Console.Write("Ingrese el radio de la circunferencia: ");
            radio = double.Parse(Console.ReadLine());
            longitud = 2 * pi * radio;
            area = Math.Round(pi * Math.Pow(radio, 2), 2);
            volumen = Math.Round((4.0 / 3.0) * pi * Math.Pow(radio, 3), 2);
            Console.WriteLine($"Longitud de la circunferencia: {longitud}");
            Console.WriteLine($"Área del círculo: {area}");
            Console.WriteLine($"Volumen de la esfera: {volumen}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 27: Consumos de restaurant (130) ----
        static void Ejercicio27()
        {
            Console.Clear();
            Console.WriteLine("--- Consumos de restaurant ---");
            double consumo, descuento, total = 0;
            for (int c = 1; c <= 130; c++)
            {
                Console.Write($"Ingrese {c}° consumo: ");
                consumo = double.Parse(Console.ReadLine());
                if (consumo > 130)
                    descuento = consumo * 0.15;
                else
                    descuento = 0;
                consumo -= descuento;
                total += consumo;
            }
            Console.WriteLine($"El total de los consumos es: {total}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 28: Suma de serie desde 8 hasta N ----
        static void Ejercicio28()
        {
            Console.Clear();
            Console.WriteLine("--- Suma de serie desde 8 hasta N ---");
            int numero, suma = 0;
            Console.Write("Ingrese el número enésimo (N): ");
            numero = int.Parse(Console.ReadLine());
            if (numero < 8)
                Console.WriteLine("Error: el número ingresado es menor a 8");
            else
            {
                for (int x = 8; x <= numero; x++)
                    suma += x;
                Console.WriteLine($"La suma de la serie de rango 8 hasta {numero}, con un incremento de 1 es: {suma}");
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 29: Egresos de caja ----
        static void Ejercicio29()
        {
            Console.Clear();
            Console.WriteLine("--- Egresos de caja ---");
            double caja = 371, egreso, totalegresos = 0;
            int cont = 0;
            do
            {
                cont++;
                Console.Write($"Ingrese {cont}° egreso (-1 para terminar): ");
                egreso = double.Parse(Console.ReadLine());
                if (egreso != -1)
                    totalegresos += egreso;
            } while (egreso != -1);

            double restocaja = caja - totalegresos;
            Console.WriteLine($"\nEl total de egresos es: {totalegresos}");
            Console.WriteLine($"Lo sobrante en caja es: {restocaja}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 30: Promedio de dos notas ----
        static void Ejercicio30()
        {
            Console.Clear();
            Console.WriteLine("--- Promedio de dos notas ---");
            double nota1, nota2, promedio;
            Console.Write("Ingrese primera nota: ");
            nota1 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese segunda nota: ");
            nota2 = double.Parse(Console.ReadLine());
            promedio = (nota1 + nota2) / 2;
            if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
            {
                if (promedio >= 10.5 && promedio <= 20)
                {
                    Console.WriteLine($"Promedio: {promedio}");
                    Console.WriteLine("Aprobado");
                }
                else
                {
                    Console.WriteLine($"Promedio: {promedio}");
                    Console.WriteLine("Desaprobado");
                }
            }
            else
                Console.WriteLine("ERROR: Las notas deben estar en la escala vigesimal (0-20)");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 31: Clasificar deportes (400 personas) ----
        static void Ejercicio31()
        {
            Console.Clear();
            Console.WriteLine("--- Clasificar deportes ---");
            int vole = 0, fut = 0, aje = 0, basq = 0;
            Console.WriteLine("LOS DEPORTES A INGRESAR PUEDEN SER FUTBOL, BASQUET, VOLEY Y AJEDREZ");
            for (int c = 1; c <= 400; c++)
            {
                Console.Write($"Ingrese deporte del {c}° alumno: ");
                string deporte = Console.ReadLine().ToLower();
                if (deporte == "voley")
                    vole++;
                else if (deporte == "futbol")
                    fut++;
                else if (deporte == "basquet")
                    basq++;
                else if (deporte == "ajedrez")
                    aje++;
                else
                    Console.WriteLine("Error: deporte no válido");
            }
            Console.WriteLine($"\nCantidad de voley: {vole}");
            Console.WriteLine($"Cantidad de futbol: {fut}");
            Console.WriteLine($"Cantidad de basquet: {basq}");
            Console.WriteLine($"Cantidad de ajedrez: {aje}");
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }

        // ---- Ejercicio 32: Claves de fiesta ----
        static void Ejercicio32()
        {
            Console.Clear();
            Console.WriteLine("--- Claves de fiesta ---");
            string c1, c2, c3, c4, c5;
            Console.Write("Ingrese primera clave: ");
            c1 = Console.ReadLine();
            if (c1 != "tienes")
                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
            else
            {
                Console.Write("Ingrese segunda clave: ");
                c2 = Console.ReadLine();
                if (c2 != "que ser")
                    Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                else
                {
                    Console.Write("Ingrese tercera clave: ");
                    c3 = Console.ReadLine();
                    if (c3 != "invitado")
                        Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                    else
                    {
                        Console.Write("Ingrese cuarta clave: ");
                        c4 = Console.ReadLine();
                        if (c4 != "para")
                            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                        else
                        {
                            Console.Write("Ingrese quinta clave: ");
                            c5 = Console.ReadLine();
                            if (c5 != "ingresar")
                                Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
                            else
                                Console.WriteLine("\nBIENVENIDO A LA FIESTA");
                        }
                    }
                }
            }
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}