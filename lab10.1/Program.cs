
using System.Globalization;
using System.Text;
List<Loan> loans = new List<Loan>();
Console.Write("How many loans do you want to enter? ");
if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
{
    Console.WriteLine("Invalid count.");
    return;
}
for (int i = 0; i < count; i++)
{
    Console.WriteLine($"\n--- Loan #{i + 1} ---");
    Console.Write("Member Name: ");
    string member = (Console.ReadLine() ?? "").Trim();
    Console.Write("Book Title: ");
    string title = (Console.ReadLine() ?? "").Trim();
    Console.Write("Book Code (e.g. LIB-2026-0042): ");
    string code = (Console.ReadLine() ?? "").Trim();
    string[] codeParts = code.Split('-');
    if (!code.StartsWith("LIB-") || codeParts.Length != 3)
    {
        Console.WriteLine("Invalid book code format! Expected format: LIB-YYYY-NNNN");
        i--;
        continue;
    }
    Console.Write("Loan Date (dd.MM.yyyy): ");
    string loanDateInput = (Console.ReadLine() ?? "").Trim();
    if (!DateTime.TryParseExact(loanDateInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime loanDate))
    {
        Console.WriteLine("Invalid loan date! Use dd.MM.yyyy format.");
        i--;
        continue;
    }
    Console.Write("Return Date (dd.MM.yyyy): ");
    string returnDateInput = (Console.ReadLine() ?? "").Trim();
    if (!DateTime.TryParseExact(returnDateInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime returnDate))
    {
        Console.WriteLine("Invalid return date! Use dd.MM.yyyy format.");
        i--;
        continue;
    }
    loans.Add(new Loan(title, member, code, loanDate, returnDate));
}
loans.Sort();
StringBuilder receipt = new StringBuilder();
receipt.AppendLine("\n========== LIBRARY RECEIPT (SORTED BY DUE DATE) ==========");
foreach (Loan loan in loans)
{
    int lateDays = (loan.ReturnDate - loan.DueDate).Days;
    if (lateDays < 0)
    {
        lateDays = 0;
    }
    int lateFee = lateDays * 5;
    receipt.AppendLine($"Member      : {loan.Member}");
    receipt.AppendLine($"Book        : {loan.Title} ({loan.BookCode})");
    receipt.AppendLine($"Loan Date   : {loan.LoanDate:dd.MM.yyyy}");
    receipt.AppendLine($"Due Date    : {loan.DueDate:dd.MM.yyyy}");
    receipt.AppendLine($"Return Date : {loan.ReturnDate:dd.MM.yyyy}");
    receipt.AppendLine($"Late Days   : {lateDays}");
    receipt.AppendLine($"Late Fee    : {lateFee} TL");
    receipt.AppendLine("----------------------------------------------------------");
}
Console.WriteLine(receipt.ToString());
public class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public string BookCode { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public DateTime DueDate => LoanDate.AddDays(14);
    public Loan(string title, string member, string bookCode, DateTime loanDate, DateTime returnDate)
    {
        Title = title;
        Member = member;
        BookCode = bookCode;
        LoanDate = loanDate;
        ReturnDate = returnDate;
    }
    public int CompareTo(Loan? other)
    {
        if (other == null) return 1;
        return DueDate.CompareTo(other.DueDate);
    }
}