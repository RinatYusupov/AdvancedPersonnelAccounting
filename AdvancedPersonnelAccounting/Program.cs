using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace AdvancedPersonnelAccounting
{
    internal class Program
    {
        static void Main(string[] _)
        {
            const string AddDossierCommand = "1";
            const string DeleteDossierCommand = "2";
            const string ShowAllDossiersCommand = "3";
            const string ExitCommand = "4";

            Dictionary<string, List<string>> positionToEmployees = new Dictionary<string, List<string>>();

            bool isWork = true;

            while (isWork)
            {
                Console.Clear();

                Console.WriteLine("2С: Кадровый учет\n");
                Console.WriteLine("Список команд:");
                Console.WriteLine($"{AddDossierCommand} - добавить досье.");
                Console.WriteLine($"{DeleteDossierCommand} - удалить досье.");
                Console.WriteLine($"{ShowAllDossiersCommand} - вывести все досье на консоль.");
                Console.WriteLine($"{ExitCommand} - выйти из программы.");

                Console.Write("Введите ваш выбор: ");

                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case AddDossierCommand:
                        AddDossier(positionToEmployees);
                        break;

                    case DeleteDossierCommand:
                        DeleteDossier(positionToEmployees);
                        break;

                    case ShowAllDossiersCommand:
                        ShowAllDossiers(positionToEmployees);
                        break;

                    case ExitCommand:
                        isWork = false;
                        break;

                    default:
                        HandleInputError();
                        break;
                }
            }
        }

        static void AddDossier(Dictionary<string, List<string>> positionsToEmployees)
        {
            string fullName = GetFullName();
            string position = GetPosition();

            bool isPositionAvailable = IsPositionAvailable(position, positionsToEmployees);

            if (isPositionAvailable == false)
            {
                AddNewPosition(position, positionsToEmployees);
                Console.WriteLine($"Должность {position} добавлена.");
            }

            positionsToEmployees[position].Add(fullName);
            Console.WriteLine($"Сотрудник {fullName} добавлен в должности {position}");

            Console.ReadKey();
        }

        static string GetFullName()
        {
            bool isNameValid;
            bool isFullName = false;
            string fullName = string.Empty;

            while (isFullName == false)
            {
                Console.Write("Введите ФИО, используя пробел для промежутка: ");

                fullName = Console.ReadLine();

                isNameValid = IsInputValid(fullName);

                if (isNameValid)
                    isFullName = IsFullName(fullName);

                if (isNameValid == false || isFullName == false)
                    HandleInputError();
            }

            return fullName;
        }

        static string GetPosition()
        {
            bool isValidPosition = false;
            string position = string.Empty;

            while (isValidPosition == false)
            {
                Console.Write("Введите должность: ");

                position = Console.ReadLine();

                isValidPosition = IsInputValid(position);

                if (isValidPosition == false)
                    HandleInputError();
            }

            return position;
        }

        static void AddNewPosition(string position, Dictionary<string, List<string>> positionsToEmployees)
        {
            positionsToEmployees[position] = new List<string>();
        }

        static void DeleteDossier(Dictionary<string, List<string>> positionsToEmployees)
        {
            string position = GetPosition();
            DeleteEmployee(position, positionsToEmployees);
            DeleteEmptyPositions(positionsToEmployees, position);

            Console.ReadKey();
        }

        static void DeleteEmployee(string deletingPosition, Dictionary<string, List<string>> positionsToEmployees)
        {
            if (positionsToEmployees.ContainsKey(deletingPosition))
            {
                Console.WriteLine($"Сотрудники занимающие должность - {deletingPosition}:");

                int positionNumber = 1;

                foreach (string employee in positionsToEmployees[deletingPosition])
                    Console.WriteLine($"{positionNumber++}. {employee}");

                Console.Write("\nВведите порядковый номер удаляемого сотрудника: ");

                string userInput = Console.ReadLine();
                int indexShifter = 1;
                int employeesCount = positionsToEmployees[deletingPosition].Count;
                int firstIndex = 0;

                if(int.TryParse(userInput, out int number))
                {
                    if (number >= firstIndex && number <= employeesCount)
                    {
                        int deletionIndex = number - indexShifter;
                        string deletingEmployeeFullName = positionsToEmployees[deletingPosition][deletionIndex];
                        positionsToEmployees[deletingPosition].RemoveAt(deletionIndex);

                        Console.WriteLine($"Сотрудник {deletingEmployeeFullName} успешно удален с позиции: {deletingPosition}");
                    }
                }
            }
            else
            {
                HandleInputError();
            }
        }

        static void DeleteEmptyPositions(Dictionary<string, List<string>> positionsToEmployees, string deletingPosition)
        {
            if (positionsToEmployees[deletingPosition].Count == 0)
            {
                positionsToEmployees.Remove(deletingPosition);
                Console.WriteLine($"Удалена пустая позиция: {deletingPosition}");
            }
        }

        static bool IsInputValid(string text)
        {
            return Regex.IsMatch(text, @"\p{IsCyrillic}")
                   || Regex.IsMatch(text, @"\p{IsCyrillic}+\s")
                   || Regex.IsMatch(text, @"^[a-zA-Z]+$")
                   || Regex.IsMatch(text, @"^[a-zA-Z\s]+$");
        }

        static bool IsFullName(string fullName)
        {
            string[] nameParts = fullName.Split();
            int fullNamePartsAmount = 3;

            return nameParts.Length == fullNamePartsAmount;
        }

        static bool IsPositionAvailable(string position, Dictionary<string, List<string>> positionsToEmployees)
        {
            return positionsToEmployees.ContainsKey(position);
        }

        static void ShowAllDossiers(Dictionary<string, List<string>> positionToEmployees)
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