using System.Collections.Generic;
using System.Security.Principal;

namespace lab_1.Models;

public class Bank
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Account> Accounts { get; set; } = new(); // счета, открытые в этом банке
}