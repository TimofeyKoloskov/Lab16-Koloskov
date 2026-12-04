// Console.Write("Сколько студентов в группе? ");
// int studentsCount = int.Parse(Console.ReadLine());
// int[] grades = new int[studentsCount];

// for (int i = 0; i < grades.Length; i++)
// {
//     Console.Write($"Оценка студента {i + 1}: ");
//     grades[i] = int.Parse(Console.ReadLine());
// }

// int sum = 0;
// foreach (int grade in grades)
// {
//     Console.WriteLine(grade);
//     sum += grade;
// }

// double average = (double)sum / grades.Length;
// Console.WriteLine(average);

// int[] points = { 4, 7, 2, 9, 5 };

// for (int i = 0; i < points.Length; i++)
// {
//     if (points[i] < 10) {
//     points[i] = points[i] + 1;
//     }
// }

// foreach (int point in points)
// {
//     Console.WriteLine(point);
// }

// int[] grades = { 4, 5, 3, 5, 4, 2 };

// for (int i = 0; i < grades.Length - 1; i++)
// {
//     for (int j = 0; j < grades.Length - 1 - i; j++)
//     {
//         if (grades[j] < grades[j + 1])
//         {
//             int temp = grades[j];
//             grades[j] = grades[j + 1];
//             grades[j + 1] = temp;
//         }
//     }
// }

// foreach (int grade in grades)
// {
//     Console.WriteLine(grade);
// }

// int[] GenerateScheduleSlots(int lessonsCount)
// {
//     int[] slots = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++)
//     {
//         slots[i] = i + 1;
//     }

//     return slots;
// }

// int[] slots = GenerateScheduleSlots(6);

// foreach (int slot in slots)
// {
//     Console.WriteLine(slot);
// }

// int[] GenerateEvenSlots(int lessonsCount)
// {
//     int[] parts = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++)
//         if (i % 2 != 0)
//         {
//             parts[i] = i + 1;
//         }

//     return parts;
// }

// int[] parts = GenerateEvenSlots(6);

// foreach (int part in parts)
// {
//     Console.WriteLine(part);
// }

// Console.Write("Введите N: ");
// int n = int.Parse(Console.ReadLine());

// int[] squares = new int[n];
// for (int i = 0; i < n; i++)
// {
//     squares[i] = (i + 1) * (i + 1);
// }

// foreach (int value in squares)
// {
//     Console.WriteLine(value);
// }

// int[] numbers = { 3, -3, 4, -4 };
// for (int i = 0; i < numbers.Length; i++)
// {
//     if (numbers[i] < 0)
//     {
//         numbers[i] = 0;
//     }
// }

// foreach (int value in numbers)
// {
//     Console.Write(value + " ");
// }

// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname)) {
// Console.WriteLine("Фамилия не введена. Завершение работы.");
// return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
// .OrderBy(_ => rnd.Next())
// .Take(2)
// .OrderBy(x => x)
// .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");

// int[] numbers = { 2, 3, 4, 5 };

// for (int i = 0; i < numbers.Length / 2; i++)
// {
//     int oppositeIndex = numbers.Length - 1 - i;
//     int temp = numbers[i];
//     numbers[i] = numbers[oppositeIndex];
//     numbers[oppositeIndex] = temp;
// }
// for (int i = 0; i < numbers.Length; i++)
//         {
//             Console.WriteLine(numbers[i] + " ");
//         }

// static int[] SquareAll(int[] numbers)
//     {
//         int[] result = new int[numbers.Length];
//         for (int i = 0; i < numbers.Length; i++)
//         {
//             result[i] = numbers[i] * numbers[i];
//         }
//         return result;
//     }


// int[] originalArray = { 1, 2, 3, 4, 5 };
//         int[] squaredArray = SquareAll(originalArray);

//         for (int i = 0; i < originalArray.Length; i++)
//         {
//             Console.Write(originalArray[i] + " ");
//         }
//         Console.WriteLine();

//         for (int i = 0; i < squaredArray.Length; i++)
//         {
//             Console.Write(squaredArray[i] + " ");
//         }
//         Console.WriteLine();

string[] names = { "Анна", "Борис", "Виктор", "Галина" };
        int[] scores = { 85, 92, 78, 95 };

        for (int i = 0; i < scores.Length - 1; i++)
        {
            for (int j = 0; j < scores.Length - 1 - i; j++)
            {
                if (scores[j] < scores[j + 1]) 
                {
                    int tempScore = scores[j];
                    scores[j] = scores[j + 1];
                    scores[j + 1] = tempScore;

                    string tempName = names[j];
                    names[j] = names[j + 1];
                    names[j + 1] = tempName;
                    
                }
            }
        }

        Console.WriteLine("Итоговый рейтинг:");
        for (int i = 0; i < names.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {names[i]} — {scores[i]}");
        }