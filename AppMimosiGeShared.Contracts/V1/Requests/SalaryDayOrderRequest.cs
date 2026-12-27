using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Requests;

/// <summary>
///     ხელფასის დარიცხვის რიცხვის ბრძანების შექმნის ან შეცვლის მოთხოვნა (AppMimosiGe#15). OrderDate თარიღია, რომლიდანაც
///     ბრძანება მოქმედებს; MonthKind: 1 წინა თვის ხელფასი, 2 მიმდინარე თვის (ჯერ არ ინახება). კვირის დღეები WeekDays-ის
///     Id-ებია (1 = ორშაბათი … 7 = კვირა); null ცარიელი სიაა
/// </summary>
public sealed class SalaryDayOrderRequest
{
    public DateTime? OrderDate { get; init; }
    public int SalaryDay { get; init; }
    public int MonthKind { get; init; }
    public IReadOnlyList<int>? OfficialNonWorkingWeekDayIds { get; init; }
    public IReadOnlyList<int>? OwnNonWorkingWeekDayIds { get; init; }
}
