using ContactPhonebookSystem.Service;

public static class ContactDisplay
{
    static ContactService _service = new ContactService();

    public static void Start()
    {
        while (true)
        {
            Console.WriteLine("\n==== CONTACT MENU ====");
            Console.WriteLine("1. View All Contacts");
            Console.WriteLine("2. Add Contact");
            Console.WriteLine("3. Update Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Search by Phone");
            Console.WriteLine("6. Search by Name");
            Console.WriteLine("7. Sort by Phone");
            Console.WriteLine("8. Sort by Name");
            Console.WriteLine("9. Count Contacts");
            Console.WriteLine("10. Check Area Code");
            Console.WriteLine("11. Show Names Only");
            Console.WriteLine("12. Exit");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewAll(); break;
                case "2": Add(); break;
                case "3": _service.Update(); break;
                case "4": Delete(); break;
                case "5": SearchByPhone(); break;
                case "6": SearchByName(); break;
                case "7": SortByPhoneNumber(); break;
                case "8": SortByName(); break;
                case "9": Count(); break;
                case "10": AreaCode(); break;
                case "11": NamesOnly(); break;
                case "12": return;
                default: Console.WriteLine("Invalid option"); break;
            }
        }
    }

    private static void ViewAll()
    {
        var contacts = _service.GetAll();
        foreach (var c in contacts)
            Console.WriteLine($"{c.Key} - {c.Value}");
    }

    private static void Add()
    {
        Console.Write("Phone: ");
        var phone = Console.ReadLine();

        Console.Write("Name: ");
        var name = Console.ReadLine();

        var result = _service.Add(phone, name);
        Console.WriteLine(result ? "Added successfully" : "Failed");
    }

    private static void SearchByPhone()
    {
        Console.Write("Phone: ");
        var phone = Console.ReadLine();

        var result = _service.SearchByPhone(phone);

        if (result.Key != null)
            Console.WriteLine($"{result.Key} - {result.Value}");
        else
            Console.WriteLine("Not found");
    }

    private static void Count()
    {
        var count = _service.CountContacts();
        Console.WriteLine($"Total contacts: {count}");
    }

    private static void AreaCode()
    {
        Console.Write("Enter area code: ");
        var code = Console.ReadLine();

        var exists = _service.ExistsByAreaCode(code);
        Console.WriteLine(exists ? "Exists" : "Not found");
    }

    private static void NamesOnly()
    {
        var names = _service.GetNamesOnly();

        foreach (var n in names)
            Console.WriteLine(n);
    }
}