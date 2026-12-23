using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     წლის სააღდგომო დღეების დაფიქსირების შედეგი
/// </summary>
public sealed record EasterDaysResponse(int Year, IReadOnlyList<EasterDayResponse> Days);
