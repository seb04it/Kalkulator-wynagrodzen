using System.Globalization;
using System.Text.Json;

namespace Money_Counter;

public partial class AdvancedCalculatorPage : ContentPage
{
    private const string StorageKey = "Money_Counter.Zmiany.v1";
    private readonly int[] _years;
    private Dictionary<string, int> _savedShifts = new();
    public AdvancedCalculatorPage()
    {
        InitializeComponent();
        LoadShifts();

        MonthPicker.ItemsSource = PayrollMath.MonthNames;
        _years = Enumerable.Range(DateTime.Today.Year - 2, 13).ToArray();
        YearPicker.ItemsSource = _years.Select(y => y.ToString()).ToArray();
        MonthPicker.SelectedIndex = DateTime.Today.Month - 1;
        YearPicker.SelectedIndex = Array.IndexOf(_years, DateTime.Today.Year);

        MonthPicker.SelectedIndexChanged += OnPeriodChanged;
        YearPicker.SelectedIndexChanged += OnPeriodChanged;

        BuildCalendar();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BuildCalendar();
    }

    private void OnPeriodChanged(object? sender, EventArgs e)
    {
        BuildCalendar();
    }

    private int SelectedYear => _years[YearPicker.SelectedIndex];
    private int SelectedMonth => MonthPicker.SelectedIndex + 1;

    private void BuildCalendar()
    {
        if (MonthPicker.SelectedIndex < 0 || YearPicker.SelectedIndex < 0)
            return;

        CalendarGrid.Children.Clear();
        CalendarGrid.RowDefinitions.Clear();
        CalendarGrid.ColumnDefinitions.Clear();

        for (int col = 0; col < 7; col++)
            CalendarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

        for (int row = 0; row < 7; row++)
            CalendarGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        string[] weekdays = Loc.ShortWeekdays;
        for (int col = 0; col < 7; col++)
        {
            var header = new Label
            {
                Text = weekdays[col],
                FontAttributes = FontAttributes.Bold,
                FontSize = 12,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            };
            CalendarGrid.Children.Add(header);
            Grid.SetRow(header, 0);
            Grid.SetColumn(header, col);
        }

        int year = SelectedYear;
        int month = SelectedMonth;
        DateTime firstDay = new DateTime(year, month, 1);
        int offset = ((int)firstDay.DayOfWeek + 6) % 7; //poniedziałek = 0
        int daysInMonth = DateTime.DaysInMonth(year, month);
        HashSet<DateTime> holidays = PayrollMath.GetPolishHolidays(year);
        Application? app = Application.Current;
        bool isDarkTheme = app is not null &&
            (app.UserAppTheme == AppTheme.Dark ||
             (app.UserAppTheme == AppTheme.Unspecified && app.RequestedTheme == AppTheme.Dark));

        for (int cell = 0; cell < 42; cell++)
        {
            int dayNumber = cell - offset + 1;
            if (dayNumber < 1 || dayNumber > daysInMonth)
                continue;

            DateTime date = new DateTime(year, month, dayNumber);
            string key = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            int shiftCode = _savedShifts.TryGetValue(key, out int savedCode) ? savedCode : 0;
            bool isHoliday = holidays.Contains(date.Date);
            bool isSunday = date.DayOfWeek == DayOfWeek.Sunday;

            string shiftLabel = shiftCode switch
            {
                1 => Loc.T("Shift_1_Short"),
                2 => Loc.T("Shift_2_Short"),
                3 => Loc.T("Shift_3_Short"),
                _ => Loc.T("Cal_Free")
            };

            string marker = isHoliday ? " ★" : (isSunday ? " ●" : "");
            Color background = shiftCode switch
            {
                1 => Color.FromArgb(isDarkTheme ? "#263D57" : "#E8F0FB"),
                2 => Color.FromArgb(isDarkTheme ? "#1D4638" : "#E7F7F0"),
                3 => Color.FromArgb(isDarkTheme ? "#3A3054" : "#F0EAFE"),
                _ when isHoliday || isSunday => Color.FromArgb(isDarkTheme ? "#482C32" : "#FCEBEC"),
                _ => Color.FromArgb(isDarkTheme ? "#253446" : "#F1F1F1")
            };

            var dayButton = new Button
            {
                Text = $"{dayNumber}{marker}\n{shiftLabel}",
                FontSize = 10,
                Padding = new Thickness(1),
                HeightRequest = 56,
                CornerRadius = 7,
                BackgroundColor = background,
                TextColor = Color.FromArgb(isDarkTheme ? "#F3F6FA" : "#172D45"),
                BorderColor = (isHoliday || isSunday)
                    ? Color.FromArgb(isDarkTheme ? "#C97070" : "#D97775")
                    : Color.FromArgb(isDarkTheme ? "#40556B" : "#DCE4ED"),
                BorderWidth = (isHoliday || isSunday) ? 1.5 : 0.5,
                CommandParameter = date
            };
            dayButton.Clicked += OnDayTapped;

            CalendarGrid.Children.Add(dayButton);
            Grid.SetRow(dayButton, (cell / 7) + 1);
            Grid.SetColumn(dayButton, cell % 7);
        }
    }

    private async void OnDayTapped(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not DateTime date)
            return;

        // Nazwy opcji są pobierane z aktualnego języka i używane zarówno w menu, jak i przy sprawdzaniu wyboru.
        string freeChoice = Loc.T("Cal_Free");
        string firstShiftChoice = Loc.T("Shift_1");
        string secondShiftChoice = Loc.T("Shift_2");
        string thirdShiftChoice = Loc.T("Shift_3");
        string cancelChoice = Loc.T("Cal_Cancel");

        string? choice = await DisplayActionSheetAsync(
            Loc.F("Cal_ChooseShift", date.ToString("dd.MM.yyyy dddd", Loc.Culture)),
            cancelChoice,
            null,
            freeChoice,
            firstShiftChoice,
            secondShiftChoice,
            thirdShiftChoice);

        // Anulowanie lub zamknięcie menu nie zmienia zapisanej zmiany.
        if (string.IsNullOrWhiteSpace(choice) || choice == cancelChoice)
            return;

        int shiftCode =
            choice == freeChoice ? 0 :
            choice == firstShiftChoice ? 1 :
            choice == secondShiftChoice ? 2 :
            choice == thirdShiftChoice ? 3 : -1;

        // Zabezpieczenie na wypadek otrzymania nieoczekiwanej wartości.
        if (shiftCode < 0)
            return;

        string key = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        if (shiftCode == 0)
            _savedShifts.Remove(key);
        else
            _savedShifts[key] = shiftCode;

        SaveShifts();
        BuildCalendar();
    }

    private void OnClearMonthClicked(object? sender, EventArgs e)
    {
        DateTime first = new DateTime(SelectedYear, SelectedMonth, 1);
        DateTime last = first.AddMonths(1);

        for (DateTime date = first; date < last; date = date.AddDays(1))
            _savedShifts.Remove(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        SaveShifts();
        BuildCalendar();
        ResultLabel.Text = Loc.T("Adv_Cleared");
    }

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        if (!PayrollMath.TryParseDecimal(RateEntry.Text, out decimal hourlyRate) || hourlyRate < 0)
        {
            ResultLabel.Text = Loc.T("Err_RateGross");
            return;
        }

        decimal bonuses = 0;

        if (!string.IsNullOrWhiteSpace(BonusEntry.Text))
        {
            if (!PayrollMath.TryParseDecimal(BonusEntry.Text, out bonuses) || bonuses < 0)
            {
                ResultLabel.Text = Loc.T("Err_Bonus");
                return;
            }
        }


        if (!PayrollMath.TryParseDecimal(MinimumWageEntry.Text, out decimal minimumWage) || minimumWage <= 0)
        {
            ResultLabel.Text = Loc.T("Err_MinWage");
            return;
        }


        if (!PayrollMath.TryParseDecimal(TaxEntry.Text, out decimal tax) || tax < 0m || tax > 100m)
        {
            ResultLabel.Text = Loc.T("Err_Deductions");
            return;
        }



        int year = SelectedYear;
        int month = SelectedMonth;
        int nominalHours = PayrollMath.GetNominalMonthlyHours(year, month);
        if (nominalHours <= 0)
        {
            ResultLabel.Text = Loc.T("Err_Nominal");
            return;
        }

        DateTime periodStart = new DateTime(year, month, 1);
        DateTime periodEnd = periodStart.AddMonths(1);
        HashSet<DateTime> holidays = PayrollMath.GetPolishHolidays(year);

        decimal totalHours = 0m;
        decimal nightHours = 0m;
        decimal sundayHolidayHours = 0m;
        int shiftsTouchingMonth = 0;

        foreach (var item in _savedShifts)
        {
            if (!DateTime.TryParseExact(item.Key, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime shiftDate))
                continue;

            if (item.Value < 1 || item.Value > 3)
                continue;

            (DateTime shiftStart, DateTime shiftEnd) = GetShiftInterval(shiftDate, item.Value);
            DateTime clippedStart = LaterOf(shiftStart, periodStart);
            DateTime clippedEnd = EarlierOf(shiftEnd, periodEnd);
            if (clippedEnd <= clippedStart)
                continue;

            shiftsTouchingMonth++;
            decimal hoursInMonth = (decimal)(clippedEnd - clippedStart).TotalHours;
            totalHours += hoursInMonth;

            // III zmiana w całości przypada na porę nocną 22:00–06:00.
            if (item.Value == 3)
                nightHours += hoursInMonth;

            // Niedziela/święto jest domyślnie liczone od 06:00 do 06:00 następnego dnia.
            // Przedział jest przycinany do obliczanego miesiąca, więc zmiana na przełomie miesięcy
            // nie jest w całości przypisywana do dnia jej rozpoczęcia.
            for (DateTime specialDate = shiftStart.Date.AddDays(-1);
                 specialDate <= shiftEnd.Date;
                 specialDate = specialDate.AddDays(1))
            {
                if (!PayrollMath.IsSundayOrHoliday(specialDate, holidays))
                    continue;

                DateTime specialStart = specialDate.Date.AddHours(6);
                DateTime specialEnd = specialStart.AddDays(1);
                DateTime overlapStart = LaterOf(LaterOf(shiftStart, specialStart), periodStart);
                DateTime overlapEnd = EarlierOf(EarlierOf(shiftEnd, specialEnd), periodEnd);
                if (overlapEnd > overlapStart)
                    sundayHolidayHours += (decimal)(overlapEnd - overlapStart).TotalHours;
            }
        }

        decimal basePay = totalHours * hourlyRate;
        decimal nightPremium = PayrollMath.CalculateNightPremium(nightHours, minimumWage, year, month);
        decimal sundayHolidayPremium = sundayHolidayHours * hourlyRate;
        decimal grossSalary = basePay + nightPremium + sundayHolidayPremium + bonuses;
        decimal netSalary = PayrollMath.CalculateNet(grossSalary, tax);
        ResultLabel.Text =
            Loc.F("Res_AdvTitle", PayrollMath.MonthNames[month - 1], year) + Environment.NewLine +
            Loc.F("Res_Shifts", shiftsTouchingMonth) + Environment.NewLine +
            Loc.F("Res_TotalHours", totalHours) + Environment.NewLine +
            Loc.F("Res_NightHours", nightHours) + Environment.NewLine +
            Loc.F("Res_SunHolHours", sundayHolidayHours) + Environment.NewLine +
            Loc.F("Res_NominalMonth", nominalHours) + Environment.NewLine + Environment.NewLine +
            Loc.F("Res_BasePay", Loc.Money(basePay)) + Environment.NewLine +
            Loc.F("Res_SunHolPremium", Loc.Money(sundayHolidayPremium)) + Environment.NewLine +
            Loc.F("Res_Night", Loc.Money(nightPremium)) + Environment.NewLine +
            Loc.F("Res_GrossAdv", Loc.Money(grossSalary)) + Environment.NewLine +
            Loc.F("Res_Net", tax.ToString("0.##", Loc.Culture), Loc.Money(netSalary)) + Environment.NewLine;
    }

    private static (DateTime Start, DateTime End) GetShiftInterval(DateTime date, int shiftCode)
    {
        DateTime day = date.Date;
        return shiftCode switch
        {
            1 => (day.AddHours(6), day.AddHours(14)),
            2 => (day.AddHours(14), day.AddHours(22)),
            3 => (day.AddHours(22), day.AddDays(1).AddHours(6)),
            _ => (day, day)
        };
    }

    private static DateTime LaterOf(DateTime first, DateTime second) => first > second ? first : second;
    private static DateTime EarlierOf(DateTime first, DateTime second) => first < second ? first : second;

    private void LoadShifts()
    {
        try
        {
            string json = Preferences.Get(StorageKey, string.Empty);
            if (!string.IsNullOrWhiteSpace(json))
                _savedShifts = JsonSerializer.Deserialize<Dictionary<string, int>>(json) ?? new Dictionary<string, int>();
        }
        catch
        {
            _savedShifts = new Dictionary<string, int>();
        }
    }

    private void SaveShifts()
    {
        Preferences.Set(StorageKey, JsonSerializer.Serialize(_savedShifts));
    }
}