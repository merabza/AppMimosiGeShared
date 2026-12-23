using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Requests;

/// <summary>
///     კვირის დღეების ბრძანების შექმნის ან შეცვლის მოთხოვნა: ამოქმედების თარიღი და კვირის შვიდივე დღე
/// </summary>
public sealed class WeekDaysOrderRequest
{
    public DateTime? EffectiveDate { get; init; }
    public IReadOnlyList<WeekDaysOrderDayRequest>? Days { get; init; }
}
