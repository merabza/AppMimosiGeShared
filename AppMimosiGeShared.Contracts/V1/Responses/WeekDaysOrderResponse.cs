using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     კვირის დღეების ბრძანება სიისა და რედაქტორისთვის; დღეები კვირის რიგითაა. IsLocked: ბრძანების მოქმედების თვის
///     ხელფასი უკვე გაცემულია, ამიტომ ბრძანება მხოლოდ იკითხება
/// </summary>
public sealed record WeekDaysOrderResponse(
    int Id,
    string Number,
    DateTime IssueDate,
    DateTime EffectiveDate,
    IReadOnlyList<WeekDaysOrderDayResponse> Days,
    bool IsLocked);
