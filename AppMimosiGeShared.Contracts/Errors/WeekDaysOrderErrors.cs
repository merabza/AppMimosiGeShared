using System;
using System.Globalization;
using SystemTools.SharedKernel;

namespace AppMimosiGeShared.Contracts.Errors;

//კვირის დღეების ბრძანებების შეცდომები (AppMimosiGe#16)
public static class WeekDaysOrderErrors
{
    public static Error WeekDaysOrderNotFound =>
        Error.NotFound(nameof(WeekDaysOrderNotFound), "კვირის დღეების ბრძანება ვერ მოიძებნა");

    public static Error EffectiveDateIsRequired =>
        Error.Problem(nameof(EffectiveDateIsRequired), "ამოქმედების თარიღი შევსებული უნდა იყოს");

    public static Error WeekDaysAreInvalid =>
        Error.Problem(nameof(WeekDaysAreInvalid), "ბრძანებაში კვირის შვიდივე დღე ზუსტად ერთხელ უნდა იყოს");

    public static Error NoWorkingWeekDay =>
        Error.Problem(nameof(NoWorkingWeekDay), "ცენტრისთვის კვირის ერთი დღე მაინც სამუშაო უნდა იყოს");

    public static Error EffectiveDateIsUsed =>
        Error.Conflict(nameof(EffectiveDateIsUsed), "ამ თარიღიდან კვირის დღეების სხვა ბრძანება უკვე მოქმედებს");

    public static Error WeekDaysOrderSavedConcurrently =>
        Error.Conflict(nameof(WeekDaysOrderSavedConcurrently),
            "ბრძანება ამავე დროს სხვამაც შეინახა: გვერდი განაახლეთ და თავიდან სცადეთ");

    public static Error SalaryIsPaid(DateTime chargeDate, DateTime transferDate)
    {
        return Error.Conflict(nameof(SalaryIsPaid),
            string.Create(CultureInfo.InvariantCulture,
                $"ბრძანება იმ თვეშიც მოქმედებს, რომლის ხელფასიც უკვე გაცემულია (უწყისი: დარიცხვა {chargeDate:dd.MM.yyyy}, გადარიცხვა {transferDate:dd.MM.yyyy}), ამიტომ ვერ შეინახება და ვერ წაიშლება"));
    }
}
