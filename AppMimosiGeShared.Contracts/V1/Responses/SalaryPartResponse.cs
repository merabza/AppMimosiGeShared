namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის მდგენელი. EmployeeName "გვარი სახელი / ნომერი"-ა. SalaryOrderId და SalaryOrderNumber ბრძანებით
///     დანიშნული ხელფასის მდგენელს აქვს (მას გამოთვლა ქმნის, D227)
/// </summary>
public sealed record SalaryPartResponse(
    int SpId,
    int TeacherContractId,
    string EmployeeName,
    int? SalaryPartTypeId,
    string? SalaryPartTypeName,
    decimal SpAmount,
    int? SalaryOrderId,
    string? SalaryOrderNumber);
