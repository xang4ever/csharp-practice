using Practice.Collections;

var stack = new SmartStack<int>();
Console.WriteLine($"Ёмкость по умолчанию: {stack.Capacity}.");

for (var i = 1; i <= 5; i++)
{
    stack.Push(i * 10);
}

Console.WriteLine($"После 5 Push: Count = {stack.Count}, Capacity = {stack.Capacity}.");

stack.PushRange(new[] { 60, 70, 80, 90 });
Console.WriteLine($"После PushRange: Count = {stack.Count}, Capacity = {stack.Capacity}.");
Console.WriteLine($"Вершина: {stack.Peek()}.");
Console.WriteLine($"Содержимое от вершины: {string.Join(", ", stack)}");

Console.WriteLine($"Pop: {stack.Pop()}, Count = {stack.Count}, Capacity = {stack.Capacity}.");
Console.WriteLine($"Contains(30): {stack.Contains(30)}, Contains(999): {stack.Contains(999)}");
Console.WriteLine($"stack[0] = {stack[0]}, stack[{stack.Count - 1}] = {stack[stack.Count - 1]}");

var letters = new SmartStack<string>(new[] { "a", "b", "c" });
Console.WriteLine($"Стек из коллекции: вершина = {letters.Peek()}, Count = {letters.Count}, Capacity = {letters.Capacity}.");

try
{
    new SmartStack<int>().Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Pop из пустого стека: {ex.Message}");
}

try
{
    Console.WriteLine(stack[100]);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Индекс вне границ стека: ожидаемая ошибка.");
}