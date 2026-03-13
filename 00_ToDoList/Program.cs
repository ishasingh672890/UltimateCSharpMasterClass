using System.Globalization;
PrintPrompt(0);
PrintPrompt();


string userInput;
var myToDo = new List<string>();
myToDo.Add("task1");
myToDo.Add("task2");
myToDo.Add("task3");
myToDo.Add("task4");

do
{
    userInput = (Console.ReadLine() ?? string.Empty).Trim().ToUpper(CultureInfo.CurrentCulture);

    string str;
    switch (userInput)
    {
        case "S":
            int j = 0;
            Console.WriteLine("Here is a list of all the todo's");
            foreach (var _ in myToDo)
            {
                Console.WriteLine($"{j+1} .{myToDo[j]}");
                j++;
            }
            PrintPrompt();
            break;
        case "A":
            Console.WriteLine("Enter TODO:");
            str = Console.ReadLine()?? string.Empty;
            if (str.Equals(null))// TODO when null it says successfully added
            {
                Console.WriteLine("The description cannot be empty. Enter the TODO description");
            }
            else
            {
                myToDo.Add(str);
                Console.WriteLine($"TODO successfully added: [{str}]");
            }
            PrintPrompt();
            break;
        case "R":
            Console.WriteLine("Remove a TODO:");
            str = Console.ReadLine() ?? string.Empty;
            

            if (str.Equals(null))// TODO when null it says successfully added
            {
                Console.WriteLine("The description cannot be empty. Enter the TODO description");
            }
            else
            {
                myToDo.Add(str);
                Console.WriteLine($"TODO successfully added: [{str}]");
            }
            PrintPrompt();
            break;
        case "E":
            PrintPrompt(2);

            break;
        default:
            PrintPrompt(1);
            PrintPrompt();

            break;
    }
} while (userInput != "E");

void ListToDo()
{
    PrintPrompt();
}

void AddToDo()
{
}

void RemoveToDo()
{
}

void PrintPrompt(int promptOption = 9)
{
    switch (promptOption)
    {
        case 0:
            Console.WriteLine("Hello");
            return;
        case 1:
            Console.WriteLine("You need to type something valid");
             return ;
        case 2:
            Console.WriteLine("Now exiting");
            return;
        case 9:
            Console.WriteLine(@"
                What do you want to do?
                [S] ee all TODOs
                [A] dd a TODOs
                [R] emove a TODOs
                [E] xit
                ");
            return;
        default:
            return;
    }
}



