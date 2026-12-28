using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანება რედაქტორისთვის. RemovalOrderId: დანიშვნის მოხსნა, თუ აქვს (ასეთი დანიშვნა აღარ იცვლება).
///     IsLocked: ბრძანებით დათვლილი რომელიმე უწყისის გადარიცხვის თარიღი წარსულშია, ამიტომ ბრძანება მხოლოდ იკითხება (D230)
///     WorkingWeekDayIds: დანიშვნის სამუშაო კვირის დღეები კვირის რიგით (1 = ორშაბათი … 7 = კვირა); მოხსნას და დღეების
///     შემოღებამდე გამოცემულ დანიშვნას ცარიელი აქვს
///     Tuition: მხოლოდ სწავლის საფასურის ბრძანებას აქვს (AppMimosiGe#14)
///     TaxFreeAmount: მხოლოდ დაუბეგრავი მინიმუმის ბრძანებას აქვს (AppMimosiGe#17)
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
    IReadOnlyList<int> WorkingWeekDayIds,
    int? RemovalOrderId,
    bool IsLocked,
    SalaryOrderTuitionResponse? Tuition = null,
    decimal? TaxFreeAmount = null);
