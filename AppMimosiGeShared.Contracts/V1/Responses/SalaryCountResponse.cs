using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     გამოთვლის შედეგი: შექმნილი ჩატარებული გაკვეთილების მდგენელები, სტრიქონები, დეტალები და ბრძანებით დანიშნული
///     ხელფასის მდგენელები. TuitionDeductionsCount: ხელფასიდან დაკავებული სწავლის საფასურები (AppMimosiGe#14).
///     ManualDeductionEmployees: თანამშრომლები, რომლებსაც სწავლის საფასურის ბრძანებაც აქვთ და ხელით ჩაწერილი
///     გამოქვითვაც (საფასური შეიძლება ორჯერ იყოს დაკავებული).
///     MonthsToRecount: იმავე წლის შემდეგი, უკვე დათვლილი უწყისების ხელფასის თვეები, რომელთა დაუბეგრავი მინიმუმის
///     ნაშთი ამ გამოთვლამ შეცვალა (AppMimosiGe#17)
/// </summary>
public sealed record SalaryCountResponse(
    int LessonPartsCount,
    int LinesCount,
    int DetailsCount,
    int OrderPartsCount,
    int TuitionDeductionsCount,
    IReadOnlyList<string> ManualDeductionEmployees,
    IReadOnlyList<DateTime> MonthsToRecount);
