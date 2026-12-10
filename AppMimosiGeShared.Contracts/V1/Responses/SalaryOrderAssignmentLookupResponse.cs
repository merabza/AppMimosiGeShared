using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     დანიშვნის ბრძანება მოხსნის ფორმისთვის. RemovalOrderId: მისი მოხსნა, თუ უკვე აქვს (ასეთს მეორე მოხსნა არ ეწერება)
/// </summary>
public sealed record SalaryOrderAssignmentLookupResponse(
    int Id,
    string Number,
    DateTime OrderDate,
    int TeacherContractId,
    string EmployeeName,
    string? SalaryPartTypeName,
    decimal GrossAmount,
    int? RemovalOrderId);
