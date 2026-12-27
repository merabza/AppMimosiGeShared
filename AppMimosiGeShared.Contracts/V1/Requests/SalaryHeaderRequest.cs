using System;

namespace AppMimosiGeShared.Contracts.V1.Requests;

/// <summary>
///     ხელფასის უწყისის შექმნის ან შეცვლის მოთხოვნა. ShSalaryMonth თვეა, რომლის ხელფასსაც უწყისი ითვლის (ინახება თვის
///     პირველი რიცხვი); თარიღებს ფორმა ხელფასის დარიცხვის რიცხვის ბრძანებით ავსებს, მაგრამ ოპერატორს შეუძლია შეცვალოს
///     (AppMimosiGe#15). დროის ნაწილი არ ინახება
/// </summary>
public sealed class SalaryHeaderRequest
{
    public DateTime ShSalaryMonth { get; init; }
    public DateTime ShChargeDate { get; init; }
    public DateTime ShTransferDate { get; init; }
}
