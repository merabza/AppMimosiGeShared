using System;
using System.Globalization;
using SystemTools.SharedKernel;

namespace AppMimosiGeShared.Contracts.Errors;

//ხელფასის ბრძანებების შეცდომები (D223–D230)
public static class SalaryOrderErrors
{
    public static Error SalaryOrderNotFound =>
        Error.NotFound(nameof(SalaryOrderNotFound), "ხელფასის ბრძანება ვერ მოიძებნა");

    public static Error OrderTypeIsInvalid =>
        Error.Problem(nameof(OrderTypeIsInvalid), "ბრძანების სახე არასწორია: 1 დანიშვნა, 2 მოხსნა");

    public static Error OrderTypeCannotChange =>
        Error.Problem(nameof(OrderTypeCannotChange), "ბრძანების სახე არ იცვლება");

    public static Error OrderDateIsRequired =>
        Error.Problem(nameof(OrderDateIsRequired), "ბრძანების თარიღი შევსებული უნდა იყოს");

    public static Error EmployeeIsRequired =>
        Error.Problem(nameof(EmployeeIsRequired), "თანამშრომელი არჩეული უნდა იყოს");

    public static Error EmployeeNotFound =>
        Error.Problem(nameof(EmployeeNotFound), "თანამშრომლის კონტრაქტი ვერ მოიძებნა");

    //ინდ. მეწარმის ფორმულა სხვაა (1%, საპენსიოს გარეშე)
    public static Error EmployeeIsIndividualEntrepreneur =>
        Error.Problem(nameof(EmployeeIsIndividualEntrepreneur),
            "ინდივიდუალურ მეწარმეს ხელფასი ბრძანებით არ ენიშნება");

    public static Error OrderDateBeforeContract =>
        Error.Problem(nameof(OrderDateBeforeContract), "ხელფასი კონტრაქტის თარიღამდე ვერ დაინიშნება");

    public static Error OrderDateAfterContractEnd =>
        Error.Problem(nameof(OrderDateAfterContractEnd),
            "ხელფასის ბრძანების თარიღი კონტრაქტის დასრულების თარიღზე გვიანი ვერ იქნება");

    public static Error SalaryTypeIsRequired =>
        Error.Problem(nameof(SalaryTypeIsRequired), "ხელფასის სახე არჩეული უნდა იყოს");

    public static Error SalaryTypeIsInvalid =>
        Error.Problem(nameof(SalaryTypeIsInvalid),
            "ხელფასის სახე დანამატის ტიპი უნდა იყოს, ჩატარებული გაკვეთილების ხელფასის გარდა");

    public static Error GrossAmountMustBePositive =>
        Error.Problem(nameof(GrossAmountMustBePositive), "დარიცხული ხელფასი დადებითი უნდა იყოს");

    public static Error WorkingWeekDaysAreRequired =>
        Error.Problem(nameof(WorkingWeekDaysAreRequired), "კვირის ერთი სამუშაო დღე მაინც მონიშნული უნდა იყოს");

    public static Error WorkingWeekDaysAreInvalid =>
        Error.Problem(nameof(WorkingWeekDaysAreInvalid),
            "სამუშაო კვირის დღეები 1-დან (ორშაბათი) 7-მდე (კვირა) უნდა იყოს, თითო მხოლოდ ერთხელ");

    public static Error AssignmentIsRequired =>
        Error.Problem(nameof(AssignmentIsRequired), "მოსახსნელი დანიშვნის ბრძანება არჩეული უნდა იყოს");

    public static Error AssignmentNotFound =>
        Error.Problem(nameof(AssignmentNotFound), "დანიშვნის ბრძანება ვერ მოიძებნა");

    public static Error AssignmentAlreadyRemoved =>
        Error.Conflict(nameof(AssignmentAlreadyRemoved), "ამ დანიშვნას მოხსნის ბრძანება უკვე აქვს");

    public static Error RemovalDateMustBeAfterAssignmentDate =>
        Error.Problem(nameof(RemovalDateMustBeAfterAssignmentDate),
            "მოხსნის თარიღი დანიშვნის თარიღზე გვიანი უნდა იყოს");

    public static Error AssignmentHasRemoval =>
        Error.Conflict(nameof(AssignmentHasRemoval),
            "დანიშვნას მოხსნის ბრძანება აქვს, ამიტომ ვეღარ შეიცვლება და ვეღარ წაიშლება: ჯერ მოხსნა წაშალეთ");

    public static Error OrderSavedConcurrently =>
        Error.Conflict(nameof(OrderSavedConcurrently),
            "ბრძანება ამავე დროს სხვამაც შეინახა: გვერდი განაახლეთ და თავიდან სცადეთ");

    //D225: თანხა უწყისის ბადეზეა, რომ უწყისმა ბრძანების თანხა ზუსტად გადაიხადოს
    public static Error GrossAmountIsNotRounded(decimal roundedGrossAmount)
    {
        return Error.Problem(nameof(GrossAmountIsNotRounded),
            string.Create(CultureInfo.InvariantCulture,
                $"დარიცხული ხელფასი უწყისის დამრგვალებას უნდა შეესაბამებოდეს (საპენსიოში ჩართულისთვის 2.50-ის, სხვებისთვის 0.05-ის ჯერადი); უახლოესი ზემოთ: {roundedGrossAmount:0.00}"));
    }

    //D230
    public static Error OrderIsLocked(DateTime chargeDate, DateTime transferDate)
    {
        return Error.Conflict(nameof(OrderIsLocked),
            string.Create(CultureInfo.InvariantCulture,
                $"ამ ბრძანებით დათვლილი ხელფასი უკვე გაცემულია (უწყისი: დარიცხვა {chargeDate:dd.MM.yyyy}, გადარიცხვა {transferDate:dd.MM.yyyy}), ამიტომ ბრძანება ვეღარ შეიცვლება და ვეღარ წაიშლება"));
    }
}
