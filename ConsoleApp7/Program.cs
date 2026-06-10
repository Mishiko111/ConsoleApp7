using ConsoleApp7.Models;



void PrintUser(User user)
{
    Console.WriteLine($"First Name: {user.FirstName}");
    Console.WriteLine($"Last Name: {user.LastName}");
    Console.WriteLine($"Email: {user.Email}");
    Console.WriteLine($"Birth Date: {user.BirthDate.ToShortDateString()}");
}






//ვარიანტი 1
User newUser = new User();
newUser.FirstName = "John";
newUser.LastName = "Doe";
newUser.Email = "john@zuzu.com";
newUser.Password = "12345678";
newUser.BirthDate = new DateTime(1990, 1, 1);






Console.WriteLine("\n");
//ვარიანიტი 2

User otherUser = new User
{
    FirstName = "Jane",
    LastName = "Smith",
    Email = "dsf@kcd",
    Password = "87654321",
    BirthDate = new DateTime(1995, 5, 15)
}; 



Console.WriteLine("\n");
void Register()

{
    Console.WriteLine("enter name");
    string name = Console.ReadLine();

    Console.WriteLine("enter lastname");
    string lastname = Console.ReadLine();

    Console.WriteLine("email");
    String email = Console.ReadLine();

    Console.WriteLine("password");
    string password = Console.ReadLine();

    Console.WriteLine("birthdate");
    DateTime birthDate = DateTime.Parse(Console.ReadLine());
    User myUser = new User
    {
        FirstName = name,
        LastName = lastname,
        Email = email,
        Password = password,
        BirthDate = birthDate
    };

    bool correctLogin = login(myUser);
    Console.Clear();
    if (correctLogin)
    {
        PrintUser(myUser);
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("email an  paroli arasworia");

    }


    bool login(User user)
    {
        Console.Clear();
        Console.WriteLine("enter email");
        string email = Console.ReadLine();
        Console.WriteLine("enter password");
        string password = Console.ReadLine();
        if (email == newUser.Email && password == newUser.Password)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


}
Register();
