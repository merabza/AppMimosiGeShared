using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანების ბეჭდვის მონაცემი (D226). ორგანიზაცია და ხელმომწერი ბრძანებიდან მოდის, არა კონფიგურაციიდან.
///     EmployeeName "სახელი გვარი"-ა. ხელფასის სახე და თანხები დანიშვნისაა (მოხსნისას მოსახსნელი დანიშვნის);
///     Assignment… ველები მხოლოდ მოხსნას აქვს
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
    string? AssignmentNumber,
    DateTime? AssignmentIssueDate,
    DateTime? AssignmentOrderDate);
