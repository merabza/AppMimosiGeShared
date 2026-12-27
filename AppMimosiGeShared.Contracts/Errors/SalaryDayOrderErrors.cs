using System;
using System.Globalization;
using SystemTools.SharedKernel;

namespace AppMimosiGeShared.Contracts.Errors;

//ხელფასის დარიცხვის რიცხვის ბრძანებების შეცდომები (AppMimosiGe#15)
public static class SalaryDayOrderErrors
{
    public static Error SalaryDayOrderNotFound =>
        Error.NotFound(nameof(SalaryDayOrderNotFound), "ხელფასის დარიცხვის რიცხვის ბრძანება ვერ მოიძებნა");

    public static Error EffectiveDateIsRequired =>
        Error.Problem(nameof(EffectiveDateIsRequired), "თარიღი, რომლიდანაც ბრძანება მოქმედებს, შევსებული უნდა იყოს");

    public static Error SalaryDayIsInvalid =>
        Error.Problem(nameof(SalaryDayIsInvalid), "ხელფასის დარიცხვის რიცხვი 1-დან 31-მდე უნდა იყოს");

    public static Error MonthKindIsInvalid =>
        Error.Problem(nameof(MonthKindIsInvalid), "ხელფასის თვე არასწორია: 1 წინა თვე, 2 მიმდინარე თვე");

    public static Error CurrentMonthIsNotSupported =>
        Error.Problem(nameof(CurrentMonthIsNotSupported), "მიმდინარე თვით დარიცხვა არ შეიძლება");

    public static Error NonWorkingWeekDaysAreInvalid =>
        Error.Problem(nameof(NonWorkingWeekDaysAreInvalid),
            "არასამუშაო კვირის დღეები 1-დან (ორშაბათი) 7-მდე (კვირა) უნდა იყოს, თითო მხოლოდ ერთხელ");

    //სამუშაო დღის გარეშე გადარიცხვის თარიღი ვერ განისაზღვრება
    public static Error OfficialWorkingWeekDayIsRequired =>
        Error.Problem(nameof(OfficialWorkingWeekDayIsRequired),
            "კვირის ერთი დღე მაინც ოფიციალურად სამუშაო უნდა იყოს");

    public static Error EffectiveDateIsTaken =>
        Error.Conflict(nameof(EffectiveDateIsTaken),
            "ამავე თარიღიდან ხელფასის დარიცხვის რიცხვის სხვა ბრძანება უკვე მოქმედებს");

    public static Error SalaryDayOrderIsLocked(DateTime chargeDate, DateTime transferDate)
    {
        return Error.Conflict(nameof(SalaryDayOrderIsLocked),
            string.Create(CultureInfo.InvariantCulture,
                $"ამ ბრძანების მოქმედების პერიოდის ხელფასი უკვე გაცემულია (უწყისი: დარიცხვა {chargeDate:dd.MM.yyyy}, გადარიცხვა {transferDate:dd.MM.yyyy}), ამიტომ ბრძანება ვეღარ შეიცვლება და ვეღარ წაიშლება"));
    }
}
