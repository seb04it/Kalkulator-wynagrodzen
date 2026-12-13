namespace Money_Counter;

public partial class BasicCalculatorPage : ContentPage
{
    private readonly int[] _years;

    public BasicCalculatorPage()
    {
        InitializeComponent();

        MonthPicker.ItemsSource = PayrollMath.MonthNames;
        _years = Enumerable.Range(DateTime.Today.Year - 2, 13).ToArray();
        YearPicker.ItemsSource = _years.Select(y => y.ToString()).ToArray();

        MonthPicker.SelectedIndex = DateTime.Today.Month - 1;
        YearPicker.SelectedIndex = Array.IndexOf(_years, DateTime.Today.Year);
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (MonthPicker.SelectedIndex < 0 || YearPicker.SelectedIndex < 0)
        {
            ResultLabel.Text = Loc.T("Err_PickPeriod");
            return;
        }

        if (!PayrollMath.TryParseDecimal(HoursEntry.Text, out decimal hours) || hours < 0)
        {
            ResultLabel.Text = Loc.T("Err_Hours");
            return;
        }

        if (!PayrollMath.TryParseDecimal(RateEntry.Text, out decimal rate) || rate < 0)
        {
            ResultLabel.Text = Loc.T("Err_Rate");
            return;
        }

        if (!PayrollMath.TryParseDecimal(NightHoursEntry.Text, out decimal nightHours)
            || nightHours < 0 || nightHours > hours)
        {
            ResultLabel.Text = Loc.T("Err_NightHours");
            return;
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

        int year = _years[YearPicker.SelectedIndex];
        int month = MonthPicker.SelectedIndex + 1;
        int nominalHours = PayrollMath.GetNominalMonthlyHours(year, month);
        if (nominalHours <= 0)
        {
            ResultLabel.Text = Loc.T("Err_Nominal");
            return;
        }

        decimal basePay = hours * rate;
        decimal nightPremium = PayrollMath.CalculateNightPremium(nightHours, minimumWage, year, month);
        decimal grossSalary = basePay + nightPremium;
        decimal netSalary = PayrollMath.CalculateNet(grossSalary, tax);
        ResultLabel.Text = string.Join(Environment.NewLine,
            Loc.F("Res_Nominal", nominalHours),
            Loc.F("Res_BasePay", Loc.Money(basePay)),
            Loc.F("Res_Night", Loc.Money(nightPremium)),
            Loc.F("Res_GrossBasic", Loc.Money(grossSalary)),
            Loc.F("Res_Net", tax.ToString("0.##", Loc.Culture), Loc.Money(netSalary)))
            + Environment.NewLine;
    }
}
