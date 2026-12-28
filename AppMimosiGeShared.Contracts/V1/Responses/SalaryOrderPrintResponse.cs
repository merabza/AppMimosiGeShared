using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანების ბეჭდვის მონაცემი (D226). ორგანიზაცია და ხელმომწერი ბრძანებიდან მოდის, არა კონფიგურაციიდან.
///     EmployeeName "სახელი გვარი"-ა. ხელფასის სახე და თანხები დანიშვნისაა (მოხსნისას მოსახსნელი დანიშვნის);
///     Assignment… ველები მხოლოდ მოხსნას აქვს, WorkingWeekDayIds (1 = ორშაბათი … 7 = კვირა) კი მხოლოდ დანიშვნას
///     Tuition: მხოლოდ სწავლის საფასურის ბრძანებას აქვს (AppMimosiGe#14)
///     TaxFreeAmount: მხოლოდ დაუბეგრავი მინიმუმის ბრძანებას აქვს (AppMimosiGe#17)
/// </summary>
public sealed record SalaryOrderPrintResponse(
    int Id,
    int OrderType,
    string Number,
    DateTime IssueDate,
    DateTime OrderDate,
    string OrganizationName,
    string SignerTitle,
    string SignerName,
    string EmployeeName,
    string ContractNumber,
    string SalaryPartTypeName,
    decimal GrossAmount,
    decimal Pension2,
    decimal IncomeTax,
    decimal NetAmount,
    IReadOnlyList<int> WorkingWeekDayIds,
    string? AssignmentNumber,
    DateTime? AssignmentIssueDate,
    DateTime? AssignmentOrderDate,
    SalaryOrderTuitionResponse? Tuition = null,
    decimal? TaxFreeAmount = null);
