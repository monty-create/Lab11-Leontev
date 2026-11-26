using System;

int[] recordBooks = { 1042, 1058, 1071, 1093, 1105 };
int target = 1099;
bool found = false;

foreach (int number in recordBooks)
{
 if (number == target)
 {
 found = true;
 break;
 }
}
Console.WriteLine(found ? "Студент найден" : "Студент не найден");

Console.WriteLine();

int variant = 1;
if (variant <= 1)
{
 Console.WriteLine("Число не является ни простым, ни составным");
}
else
{
 bool isPrime = true;
 for (int divisor = 2; divisor < variant; divisor++)
 {
 if (variant % divisor == 0)
 {
 isPrime = false;
 break;
 }
 }
 Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
}

Console.WriteLine();

int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
int sum = 0;
int passedCount = 0;

foreach (int points in pointsPerLab)
{
 if (points < 0)
 {
 continue;
 }
 sum += points;
 passedCount++;
}
Console.WriteLine($"Сумма баллов за сданные работы: {sum}");
Console.WriteLine($"Сдано работ: {passedCount}");

Console.WriteLine();

int[] groupIds = { 101, 104, 107, 104, 110 };
bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length && !hasDuplicates; i++)
{
 for (int j = i + 1; j < groupIds.Length; j++)
 {
 if (groupIds[i] == groupIds[j])
 {
 Console.WriteLine($"Совпавшие номера: {groupIds[i]} и {groupIds[j]}");
 hasDuplicates = true;
 break;
 }
 }
}
Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");

Console.WriteLine();

int days = 5;
int lessonsPerDay = 6;
bool foundSlot = false;

for (int day = 1; day <= days && !foundSlot; day++)
{
 for (int lesson = 1; lesson <= lessonsPerDay; lesson++)
 {
 bool isFree = (day == 3 && lesson == 4);
 if (isFree)
 {
 Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
 foundSlot = true;
 break;
 }
 }
}
if (!foundSlot)
{
 Console.WriteLine("Свободных слотов нет");
}

Console.WriteLine();

// Задача Б
int checkNum = 23;
bool prime = checkNum > 1;
for (int i = 2; i < checkNum; i++)
{
 if (checkNum % i == 0)
 {
 prime = false;
 break;
 }
}
Console.WriteLine(prime ? $"{checkNum} — простое число" : $"{checkNum} — не простое число");

Console.WriteLine();

// Задача В
int[] nums = { 3, 8, 12, 5, 7, 10, 15 };
int evenSum = 0;

foreach (int num in nums)
{
 if (num % 2 != 0)
 {
 continue;
 }
 evenSum += num;
}
Console.WriteLine($"Сумма чётных чисел: {evenSum}");

Console.WriteLine();

// Вариант 1
int[] values = { 12, -5, 18, 35, 52, 21, -4, 49, 0 };
int negIndex = -1;

for (int i = 0; i < values.Length; i++)
{
 if (values[i] < 0)
 {
 negIndex = i;
 break;
 }
}
if (negIndex != -1)
{
 Console.WriteLine($"Индекс первого отрицательного числа: {negIndex}");
}
else
{
 Console.WriteLine("Не найдено");
}

Console.WriteLine();

// Вариант 3
int[] items = { 12, -5, 18, 35, 52, 21, -4, 49, 0 };
int totalSum = 0;

foreach (int item in items)
{
 if (item % 3 == 0)
 {
 continue;
 }
 totalSum += item;
}
Console.WriteLine($"Сумма чисел, не кратных 3: {totalSum}");