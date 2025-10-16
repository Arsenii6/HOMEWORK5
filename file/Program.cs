using Students;
using Hospitals;
using Grandmas;
namespace file
{
    class Program
    {   
        // Методы к заданию 2=========================================================================
        // Получает путь к файлу students.txt в проекте
        static string GetFilePath()
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(currentDirectory, "students.txt");
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Файл students.txt не найден в проекте!");
            }
            return filePath;
        }
        // Читает информацию о студентах из файла и создает список
        static List<Student> ReadStudentsFromFile()
        {
            var students = new List<Student>();
            string filePath = GetFilePath();
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] data = line.Split(',');
                if (data.Length == 5)
                {
                    if (int.TryParse(data[2].Trim(), out int birthYear) && int.TryParse(data[4].Trim(), out int score))
                    {
                        students.Add(new Student
                        {
                            LastName = data[0].Trim(),
                            FirstName = data[1].Trim(),
                            BirthYear = birthYear,
                            Exam = data[3].Trim(),
                            Score = score
                        });
                    }
                }
            }
            return students;
        }
        // Сохраняет информацию о студентах в файл
        static void SaveStudentsToFile(List<Student> students)
        {
            string filePath = GetFilePath();
            var lines = new List<string>();
            foreach (var student in students)
            {
                lines.Add($"{student.LastName}, {student.FirstName}, {student.BirthYear}, {student.Exam}, {student.Score}");
            }
            File.WriteAllLines(filePath, lines);
        }
        // Получает числовое значение от пользователя
        static int GetValidNumber(string prompt, string errorMessage)
        {
            int result;
            Console.Write(prompt);
            string input = Console.ReadLine();
            while (!int.TryParse(input, out result))
            {
                Console.WriteLine(errorMessage);
                Console.Write(prompt);
                input = Console.ReadLine();
            }
            return result;
        }
        // Добавляет нового студента
        static void AddNewStudent(List<Student> students)
        {
            Console.WriteLine("Добавление нового студента:");
            Console.Write("Фамилия: ");
            string lastName = Console.ReadLine();
            Console.Write("Имя: ");
            string firstName = Console.ReadLine();
            int birthYear = GetValidNumber("Год рождения: ", "Ошибка! Введите корректный год рождения.");
            Console.Write("Экзамен: ");
            string exam = Console.ReadLine();
            int score = GetValidNumber("Баллы: ", "Ошибка! Введите корректное количество баллов.");
            students.Add(new Student
            {
                LastName = lastName,
                FirstName = firstName,
                BirthYear = birthYear,
                Exam = exam,
                Score = score
            });
            Console.WriteLine("Студент успешно добавлен!\n");
        }
        // Удаляет студента по фамилии и имени
        static void RemoveStudent(List<Student> students)
        {
            Console.Write("Введите фамилию студента для удаления: ");
            string lastName = Console.ReadLine();
            Console.Write("Введите имя студента для удаления: ");
            string firstName = Console.ReadLine();
            var studentToRemove = students.FirstOrDefault(s =>
                s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase) &&
                s.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase));
            if (!studentToRemove.Equals(default(Student)))
            {
                students.Remove(studentToRemove);
                Console.WriteLine("Студент успешно удален!\n");
            }
            else
            {
                Console.WriteLine("Студент не найден!\n");
            }
        }
        // Сортирует студентов по баллам и выводит результат
        static void SortAndDisplayStudentsByScore(List<Student> students)
        {
            var sortedStudents = students.OrderBy(s => s.Score).ToList();
            Console.WriteLine("Студенты отсортированные по баллам (по возрастанию):");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("Фамилия       | Имя       | Год | Экзамен          | Баллы");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var student in sortedStudents)
            {
                Console.WriteLine($"{student.LastName,-13} | {student.FirstName,-9} | {student.BirthYear} | {student.Exam,-15} | {student.Score}");
            }
            Console.WriteLine();
        }
        // Выводит список студентов
        static void DisplayStudents(List<Student> students)
        {
            Console.WriteLine("Список студентов:");
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine("Фамилия       | Имя       | Год | Экзамен          | Баллы");
            Console.WriteLine("------------------------------------------------------------");
            foreach (var student in students)
            {
                Console.WriteLine($"{student.LastName,-13} | {student.FirstName,-9} | {student.BirthYear} | {student.Exam,-15} | {student.Score}");
            }
            Console.WriteLine();
        }
        // Отображает меню
        static void DisplayMenu()
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Новый студент - добавить нового студента");
            Console.WriteLine("2. Удалить - удалить студента по фамилии и имени");
            Console.WriteLine("3. Сортировать - отсортировать по баллам");
            Console.WriteLine("4. Показать - отобразить список студентов");
            Console.WriteLine("5. Выход - завершить программу");
            Console.Write("Выберите действие: ");
        }

        //Методы к заданию 3=================================================================
        // Создает список бабуль
        static Queue<Grandma> CreateGrandmas()
        {
            var grandmas = new Queue<Grandma>();
            grandmas.Enqueue(new Grandma
            {
                Name = "Мария Ивановна",
                Age = 75,
                Diseases = new List<string> { "Гипертония", "Артрит" },
                Medicines = new List<string> { "Таблетки от давления", "Обезболивающее" }
            });
            grandmas.Enqueue(new Grandma
            {
                Name = "Анна Петровна",
                Age = 80,
                Diseases = new List<string> { "Диабет", "Катаракта" },
                Medicines = new List<string> { "Инсулин", "Глазные капли" }
            });
            grandmas.Enqueue(new Grandma
            {
                Name = "Ольга Сидоровна",
                Age = 78,
                Diseases = new List<string> { "Остеопороз" },
                Medicines = new List<string> { "Кальций" }
            });
            return grandmas;
        }
        // Создает стек больниц
        static Stack<Hospital> CreateHospitals()
        {
            var hospitals = new Stack<Hospital>();
            hospitals.Push(new Hospital
            {
                Name = "Городская больница №1",
                TreatedDiseases = new List<string> { "Гипертония", "Диабет", "Артрит" },
                Capacity = 100,
                CurrentPatients = 45
            });
            hospitals.Push(new Hospital
            {
                Name = "Кардиологический центр",
                TreatedDiseases = new List<string> { "Гипертония", "Аритмия", "Стенокардия" },
                Capacity = 50,
                CurrentPatients = 30
            });
            hospitals.Push(new Hospital
            {
                Name = "Офтальмологическая клиника",
                TreatedDiseases = new List<string> { "Катаракта", "Глаукома" },
                Capacity = 30,
                CurrentPatients = 15
            });
            return hospitals;
        }
        // Рассчитывает процент заполненности больницы
        static double CalculateOccupancyPercentage(Hospital hospital)
        {
            return (double)hospital.CurrentPatients / hospital.Capacity * 100;
        }
        // Проверяет, лечит ли больница более 50% болезней бабули
        static bool CanTreatGrandma(Hospital hospital, Grandma grandma)
        {
            if (grandma.Diseases.Count == 0)
                return true;
            int treatedDiseases = grandma.Diseases.Count(disease =>
                hospital.TreatedDiseases.Contains(disease));
            double treatmentPercentage = (double)treatedDiseases / grandma.Diseases.Count * 100;
            return treatmentPercentage > 50;
        }
        // Распределяет бабулю по больницам
        static void DistributeGrandma(Queue<Grandma> grandmas, Stack<Hospital> hospitals)
        {
            if (grandmas.Count == 0)
            {
                Console.WriteLine("Очередь бабуль пуста!\n");
                return;
            }
            Grandma grandma = grandmas.Dequeue();
            Console.WriteLine($"\nРаспределяем бабулю: {grandma.Name}, {grandma.Age} лет");
            if (grandma.Diseases.Count > 0)
            {
                Console.WriteLine($"Болезни: {string.Join(", ", grandma.Diseases)}");
            }
            else
            {
                Console.WriteLine("Болезней нет - хочет просто спросить");
            }
            bool foundHospital = false;
            var hospitalStack = new Stack<Hospital>(hospitals.Reverse());
            foreach (var hospital in hospitalStack)
            {
                if (hospital.CurrentPatients < hospital.Capacity && CanTreatGrandma(hospital, grandma))
                {
                    Console.WriteLine($"Бабуля направлена в: {hospital.Name}");
                    foundHospital = true;
                    break;
                }
            }
            if (!foundHospital)
            {
                Console.WriteLine("Бабуля осталась на улице плакать - подходящей больницы не найдено");
            }
        }
        // Добавляет новую бабулю через ввод с клавиатуры
        static void AddNewGrandma(Queue<Grandma> grandmas)
        {
            Console.WriteLine("Добавление новой бабули:");
            Console.Write("Имя: ");
            string name = Console.ReadLine();
            int age;
            while (true)
            {
                Console.Write("Возраст: ");
                if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                    break;
                Console.WriteLine("Ошибка! Введите корректный возраст.");
            }
            Console.WriteLine("Введите болезни через запятую (или оставьте пустым): ");
            string diseasesInput = Console.ReadLine();
            var diseases = string.IsNullOrWhiteSpace(diseasesInput) ?
                new List<string>() :
                diseasesInput.Split(',').Select(d => d.Trim()).ToList();
            Console.WriteLine("Введите лекарства через запятую (или оставьте пустым): ");
            string medicinesInput = Console.ReadLine();
            var medicines = string.IsNullOrWhiteSpace(medicinesInput) ?
                new List<string>() :
                medicinesInput.Split(',').Select(m => m.Trim()).ToList();
            grandmas.Enqueue(new Grandma
            {
                Name = name,
                Age = age,
                Diseases = diseases,
                Medicines = medicines
            });
            Console.WriteLine("Бабуля добавлена в очередь!\n");
        }
        // Выводит информацию о всех бабулях
        static void DisplayGrandmas(Queue<Grandma> grandmas)
        {
            Console.WriteLine("Список бабуль в очереди:");
            Console.WriteLine("==================================================");
            if (grandmas.Count == 0)
            {
                Console.WriteLine("Очередь пуста");
                return;
            }
            int index = 1;
            foreach (var grandma in grandmas)
            {
                Console.WriteLine($"{index}. {grandma.Name}, {grandma.Age} лет");
                if (grandma.Diseases.Count > 0)
                {
                    Console.WriteLine($"   Болезни: {string.Join(", ", grandma.Diseases)}");
                    Console.WriteLine($"   Лекарства: {string.Join(", ", grandma.Medicines)}");
                }
                else
                {
                    Console.WriteLine($"   Болезней нет");
                }
                Console.WriteLine();
                index++;
            }
        }
        // Выводит информацию о всех больницах
        static void DisplayHospitals(Stack<Hospital> hospitals)
        {
            Console.WriteLine("Список больниц:");
            Console.WriteLine("==================================================");
            var hospitalList = hospitals.ToList();
            for (int i = 0; i < hospitalList.Count; i++)
            {
                var hospital = hospitalList[i];
                double occupancy = CalculateOccupancyPercentage(hospital);
                Console.WriteLine($"{i + 1}. {hospital.Name}");
                Console.WriteLine($"   Вместимость: {hospital.CurrentPatients}/{hospital.Capacity}");
                Console.WriteLine($"   Заполненность: {occupancy:F1}%");
                Console.WriteLine($"   Лечат: {string.Join(", ", hospital.TreatedDiseases)}");
                Console.WriteLine();
            }
        }
        // Отображает меню
        static void DisplayMenu2()
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Добавить бабулю - добавить новую бабулю в очередь");
            Console.WriteLine("2. Распределить - распределить следующую бабулю по больницам");
            Console.WriteLine("3. Показать бабуль - отобразить список бабуль");
            Console.WriteLine("4. Показать больницы - отобразить список больниц");
            Console.WriteLine("5. Выход - завершить программу");
            Console.Write("Выберите действие: ");
        }

        // Методы для задания 4====================================================================
        // Метод для поиска кратчайшего пути в графе 
        static Dictionary<char, int> FindShortestPath(Dictionary<char, Dictionary<char, int>> graph, char startNode)
        {
            var distances = new Dictionary<char, int>();
            var visited = new HashSet<char>();
            // Инициализирует расстояния
            foreach (char node in graph.Keys)
            {
                distances[node] = int.MaxValue;
            }
            distances[startNode] = 0;
            // Пока есть непосещенные узлы
            while (visited.Count < graph.Count)
            {
                // Находит узел с минимальным расстоянием
                char currentNode = '\0';
                int minDistance = int.MaxValue;
                foreach (char node in graph.Keys)
                {
                    if (!visited.Contains(node) && distances[node] < minDistance)
                    {
                        minDistance = distances[node];
                        currentNode = node;
                    }
                }
                if (currentNode == '\0') break;
                visited.Add(currentNode);
                // Обновляет расстояния до соседей
                foreach (var neighbor in graph[currentNode])
                {
                    if (!visited.Contains(neighbor.Key))
                    {
                        int newDistance = distances[currentNode] + neighbor.Value;
                        if (newDistance < distances[neighbor.Key])
                        {
                            distances[neighbor.Key] = newDistance;
                        }
                    }
                }
            }
            return distances;
        }
        // Метод для создания графа
        static Dictionary<char, Dictionary<char, int>> CreateSampleGraph()
        {
            var graph = new Dictionary<char, Dictionary<char, int>>
            {
                ['A'] = new Dictionary<char, int> { ['B'] = 4, ['C'] = 2 },
                ['B'] = new Dictionary<char, int> { ['A'] = 4, ['C'] = 1, ['D'] = 5 },
                ['C'] = new Dictionary<char, int> { ['A'] = 2, ['B'] = 1, ['D'] = 8, ['E'] = 10 },
                ['D'] = new Dictionary<char, int> { ['B'] = 5, ['C'] = 8, ['E'] = 2, ['F'] = 6 },
                ['E'] = new Dictionary<char, int> { ['C'] = 10, ['D'] = 2, ['F'] = 3 },
                ['F'] = new Dictionary<char, int> { ['D'] = 6, ['E'] = 3 }
            };
            return graph;
        }
        // Метод для вывода графа на экран
        static void DisplayGraph(Dictionary<char, Dictionary<char, int>> graph)
        {
            Console.WriteLine("Структура графа:");
            Console.WriteLine("=================");
            foreach (var node in graph)
            {
                Console.Write($"Узел {node.Key} соединен с: ");
                foreach (var neighbor in node.Value)
                {
                    Console.Write($"{neighbor.Key}(вес:{neighbor.Value}) ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
        // Метод для вывода кратчайших путей
        static void DisplayShortestPaths(Dictionary<char, int> distances, char startNode)
        {
            Console.WriteLine($"Кратчайшие пути от узла {startNode}:");
            Console.WriteLine("=================================");
            foreach (var distance in distances)
            {
                if (distance.Value == int.MaxValue)
                {
                    Console.WriteLine($"До узла {distance.Key}: недостижим");
                }
                else
                {
                    Console.WriteLine($"До узла {distance.Key}: {distance.Value}");
                }
            }
            Console.WriteLine();
        }
        static void Main()
        {
            //Задание 2
            Console.WriteLine("№2");
            try
            {
                List<Student> students = ReadStudentsFromFile();
                Console.WriteLine("Система управления студентами");
                Console.WriteLine("==============================");
                Console.WriteLine($"Загружено студентов: {students.Count}");
                string userChoice = "";
                while (userChoice != "5" && userChoice != "выход")
                {
                    DisplayMenu();
                    userChoice = Console.ReadLine().ToLower();

                    switch (userChoice)
                    {
                        case "1":
                        case "новый студент":
                            AddNewStudent(students);
                            SaveStudentsToFile(students);
                            break;
                        case "2":
                        case "удалить":
                            RemoveStudent(students);
                            SaveStudentsToFile(students);
                            break;
                        case "3":
                        case "сортировать":
                            SortAndDisplayStudentsByScore(students);
                            break;
                        case "4":
                        case "показать":
                            DisplayStudents(students);
                            break;
                        case "5":
                        case "выход":
                            Console.WriteLine("Программа завершена.");
                            break;
                        default:
                            Console.WriteLine("Неверная команда! Попробуйте снова.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 3
            Console.WriteLine("№3");
            try
            {
                Queue<Grandma> grandmas = CreateGrandmas();
                Stack<Hospital> hospitals = CreateHospitals();
                Console.WriteLine("Система распределения бабуль по больницам");
                Console.WriteLine("===========================================");
                bool running = true;
                while (running)
                {
                    DisplayMenu2();
                    string choice = Console.ReadLine().ToLower();
                    switch (choice)
                    {
                        case "1":
                        case "добавить бабулю":
                            AddNewGrandma(grandmas);
                            break;
                        case "2":
                        case "распределить":
                            DistributeGrandma(grandmas, hospitals);
                            break;
                        case "3":
                        case "показать бабуль":
                            DisplayGrandmas(grandmas);
                            break;
                        case "4":
                        case "показать больницы":
                            DisplayHospitals(hospitals);
                            break;
                        case "5":
                        case "выход":
                            running = false;
                            Console.WriteLine("Программа завершена.");
                            break;
                        default:
                            Console.WriteLine("Неверная команда! Попробуйте снова.");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            //Задание 4
            Console.WriteLine("№4");
            try
            {
                Dictionary<char, Dictionary<char, int>> graph = CreateSampleGraph();
                Console.WriteLine("Алгоритм поиска кратчайшего пути в графе");
                Console.WriteLine("========================================");
                DisplayGraph(graph);
                char startNode = 'A';
                Dictionary<char, int> shortestPaths = FindShortestPath(graph, startNode);
                DisplayShortestPaths(shortestPaths, startNode);
                startNode = 'D';
                shortestPaths = FindShortestPath(graph, startNode);
                DisplayShortestPaths(shortestPaths, startNode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}

