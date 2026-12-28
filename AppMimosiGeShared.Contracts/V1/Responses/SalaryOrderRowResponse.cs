using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანებების სიის სტრიქონი. EmployeeName "გვარი სახელი / ნომერი"-ა. მოხსნის სტრიქონში ხელფასის სახე და
///     თანხები მოსახსნელი დანიშვნისაა, AssignmentNumber კი მისი ნომერი; დანიშვნის სტრიქონში Removal… მისი მოხსნაა, თუ
///     აქვს. IsLocked: ბრძანებით დათვლილი რომელიმე უწყისის გადარიცხვის თარიღი წარსულშია (D230)
///     Tuition: მხოლოდ სწავლის საფასურის ბრძანებას აქვს (AppMimosiGe#14)
///     TaxFreeAmount: მხოლოდ დაუბეგრავი მინიმუმის ბრძანებას აქვს (AppMimosiGe#17)
/// </summary>
public sealed record SalaryOrderRowResponse(
    int Id,
    int OrderType,
    string Number,
    DateTime IssueDate,
    DateTime OrderDate,
    int TeacherContractId,
    string EmployeeName,
    string? SalaryPartTypeName,
    decimal? GrossAmount,
    decimal? NetAmount,
    int? AssignmentOrderId,
    string? AssignmentNumber,
    int? RemovalOrderId,
    string? RemovalNumber,
    DateTime? RemovalDate,
    bool IsLocked,
    SalaryOrderTuitionResponse? Tuition = null,
    decimal? TaxFreeAmount = null);
