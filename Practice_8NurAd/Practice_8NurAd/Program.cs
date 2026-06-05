using System;
using System.Collections.Generic;

namespace Practice_8NurAd
{
    class Program
    {
        static void Main(string[] args)
        {
            ChildList<Child> mainList = new ChildList<Child>();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Управление списком детей");
                Console.WriteLine("1 - Добавить элемент в конец");
                Console.WriteLine("2 - Добавить элемент по индексу");
                Console.WriteLine("3 - Удалить последний элемент");
                Console.WriteLine("4 - Удалить элемент по индексу");
                Console.WriteLine("5 - Добавить элементы из другого списка в конец");
                Console.WriteLine("6 - Добавить элементы из другого списка на указанную позицию");
                Console.WriteLine("7 - Удалить все элементы от индекса до индекса");
                Console.WriteLine("8 - Очистить список");
                Console.WriteLine("9 - Получить количество элементов в списке");
                Console.WriteLine("10 - Вывести список по возрастанию");
                Console.WriteLine("11 - Вывести список по убыванию");
                Console.WriteLine("12 - Вывести перевернутый список");
                Console.WriteLine("13 - Вывести список с удаленными дубликатами");
                Console.WriteLine("14 - Найти элемент по условию");
                Console.WriteLine("15 - Сгенерировать список из 5 объектов");
                Console.WriteLine("0 - Выйти");
                Console.WriteLine("\nТекущий список:");
                PrintList(mainList);
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1":
                        AddElementToEnd(mainList);
                        break;
                    case "2":
                        AddElementByIndex(mainList);
                        break;
                    case "3":
                        RemoveLastElement(mainList);
                        break;
                    case "4":
                        RemoveElementByIndex(mainList);
                        break;
                    case "5":
                        AddRangeToEnd(mainList);
                        break;
                    case "6":
                        AddRangeByIndex(mainList);
                        break;
                    case "7":
                        RemoveRange(mainList);
                        break;
                    case "8":
                        ClearList(mainList);
                        break;
                    case "9":
                        GetCount(mainList);
                        break;
                    case "10":
                        SortAndPrint(mainList, 1);
                        break;
                    case "11":
                        SortAndPrint(mainList, 0);
                        break;
                    case "12":
                        ReverseAndPrint(mainList);
                        break;
                    case "13":
                        DistinctAndPrint(mainList);
                        break;
                    case "14":
                        FindElement(mainList);
                        break;
                    case "15":
                        GenerateTestData(mainList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор! Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                }
            }
        }

        static void PrintList(ChildList<Child> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("[пусто]");
                return;
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i}. {list[i]}");
            }
        }

        static int GetNextId(ChildList<Child> list)
        {
            if (list.Count == 0)
                return 1;

            int maxId = 0;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id > maxId)
                    maxId = list[i].Id;
            }
            return maxId + 1;
        }

        static Child CreateChildFromInput(ChildList<Child> list, bool autoGenerateId = true)
        {
            try
            {
                int id;
                if (autoGenerateId)
                {
                    id = GetNextId(list);
                    Console.WriteLine($"ID будет сгенерирован автоматически: {id}");
                }
                else
                {
                    Console.Write("Введите ID ребенка: ");
                    id = int.Parse(Console.ReadLine());
                }

                Console.Write("Введите ФИО ребенка: ");
                string name = Console.ReadLine();

                Console.Write("Введите возраст ребенка: ");
                int age = int.Parse(Console.ReadLine());

                Console.Write("Введите номер группы (1-30): ");
                int group = int.Parse(Console.ReadLine());

                Console.Write("Введите ФИО воспитателя: ");
                string mentor = Console.ReadLine();

                return new Child(id, name, age, group, mentor);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании ребенка: {ex.Message}");
                return null;
            }
        }

        static void AddElementToEnd(ChildList<Child> list)
        {
            Console.WriteLine("Добавление элемента в конец");
            Child newChild = CreateChildFromInput(list, true);
            if (newChild != null)
            {
                list.Add(newChild);
                Console.WriteLine("Элемент успешно добавлен!");
            }
        }

        static void AddElementByIndex(ChildList<Child> list)
        {
            Console.WriteLine("Добавление элемента по индексу");
            Console.Write($"Введите индекс (0-{list.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                Child newChild = CreateChildFromInput(list, true);
                if (newChild != null)
                {
                    try
                    {
                        list.Insert(index, newChild);
                        Console.WriteLine("Элемент успешно добавлен!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Неверный формат индекса!");
            }
        }

        static void RemoveLastElement(ChildList<Child> list)
        {
            Console.WriteLine("Удаление последнего элемента");
            try
            {
                list.RemoveLast();
                Console.WriteLine("Последний элемент успешно удален!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void RemoveElementByIndex(ChildList<Child> list)
        {
            Console.WriteLine("Удаление элемента по индексу");
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            Console.Write($"Введите индекс для удаления (0-{list.Count - 1}): ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                try
                {
                    list.RemoveAt(index);
                    Console.WriteLine("Элемент успешно удален!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат индекса!");
            }
        }

        static void AddRangeToEnd(ChildList<Child> list)
        {
            Console.WriteLine("Добавление элементов из другого списка в конец");
            ChildList<Child> tempList = CreateTempList(list);
            if (tempList != null && tempList.Count > 0)
            {
                list.AddRange(tempList);
                Console.WriteLine($"Добавлено {tempList.Count} элементов!");
            }
        }

        static void AddRangeByIndex(ChildList<Child> list)
        {
            Console.WriteLine("Добавление элементов из другого списка на указанную позицию");
            Console.Write($"Введите индекс для вставки (0-{list.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                ChildList<Child> tempList = CreateTempList(list);
                if (tempList != null && tempList.Count > 0)
                {
                    try
                    {
                        list.InsertRange(index, tempList);
                        Console.WriteLine($"Добавлено {tempList.Count} элементов на позицию {index}!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Неверный формат индекса!");
            }
        }

        static ChildList<Child> CreateTempList(ChildList<Child> originalList)
        {
            Console.WriteLine("Создание временного списка:");
            Console.Write("Сколько элементов добавить? ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Неверное количество!");
                return null;
            }

            ChildList<Child> tempList = new ChildList<Child>();
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nЭлемент {i + 1}:");
                Child child = CreateChildFromInput(originalList, true);
                if (child != null)
                {
                    tempList.Add(child);
                }
                else
                {
                    Console.WriteLine("Пропуск элемента из-за ошибки...");
                }
            }
            return tempList;
        }

        static void RemoveRange(ChildList<Child> list)
        {
            Console.WriteLine("Удаление диапазона элементов");
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            Console.Write($"Введите начальный индекс (0-{list.Count - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int firstIndex))
            {
                Console.WriteLine("Неверный формат индекса!");
                return;
            }

            Console.Write($"Введите конечный индекс (0-{list.Count - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out int secondIndex))
            {
                Console.WriteLine("Неверный формат индекса!");
                return;
            }

            try
            {
                list.RemoveRange(firstIndex, secondIndex);
                Console.WriteLine("Диапазон успешно удален!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void ClearList(ChildList<Child> list)
        {
            Console.WriteLine("Очистка списка");
            Console.Write("Вы уверены? (да/нет): ");
            string confirm = Console.ReadLine();
            if (confirm?.ToLower() == "да")
            {
                list.Clear();
                Console.WriteLine("Список очищен!");
            }
            else
            {
                Console.WriteLine("Операция отменена.");
            }
        }

        static void GetCount(ChildList<Child> list)
        {
            Console.WriteLine($"Количество элементов в списке");
            Console.WriteLine($"Всего элементов: {list.Count}");
            Console.WriteLine($"Вместимость: {list.Capacity}");
        }

        static void SortAndPrint(ChildList<Child> list, int order)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine(order == 1 ? "Сортировка по возрастанию" : "Сортировка по убыванию");

            // Создаем копию списка для сортировки
            ChildList<Child> tempList = new ChildList<Child>();
            for (int i = 0; i < list.Count; i++)
            {
                tempList.Add(list[i]);
            }

            tempList.Sort(order);
            PrintList(tempList);

            Console.WriteLine("\nОригинальный список не изменился!");
        }

        static void ReverseAndPrint(ChildList<Child> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            Console.WriteLine("Перевернутый список");
            ChildList<Child> tempList = new ChildList<Child>();
            for (int i = 0; i < list.Count; i++)
            {
                tempList.Add(list[i]);
            }

            tempList.Reverse();
            PrintList(tempList);

            Console.WriteLine("\nОригинальный список не изменился!");
        }

        static void DistinctAndPrint(ChildList<Child> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            Console.WriteLine("Список без дубликатов");
            ChildList<Child> tempList = new ChildList<Child>();
            for (int i = 0; i < list.Count; i++)
            {
                tempList.Add(list[i]);
            }

            tempList.Distinct();
            PrintList(tempList);

            Console.WriteLine($"\nУдалено {list.Count - tempList.Count} дубликатов");
            Console.WriteLine("Оригинальный список не изменился!");
        }

        static void FindElement(ChildList<Child> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Список пуст!");
                return;
            }

            Console.WriteLine("Поиск элемента по условию");
            Console.WriteLine("Выберите критерий поиска:");
            Console.WriteLine("1 - По ID");
            Console.WriteLine("2 - По возрасту");
            Console.WriteLine("3 - По группе");
            Console.WriteLine("4 - По имени ребенка");
            Console.WriteLine("5 - По имени воспитателя");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            Predicate<Child> predicate = null;

            switch (choice)
            {
                case "1":
                    Console.Write("Введите ID: ");
                    if (int.TryParse(Console.ReadLine(), out int id))
                    {
                        predicate = c => c.Id == id;
                    }
                    break;
                case "2":
                    Console.Write("Введите возраст: ");
                    if (int.TryParse(Console.ReadLine(), out int age))
                    {
                        predicate = c => c.Age == age;
                    }
                    break;
                case "3":
                    Console.Write("Введите номер группы: ");
                    if (int.TryParse(Console.ReadLine(), out int group))
                    {
                        predicate = c => c.Group == group;
                    }
                    break;
                case "4":
                    Console.Write("Введите часть имени ребенка: ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        predicate = c => c.Name.Contains(name.Trim(), StringComparison.OrdinalIgnoreCase);
                    }
                    break;
                case "5":
                    Console.Write("Введите часть имени воспитателя: ");
                    string mentor = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(mentor))
                    {
                        predicate = c => c.Mentor.Contains(mentor.Trim(), StringComparison.OrdinalIgnoreCase);
                    }
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    return;
            }

            if (predicate != null)
            {
                Child found = list.Find(predicate);
                if (found != null)
                {
                    Console.WriteLine("\nЭлемент найден:");
                    Console.WriteLine(found);
                }
                else
                {
                    Console.WriteLine("Элемент не найден!");
                }
            }
            else
            {
                Console.WriteLine("Неверные критерии поиска!");
            }
        }

        static void GenerateTestData(ChildList<Child> list)
        {
            Console.WriteLine("Генерация тестовых данных");
            Console.Write("Будут добавлены 5 тестовых объектов. Продолжить? (да/нет): ");
            string confirm = Console.ReadLine();

            if (confirm?.ToLower() != "да")
            {
                Console.WriteLine("Операция отменена.");
                return;
            }

            string[] firstNames = { "Иван", "Петр", "Сидор", "Анна", "Мария", "Елена", "Дмитрий", "Алексей", "Ольга", "Татьяна" };
            string[] lastNames = { "Иванов", "Петров", "Сидоров", "Козлов", "Смирнов", "Кузнецов", "Попов", "Васильев" };
            string[] patronymics = { "Иванович", "Петрович", "Сидорович", "Алексеевич", "Дмитриевич", "Сергеевич", "Владимирович" };
            string[] mentorFirstNames = { "Мария", "Елена", "Ольга", "Татьяна", "Светлана", "Наталья" };
            string[] mentorLastNames = { "Петрова", "Смирнова", "Кузнецова", "Иванова", "Соколова", "Михайлова" };
            string[] mentorPatronymics = { "Ивановна", "Петровна", "Сидоровна", "Алексеевна", "Дмитриевна", "Сергеевна" };

            Random random = new Random();
            int startId = GetNextId(list);

            for (int i = 0; i < 5; i++)
            {
                string firstName = firstNames[random.Next(firstNames.Length)];
                string lastName = lastNames[random.Next(lastNames.Length)];
                string patronymic = patronymics[random.Next(patronymics.Length)];
                string fullName = $"{lastName} {firstName} {patronymic}";

                int age = random.Next(3, 11);

                int group = random.Next(1, 31);

                string mentorFirstName = mentorFirstNames[random.Next(mentorFirstNames.Length)];
                string mentorLastName = mentorLastNames[random.Next(mentorLastNames.Length)];
                string mentorPatronymic = mentorPatronymics[random.Next(mentorPatronymics.Length)];
                string mentorFullName = $"{mentorLastName} {mentorFirstName} {mentorPatronymic}";

                try
                {
                    Child newChild = new Child(startId + i, fullName, age, group, mentorFullName);
                    list.Add(newChild);
                    Console.WriteLine($"Добавлен: {newChild}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при генерации элемента {i + 1}: {ex.Message}");
                }
            }

            Console.WriteLine("\nГенерация завершена! Добавлено 5 объектов.");
        }
    }
}