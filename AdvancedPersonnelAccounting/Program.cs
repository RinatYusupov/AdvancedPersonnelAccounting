using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace AdvancedPersonnelAccounting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string AddDossierCommand = "1";
            const string DeleteDossierCommand = "2";
            const string GetAllDossiersCommand = "3";

            List<string> names = new List<string>();
            Dictionary<string, List<string>> positionToEmployees = new Dictionary<string, List<string>>();

            string userInput;

            bool isWork = true;

            while (isWork)
            {
                Console.Clear();

                Console.WriteLine("2С: Кадровый учет\n");
                Console.WriteLine("Список команд:");
                Console.WriteLine($"{AddDossierCommand} - добавить досье.");
                Console.WriteLine($"{DeleteDossierCommand} - удалить досье.");
                Console.WriteLine($"{GetAllDossiersCommand} - вывести все досье на консоль.");

                Console.Write("Введите ваш выбор: ");

                userInput = Console.ReadLine();

                switch (userInput)
                {
                    case AddDossierCommand:
                        AddDossier(names, positionToEmployees);
                        break;

                    case DeleteDossierCommand:
                        DeleteDossier(positionToEmployees);
                        break;

                    case GetAllDossiersCommand:
                        GetAllDossiers(positionToEmployees);
                        break;

                    default:
                        HandleInputError();
                        break;
                }
            }
        }

        static void AddDossier(List<string> names, Dictionary<string, List<string>> positionToEmployees)
        {
            bool isInputCorrect = false;

            while (isInputCorrect == false)
            {
                Console.Write("Введите ФИО, используя пробел для промежутка: ");

                string fullName = Console.ReadLine();

                isInputCorrect = ValidateInput(fullName);

                bool isFullName = false;

                if (isInputCorrect)
                    isFullName = IsFullName(fullName);

                if (isFullName)
                {
                    bool isTryingInput = true;
                    bool isEmployeeAvailable = false;
                    string position;

                    do
                    {
                        Console.Write("Введите должность: ");

                        position = Console.ReadLine();

                        isInputCorrect = ValidateInput(position);

                        if (isInputCorrect)
                        {
                            isEmployeeAvailable = IsEmployeeAvailable(fullName, positionToEmployees);
                            bool isEmployeeAlreadyInPosition = false;

                            if (isEmployeeAvailable)
                                isEmployeeAlreadyInPosition = IsEmployeeInPosition(fullName, position, positionToEmployees);

                            if (isEmployeeAlreadyInPosition)
                            {
                                Console.WriteLine($"Сотрудник {fullName} уже занимает указанную должность.\nВыберите другую должность");
                            }
                            else
                            {
                                isTryingInput = false;
                            }
                        }
                        else
                        {
                            HandleInputError();
                        }

                    } while (isTryingInput);

                    if (isEmployeeAvailable == false)
                    {
                        names = AddNewEmployee(fullName, names, out bool isEmployeeAdded);

                        if (isEmployeeAdded)
                            Console.WriteLine($"Сотрудник {fullName} добавлен.");
                    }

                    bool isPositionAvailable = IsPositionAvailable(position, positionToEmployees);

                    if (isPositionAvailable == false)
                    {
                        positionToEmployees = AddNewPosition(position, positionToEmployees, out bool isPositionAdded);

                        if (isPositionAdded)
                            Console.WriteLine($"Должность {position} добавлена.");
                        else
                            HandleInputError();
                    }

                    positionToEmployees[position].Add(fullName);

                    bool isDossierAdded = positionToEmployees[position].Contains(fullName);

                    if (isDossierAdded)
                        Console.WriteLine($"Сотрудник {fullName} добавлен в должности {position}");

                    Console.ReadKey();
                }
                else
                {
                    HandleInputError();
                }
            }
        }

        static List<string> AddNewEmployee(string fullName, List<string> names, out bool isEmployeeAdded)
        {
            names.Add(fullName);
            isEmployeeAdded = IsEmployeeAdded(fullName, names);

            return names;
        }

        static Dictionary<string, List<string>> AddNewPosition(string position, Dictionary<string, List<string>> positionsToEmployees, out bool isPositionAdded)
        {
            positionsToEmployees[position] = new List<string>();
            isPositionAdded = IsPositionAdded(position, positionsToEmployees);

            return positionsToEmployees;
        }

        static bool IsEmployeeAdded(string fullName, List<string> names)
        {
            bool isAdded = names.Contains(fullName);

            return isAdded;
        }

        static bool IsPositionAdded(string position, Dictionary<string, List<string>> positionToEmployees)
        {
            bool isPositionAdded = positionToEmployees.ContainsKey(position);

            return isPositionAdded;
        }

        static void DeleteDossier(Dictionary<string, List<string>> positionsToEmployees)
        {
            Console.Write("Для удаления введите ФИО сотрудника через пробел: ");

            string name = Console.ReadLine();

            bool isInputCorrect = ValidateInput(name);

            if (isInputCorrect)
            {
                bool isEmployeeDeleted = DeleteEmployee(name, positionsToEmployees, out List<string> employeeDeletedPositions);
                bool isEmptyPositionDeleted;

                if (isEmployeeDeleted)
                {
                    string employeeDeletedPositionsString = string.Join(", ", employeeDeletedPositions);
                    Console.WriteLine($"Сотрудник {name} успешно удален с позиций: {employeeDeletedPositionsString}");

                    isEmptyPositionDeleted = DeleteEmptyPositions(positionsToEmployees, out string[] deletedPositions);

                    if (isEmptyPositionDeleted)
                    {
                        string emptyDeletedPositionsString = string.Join(", ", deletedPositions);
                        Console.WriteLine($"Успешно удалены пустые позиции: {emptyDeletedPositionsString}");
                    }
                }
                else
                {
                    Console.WriteLine("Сотрудник не найден.");
                }

                Console.ReadKey();
            }
            else
            {
                HandleInputError();
            }
        }

        static bool DeleteEmployee(string name, Dictionary<string, List<string>> positionsToEmployees, out List<string> deletedEmployeePositions)
        {
            deletedEmployeePositions = new List<string>();

            foreach (KeyValuePair<string, List<string>> position in positionsToEmployees)
            {
                bool isPositionContainsEmployee = position.Value.Contains(name);

                if (isPositionContainsEmployee)
                {
                    position.Value.Remove(name);
                    deletedEmployeePositions.Add(position.Key);
                }
            }

            if (deletedEmployeePositions.Count > 0)
                return true;

            return false;
        }

        static bool DeleteEmptyPositions(Dictionary<string, List<string>> positionsToEmployees, out string[] deletedPositions)
        {
            List<string> keysToRemove = new List<string>();

            foreach (KeyValuePair<string, List<string>> position in positionsToEmployees)
            {
                if (position.Value.Count == 0)
                {
                    keysToRemove.Add(position.Key);
                }
            }

            foreach (string key in keysToRemove)
            {
                positionsToEmployees.Remove(key);
            }

            deletedPositions = keysToRemove.ToArray();
            bool isEmptyPositionsDeleted = keysToRemove.Count > 0;

            return isEmptyPositionsDeleted;
        }

        static bool ValidateInput(string text)
        {
            return Regex.IsMatch(text, @"\p{IsCyrillic}")
                   || Regex.IsMatch(text, @"\p{IsCyrillic}+\s")
                   || Regex.IsMatch(text, @"^[a-zA-Z]+$")
                   || Regex.IsMatch(text, @"^[a-zA-Z\s]+$");
        }

        static bool IsFullName(string fullName)
        {
            string[] nameParts = fullName.Split();

            if (nameParts.Length == 3)
                return true;
            else
                return false;
        }

        static bool IsEmployeeAvailable(string fullName, Dictionary<string, List<string>> positionsToEmployees)
        {
            bool isEmployeeAvailable = false;

            foreach (KeyValuePair<string, List<string>> position in positionsToEmployees)
            {
                if (position.Value.Contains(fullName))
                {
                    isEmployeeAvailable = true;
                    break;
                }
            }

            return isEmployeeAvailable;
        }

        static bool IsEmployeeInPosition(string fullName, string position, Dictionary<string, List<string>> positionsToEmployees)
        {
            if (positionsToEmployees.ContainsKey(position))
            {
                if (positionsToEmployees[position].Contains(fullName))
                    return true;
                else
                    return false;
            }
            else
            {
                return false;
            }
        }

        static bool IsPositionAvailable(string position, Dictionary<string, List<string>> positionsToEmployees)
        {
            bool isPositionAvailable = positionsToEmployees.ContainsKey(position);

            return isPositionAvailable;
        }

        static void GetAllDossiers(Dictionary<string, List<string>> positionToEmployees)
        {
            if (positionToEmployees.Count > 0)
            {
                foreach (KeyValuePair<string, List<string>> position in positionToEmployees)
                {
                    List<string> employees = position.Value;
                    string employeesToString = employees.Count > 0 ? string.Join(", ", employees) : "Сотрудники отсутствуют.";

                    Console.Write($"\nДолжность {position.Key} занимают сотрудники: {employeesToString}");
                }

                Console.ReadKey();
            }
            else
            {
                Console.Write("Досье пустое\n\nДля продолжения нажмите любую клавишу...");

                Console.ReadKey();
            }
        }

        static void HandleInputError()
        {
            Console.Clear();
            Console.Write("Неверный ввод. Повторите попытку сначала.\n\nНажмите любую клавишу...");

            Console.ReadKey();
            Console.Clear();
        }
    }
}