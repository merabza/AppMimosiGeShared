namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     კვირის დღე ბრძანებაში. WeekDayId: 1 = ორშაბათი … 7 = კვირა; IsOfficial: ოფიციალური დასვენება, IsOwn: ცენტრის
/// </summary>
public sealed record WeekDaysOrderDayResponse(int WeekDayId, bool IsOfficial, bool IsOwn);
