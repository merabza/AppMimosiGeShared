using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის დარიცხვის რიცხვის ბრძანება, სიის სტრიქონიც და რედაქტორის მონაცემიც (AppMimosiGe#15). IsLocked: ამ
///     ბრძანების მოქმედების პერიოდის რომელიმე უწყისის გადარიცხვის თარიღი წარსულშია
/// </summary>
public sealed record SalaryDayOrderResponse(
    int Id,
    string Number,
    DateTime IssueDate,
    DateTime OrderDate,
    int SalaryDay,
    int MonthKind,
    IReadOnlyList<int> OfficialNonWorkingWeekDayIds,
    IReadOnlyList<int> OwnNonWorkingWeekDayIds,
    bool IsLocked);
