using System.Text.RegularExpressions;
using ContactPhonebookSystem.Data;

namespace ContactPhonebookSystem.Service;

public class ContactService
{
    //VALIDATION
    private bool IsValidPhone(string phoneNumber)
    {
        return Regex.IsMatch(phoneNumber, @"^\d{11}$");
    }
    
    // VIEW ALL
    public Dictionary<string, string> GetAll()
    {
        return DataStore.Contacts;
    }
    
    // ADD
    public bool Add(string phoneNumber, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;
        if (!IsValidPhone(phoneNumber))
            return  false;
        if (DataStore.Contacts.ContainsKey(phoneNumber))
            return  false;
        DataStore.Contacts.Add(phoneNumber, name);
        return true;
    }
    
    // UPDATE
    public bool UpdateContact(string phoneNumber, string newName)
    {
        if (!DataStore.Contacts.ContainsKey(phoneNumber))
            return false;
        DataStore.Contacts[phoneNumber] = newName;
        return true;
    }
    
    // DELETE
    public bool Delete(string phoneNumber)
    {
        return DataStore.Contacts.Remove(phoneNumber);
    }
    
    
    public Dictionary<string, string> GetAll()
    {
        return DataStore.Contacts;
    }
    
    // SEARCH - LINQ
    public KeyValuePair<string, string> SearchByPhone (string phone)
    {
        return DataStore.Contacts.FirstOrDefault(c => c.Key == phone);
    }

    public Dictionary<string, string> SearchByName(string name)
    {
        return DataStore.Contacts
            .Where(c => c.Value.ToLower().Contains(name.ToLower()))
            .ToDictionary(c => c.Key, c => c.Value);
    }
    
    // SORT 
    public Dictionary<string, string> SortByPhoneNumber()
    {
        return DataStore.Contacts
            .OrderBy(c => c.Key)
            .ToDictionary(c => c.Key, c => c.Value);
    }

    public Dictionary<string, string> SortByName()
    {
        return DataStore.Contacts
            .OrderBy(c => c.Value)
            .ToDictionary(c => c.Key, c => c.Value);
    }
    
    // Count 
    public int CountContacts()
    {
        return DataStore.Contacts.Count();
    }

// Availability Check
    public bool ExistsByAreaCode(string code)
    {
        return DataStore.Contacts.Any(c => c.Key.StartsWith(code));
    }

// Data Projection - Names Only
    public List<string> GetNamesOnly()
    {
        return DataStore.Contacts.Select(c => c.Value).ToList();
    }

}