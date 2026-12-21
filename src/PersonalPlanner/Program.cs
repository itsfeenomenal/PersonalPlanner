
TodoItem firstItem = new TodoItem("Gym", "Go and workout for at least 1 hour.", new DateTime(2027, 1, 1));

Console.WriteLine($"Title: {firstItem.Title}");
Console.WriteLine($"Description: {firstItem.Description}");
Console.WriteLine($"DueDate: {firstItem.DueDate:dd-MM-yyyy}");
Console.WriteLine($"IsCompleted: {firstItem.IsCompleted}");



firstItem.Title = "Workout Queen";
firstItem.IsCompleted = true;


Console.WriteLine($"Title: {firstItem.Title}");
Console.WriteLine($"IsCompleted: {firstItem.IsCompleted}");