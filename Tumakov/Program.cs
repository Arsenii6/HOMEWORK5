namespace Tumakov
{
    class Program
    {   
        // Методы 6.1=========================================================================
        // Определяет полный путь к файлу для чтения
        static string GetFileLocation(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename))
            {
                throw new ArgumentException("Не указано имя файла!");
            }

            string fullPath;

            // Проверяет абсолютный путь
            if (Path.IsPathRooted(filename))
            {
                fullPath = filename;
            }
            else
            {
                // Формирует путь относительно рабочей директории
                string currentFolder = Directory.GetCurrentDirectory();
                fullPath = Path.Combine(currentFolder, filename);
            }

            // Проверяет наличие файла
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"Файл {filename} не обнаружен! Искали здесь: {fullPath}");
            }

            return fullPath;
        }

        // Загружает текстовый файл в массив символов
        static char[] ConvertFileToCharArray(string filePath)
        {
            try
            {
                string fileText = File.ReadAllText(filePath);

                if (string.IsNullOrEmpty(fileText))
                {
                    throw new InvalidDataException("Файл не содержит текста!");
                }
                return fileText.ToCharArray();
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException($"Нет доступа к файлу '{Path.GetFileName(filePath)}'!");
            }
            catch (IOException ex)
            {
                throw new IOException($"Ошибка чтения файла: {ex.Message}");
            }
        }
        static (int vowels, int consonants) CalculateLetterStats(char[] characters)
        {
            int vowelsCount = 0;
            int consonantsCount = 0;
            char[] vowelChars = {
                'a', 'e', 'i', 'o', 'u', 'y',
                'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я',
                'A', 'E', 'I', 'O', 'U', 'Y',
                'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я'
                };
            foreach (char ch in characters)
            {
                if (vowelChars.Contains(ch))
                {
                    vowelsCount++;
                }
                else if (char.IsLetter(ch))
                {
                    consonantsCount++;
                }
            }
            return (vowelsCount, consonantsCount);
        }

        // Методы 6.2=============================================================
        // Выводит матрицу на экран
        static void DisplayMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{matrix[i, j],4}");
                }
                Console.WriteLine();
            }
        }
        // Умножает две матрицы и возвращает результат
        static int[,] MultiplyMatrices(int[,] firstMatrix, int[,] secondMatrix)
        {
            int firstRows = firstMatrix.GetLength(0);
            int firstCols = firstMatrix.GetLength(1);
            int secondRows = secondMatrix.GetLength(0);
            int secondCols = secondMatrix.GetLength(1);
            if (firstCols != secondRows)
            {
                throw new ArgumentException("Невозможно умножить матрицы: количество столбцов первой матрицы не равно количеству строк второй матрицы");
            }
            int[,] result = new int[firstRows, secondCols];
            for (int i = 0; i < firstRows; i++)
            {
                for (int j = 0; j < secondCols; j++)
                {
                    for (int k = 0; k < firstCols; k++)
                    {
                        result[i, j] += firstMatrix[i, k] * secondMatrix[k, j];
                    }
                }
            }
            return result;
        }

        //Методы 6.3================================================================
        // Генерирует массив температур за год
        static int[,] GenerateYearTemperatures()
        {
            Random random = new Random();
            int[,] temperatures = new int[12, 30];

            for (int month = 0; month < 12; month++)
            {
                for (int day = 0; day < 30; day++)
                {
                    temperatures[month, day] = random.Next(-30, 36);
                }
            }
            return temperatures;
        }
        // Вычисляет средние температуры по месяцам
        static double[] CalculateMonthlyAverages(int[,] temperatures)
        {
            double[] averages = new double[12];
            for (int month = 0; month < 12; month++)
            {
                int monthlySum = 0;
                for (int day = 0; day < 30; day++)
                {
                    monthlySum += temperatures[month, day];
                }
                averages[month] = Math.Round(monthlySum / 30.0, 1);
            }
            return averages;
        }
        // Сортирует массив средних температур
        static double[] SortTemperatureArray(double[] temperatures)
        {
            double[] sorted = new double[temperatures.Length];
            Array.Copy(temperatures, sorted, temperatures.Length);
            Array.Sort(sorted);
            return sorted;
        }
        // Выводит массив температур на экран
        static void PrintTemperatureArray(double[] temperatures, string title)
        {
            Console.WriteLine(title);

            for (int i = 0; i < temperatures.Length; i++)
            {
                Console.Write($"{temperatures[i]}°C");
                if (i < temperatures.Length - 1) Console.Write(", ");
            }
            Console.WriteLine("\n");
        }
        // Выводит названия месяцев
        static string GetMonthName(int monthIndex)
        {
            string[] monthNames = {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
            };
            return monthNames[monthIndex];
        }

        //Методы ДЗ 6.1=============================================================
        // Загружает текстовый файл в массив символов
        static char[] ConvertFileToCharArray2(string filePath)
        {
            try
            {
                string fileText = File.ReadAllText(filePath);
                if (string.IsNullOrEmpty(fileText))
                {
                    throw new InvalidDataException("Файл не содержит текста!");
                }
                return fileText.ToCharArray();
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException($"Нет доступа к файлу '{Path.GetFileName(filePath)}'!");
            }
            catch (IOException ex)
            {
                throw new IOException($"Ошибка чтения файла: {ex.Message}");
            }
        }
        // Анализирует список символов и возвращает количество гласных и согласных
        static (int vowels, int consonants) CalculateLetterStatsWithList(char[] characters)
        {
            List<char> charList = new List<char>(characters);
            int vowelsCount = 0;
            int consonantsCount = 0;
            List<char> vowelChars = new List<char> {
            'a', 'e', 'i', 'o', 'u', 'y',
            'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я',
            'A', 'E', 'I', 'O', 'U', 'Y',
            'А', 'Е', 'Ё', 'И', 'О', 'У', 'Ы', 'Э', 'Ю', 'Я'
            };
            foreach (char ch in charList)
            {
                if (vowelChars.Contains(ch))
                {
                    vowelsCount++;
                }
                else if (char.IsLetter(ch))
                {
                    consonantsCount++;
                }
            }
            return (vowelsCount, consonantsCount);
        }

        //Методы ДЗ 6.2=============================================================
        // Выводит матрицу на экран из LinkedList
        static void DisplayMatrix2(LinkedList<LinkedList<int>> matrix)
        {
            foreach (var row in matrix)
            {
                foreach (var element in row)
                {
                    Console.Write($"{element,4}");
                }
                Console.WriteLine();
            }
        }
        // Умножает две матрицы и возвращает результат в виде LinkedList
        static LinkedList<LinkedList<int>> MultiplyMatricesWithLinkedList(
            LinkedList<LinkedList<int>> firstMatrix,
            LinkedList<LinkedList<int>> secondMatrix)
        {
            int firstCols = firstMatrix.First.Value.Count;
            int secondRows = secondMatrix.Count;
            if (firstCols != secondRows)
            {
                throw new ArgumentException("Невозможно умножить матрицы: количество столбцов первой матрицы не равно количеству строк второй матрицы");
            }
            var result = new LinkedList<LinkedList<int>>();
            foreach (var firstRow in firstMatrix)
            {
                var resultRow = new LinkedList<int>();
                var secondFirstRow = secondMatrix.First;
                for (int j = 0; j < secondFirstRow.Value.Count; j++)
                {
                    int sum = 0;
                    int colIndex = 0;
                    foreach (var firstElement in firstRow)
                    {
                        var secondRowNode = secondMatrix.First;
                        for (int k = 0; k < colIndex; k++)
                        {
                            secondRowNode = secondRowNode.Next;
                        }
                        var secondElementNode = secondRowNode.Value.First;
                        for (int k = 0; k < j; k++)
                        {
                            secondElementNode = secondElementNode.Next;
                        }
                        sum += firstElement * secondElementNode.Value;
                        colIndex++;
                    }
                    resultRow.AddLast(sum);
                }
                result.AddLast(resultRow);
            }
            return result;
        }

        //Методы ДЗ 6.3=============================================================
        // Генерирует словарь с температурами за год
        static Dictionary<string, int[]> GenerateYearTemperatures2()
            {
                Random random = new Random();
                var temperatures = new Dictionary<string, int[]>();
                string[] monthNames = {
                "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
                "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
                    };
                foreach (string month in monthNames)
                {
                    int[] monthTemperatures = new int[30];
                    for (int day = 0; day < 30; day++)
                    {
                   
                        monthTemperatures[day] = random.Next(-30, 36);
                    }
                    temperatures.Add(month, monthTemperatures);
                }
                return temperatures;
            }
        // Вычисляет средние температуры по месяцам из словаря
        static Dictionary<string, double> CalculateMonthlyAverages(Dictionary<string, int[]> temperatures)
        {
            var averages = new Dictionary<string, double>();
            foreach (var monthData in temperatures)
            {
                int monthlySum = 0;
                foreach (int temp in monthData.Value)
                {
                    monthlySum += temp;
                }
                averages[monthData.Key] = Math.Round(monthlySum / 30.0, 1);
            }
            return averages;
        }
        // Сортирует словарь средних температур по значениям
        static Dictionary<string, double> SortTemperatureDictionary(Dictionary<string, double> temperatures)
        {
            return temperatures.OrderBy(x => x.Value)
                              .ToDictionary(x => x.Key, x => x.Value);
        }
        // Выводит словарь температур на экран
        static void PrintTemperatureDictionary(Dictionary<string, double> temperatures, string title)
        {
            Console.WriteLine(title);

            foreach (var month in temperatures)
            {
                Console.WriteLine($"{month.Key}: {month.Value}°C");
            }
            Console.WriteLine();
        }
        static void Main()
        {
            //Задание 1
            Console.WriteLine("№1");
            try
            {
                string fileLocation = GetFileLocation("text.txt");
                char[] textCharacters = ConvertFileToCharArray(fileLocation);
                (int vowels, int consonants) = CalculateLetterStats(textCharacters);
                Console.WriteLine("Результаты анализа текста:");
                Console.WriteLine($"Гласные буквы: {vowels}");
                Console.WriteLine($"Согласные буквы: {consonants}");
                Console.WriteLine($"Всего буквенных символов: {vowels + consonants}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 2
            Console.WriteLine("№2");
            try
            {
                // Первая матрица 2x3
                int[,] matrixA = {
                {1, 2, 3},
                {4, 5, 6}
                };

                // Вторая матрица 3x2
                int[,] matrixB = {
                {7, 8},
                {9, 10},
                {11, 12}
                };
                Console.WriteLine("Первая матрица:");
                DisplayMatrix(matrixA);
                Console.WriteLine("\nВторая матрица:");
                DisplayMatrix(matrixB);
                int[,] resultMatrix = MultiplyMatrices(matrixA, matrixB);
                Console.WriteLine("\nРезультат умножения матриц:");
                DisplayMatrix(resultMatrix);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 3
            Console.WriteLine("№3");
            try
            {
                int[,] yearTemperatures = GenerateYearTemperatures();
                double[] monthlyAverages = CalculateMonthlyAverages(yearTemperatures);
                Console.WriteLine("Средние температуры по месяцам:");
                for (int i = 0; i < 12; i++)
                {
                    Console.WriteLine($"{GetMonthName(i)}: {monthlyAverages[i]}°C");
                }
                Console.WriteLine();
                double[] sortedTemperatures = SortTemperatureArray(monthlyAverages);
                PrintTemperatureArray(sortedTemperatures, "Средние температуры по возрастанию:");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 4
            Console.WriteLine("№4");
            try
            {
                string fileLocation = GetFileLocation("text.txt");
                char[] textCharacters = ConvertFileToCharArray2(fileLocation);
                (int vowels, int consonants) = CalculateLetterStatsWithList(textCharacters);
                Console.WriteLine("Результаты анализа текста (с использованием List<T>):");
                Console.WriteLine($"Гласные буквы: {vowels}");
                Console.WriteLine($"Согласные буквы: {consonants}");
                Console.WriteLine($"Всего буквенных символов: {vowels + consonants}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 5
            Console.WriteLine("№5");
            try
            {
                // Создает первую матрицу 2x3 с помощью LinkedList
                var matrixA = new LinkedList<LinkedList<int>>();
                var row1 = new LinkedList<int>();
                row1.AddLast(1);
                row1.AddLast(2);
                row1.AddLast(3);
                matrixA.AddLast(row1);
                var row2 = new LinkedList<int>();
                row2.AddLast(4);
                row2.AddLast(5);
                row2.AddLast(6);
                matrixA.AddLast(row2);
                // Создает вторую матрицу 3x2 с помощью LinkedList
                var matrixB = new LinkedList<LinkedList<int>>();
                var row3 = new LinkedList<int>();
                row3.AddLast(7);
                row3.AddLast(8);
                matrixB.AddLast(row3);
                var row4 = new LinkedList<int>();
                row4.AddLast(9);
                row4.AddLast(10);
                matrixB.AddLast(row4);
                var row5 = new LinkedList<int>();
                row5.AddLast(11);
                row5.AddLast(12);
                matrixB.AddLast(row5);
                Console.WriteLine("Первая матрица (LinkedList):");
                DisplayMatrix2(matrixA);
                Console.WriteLine("\nВторая матрица (LinkedList):");
                DisplayMatrix2(matrixB);
                var resultMatrix = MultiplyMatricesWithLinkedList(matrixA, matrixB);
                Console.WriteLine("\nРезультат умножения матриц (LinkedList):");
                DisplayMatrix2(resultMatrix);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 6
            Console.WriteLine("№6");
            try
            {
                Dictionary<string, int[]> yearTemperatures = GenerateYearTemperatures2();
                Dictionary<string, double> monthlyAverages = CalculateMonthlyAverages(yearTemperatures);
                Console.WriteLine("Средние температуры по месяцам:");
                PrintTemperatureDictionary(monthlyAverages, "");
                Dictionary<string, double> sortedTemperatures = SortTemperatureDictionary(monthlyAverages);
                PrintTemperatureDictionary(sortedTemperatures, "Средние температуры по возрастанию:");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}