using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის დარიცხვის რიცხვის ბრძანების ბეჭდვის მონაცემი (AppMimosiGe#15). ორგანიზაცია და ხელმომწერი ბრძანებიდან
///     მოდის, არა კონფიგურაციიდან
/// </summary>
public sealed record SalaryDayOrderPrintResponse(
    int Id,
    string Number,
    DateTime IssueDate,
    DateTime OrderDate,
    string OrganizationName,
    string SignerTitle,
    string SignerName,
    int SalaryDay,
    int MonthKind,
    IReadOnlyList<int> OfficialNonWorkingWeekDayIds,
    IReadOnlyList<int> OwnNonWorkingWeekDayIds);
