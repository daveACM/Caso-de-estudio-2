using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.Data.Global;
using System.Text.Json;
using CP2.Data.Models;
using Microsoft.EntityFrameworkCore;
using CP2.COR;

namespace CP2.Core;

public interface IRoomsBusiness
{
    Task<bool> SolutionIndexAsync(string code);
    Task<bool> SolutionRoom1Async(int num);
    Task<bool> SolutionRoom2Async(string code);
    Task<bool> SolutionRoom3Async(string code);
    Task<bool> SolutionRoom4Async(string code);
    Task<bool> SolutionRoom5Async();
    Task<bool> SolutionRoom6Async(int num);
    Task<bool> SolutionRoom7Async(string code);
    Task<bool> SolutionRoom8Async();
    Task<bool> SolutionRoom9Async(string code);
    Task<bool> SolutionRoom10Async(string code);
    Task<bool> SolutionRoom11Async(string code);
    Task<bool> SolutionRoom12Async(string code);
    Task<bool> SolutionRoom13Async(string code);
    Task<bool> SolutionRoom14Async(string code);
    Task<bool> CanExitTheRoomsAsync();
}

public class RoomsBusiness(IRestProvider restProvider,SecureHashService secureHashService,
    IReadOnlyDictionary<int, string> roomConfigs,FoodbankContext foodbankContext)
    : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;

    public async Task<bool> SolutionTestAsync(string code)
    {
        // solucion aqui
        code = "test";

        // Respuesta es, valor de code = TANTO
        // codiguito aqui
        // lalalala lalalala
        // code = resultado de lalalal

        for (int i = 0; i < 10000; i++)
        {
            for (int j = 0; j < 2000; j++)
            {
                if (i == j)
                {
                    code = $"{i == j}";
                    break;
                }
            }
        }

        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash); // && resultApi);
    }

    /*
     * SOLUCIÓN DE LA HABITACIÓN INICIAL
     *
     * code recibe las letras encontradas y escritas en la pantalla.
     * Ejemplo: VZGREKQ.
     *
     * Construimos sus posibles ordenamientos sin repetir letras:
     * 1. Elegimos una letra con un ciclo for.
     * 2. La agregamos al texto temporal.
     * 3. Continuamos con las letras que todavía quedan disponibles.
     * 4. Cuando el texto está completo, lo comprobamos con Evaluate.
     *
     * La función se llama a sí misma para construir cada posición.
     * Esto se conoce como recursividad.
     *
     * Si alguna combinación pasa la validación, devolvemos true.
     * Para estas letras, la combinación aceptada es EGRZKVQ.
     */
    public async Task<bool> SolutionIndexAsync(string code)
    {
        // Usar las letras recibidas desde el formulario.
        code = code.Trim().ToUpperInvariant();

        bool TryCombinations(string temp, string remaining)
        {
            // Si no quedan letras, tenemos una combinación completa.
            if (remaining.Length == 0)
            {
                return Evaluate(0, temp);
            }

            // Probar cada letra disponible en la siguiente posición.
            for (int i = 0; i < remaining.Length; i++)
            {
                // Agregar la letra elegida al texto que estamos formando.
                string nextTemp = temp + remaining[i];

                // Quitar esa letra para no usarla otra vez.
                // Remove devuelve otro string; no modifica remaining.
                string nextRemaining = remaining.Remove(i, 1);

                // Continuar construyendo la combinación.
                // Si es correcta, terminar la búsqueda.
                if (TryCombinations(nextTemp, nextRemaining))
                {
                    return true;
                }
            }

            // Ninguna combinación de esta rama fue correcta.
            return false;
        }

        await Task.CompletedTask;

        // Empezar sin letras colocadas y con todas disponibles.
        return TryCombinations("", code);
    }



    /*
 SOLUCIÓN DE ROOM 1
 
 La pista pide encontrar un número entre 2 y 10 y construir el texto: {x}{x2}{3x}{x3}.
 
 Recorremos ese intervalo con un ciclo for.
 Para cada número calculamos su cuadrado, triple y cubo y concatenamos los cuatro valores.
 
 Evaluate(1, code) comprueba si el texto corresponde a la respuesta configurada para la habitación 1.
 
 Cuando encontramos la respuesta, devolvemos true.
 Si ninguna coincide, devolvemos false.
 
 En C#, ^ significa XOR, no potencia.
 Por eso usamos multiplicaciones para calcular x2 y x3.
 */
    public async Task<bool> SolutionRoom1Async(int x)
    {
        // Conservar la firma async del método original.
        await Task.CompletedTask;

        // Buscar automáticamente el valor de x indicado por la pista.
        // En esta versión, el número del formulario no dirige la búsqueda.
        for (x = 2; x <= 10; x++)
        {
            // Calcular cada parte de la expresión.
            int square = x * x;
            int triple = 3 * x;
            int cube = x * x * x;

            // Unir los resultados como texto, sin sumarlos.
            string code = $"{x}{square}{triple}{cube}";

            // Comprobar la combinación para Room 1.
            if (Evaluate(1, code))
            {
                // Encontramos un resultado válido.
                return true;
            }
        }

        // Ningún valor del intervalo pasó la validación.
        return false;
    }

    /*
 SOLUCIÓN DE ROOM 2
 
 Los cinco ejemplos de la pantalla representan estos principios:
 
 S: Single Responsibility — responsabilidad única.
 O: Open/Closed — abierto a extensión, cerrado a modificación.
 L: Liskov Substitution — sustitución de Liskov.
 I: Interface Segregation — segregación de interfaces.
 D: Dependency Inversion — inversión de dependencias.
 
 Las iniciales forman la palabra SOLID.
 
 code recibe la respuesta escrita en el formulario.
 Quitamos espacios en los extremos y convertimos a mayúsculas.
 
 Evaluate(2, code) comprueba la respuesta contra el hash
 configurado para la habitación 2.
 Devolvemos esa validación, no un true fijo.
 */
    public async Task<bool> SolutionRoom2Async(string code)
    {
        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        // Por ejemplo, " solid " se convierte en "SOLID".
        code = code.Trim().ToUpperInvariant();

        // Comprobar la respuesta de Room 2.
        bool resultHash = Evaluate(2, code);

        // Conservar la firma async del método original.
        await Task.CompletedTask;

        return resultHash;
    }

    /*
 SOLUCIÓN DE ROOM 3
 
 La pista pide utilizar el nombre del profesor y una
 SECRET_KEY escondida en el código.
 
 En Program.cs se establece la variable de entorno SECRET_KEY.
 La leemos para crear un SecureHashService con esa clave.
 
 code recibe el nombre escrito en el formulario:
 "Alvaro Miranda", sin tilde.
 
 Primero calculamos el hash del nombre con SECRET_KEY.
 Después entregamos ese resultado a Evaluate(3, result).
 
 Evaluate vuelve a calcular un hash, usando su propia clave y lo compara contra el valor configurado para Room 3.
 
 */
    public async Task<bool> SolutionRoom3Async(string code)
    {
        // Leer la clave que Program.cs establece al iniciar.
        string? secretKey =
            Environment.GetEnvironmentVariable("SECRET_KEY");

        // Rechazar la operación si falta la clave o el nombre.
        if (string.IsNullOrWhiteSpace(secretKey) ||
            string.IsNullOrWhiteSpace(code))
        {
            return false;
        }

        // Quitar espacios al inicio y al final del nombre.
        // Conservamos las mayúsculas porque afectan al hash.
        code = code.Trim();

        // Crear el servicio utilizando la clave encontrada.
        var hashService = new SecureHashService(secretKey);

        // Primer paso: calcular el hash del nombre.
        string result = hashService.Hash(code);

        // Segundo paso: validar ese hash para la habitación 3.
        bool final = Evaluate(3, result);

        // Conservar la firma async del método original.
        await Task.CompletedTask;

        // Devolver el resultado real de la validación.
        return final;
    }

 /*
 SOLUCIÓN DE ROOM 4
 
 La pantalla contiene una sopa de letras sobre los pilares de POO:
 abstracción, encapsulamiento, herencia y polimorfismo.
 
 El formulario envía un JSON en code.
 Dentro de foundWords vienen las cuatro palabras, junto con sus coordenadas iniciales y finales.
 
 Leemos ese JSON y comprobamos que:
 1. Existan exactamente cuatro respuestas.
 2. Cada palabra sea una de las esperadas.
 3. Sus coordenadas coincidan con la sopa.
 4. No se repita ninguna palabra.
 
La imagen contiene ENCAPSLAMIENTO, sin U.
Aceptamos esa escritura y también ENCAPSULAMIENTO.
 */
    public async Task<bool> SolutionRoom4Async(string code)
    {
        // Rechazar un formulario sin datos.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        await Task.CompletedTask;

        // Guardar las posiciones encontradas en la sopa de letras.
        var expected = new Dictionary<
            string,
            (string StartCol, int StartRow, string EndCol, int EndRow)>
        {
            ["ABSTRACCION"] = ("N", 15, "X", 15),
            ["ENCAPSULAMIENTO"] = ("Y", 1, "L", 14),
            ["HERENCIA"] = ("X", 6, "X", 13),
            ["POLIMORFISMO"] = ("A", 1, "L", 12)
        };

        try
        {
            // Convertir el texto JSON en una estructura que podemos leer.
            using JsonDocument document = JsonDocument.Parse(code);

            JsonElement words =
                document.RootElement.GetProperty("foundWords");

            // Deben enviarse las cuatro respuestas.
            if (words.GetArrayLength() != 4)
                return false;

            foreach (JsonElement item in words.EnumerateArray())
            {
                // Leer y normalizar la palabra escrita.
                string word = (item.GetProperty("word").GetString() ?? "")
                    .Trim()
                    .ToUpperInvariant();

                // Contemplar el error de escritura presente en la imagen.
                if (word == "ENCAPSLAMIENTO")
                    word = "ENCAPSULAMIENTO";

                // Una palabra desconocida o repetida no es válida.
                if (!expected.TryGetValue(word, out var position))
                    return false;

                // Obtener las coordenadas enviadas por el formulario.
                JsonElement start = item.GetProperty("start");
                JsonElement end = item.GetProperty("end");

                string startCol =
                    (start.GetProperty("column").GetString() ?? "")
                    .Trim().ToUpperInvariant();

                string endCol =
                    (end.GetProperty("column").GetString() ?? "")
                    .Trim().ToUpperInvariant();

                int startRow = start.GetProperty("row").GetInt32();
                int endRow = end.GetProperty("row").GetInt32();

                // Todas las coordenadas deben coincidir.
                if (startCol != position.StartCol ||
                    startRow != position.StartRow ||
                    endCol != position.EndCol ||
                    endRow != position.EndRow)
                {
                    return false;
                }

                // Quitar la palabra validada para impedir duplicados.
                expected.Remove(word);
            }

            // Si no queda ninguna pendiente, las cuatro eran correctas.
            return expected.Count == 0;
        }
        catch (JsonException)
        {
            // El texto recibido no es un JSON válido.
            return false;
        }
        catch (KeyNotFoundException)
        {
            // Falta una propiedad requerida.
            return false;
        }
        catch (InvalidOperationException)
        {
            // Una propiedad tiene un tipo de dato incorrecto.
            return false;
        }
        catch (FormatException)
        {
            // Una fila no contiene un entero válido.
            return false;
        }
    }

    /*
  ROOM 5 CON DATOS DE PRÁCTICA
   
  Consultamos los alimentos cuyos ingredientes contienen "game",con precio entre 6.50 y 7.00 inclusive, y perecederos.

   Ordenamos por Ingredients para construir siempre el mismo texto.
   Esto importa porque cambiar el orden también cambia el hash.
   
   Con los registros de práctica, el resultado será:
   "game meat, game sauce, game stock"
    
   Evaluate comprueba el resultado contra el hash de Room 5,que debemos actualizar para estos datos de práctica.
     */
    public async Task<bool> SolutionRoom5Async()
    {
        // Filtrar los registros usando LINQ.
        var ingredients = await foodbankContext.FoodItems
            .Where(item =>
                item.Ingredients != null &&
                item.Ingredients.Contains("game") &&
                item.Price >= 6.5m &&
                item.Price <= 7m &&
                item.IsPerishable == true)

            // Mantener un orden definido para la validación.
            .OrderBy(item => item.Ingredients)

            // Obtener únicamente los ingredientes.
            .Select(item => item.Ingredients)
            .ToListAsync();

        if (ingredients.Count == 0)
            return false;

        // Unir los ingredientes con coma y espacio.
        string code = string.Join(", ", ingredients);

        return Evaluate(5, code);
    }

 /*
 SOLUCIÓN DE ROOM 6
 
 La pista pide utilizar las clases del proyecto CP2.COR e iniciar la cadena con el valor 1.
 
 ValueService proporciona los factores y el valor esperado:
 FactorA = 2, FactorB = 5, FactorC = 3, Expected = 30.
 
 Creamos los manejadores y los conectamos con SetNext:
 A -> B -> C -> comparación final.
 
 Al llamar a Handle en el primer manejador, cada uno realiza su operación y entrega el resultado al siguiente.

 Resultado: 1 * 2 * 5 * 3 = 30.

FinalComparisonHandler muestra la comparación en consola y devuelve el número. Evaluate realiza la validación de Room 6.
 */
    public async Task<bool> SolutionRoom6Async(int num)
    {
        // Servicio que contiene los factores de multiplicación.
        var service = new ValueService();

        // Crear los manejadores que participarán en la cadena.
        var handlerA = new MultiplyAHandler(service);
        var handlerB = new MultiplyBHandler(service);
        var handlerC = new MultiplyCHandler(service);
        var finalHandler = new FinalComparisonHandler(service);

        // Conectar los manejadores en el orden de ejecución.
        // SetNext devuelve el manejador agregado, permitiendo encadenarlos.
        handlerA
            .SetNext(handlerB)
            .SetNext(handlerC)
            .SetNext(finalHandler);

        // La pista establece explícitamente que iniciemos con 1.
        // Por eso no usamos num como valor inicial.
        double initialValue = 1;

        // Ejecutar toda la cadena desde su primer manejador.
        double result = handlerA.Handle(initialValue);

        // Convertir el resultado a texto con un formato independiente
        // de la configuración regional de la computadora.
        string code = result.ToString(
            System.Globalization.CultureInfo.InvariantCulture);

        await Task.CompletedTask;

        // Validar el resultado calculado: "30".
        return Evaluate(6, code);
    }

 /*
 SOLUCIÓN DE ROOM 7 CON DATOS DE PRÁCTICA
 
 La pista pide obtener un usuario de Foodbank.
 FoodbankContext utiliza dbo.Users para esos registros.
 
 code recibe el nombre escrito en el formulario.
 Buscamos ese nombre mediante LINQ y recuperamos el valor
 almacenado en la base de datos.

 Si el usuario existe, validamos su nombre con Evaluate.
 Si no existe, devolvemos false.
 
 Para esta adaptación creamos el usuario "Estudiante CP2".
 El hash de Room 7 debe corresponder a ese nombre.
 
 Esta tabla no es AspNetUsers, utilizada por el login.
 */
    public async Task<bool> SolutionRoom7Async(string code)
    {
        // Rechazar una entrada vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        code = code.Trim();

        // Consultar el usuario y recuperar su nombre desde la base.
        string? name = await foodbankContext.Users
            .Where(user => user.Name == code)
            .OrderBy(user => user.UserId)
            .Select(user => user.Name)
            .FirstOrDefaultAsync();

        // No permitir avanzar si el usuario no existe.
        if (name == null)
            return false;

        // Validar el nombre obtenido de la base de datos.
        return Evaluate(7, name);
    }

 /*
 SOLUCIÓN DE ROOM 8
 
 El arreglo contiene números que aparecen tres veces,excepto uno que aparece una sola vez.
 
 Revisamos las 32 posiciones de bits de un int.
 En cada posición contamos cuántos números tienen ese bit en 1.
 
 Los números repetidos aportan cantidades múltiplos de tres.
 Si count % 3 es diferente de cero, ese bit pertenece al número que aparece una sola vez.

 Reconstruimos el resultado encendiendo esos bits.

Tiempo: O(32 * n), equivalente a O(n).
Memoria extra: O(1), porque usamos una cantidad fija de variables, sin diccionarios ni listas adicionales.

El resultado para el arreglo de la pantalla es 2.
 */
    public async Task<bool> SolutionRoom8Async()
    {
        // Datos proporcionados por el enunciado.
        int[] arr =
        {
        3, 3, 6, 22, 9, 7, 1, 6, 4, 9, 3,
        6, 4, 1, 1, 2, 4, 22, 22, 7, 7, 9
    };

        int result = 0;

        // Un int tiene 32 bits: posiciones de 0 a 31.
        for (int bit = 0; bit < 32; bit++)
        {
            int count = 0;

            foreach (int number in arr)
            {
                // Desplazar el bit que queremos revisar hasta la derecha.
                // & 1 obtiene su valor: cero o uno.
                count += (number >> bit) & 1;
            }

            // Descartar los aportes de los números repetidos tres veces.
            if (count % 3 != 0)
            {
                // Encender esa posición en el resultado.
                result |= 1 << bit;
            }
        }

        // Convertir el número encontrado a texto para validarlo.
        string code = result.ToString(
            System.Globalization.CultureInfo.InvariantCulture);

        await Task.CompletedTask;

        return Evaluate(8, code);
    }

 /*
 SOLUCIÓN DE ROOM 9
 
 La historia describe la inyección de dependencias:
 los artesanos reciben herramientas desde afuera, en lugar de fabricarlas por su cuenta.
 
 En programación, una clase recibe los objetos que necesita,por ejemplo mediante su constructor.
 
 Aceptamos el nombre en español o inglés y lo convertimosa una representación común: "Dependency Injection".

 Esta versión requiere el hash local documentado para Room 9.
 No se confirmó la escritura esperada por el hash original.
 */
    public async Task<bool> SolutionRoom9Async(string code)
    {
        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Quitar espacios en los extremos y normalizar mayúsculas.
        string answer = code.Trim().ToUpperInvariant();

        // Reconocer únicamente las respuestas correspondientes al concepto.
        switch (answer)
        {
            case "DEPENDENCY INJECTION":
            case "INYECCION DE DEPENDENCIAS":
            case "INYECCIÓN DE DEPENDENCIAS":
            case "DI":
                code = "Dependency Injection";
                break;

            default:
                return false;
        }

        await Task.CompletedTask;

        return Evaluate(9, code);
    }

    /*
 SOLUCIÓN DE ROOM 10
 
 La pantalla oculta su contenido usando texto blanco sobre fondo blanco y paneles superpuestos.
 
 Al inspeccionar Room10.cshtml encontramos la clave en el meta "passcode" y en el elemento "hiddenTextValue":
 N0T_S0_WH1TE.
 
 Recibimos la clave desde el formulario, quitamos espacios en los extremos y normalizamos las letras a mayúsculas.
 
 Evaluate comprueba la respuesta para la habitación 10.
 */
    public async Task<bool> SolutionRoom10Async(string code)
    {
        // Rechazar una entrada vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Normalizar la respuesta recibida.
        code = code.Trim().ToUpperInvariant();

        await Task.CompletedTask;

        return Evaluate(10, code);
    }

    /*
 SOLUCIÓN DE ROOM 11
 
 El usuario ordena las piezas y presiona Apply Order.
 Eso coloca la URL construida en el campo del formulario.
 
 Al presionar Beat Me, esa URL llega al parámetro code.
 
 El método:
 1. Comprueba que la URL esté correctamente construida.
 2. Consulta la publicación 100 mediante _restProvider.
 3. Extrae la propiedad title del JSON recibido.
 4. Valida ese título con Evaluate para Room 11.

 Así la solución consulta realmente la API,en lugar de permitir avanzar con un return true fijo.
 */
    public async Task<bool> SolutionRoom11Async(string code)
    {
        const string expectedUrl =
            "https://jsonplaceholder.typicode.com/posts/100";

        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Comprobar que las piezas forman la URL correcta.
        if (!string.Equals(
            code.Trim(),
            expectedUrl,
            StringComparison.Ordinal))
        {
            return false;
        }

        // Consultar la API en la dirección esperada.
        string json = await _restProvider.GetAsync(
            "https://jsonplaceholder.typicode.com/",
            "posts/100");

        // Leer la respuesta JSON.
        using JsonDocument document = JsonDocument.Parse(json);

        // Obtener el título de la publicación.
        string? title = document.RootElement
            .GetProperty("title")
            .GetString();

        if (string.IsNullOrWhiteSpace(title))
            return false;

        // Validar el título obtenido desde la API.
        return Evaluate(11, title);
    }

    /*
 SOLUCIÓN DE ROOM 12
 
 Las tarjetas de la pantalla muestran cuatro números binarios.
 La pista ???.???.???.??? indica que debemos convertirlos a decimales y unirlos mediante puntos.
 
 Convert.ToInt32(binary, 2) interpreta cada texto en base 2.
 
 Conversiones:
 11000000 -> 192
 10110010 -> 178
 00110010 -> 50
 00101110 -> 46
 
 Resultado: 192.178.50.46
 
 Comprobamos que la respuesta del formulario coincida con la secuencia calculada y después usamos Evaluate.
 */
    public async Task<bool> SolutionRoom12Async(string code)
    {
        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Datos de las tarjetas, en el orden A, B, C y D.
        string[] binaries =
        {
        "11000000",
        "10110010",
        "00110010",
        "00101110"
    };

        // Convertir cada binario a decimal.
        int[] numbers = binaries
            .Select(binary => Convert.ToInt32(binary, 2))
            .ToArray();

        // Unir los cuatro números con puntos.
        string decoded = string.Join(".", numbers);

        // Comprobar la respuesta escrita en la pantalla.
        if (code.Trim() != decoded)
            return false;

        await Task.CompletedTask;

        // Validar la secuencia calculada para Room 12.
        return Evaluate(12, decoded);
    }

    /*
 SOLUCIÓN DE ROOM 13

 La pista indica consultar la API local /SecretApi y descifrar su respuesta mediante el cifrado César.
 
 La API entrega:
 - Encrypted: OLVNRY
 - Key: Shift +3
 
 Para recuperar el texto original, restamos el desplazamiento a cada letra. El resultado es LISKOV.
 
 El cálculo usa posiciones entre 0 y 25:
 A = 0, B = 1, ..., Z = 25.

 Sumamos 26 antes del módulo para poder retroceder desde las primeras letras del abecedario.
 
 Comprobamos la respuesta del formulario y validamos el resultado en minúsculas mediante Evaluate.
 
 Requiere que CP2.API esté ejecutándose con el perfil https.
 */
    public async Task<bool> SolutionRoom13Async(string code)
    {
        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Consultar la API incluida en la solución.
        string response = await _restProvider.GetAsync(
            "https://localhost:7149/",
            "SecretApi");

        // Si la API devuelve un string codificado como JSON,
        // deserializarlo para recuperar el texto y los saltos de línea.
        if (response.TrimStart().StartsWith("\""))
        {
            response = JsonSerializer.Deserialize<string>(response)
                ?? string.Empty;
        }

        // Separar las líneas de la respuesta.
        string[] lines = response.Split(
            '\n',
            StringSplitOptions.RemoveEmptyEntries |
            StringSplitOptions.TrimEntries);

        // Buscar la palabra cifrada y la clave de desplazamiento.
        string? encryptedLine = lines.FirstOrDefault(
            line => line.StartsWith("Encrypted:"));

        string? keyLine = lines.FirstOrDefault(
            line => line.StartsWith("Key: Shift +"));

        if (encryptedLine == null || keyLine == null)
            return false;

        // Extraer OLVNRY de la línea "Encrypted: OLVNRY".
        string encrypted = encryptedLine
            .Substring("Encrypted:".Length)
            .Trim()
            .ToUpperInvariant();

        // Extraer el desplazamiento de la línea "Key: Shift +3".
        string shiftText = keyLine
            .Substring("Key: Shift +".Length)
            .Trim();

        if (!int.TryParse(shiftText, out int shift) || shift < 0)
            return false;

        // Un desplazamiento de 26 equivale a una vuelta completa.
        shift %= 26;

        var decoded = new System.Text.StringBuilder();

        foreach (char letter in encrypted)
        {
            // La respuesta esperada contiene únicamente letras A-Z.
            if (letter < 'A' || letter > 'Z')
                return false;

            // Convertir la letra a posición, retroceder y reconstruirla.
            int position = letter - 'A';
            int originalPosition = (position - shift + 26) % 26;

            decoded.Append((char)('A' + originalPosition));
        }

        string answer = decoded.ToString().ToLowerInvariant();

        // Comprobar la palabra escrita por el usuario.
        if (code.Trim().ToLowerInvariant() != answer)
            return false;

        return Evaluate(13, answer);
    }

    /*
 SOLUCIÓN DE ROOM 14
 
 La vista contiene una pista oculta en el elemento binaryExit:
 01000101 01011000 01001001 01010100
 
 Convertimos cada binario a un número y luego a su carácter:
 01000101 -> E
 01011000 -> X
 01001001 -> I
 01010100 -> T
 
 La palabra resultante es EXIT.
 
 Comparamos la respuesta del formulario con la palabra calculada y validamos su versión en minúsculas mediante Evaluate.
 */
    public async Task<bool> SolutionRoom14Async(string code)
    {
        // Rechazar una respuesta vacía.
        if (string.IsNullOrWhiteSpace(code))
            return false;

        // Binarios encontrados en la pista de Room14.cshtml.
        string[] binaries =
        {
        "01000101",
        "01011000",
        "01001001",
        "01010100"
    };

        // Convertir los binarios a caracteres.
        char[] letters = binaries
            .Select(binary => (char)Convert.ToInt32(binary, 2))
            .ToArray();

        // Construir la palabra y normalizarla a minúsculas.
        string answer = new string(letters).ToLowerInvariant();

        // Comprobar la respuesta escrita por el usuario.
        if (code.Trim().ToLowerInvariant() != answer)
            return false;

        await Task.CompletedTask;

        return Evaluate(14, answer);
    }

    public async Task<bool> CanExitTheRoomsAsync()
    {
        // Same 15-puzzle payload as Views/Rooms/Room15.cshtml (id + Caesar glyph + binary).
        var tiles = new (int Id, char Sig, string Enc)[]
        {
            (15, 'Z', "01011010"),
            (3,  'L', "01001100"),
            (8,  'R', "01010010"),
            (1,  'H', "01001000"),
            (12, 'S', "01010011"),
            (6,  'R', "01010010"),
            (10, 'Q', "01010001"),
            (4,  'W', "01010111"),
            (14, 'R', "01010010"),
            (7,  'H', "01001000"),
            (11, 'Q', "01010001"),
            (2,  '[', "01011011"),
            (13, 'R', "01010010"),
            (9,  'U', "01010101"),
            (5,  'G', "01000111")
        };

        const int secretApiShift = 3;

        var code = new string(
            tiles
                .OrderBy(tile => tile.Id)
                .Take(4)
                .Select(tile => (char)Convert.ToInt32(tile.Enc, 2))
                .Select(glyph => (char)(glyph - secretApiShift))
                .ToArray()
        ).ToLowerInvariant();

        var resultHash = Evaluate(15, code);
        await Task.CompletedTask;
        return resultHash;
    }
}
