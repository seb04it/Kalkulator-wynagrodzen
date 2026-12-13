namespace Money_Counter;

/// <summary>
/// All UI texts: key = (Polish, English). To add a text, add one line here and use
/// {local:Tr Key} in XAML or Loc.T("Key") / Loc.F("Key", args) in C#.
/// </summary>
public static class LocStrings
{
    public static readonly string[] MonthsPl =
    {
        "Styczeń", "Luty", "Marzec", "Kwiecień", "Maj", "Czerwiec",
        "Lipiec", "Sierpień", "Wrzesień", "Październik", "Listopad", "Grudzień"
    };

    public static readonly string[] MonthsEn =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December"
    };

    public static readonly string[] WeekdaysPl = { "Pn", "Wt", "Śr", "Cz", "Pt", "Sb", "Nd" };
    public static readonly string[] WeekdaysEn = { "Mo", "Tu", "We", "Th", "Fr", "Sa", "Su" };

    public static readonly Dictionary<string, (string Pl, string En)> Texts = new()
    {
        // ---- Navigation / page titles ----
        ["Nav_Basic"] = ("Kalkulator podstawowy", "Basic Calculator"),
        ["Nav_Advanced"] = ("Kalkulator zaawansowany", "Advanced Calculator"),
        ["Nav_Settings"] = ("Ustawienia", "Settings"),

        // ---- Home ----
        ["Main_Tagline"] = ("Kontroluj swoje wynagrodzenie.", "Keep track of your pay."),
        ["Main_Steps"] = ("PLANUJ  •  OBLICZAJ  •  SPRAWDZAJ", "PLAN  •  CALCULATE  •  CHECK"),
        ["Main_Choose"] = ("Wybierz kalkulator", "Choose a calculator"),
        ["Main_ChooseHint"] = ("Wybierz sposób rozliczenia swojego czasu pracy.", "Choose how to settle your working time."),
        ["Main_BasicDesc"] = ("Szybkie obliczenie wypłaty na podstawie godzin i stawki.", "Quick pay estimate based on hours and hourly rate."),
        ["Main_AdvancedDesc"] = ("Kalendarz zmian, nocki oraz niedziele i święta.", "Shift calendar, night work, Sundays and holidays."),
        ["Main_SettingsDesc"] = ("Wygląd, język i preferencje aplikacji.", "Appearance, language and app preferences."),
        ["Main_Footer"] = ("Twoje dane pozostają na urządzeniu. Wyniki mają charakter szacunkowy.", "Your data stays on your device. Results are estimates only."),

        // ---- Shared by both calculators ----
        ["Common_Period"] = ("Okres rozliczenia", "Billing period"),
        ["Common_Month"] = ("Miesiąc", "Month"),
        ["Common_PickMonth"] = ("Wybierz miesiąc", "Select month"),
        ["Common_Year"] = ("Rok", "Year"),
        ["Common_PickYear"] = ("Wybierz rok", "Select year"),
        ["Common_Rate"] = ("Stawka godzinowa brutto (zł)", "Gross hourly rate (PLN)"),
        ["Common_RatePh"] = ("Np. 32,50", "E.g. 32.50"),
        ["Common_MinWage"] = ("Minimalne wynagrodzenie miesięczne brutto (zł)", "Minimum monthly gross wage (PLN)"),
        ["Common_Deductions"] = ("Szacunkowe potrącenia (%)", "Estimated deductions (%)"),
        ["Common_DeductionsPh"] = ("Np. 21,65", "E.g. 21.65"),
        ["Common_DeductionsHint"] = ("Wpisz swój procent potrąceń na podstawie wcześniejszych wypłat brutto i netto.", "Enter your deduction percentage based on your previous gross and net payslips."),
        ["Common_Summary"] = ("Podsumowanie", "Summary"),

        // ---- Basic calculator ----
        ["Basic_Subtitle"] = ("Szybko oszacuj miesięczne wynagrodzenie.", "Quickly estimate your monthly pay."),
        ["Basic_WorkTime"] = ("Czas pracy i stawka", "Working time and rate"),
        ["Basic_Hours"] = ("Liczba przepracowanych godzin", "Hours worked"),
        ["Basic_HoursPh"] = ("Np. 168", "E.g. 168"),
        ["Basic_NightHours"] = ("Liczba godzin nocnych", "Night hours"),
        ["Basic_NightPh"] = ("Np. 40", "E.g. 40"),
        ["Basic_Extras"] = ("Dodatki i potrącenia", "Premiums and deductions"),
        ["Basic_MinWageHint"] = ("Zmień tę kwotę, jeśli obliczasz miesiąc z innego roku.", "Change this amount if you are calculating a month from another year."),
        ["Basic_Calculate"] = ("OBLICZ WYNAGRODZENIE", "CALCULATE PAY"),

        // ---- Advanced calculator ----
        ["Adv_Subtitle"] = ("Kalendarz zmian i rozliczenie dodatków.", "Shift calendar and premium settlement."),
        ["Adv_Calendar"] = ("Kalendarz pracy", "Work calendar"),
        ["Adv_CalendarHint"] = ("Dotknij wybranego dnia, aby przypisać zmianę. Zaznaczenia są zapisywane na urządzeniu.", "Tap a day to assign a shift. Your selections are saved on this device."),
        ["Shift_1"] = ("I zmiana", "1st shift"),
        ["Shift_2"] = ("II zmiana", "2nd shift"),
        ["Shift_3"] = ("III zmiana", "3rd shift"),
        ["Shift_1_Short"] = ("I zm.", "1st"),
        ["Shift_2_Short"] = ("II zm.", "2nd"),
        ["Shift_3_Short"] = ("III zm.", "3rd"),
        ["Adv_SundayHoliday"] = ("Niedziela / święto", "Sunday / holiday"),
        ["Adv_Data"] = ("Dane do obliczeń", "Calculation data"),
        ["Adv_Bonus"] = ("Premie i bonusy brutto (zł)", "Gross bonuses (PLN)"),
        ["Adv_BonusPh"] = ("Np. 800 (opcjonalnie)", "E.g. 800 (optional)"),
        ["Adv_MinWageHint"] = ("4806 zł obowiązuje w 2026 r. Dla innego roku wpisz właściwą kwotę.", "PLN 4806 applies in 2026. For another year, enter the correct amount."),
        ["Adv_Calculate"] = ("OBLICZ WYNAGRODZENIE ZA MIESIĄC", "CALCULATE PAY FOR THE MONTH"),
        ["Adv_Clear"] = ("Wyczyść zaznaczenia w tym miesiącu", "Clear selections in this month"),
        ["Adv_SummaryMonth"] = ("Podsumowanie miesiąca", "Monthly summary"),
        ["Adv_Disclaimer"] = ("Wynik jest szacunkiem. Sprawdź zasady rozliczania dodatków i potrąceń obowiązujące u pracodawcy.", "The result is an estimate. Check the rules for premiums and deductions applied by your employer."),
        ["Cal_Free"] = ("Wolne", "Off"),
        ["Cal_Cancel"] = ("Anuluj", "Cancel"),
        ["Cal_ChooseShift"] = ("{0} - wybierz zmianę", "{0} - choose a shift"),
        ["Adv_Cleared"] = ("Zaznaczenia w wybranym miesiącu zostały wyczyszczone.", "Selections in the chosen month have been cleared."),

        // ---- Validation messages ----
        ["Err_PickPeriod"] = ("Wybierz miesiąc i rok.", "Select a month and a year."),
        ["Err_Hours"] = ("Podaj poprawną liczbę godzin pracy.", "Enter a valid number of hours worked."),
        ["Err_Rate"] = ("Podaj poprawną stawkę godzinową.", "Enter a valid hourly rate."),
        ["Err_RateGross"] = ("Podaj poprawną stawkę godzinową brutto.", "Enter a valid gross hourly rate."),
        ["Err_NightHours"] = ("Liczba godzin nocnych musi być od 0 do liczby godzin pracy.", "Night hours must be between 0 and the number of hours worked."),
        ["Err_MinWage"] = ("Podaj prawidłową kwotę minimalnego wynagrodzenia.", "Enter a valid minimum wage amount."),
        ["Err_Deductions"] = ("Podaj prawidłowy % różnicy wypłat brutto netto", "Enter a valid percentage difference between gross and net pay."),
        ["Err_Bonus"] = ("Podaj prawidłową sumę dodatków i/lub premii", "Enter a valid total of bonuses and/or premiums."),
        ["Err_Nominal"] = ("Nie udało się ustalić wymiaru czasu pracy dla tego miesiąca.", "Could not determine the working time norm for this month."),

        // ---- Results ----
        ["Res_Nominal"] = ("Wymiar czasu pracy: {0} h", "Working time norm: {0} h"),
        ["Res_BasePay"] = ("Wynagrodzenie podstawowe brutto: {0}", "Gross base pay: {0}"),
        ["Res_Night"] = ("Dodatek nocny 20%: {0}", "Night premium 20%: {0}"),
        ["Res_GrossBasic"] = ("Razem brutto (szacunek): {0}", "Total gross (estimate): {0}"),
        ["Res_Net"] = ("Netto - szacunek po odjęciu {0}% podatku: {1}", "Net - estimate after deducting {0}% tax: {1}"),
        ["Res_AdvTitle"] = ("Podsumowanie: {0} {1}", "Summary: {0} {1}"),
        ["Res_Shifts"] = ("Zmiany, które przypadają na ten miesiąc: {0}", "Shifts falling in this month: {0}"),
        ["Res_TotalHours"] = ("Godziny pracy w miesiącu: {0:0.##} h", "Hours worked in the month: {0:0.##} h"),
        ["Res_NightHours"] = ("W tym godziny nocne: {0:0.##} h", "Of which night hours: {0:0.##} h"),
        ["Res_SunHolHours"] = ("Godziny w niedziele/święta (okno 06:00–06:00): {0:0.##} h", "Hours on Sundays/holidays (06:00–06:00 window): {0:0.##} h"),
        ["Res_NominalMonth"] = ("Nominalny wymiar miesiąca: {0} h", "Nominal working time for the month: {0} h"),
        ["Res_SunHolPremium"] = ("Dodatek niedzielno-świąteczny 100%: {0}", "Sunday/holiday premium 100%: {0}"),
        ["Res_GrossAdv"] = ("Razem brutto — szacunek z dodatkiem niedzielno-świątecznych 100% i nocnym 20%: {0}", "Total gross — estimate including 100% Sunday/holiday and 20% night premiums: {0}"),

        // ---- Settings ----
        ["Set_Subtitle"] = ("Dostosuj wygląd i język Money Counter.", "Customize the appearance and language of Money Counter."),
        ["Set_Appearance"] = ("Wygląd", "Appearance"),
        ["Set_AppearanceHint"] = ("Wybierz motyw aplikacji.", "Choose the app theme."),
        ["Set_ThemeSystem"] = ("Zgodnie z ustawieniami systemu", "Follow system settings"),
        ["Set_ThemeLight"] = ("Jasny", "Light"),
        ["Set_ThemeDark"] = ("Ciemny", "Dark"),
        ["Set_ThemeSystemDesc"] = ("Aplikacja korzysta z motywu systemowego (obecnie: {0}).", "The app follows the system theme (currently: {0})."),
        ["Set_ThemeNowDark"] = ("ciemny", "dark"),
        ["Set_ThemeNowLight"] = ("jasny", "light"),
        ["Set_ThemeAlwaysDark"] = ("Aplikacja zawsze używa ciemnego motywu.", "The app always uses the dark theme."),
        ["Set_ThemeAlwaysLight"] = ("Aplikacja zawsze używa jasnego motywu.", "The app always uses the light theme."),
        ["Set_Language"] = ("Język", "Language"),
        ["Set_LanguageHint"] = ("Wybierz język aplikacji.", "Choose the app language."),
        ["Set_Footer"] = ("Ustawienia zapisują się automatycznie i zostaną zachowane po ponownym uruchomieniu aplikacji.", "Settings are saved automatically and kept after restarting the app."),
    };
}
