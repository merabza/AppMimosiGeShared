using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანება რედაქტორისთვის. RemovalOrderId: დანიშვნის მოხსნა, თუ აქვს (ასეთი დანიშვნა აღარ იცვლება).
///     IsLocked: ბრძანებით დათვლილი რომელიმე უწყისის გადარიცხვის თარიღი წარსულშია, ამიტომ ბრძანება მხოლოდ იკითხება (D230)
/// </summary>
public sealed record SalaryOrderResponse(
    int Id,
    int OrderType,
    string Number,
    DateTime IssueDate,
    DateTime OrderDate,
    int TeacherContractId,
    int? AssignmentOrderId,
    int? SalaryPartTypeId,
    decimal? GrossAmount,
    decimal? Pension2,
    decimal? IncomeTax,
    decimal? NetAmount,
    int? RemovalOrderId,
    bool IsLocked);
