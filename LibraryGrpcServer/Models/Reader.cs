namespace LibraryGrpcServer.Models;

public class Reader
{
    public int Id { get; set; }

    public string LastName { get; set; } = "";

    public string FirstName { get; set; } = "";

    public string? MiddleName { get; set; }

    public string Address { get; set; } = "";

    public string Phone { get; set; } = "";

    public DateTime BirthDate { get; set; }

    public string LibraryCardNumber { get; set; } = "";

    public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
}