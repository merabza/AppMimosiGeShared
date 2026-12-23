namespace AppMimosiGeShared.Contracts.V1.Requests;

/// <summary>
///     კვირის დღე ბრძანებაში. WeekDayId: 1 = ორშაბათი … 7 = კვირა; IsOfficial: ოფიციალური დასვენება, IsOwn: ცენტრის
/// </summary>
public sealed record WeekDaysOrderDayRequest(int WeekDayId, bool IsOfficial, bool IsOwn);
