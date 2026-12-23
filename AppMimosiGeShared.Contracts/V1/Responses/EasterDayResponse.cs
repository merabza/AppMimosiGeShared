using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     სააღდგომო დღე. IsAdded: ახლა დაემატა; false: ეს თარიღი უქმე დღეებში უკვე იყო და არ შეცვლილა
/// </summary>
public sealed record EasterDayResponse(DateTime Date, string Name, bool IsAdded);
