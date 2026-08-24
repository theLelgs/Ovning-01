if (6>3)
{
    Console.WriteLine("Hello World!");
}

Console.WriteLine("What is your username?");
string username = Console.ReadLine();
Console.WriteLine("What is your password?");
string password = Console.ReadLine();
if (username=="kalleanka"&&password=="12345")
{
    Console.WriteLine("Welcome!");
}

for (int i = 0; i < 32; i++)
{
    Console.WriteLine("Hello, World!");
}

while (password!="12345")
{
    Console.WriteLine("Wrong password!");
}

for (int i = 0; i < 5; i++)
{
    string input = Console.ReadLine();
    if (int.TryParse(input, out int num)&&num>5)
    {
        Console.WriteLine("Högre än 5");
    }
}

string temp = null
while (!int.TryParse(temp, out int tempnum))
{
    temp=Console.ReadLine();
}




Console.WriteLine("Game Start!");
bool complete = false;

int correct = Random.Shared.Next(10)+1
string guess = Console.ReadLine();
while (complete)
{
    while (!Int.TryParse(guess, out int number))
    {
        if(number==correct)
        {
            complete=true;
        }
        else if (number>correct)
        {       
            Console.WriteLine("Your number was too high!");
        }
        else 
        {
            Console.WriteLine("Your number was too low!");
        }
    }
}
Console.ReadLine();