using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     კვირის დღეების ბრძანების ბეჭდვის მონაცემი. ორგანიზაცია და ხელმომწერი ბრძანებიდან მოდის, არა კონფიგურაციიდან
/// </summary>
public sealed record WeekDaysOrderPrintResponse(
    int Id,
    string Number,
    DateTime IssueDate,
    DateTime EffectiveDate,
    string OrganizationName,
    string SignerTitle,
    string SignerName,
    IReadOnlyList<WeekDaysOrderDayResponse> Days);
