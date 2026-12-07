using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

class Account
{
    private string username;
    private string password;
    private string role;
    private string fullName;
    private string contactNumber;
    private string address;

    public string Username
    {
        get { return username; }
        set { username = value; }
    }

    public string Password
    {
        get { return password; }
        set { password = value; }
    }

    public string Role
    {
        get { return role; }
        set { role = value; }
    }

    public string FullName
    {
        get { return fullName; }
        set { fullName = value; }
    }

    public string ContactNumber
    {
        get { return contactNumber; }
        set { contactNumber = value; }
    }

    public string Address
    {
        get { return address; }
        set { address = value; }
    }

    public Account(string username, string password, string role)
    {
        this.username = username;
        this.password = password;
        this.role = role;
        this.fullName = username;
        this.contactNumber = "";
        this.address = "";
    }

    public Account(string username, string password, string role, string fullName, string contactNumber, string address)
    {
        this.username = username;
        this.password = password;
        this.role = role;
        this.fullName = fullName;
        this.contactNumber = contactNumber;
        this.address = address;
    }
}
abstract class FarmRecord
{
    private string date;

    public string Date
    {
        get { return date; }
        set { date = value; }
    }

    public FarmRecord(string date)
    {
        this.date = date;
    }
    public abstract void DisplayRecordInfo();
}


class Flock
{
    private string flockID;
    private int numberOfChickens;
    private string chickenType;

    public string FlockID
    {
        get { return flockID; }
        set { flockID = value; }
    }

    public int NumberOfChickens
    {
        get { return numberOfChickens; }
        set { numberOfChickens = value; }
    }

    public string ChickenType
    {
        get { return chickenType; }
        set { chickenType = value; }
    }

    public Flock(string flockID, int numberOfChickens, string chickenType)
    {
        this.flockID = flockID;
        this.numberOfChickens = numberOfChickens;
        this.chickenType = chickenType;
    }

    public void DisplayFlockInfo()
    {
        Console.WriteLine("Flock ID: " + FlockID);
        Console.WriteLine("Number of Chickens: " + NumberOfChickens);
        Console.WriteLine("Chicken Type: " + ChickenType);
    }
}



class ProductionRecord : FarmRecord
{
    private int eggsCollected;
    private int damagedEggs;
    private int unsellableEggs;
    private string flockID;

    public int EggsCollected
    {
        get { return eggsCollected; }
        set { eggsCollected = value; }
    }

    public int DamagedEggs
    {
        get { return damagedEggs; }
        set { damagedEggs = value; }
    }

    public int UnsellableEggs
    {
        get { return unsellableEggs; }
        set { unsellableEggs = value; }
    }

    public string FlockID
    {
        get { return flockID; }
        set { flockID = value; }
    }

    public ProductionRecord(string date, string flockID, int eggsCollected, int damagedEggs, int unsellableEggs) : base(date)
    {
        this.flockID = flockID;
        this.eggsCollected = eggsCollected;
        this.damagedEggs = damagedEggs;
        this.unsellableEggs = unsellableEggs;
    }

    public int GetGoodEggs()
    {
        return EggsCollected - DamagedEggs - UnsellableEggs;
    }

    public void DisplayProductionInfo()
    {
        Console.WriteLine("Date: " + Date);
        Console.WriteLine("Eggs Collected: " + EggsCollected);
        Console.WriteLine("Damaged Eggs: " + DamagedEggs);
        Console.WriteLine("Unsellable Eggs: " + UnsellableEggs);
        Console.WriteLine("Saleable Eggs: " + GetGoodEggs());
        Console.WriteLine("Flock ID: " + FlockID);
    }

    public override void DisplayRecordInfo()
    {
        DisplayProductionInfo();
    }
}
class FeedRecord : FarmRecord
{
    private double feedUsedKg;
    private double costPerKg;

    public double FeedUsedKg
    {
        get { return feedUsedKg; }
        set { feedUsedKg = value; }
    }
    public double CostPerKg
    {
        get { return costPerKg; }
        set { costPerKg = value; }
    }
    public FeedRecord(string date, double feedUsedKg, double costPerKg) : base(date)
    {
        this.feedUsedKg = feedUsedKg;
        this.costPerKg = costPerKg;
    }
    public double GetTotalFeedCost()
    {
        return FeedUsedKg * CostPerKg;
    }
    public void DisplayFeedInfo()
    {
        Console.WriteLine("Date: " + Date);
        Console.WriteLine("Feed Used (kg): " + FeedUsedKg);
        Console.WriteLine("Cost per kg: " + CostPerKg);
        Console.WriteLine("Total Feed Cost: " + GetTotalFeedCost());
    }

    public override void DisplayRecordInfo()
    {
        DisplayFeedInfo();
    }
}


class EggSale : FarmRecord
{
    private int eggsSold;
    private double pricePerEgg;
    private string receiptNumber;
    private double lateFee;

    // Late fee collected together with this sale (0 for normal sales)
    public double LateFee
    {
        get { return lateFee; }
        set { lateFee = value; }
    }

    public string ReceiptNumber
    {
        get { return receiptNumber; }
        set { receiptNumber = value; }
    }

    public int EggsSold
    {
        get { return eggsSold; }
        set { eggsSold = value; }
    }

    public double PricePerEgg
    {
        get { return pricePerEgg; }
        set { pricePerEgg = value; }
    }

    public EggSale(string date, int eggsSold, double pricePerEgg, string receiptNumber) : base(date)
    {
        this.eggsSold = eggsSold;
        this.pricePerEgg = pricePerEgg;
        this.receiptNumber = receiptNumber;
        this.lateFee = 0;
    }

    public EggSale(string date, int eggsSold, double pricePerEgg, string receiptNumber, double lateFee) : base(date)
    {
        this.eggsSold = eggsSold;
        this.pricePerEgg = pricePerEgg;
        this.receiptNumber = receiptNumber;
        this.lateFee = lateFee;
    }

    public double GetTotalSales()
    {
        return (EggsSold * PricePerEgg) + LateFee;
    }

    public void DisplaySalesInfo()
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("             POULTRY FARM");
        Console.WriteLine("               SALES RECEIPT");
        Console.WriteLine("========================================");
        Console.WriteLine("Receipt No.: " + ReceiptNumber);
        Console.WriteLine("Date:        " + Date);
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("Item:        Chicken Eggs");
        Console.WriteLine("Quantity:    " + EggsSold);
        Console.WriteLine("Price/Egg:   PHP " + PricePerEgg.ToString("F2"));
        if (LateFee > 0)
        {
            Console.WriteLine("Late Fee:    PHP " + LateFee.ToString("F2"));
        }
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("TOTAL:       PHP " + GetTotalSales().ToString("F2"));
        Console.WriteLine("========================================");
        Console.WriteLine("          THANK YOU FOR BUYING!");
        Console.WriteLine("========================================");
    }
    public override void DisplayRecordInfo()
    {
        DisplaySalesInfo();
    }
}


class FarmExpense : FarmRecord
{
    private string expenseName;
    private double amount;

    public string ExpenseName
    {
        get { return expenseName; }
        set { expenseName = value; }
    }

    public double Amount
    {
        get { return amount; }
        set { amount = value; }
    }

    public FarmExpense(string date, string expenseName, double amount) : base(date)
    {
        this.expenseName = expenseName;
        this.amount = amount;
    }

    public void DisplayExpenseInfo()
    {
        Console.WriteLine("Date: " + Date);
        Console.WriteLine("Expense Name: " + ExpenseName);
        Console.WriteLine("Amount: " + Amount);
    }

    public override void DisplayRecordInfo()
    {
        DisplayExpenseInfo();
    }
}

class Order
{
    private string orderNumber;
    private string customerName;
    private string orderDate;
    private string pickupDate;
    private int quantity;
    private double pricePerEgg;
    private string orderStatus;
    private string customerUsername;
    private string fulfillmentType;
    private string deliveryAddress;
    private double deliveryFee;
    private double rescheduleFee;

    public string OrderNumber
    {
        get { return orderNumber; }
        set { orderNumber = value; }
    }

    public string CustomerName
    {
        get { return customerName; }
        set { customerName = value; }
    }

    public string OrderDate
    {
        get { return orderDate; }
        set { orderDate = value; }
    }

    public string PickupDate
    {
        get { return pickupDate; }
        set { pickupDate = value; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }

    public double PricePerEgg
    {
        get { return pricePerEgg; }
        set { pricePerEgg = value; }
    }

    public string OrderStatus
    {
        get { return orderStatus; }
        set { orderStatus = value; }
    }

    public string CustomerUsername
    {
        get { return customerUsername; }
        set { customerUsername = value; }
    }

    public string FulfillmentType
    {
        get { return fulfillmentType; }
        set { fulfillmentType = value; }
    }

    public string DeliveryAddress
    {
        get { return deliveryAddress; }
        set { deliveryAddress = value; }
    }

    public double DeliveryFee
    {
        get { return deliveryFee; }
        set { deliveryFee = value; }
    }

    // Total of all rescheduling fees charged on this order (PHP 50.00 for each confirmed reschedule).
    // Older records do not have this value, so it starts at 0.
    public double RescheduleFee
    {
        get { return rescheduleFee; }
        set { rescheduleFee = value; }
    }

    // Fee charged for every successfully confirmed reschedule (Pickup or Home Delivery)
    public const double RescheduleFeeAmount = 50.00;

    public Order(string orderNumber, string customerName,
        string orderDate, string pickupDate, int quantity,
        double pricePerEgg, string orderStatus)
    {
        this.orderNumber = orderNumber;
        this.customerName = customerName;
        this.orderDate = orderDate;
        this.pickupDate = pickupDate;
        this.quantity = quantity;
        this.pricePerEgg = pricePerEgg;
        this.orderStatus = orderStatus;
        this.customerUsername = "";
        this.fulfillmentType = "Pickup";
        this.deliveryAddress = "";
        this.deliveryFee = 0;
    }

    public Order(string orderNumber, string customerName,
        string orderDate, string pickupDate, int quantity,
        double pricePerEgg, string orderStatus,
        string customerUsername, string fulfillmentType,
        string deliveryAddress, double deliveryFee)
    {
        this.orderNumber = orderNumber;
        this.customerName = customerName;
        this.orderDate = orderDate;
        this.pickupDate = pickupDate;
        this.quantity = quantity;
        this.pricePerEgg = pricePerEgg;
        this.orderStatus = orderStatus;
        this.customerUsername = customerUsername;
        this.fulfillmentType = fulfillmentType;
        this.deliveryAddress = deliveryAddress;
        this.deliveryFee = deliveryFee;
    }

    public double GetEggSubtotal()
    {
        return Quantity * PricePerEgg;
    }

    // Late fee for overdue pickup orders ONLY: PHP 10 for every day past the pickup date
    public const double LateFeePerDay = 10.00;

    public int GetDaysOverdue()
    {
        if (FulfillmentType != "Pickup" || OrderStatus != "Overdue")
        {
            return 0;
        }

        DateTime pickupDateValue;

        if (!DateTime.TryParse(PickupDate, out pickupDateValue))
        {
            return 0;
        }

        int daysLate = (DateTime.Today - pickupDateValue.Date).Days;

        if (daysLate < 1)
        {
            return 0;
        }

        return daysLate;
    }

    public double GetLateFee()
    {
        return GetDaysOverdue() * LateFeePerDay;
    }

    public double GetTotalAmount()
    {
        return (Quantity * PricePerEgg) + DeliveryFee + RescheduleFee + GetLateFee();
    }
}

class Payment
{
    private string orderNumber;
    private string paymentType;
    private double amountPaid;
    private double remainingBalance;
    private string paymentStatus;

    public string OrderNumber
    {
        get { return orderNumber; }
        set { orderNumber = value; }
    }

    public string PaymentType
    {
        get { return paymentType; }
        set { paymentType = value; }
    }

    public double AmountPaid
    {
        get { return amountPaid; }
        set { amountPaid = value; }
    }

    public double RemainingBalance
    {
        get { return remainingBalance; }
        set { remainingBalance = value; }
    }

    public string PaymentStatus
    {
        get { return paymentStatus; }
        set { paymentStatus = value; }
    }

    public Payment(string orderNumber, string paymentType,
        double amountPaid, double remainingBalance,
        string paymentStatus)
    {
        this.orderNumber = orderNumber;
        this.paymentType = paymentType;
        this.amountPaid = amountPaid;
        this.remainingBalance = remainingBalance;
        this.paymentStatus = paymentStatus;
    }
}




// Creates the production graphs with the ScottPlot library (NuGet package "ScottPlot").
// Graphs are saved as PNG files in the "Graphs" folder next to the program.
static class ProductionGraphs
{
    public static void CreateGraphs(List<ProductionRecord> records, DateTime startDate, DateTime endDate)
    {
        // Combine all flocks into one total of eggs collected per day
        SortedDictionary<DateTime, int> dailyTotals = CombineByDay(records);

        Console.WriteLine("\n================ PRODUCTION GRAPHS ================");

        Directory.CreateDirectory("Graphs");

        string rangeText = startDate.ToString("yyyyMMdd") + "-" + endDate.ToString("yyyyMMdd");
        string barPath = Path.Combine("Graphs", "BarGraph_" + rangeText + ".png");
        string polygonPath = Path.Combine("Graphs", "FrequencyPolygon_" + rangeText + ".png");

        try
        {
            CreateBarGraph(dailyTotals, barPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not create the bar graph: " + ex.Message);
        }

        try
        {
            CreateFrequencyPolygon(dailyTotals, polygonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not create the frequency polygon: " + ex.Message);
        }
    }

    // Bar graph: production over time.

    static void CreateBarGraph(SortedDictionary<DateTime, int> dailyTotals, string filePath)
    {
        DateTime firstDay = DateTime.MaxValue;
        DateTime lastDay = DateTime.MinValue;

        foreach (KeyValuePair<DateTime, int> day in dailyTotals)
        {
            if (day.Key < firstDay)
            {
                firstDay = day.Key;
            }

            if (day.Key > lastDay)
            {
                lastDay = day.Key;
            }
        }

        int spanDays = (lastDay - firstDay).Days + 1;

        string periodName;
        string labelFormat;
        string title;
        string xLabel;
        string yLabel;

        if (spanDays <= 31)
        {
            periodName = "Day";
            labelFormat = "MMM dd";
            title = "Daily Egg Production";
            xLabel = "Date";
            yLabel = "Eggs collected";
        }
        else if (spanDays <= 183)
        {
            periodName = "Week";
            labelFormat = "MMM dd";
            title = "Weekly Egg Production";
            xLabel = "Week starting (Monday)";
            yLabel = "Average eggs collected per recorded day";
        }
        else
        {
            periodName = "Month";
            labelFormat = "MMM yyyy";
            title = "Monthly Egg Production";
            xLabel = "Month";
            yLabel = "Average eggs collected per recorded day";
        }

        // Group the daily totals into periods
        SortedDictionary<DateTime, int> periodTotals = new SortedDictionary<DateTime, int>();
        SortedDictionary<DateTime, int> periodDays = new SortedDictionary<DateTime, int>();

        foreach (KeyValuePair<DateTime, int> day in dailyTotals)
        {
            DateTime periodStart = GetPeriodStart(day.Key, periodName);

            if (periodTotals.ContainsKey(periodStart))
            {
                periodTotals[periodStart] += day.Value;
                periodDays[periodStart] += 1;
            }
            else
            {
                periodTotals.Add(periodStart, day.Value);
                periodDays.Add(periodStart, 1);
            }
        }

        int barCount = periodTotals.Count;
        double[] values = new double[barCount];
        string[] labels = new string[barCount];

        if (periodName != "Day")
        {
            Console.WriteLine("\nBar graph data (" + periodName.ToLower() + "ly average):");
            Console.WriteLine("{0,-14}{1,14}{2,20}", periodName, "Days recorded", "Avg eggs per day");
        }

        int index = 0;

        foreach (KeyValuePair<DateTime, int> period in periodTotals)
        {
            int recordedDays = periodDays[period.Key];

            if (periodName == "Day")
            {
                values[index] = period.Value;
            }
            else
            {
                values[index] = (double)period.Value / recordedDays;
            }

            labels[index] = period.Key.ToString(labelFormat, CultureInfo.InvariantCulture);

            if (periodName != "Day")
            {
                Console.WriteLine("{0,-14}{1,14}{2,20}", labels[index], recordedDays, values[index].ToString("F1"));
            }

            index++;
        }

        // Only label about 12 bars so the axis stays readable
        int labelStep = (int)Math.Ceiling(barCount / 12.0);
        List<ScottPlot.Tick> tickList = new List<ScottPlot.Tick>();

        for (int i = 0; i < barCount; i++)
        {
            if (i % labelStep == 0)
            {
                tickList.Add(new ScottPlot.Tick(i, labels[i]));
            }
        }

        SaveBarGraph(values, tickList, title, xLabel, yLabel, filePath);
    }

    // Frequency polygon: how often each level of daily production happened.
    // Daily totals are grouped into classes, then the class frequencies are
    // plotted at the class midpoints and joined by a line (with an empty class at each end).
    static void CreateFrequencyPolygon(SortedDictionary<DateTime, int> dailyTotals, string filePath)
    {
        int dayCount = dailyTotals.Count;

        if (dayCount < 2)
        {
            Console.WriteLine("\nA frequency polygon needs at least 2 days of production records.");
            return;
        }

        int minEggs = int.MaxValue;
        int maxEggs = int.MinValue;

        foreach (KeyValuePair<DateTime, int> day in dailyTotals)
        {
            if (day.Value < minEggs)
            {
                minEggs = day.Value;
            }

            if (day.Value > maxEggs)
            {
                maxEggs = day.Value;
            }
        }

        // Number of classes (Sturges' rule) and class width
        int classCount = (int)Math.Ceiling(1 + 3.322 * Math.Log10(dayCount));

        if (classCount < 3)
        {
            classCount = 3;
        }

        int classWidth = (int)Math.Ceiling((maxEggs - minEggs + 1.0) / classCount);

        if (classWidth >= 5)
        {
            classWidth = (int)(Math.Ceiling(classWidth / 5.0) * 5);
        }

        int lowerStart = (minEggs / classWidth) * classWidth;
        int totalClasses = (maxEggs - lowerStart) / classWidth + 1;

        int[] frequencies = new int[totalClasses];

        foreach (KeyValuePair<DateTime, int> day in dailyTotals)
        {
            frequencies[(day.Value - lowerStart) / classWidth]++;
        }

        // Frequency table
        Console.WriteLine("\nFrequency distribution of daily egg production:");
        Console.WriteLine("{0,-18}{1,12}{2,18}", "Class (eggs/day)", "Midpoint", "Frequency (days)");

        // Polygon points: one empty class before the first and after the last
        double[] xs = new double[totalClasses + 2];
        double[] ys = new double[totalClasses + 2];

        for (int i = 0; i < totalClasses; i++)
        {
            int lower = lowerStart + i * classWidth;
            int upper = lower + classWidth - 1;
            double midpoint = lower + (classWidth - 1) / 2.0;

            Console.WriteLine("{0,-18}{1,12}{2,18}", lower + " - " + upper, midpoint.ToString("F1"), frequencies[i]);

            xs[i + 1] = midpoint;
            ys[i + 1] = frequencies[i];
        }

        xs[0] = xs[1] - classWidth;
        ys[0] = 0;
        xs[totalClasses + 1] = xs[totalClasses] + classWidth;
        ys[totalClasses + 1] = 0;

        ScottPlot.Plot plt = new ScottPlot.Plot();
        plt.Add.Scatter(xs, ys);
        plt.Axes.Margins(bottom: 0);
        plt.Title("Frequency Polygon of Daily Egg Production");
        plt.XLabel("Eggs collected per day (class midpoint)");
        plt.YLabel("Frequency (number of days)");
        plt.SavePng(filePath, 1200, 700);

        Console.WriteLine("\nFrequency polygon saved: " + Path.GetFullPath(filePath));
        OpenFile(filePath);
    }

    // Weekly summary graph: one bar per day (Monday to Sunday) of the chosen week
    public static void CreateWeeklyGraph(List<ProductionRecord> records, DateTime weekStart)
    {
        try
        {
            weekStart = weekStart.Date;
            SortedDictionary<DateTime, int> dailyTotals = CombineByDay(records);

            double[] values = new double[7];
            List<ScottPlot.Tick> tickList = new List<ScottPlot.Tick>();

            for (int i = 0; i < 7; i++)
            {
                DateTime day = weekStart.AddDays(i);

                if (dailyTotals.ContainsKey(day))
                {
                    values[i] = dailyTotals[day];
                }

                tickList.Add(new ScottPlot.Tick(i, day.ToString("ddd dd", CultureInfo.InvariantCulture)));
            }

            string title = "Weekly Egg Production (" + weekStart.ToString("yyyy-MM-dd") + " to " + weekStart.AddDays(6).ToString("yyyy-MM-dd") + ")";
            string filePath = Path.Combine("Graphs", "WeeklyGraph_" + weekStart.ToString("yyyyMMdd") + ".png");

            Directory.CreateDirectory("Graphs");
            SaveBarGraph(values, tickList, title, "Day of the week", "Eggs collected", filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not create the weekly graph: " + ex.Message);
        }
    }

    // Monthly summary graphs:
    // 1) one bar per day of the chosen month
    // 2) if other years also have records for the same month, a comparison of the average daily production per year
    public static void CreateMonthlyGraphs(List<ProductionRecord> records, int month, int year)
    {
        try
        {
            SortedDictionary<DateTime, int> dailyTotals = CombineByDay(records);
            string monthName = new DateTime(year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture);
            int daysInMonth = DateTime.DaysInMonth(year, month);

            Directory.CreateDirectory("Graphs");

            // Graph 1: daily production in the chosen month
            double[] dailyValues = new double[daysInMonth];
            List<ScottPlot.Tick> dayTicks = new List<ScottPlot.Tick>();

            for (int d = 1; d <= daysInMonth; d++)
            {
                DateTime day = new DateTime(year, month, d);

                if (dailyTotals.ContainsKey(day))
                {
                    dailyValues[d - 1] = dailyTotals[day];
                }

                dayTicks.Add(new ScottPlot.Tick(d - 1, d.ToString()));
            }

            string dailyPath = Path.Combine("Graphs", "MonthlyGraph_" + year + "-" + month.ToString("00") + ".png");
            SaveBarGraph(dailyValues, dayTicks, "Daily Egg Production - " + monthName + " " + year, "Day of the month", "Eggs collected", dailyPath);

            // Graph 2: the same month in every year that has records
            SortedDictionary<int, int> yearTotals = new SortedDictionary<int, int>();
            SortedDictionary<int, int> yearDays = new SortedDictionary<int, int>();

            foreach (KeyValuePair<DateTime, int> day in dailyTotals)
            {
                if (day.Key.Month == month)
                {
                    if (yearTotals.ContainsKey(day.Key.Year))
                    {
                        yearTotals[day.Key.Year] += day.Value;
                        yearDays[day.Key.Year] += 1;
                    }
                    else
                    {
                        yearTotals.Add(day.Key.Year, day.Value);
                        yearDays.Add(day.Key.Year, 1);
                    }
                }
            }

            if (yearTotals.Count < 2)
            {
                Console.WriteLine("\nNo year comparison graph: no other year has records for " + monthName + ".");
                return;
            }

            double[] yearValues = new double[yearTotals.Count];
            List<ScottPlot.Tick> yearTicks = new List<ScottPlot.Tick>();
            int index = 0;

            Console.WriteLine("\n" + monthName + " compared by year (average eggs per recorded day):");
            Console.WriteLine("{0,-8}{1,14}{2,20}", "Year", "Days recorded", "Avg eggs per day");

            foreach (KeyValuePair<int, int> y in yearTotals)
            {
                yearValues[index] = (double)y.Value / yearDays[y.Key];
                yearTicks.Add(new ScottPlot.Tick(index, y.Key.ToString()));

                Console.WriteLine("{0,-8}{1,14}{2,20}", y.Key, yearDays[y.Key], yearValues[index].ToString("F1"));

                index++;
            }

            string comparePath = Path.Combine("Graphs", "MonthComparison_" + month.ToString("00") + ".png");
            SaveBarGraph(yearValues, yearTicks, "Average Daily Production in " + monthName + " (by year)", "Year", "Average eggs collected per recorded day", comparePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Could not create the monthly graphs: " + ex.Message);
        }
    }

    // Adds up the eggs collected for each date (all flocks together)
    static SortedDictionary<DateTime, int> CombineByDay(List<ProductionRecord> records)
    {
        SortedDictionary<DateTime, int> dailyTotals = new SortedDictionary<DateTime, int>();

        for (int i = 0; i < records.Count; i++)
        {
            DateTime day = DateTime.Parse(records[i].Date).Date;

            if (dailyTotals.ContainsKey(day))
            {
                dailyTotals[day] += records[i].EggsCollected;
            }
            else
            {
                dailyTotals.Add(day, records[i].EggsCollected);
            }
        }

        return dailyTotals;
    }

    // Draws a bar graph with ScottPlot and saves it as a PNG file
    static void SaveBarGraph(double[] values, List<ScottPlot.Tick> tickList, string title, string xLabel, string yLabel, string filePath)
    {
        ScottPlot.Plot plt = new ScottPlot.Plot();
        plt.Add.Bars(values);
        plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(tickList.ToArray());
        plt.Axes.Margins(bottom: 0);
        plt.Title(title);
        plt.XLabel(xLabel);
        plt.YLabel(yLabel);
        plt.SavePng(filePath, 1200, 700);

        Console.WriteLine("\nBar graph saved: " + Path.GetFullPath(filePath));
        OpenFile(filePath);
    }

    static DateTime GetPeriodStart(DateTime date, string periodName)
    {
        if (periodName == "Week")
        {
            int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.AddDays(-daysSinceMonday);
        }

        if (periodName == "Month")
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        return date;
    }

    // Opens the saved PNG in the default image viewer (ignored if it is not possible)
    static void OpenFile(string filePath)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Path.GetFullPath(filePath)) { UseShellExecute = true });
        }
        catch
        {
        }
    }
}

internal class Program
{

    // Price per egg used for new sales and new pre-orders. Only the Admin can change it.
    // It is saved in Settings.txt and loaded every time the program starts.
    static double EggPrice = 8.00;

    // Delivery fee configured by the Admin for home delivery pre-orders.
    // Also saved in Settings.txt.
    static double DeliveryFee = 0.00;

    // Title shown at the top of the main menu (change it here)
    static string SystemTitle = "POULTRY EGG FARM MANAGEMENT SYSTEM";

    // Warnings found while loading the text files (shown once after loading)
    static string LoadWarning = "";

    static void Main(string[] args)
    {
        LoadSettings();

        string choice;
        bool dataLoaded = false;
        List<Flock> flocks = new List<Flock>();
        List<ProductionRecord> productionRecords = new List<ProductionRecord>();
        List<FeedRecord> feedRecords = new List<FeedRecord>();
        List<EggSale> eggSales = new List<EggSale>();
        List<FarmExpense> expenses = new List<FarmExpense>();
        List<Order> orders = new List<Order>();
        List<Payment> payments = new List<Payment>();
        List<Account> accounts = CreateDefaultAccounts();

        // Load the saved text files automatically when the program starts
        try
        {
            LoadAccountData(accounts);
            LoadFarmData(flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
            if (UpdateOverdueOrders(orders))
            {
                SaveOrderData(orders, payments);
            }
            SyncLateFeeBalances(orders, payments);
            dataLoaded = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading saved data: " + ex.Message);
            Console.WriteLine("Fix the text file and restart the program.");
            Console.WriteLine("Press Enter to continue.");
            Console.ReadLine();
        }


        if (LoadWarning != "")
        {
            Console.WriteLine(LoadWarning);
            Console.WriteLine("Press Enter to continue.");
            Console.ReadLine();
        }

        while (true)
        {
            SafeClear();

            ShowMainMenu(dataLoaded);

            string mainMenuChoice = Console.ReadLine();

            if (mainMenuChoice == "2")
            {
                Console.WriteLine("Exiting the system...");
                break;
            }

            else if (mainMenuChoice != "1")
            {
                Console.WriteLine("Invalid choice.");
                Console.WriteLine("Press Enter to continue.");
                Console.ReadLine();
                continue;
            }

            if (!dataLoaded)
            {
                Console.WriteLine("The saved data could not be loaded, so login is blocked to protect your files.");
                Console.WriteLine("Fix the text file and restart the program.");
                Console.WriteLine("Press Enter to return to the Main Menu.");
                Console.ReadLine();
                continue;
            }

            SafeClear();

            Account loggedInAccount = null;

            Console.WriteLine("\n===== SELECT ACCOUNT TYPE =====");
            Console.WriteLine("1. Admin (Owner)");
            Console.WriteLine("2. Staff (Worker)");
            Console.WriteLine("3. Customer");
            Console.WriteLine("0. Back");
            Console.Write("Select account type: ");

            string roleChoice = Console.ReadLine();
            string selectedRole = "";

            if (roleChoice == "1")
            {
                selectedRole = "Admin";
            }
            else if (roleChoice == "2")
            {
                selectedRole = "Staff";
            }
            else if (roleChoice == "3")
            {
                selectedRole = "Customer";
            }
            else if (roleChoice == "0")
            {
                continue;
            }
            else
            {
                Console.WriteLine("Invalid account type.");
                Console.WriteLine("Press Enter to continue.");
                Console.ReadLine();
                continue;
            }

            if (selectedRole == "Customer")
            {
                bool backToMain = false;

                while (loggedInAccount == null && !backToMain)
                {
                    SafeClear();
                    Console.WriteLine("\n===== CUSTOMER ACCOUNT =====");
                    Console.WriteLine("1. Login");
                    Console.WriteLine("2. Register New Account");
                    Console.WriteLine("0. Back");
                    Console.Write("Select an option: ");

                    string custAuthChoice = Console.ReadLine();

                    if (custAuthChoice == "1")
                    {
                        SafeClear();
                        Console.WriteLine("\n===== CUSTOMER LOGIN =====");
                        Console.Write("Enter Username: ");
                        string custUsername = Console.ReadLine();

                        Console.Write("Enter Password: ");
                        string custPassword = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(custUsername))
                        {
                            custUsername = "";
                        }

                        for (int i = 0; i < accounts.Count; i++)
                        {
                            if (accounts[i].Role == "Customer" &&
                                accounts[i].Username.Trim().ToLower() == custUsername.Trim().ToLower() &&
                                accounts[i].Password == custPassword)
                            {
                                loggedInAccount = accounts[i];
                                break;
                            }
                        }

                        if (loggedInAccount == null)
                        {
                            Console.WriteLine("Invalid username or password. Please register if you do not have an account.");
                            Console.WriteLine("Press Enter to continue.");
                            Console.ReadLine();
                        }
                    }
                    else if (custAuthChoice == "2")
                    {
                        RegisterCustomerAccount(accounts);
                        Console.WriteLine("Press Enter to continue.");
                        Console.ReadLine();
                    }
                    else if (custAuthChoice == "0")
                    {
                        backToMain = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                        Console.WriteLine("Press Enter to continue.");
                        Console.ReadLine();
                    }
                }

                if (backToMain || loggedInAccount == null)
                {
                    continue;
                }
            }
            else
            {
                SafeClear();

                Console.WriteLine("\n===== LOGIN =====");
                Console.WriteLine("Selected Role: " + selectedRole);
                Console.Write("Enter Password: ");
                string password = Console.ReadLine();

                for (int i = 0; i < accounts.Count; i++)
                {
                    if (accounts[i].Role == selectedRole && accounts[i].Password == password)
                    {
                        loggedInAccount = accounts[i];
                        break;
                    }
                }

                if (loggedInAccount == null)
                {
                    Console.WriteLine("Incorrect password.");
                    Console.WriteLine("Press Enter to return to the Main Menu.");
                    Console.ReadLine();
                    continue;
                }
            }

            Console.WriteLine("\nLogin successful!");
            Console.WriteLine("Welcome, " + loggedInAccount.FullName);
            Console.WriteLine("Role: " + loggedInAccount.Role);


            do
            {
                if (UpdateOverdueOrders(orders))
                {
                    try
                    {
                        SaveOrderData(orders, payments);
                    }
                    catch
                    {
                    }
                }

                SyncLateFeeBalances(orders, payments);

                SafeClear();

                int panelWidth = (loggedInAccount.Role == "Admin" || loggedInAccount.Role == "Staff") ? 74 : 48;

                if (loggedInAccount.Role == "Customer")
                {
                    Console.WriteLine("Logged in as: " + loggedInAccount.FullName + " (" + loggedInAccount.Username + ")");
                }
                else
                {
                    if (loggedInAccount.Role == "Admin")
                    {
                        Console.WriteLine("Logged in as: Admin (Owner)");
                    }
                    else
                    {
                        Console.WriteLine("Logged in as: Staff (Worker)");
                    }
                }

                Console.WriteLine(new string('-', panelWidth));

                if (loggedInAccount.Role == "Admin")
                {
                    string[] mainOptions =
                    {
                        " 1. Flock Management",
                        " 2. View All Flocks",
                        " 3. Update Flock Information",
                        " 4. Search Flock Information",
                        " 5. Remove Flock Information",
                        " 6. View Egg Inventory",
                        " 7. View Production Analysis",
                        " 8. View Profitability Report",
                        " 9. View Sales Records",
                        "10. Sales Reports",
                        "11. Set Egg Price",
                        "12. Set Delivery Fee",
                        "13. Save Data"
                    };

                    string[] otherOptions =
                    {
                        "14. Record Daily Egg Production",
                        "15. Record Feed Consumption",
                        "16. Record Egg Sales (POS)",
                        "17. Record Operating Expenses",
                        "18. Manage Pre-Orders & Deliveries"
                    };

                    Console.WriteLine("MAIN OPTIONS".PadRight(38) + "DAILY & ORDER OPTIONS");
                    Console.WriteLine(new string('-', 12).PadRight(38) + new string('-', 21));

                    int adminRows = Math.Max(mainOptions.Length, otherOptions.Length);

                    for (int row = 0; row < adminRows; row++)
                    {
                        string leftText = row < mainOptions.Length ? mainOptions[row] : "";
                        string rightText = row < otherOptions.Length ? otherOptions[row] : "";

                        Console.WriteLine(leftText.PadRight(38) + rightText);
                    }
                }
                else if (loggedInAccount.Role == "Staff")
                {
                    string[] dailyWork =
                    {
                        " 1. Record Egg Sales (POS)",
                        " 2. Record Daily Egg Production",
                        " 3. Record Feed Consumption",
                        " 4. Record Operating Expenses",
                        " 5. Manage Pre-Orders & Deliveries"
                    };

                    string[] viewAndSave =
                    {
                        " 6. View Egg Inventory",
                        " 7. View Production Analysis",
                        " 8. View All Flocks",
                        " 9. Save Data"
                    };

                    Console.WriteLine("DAILY WORK".PadRight(38) + "VIEW & SAVE");
                    Console.WriteLine(new string('-', 10).PadRight(38) + new string('-', 11));

                    int staffRows = Math.Max(dailyWork.Length, viewAndSave.Length);

                    for (int row = 0; row < staffRows; row++)
                    {
                        string leftText = row < dailyWork.Length ? dailyWork[row] : "";
                        string rightText = row < viewAndSave.Length ? viewAndSave[row] : "";

                        Console.WriteLine(leftText.PadRight(38) + rightText);
                    }
                }
                else if (loggedInAccount.Role == "Customer")
                {
                    Console.WriteLine(" 1. View Egg Inventory");
                    Console.WriteLine(" 2. Purchase Eggs");
                    Console.WriteLine(" 3. Place Egg Pre-Order (Pickup / Delivery)");
                    Console.WriteLine(" 4. View My Pre-Orders & Status");
                    Console.WriteLine(" 5. Delete My Account");
                }

                Console.WriteLine(" 0. Logout");
                Console.WriteLine(new string('=', panelWidth));

                Console.Write("Select an option: ");

                choice = Console.ReadLine();

                if (choice == null)
                {
                    choice = "";
                }

                choice = choice.Trim();

                string mappedChoice = MapMenuChoice(loggedInAccount.Role, choice);

                if (mappedChoice == "INVALID")
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                    continue;
                }

                choice = mappedChoice;

                switch (choice)
                {
                    case "1":
                        {
                            Console.WriteLine("\n--- FLOCK MANAGEMENT ---");

                            Console.Write("Enter Flock ID: ");
                            string flockID = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(flockID))
                            {
                                Console.WriteLine("Flock ID cannot be empty.");
                                break;
                            }

                            bool duplicateID = false;

                            for (int i = 0; i < flocks.Count; i++)
                            {
                                if (flocks[i].FlockID.ToUpper() == flockID.Trim().ToUpper())
                                {
                                    duplicateID = true;
                                    break;
                                }
                            }

                            if (duplicateID)
                            {
                                Console.WriteLine("This Flock ID already exists.");
                                break;
                            }

                            Console.Write("Enter Number of Chickens: ");
                            int numberOfChickens;

                            string input = Console.ReadLine();

                            try
                            {
                                numberOfChickens = int.Parse(input);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter a whole number.");
                                break;
                            }

                            if (numberOfChickens <= 0)
                            {
                                Console.WriteLine("Number of chickens must be greater than 0.");
                                break;
                            }

                            Console.Write("Enter Chicken Type: ");
                            string chickenType = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(chickenType))
                            {
                                Console.WriteLine("Chicken type cannot be empty.");
                                break;
                            }


                            Flock flock1 = new Flock(flockID.Trim(), numberOfChickens, chickenType.Trim());

                            flocks.Add(flock1);

                            try
                            {
                                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                Console.WriteLine("\nFlock registered and saved successfully!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving flock: " + ex.Message);
                            }

                            flock1.DisplayFlockInfo();


                            break;
                        }

                    case "2":
                        Console.WriteLine("\n--- DAILY EGG PRODUCTION ---");

                        Console.Write("Enter Date (YYYY-MM-DD): ");
                        string date = Console.ReadLine();

                        DateTime productionDateValue;

                        try
                        {
                            productionDateValue = DateTime.Parse(date);
                        }
                        catch
                        {
                            Console.WriteLine("Invalid date. Please enter a valid date.");
                            break;
                        }

                        date = productionDateValue.ToString("yyyy-MM-dd");

                        Console.WriteLine("\n===== SELECT FLOCK =====");

                        for (int i = 0; i < flocks.Count; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + flocks[i].FlockID);
                        }

                        Console.Write("Enter Flock ID: ");
                        string selectedFlockID = Console.ReadLine();

                        Flock selectedFlock = null;

                        for (int i = 0; i < flocks.Count; i++)
                        {
                            if (flocks[i].FlockID.Trim().ToLower() == selectedFlockID.Trim().ToLower())
                            {
                                selectedFlock = flocks[i];
                                break;
                            }
                        }

                        if (selectedFlock == null)
                        {
                            Console.WriteLine("Flock ID not found. Please register the flock first.");
                            break;
                        }


                        int duplicateCount = 0;

                        for (int i = 0; i < productionRecords.Count; i++)
                        {
                            if (productionRecords[i].Date == date && productionRecords[i].FlockID.ToLower() == selectedFlockID.Trim().ToLower())
                            {
                                duplicateCount++;
                            }
                        }

                        if (duplicateCount > 0)
                        {
                            Console.WriteLine("Production has already been recorded for this date.");
                            break;
                        }

                        Console.Write("Enter Number of Eggs Collected: ");
                        int eggsCollected = -1;

                        while (eggsCollected < 0)
                        {
                            try
                            {
                                eggsCollected = int.Parse(Console.ReadLine());

                                if (eggsCollected < 0)
                                {
                                    Console.Write("Invalid input. Enter a non-negative whole number: ");
                                }
                            }
                            catch
                            {
                                Console.Write("Invalid input. Enter a non-negative whole number: ");
                            }
                        }

                        Console.Write("Enter Number of Damaged Eggs: ");
                        int damagedEggs = -1;

                        while (damagedEggs < 0)
                        {
                            try
                            {
                                damagedEggs = int.Parse(Console.ReadLine());

                                if (damagedEggs < 0)
                                {
                                    Console.Write("Invalid input. Enter a non-negative whole number: ");
                                }
                            }
                            catch
                            {
                                Console.Write("Invalid input. Enter a non-negative whole number: ");
                            }
                        }

                        Console.Write("Enter Number of Unsellable Eggs: ");
                        int unsellableEggs = -1;

                        while (unsellableEggs < 0)
                        {
                            try
                            {
                                unsellableEggs = int.Parse(Console.ReadLine());

                                if (unsellableEggs < 0)
                                {
                                    Console.Write("Invalid input. Enter a non-negative whole number: ");
                                }
                            }
                            catch
                            {
                                Console.Write("Invalid input. Enter a non-negative whole number: ");
                            }
                        }

                        if (damagedEggs + unsellableEggs <= eggsCollected)
                        {
                            ProductionRecord production1 = new ProductionRecord(date, selectedFlock.FlockID, eggsCollected, damagedEggs, unsellableEggs);

                            productionRecords.Add(production1);
                            try
                            {
                                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                Console.WriteLine("Production data saved automatically!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving production data: " + ex.Message);
                            }

                            double productionRate = ((double)eggsCollected / selectedFlock.NumberOfChickens) * 100;

                            Console.WriteLine("\nProduction record added!");
                            DisplayFarmRecord(production1);

                            Console.WriteLine("Production Rate: " + productionRate.ToString("F2") + "%");
                        }
                        else
                        {
                            Console.WriteLine("Invalid egg quantities. Damaged and unsellable eggs cannot exceed total eggs collected.");
                        }
                        break;

                    case "3":
                        {
                            Console.WriteLine("\n--- FEED CONSUMPTION ---");

                            Console.Write("Enter Date (YYYY-MM-DD): ");
                            string feedDate = Console.ReadLine();

                            DateTime feedDateValue;

                            try
                            {
                                feedDateValue = DateTime.Parse(feedDate);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid date. Please enter a valid date.");
                                break;
                            }

                            feedDate = feedDateValue.ToString("yyyy-MM-dd");

                            int feedDuplicateCount = 0;

                            for (int i = 0; i < feedRecords.Count; i++)
                            {
                                if (feedRecords[i].Date == feedDate)
                                {
                                    feedDuplicateCount++;
                                }
                            }

                            if (feedDuplicateCount > 0)
                            {
                                Console.WriteLine("Feed consumption has already been recorded for this date.");
                                break;
                            }

                            Console.Write("Enter Feed Used (kg): ");
                            double feedUsedKg;

                            try
                            {
                                feedUsedKg = double.Parse(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter a number for feed used.");
                                break;
                            }

                            if (feedUsedKg <= 0)
                            {
                                Console.WriteLine("Feed used must be greater than zero.");
                                break;
                            }

                            Console.Write("Enter Cost per kg (PHP): ");
                            double costPerKg;

                            try
                            {
                                costPerKg = double.Parse(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter a number for the cost.");
                                break;
                            }

                            if (costPerKg < 0)
                            {
                                Console.WriteLine("Cost per kg cannot be negative.");
                                break;
                            }

                            FeedRecord feed1 = new FeedRecord(feedDate, feedUsedKg, costPerKg);

                            feedRecords.Add(feed1);

                            try
                            {
                                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                Console.WriteLine("Feed data saved automatically!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving feed data: " + ex.Message);
                            }

                            Console.WriteLine("\nFeed record added!");
                            DisplayFarmRecord(feed1);
                            break;
                        }

                    case "4":
                        {
                            int totalGoodEggs = 0;
                            int totalEggsSold = 0;

                            for (int i = 0; i < productionRecords.Count; i++)
                            {
                                totalGoodEggs += productionRecords[i].GetGoodEggs();
                            }

                            for (int i = 0; i < eggSales.Count; i++)
                            {
                                totalEggsSold += eggSales[i].EggsSold;
                            }

                            int reservedEggs = GetReservedEggs(orders);
                            int availableEggs = totalGoodEggs - totalEggsSold - reservedEggs;

                            Console.WriteLine("\n========== EGG INVENTORY ==========");
                            Console.WriteLine("-----------------------------------");
                            Console.WriteLine("{0,-25} {1,10}", "Description", "Quantity");
                            Console.WriteLine("-----------------------------------");

                            // Customers only see the available eggs, not the other inventory figures
                            if (loggedInAccount.Role != "Customer")
                            {
                                Console.WriteLine("{0,-25} {1,10}", "Saleable Eggs", totalGoodEggs);
                                Console.WriteLine("{0,-25} {1,10}", "Eggs Sold", totalEggsSold);
                                Console.WriteLine("{0,-25} {1,10}", "Reserved (Pre-Orders)", reservedEggs);
                            }

                            Console.WriteLine("{0,-25} {1,10}", "Available Eggs", (loggedInAccount.Role == "Customer" ? Math.Max(availableEggs, 0) : availableEggs));
                            Console.WriteLine("-----------------------------------");

                            if (loggedInAccount.Role == "Customer")
                            {
                                if (availableEggs <= 0)
                                {
                                    Console.WriteLine("No eggs are currently available.");
                                }
                            }
                            else if (productionRecords.Count == 0)
                            {
                                Console.WriteLine("No egg production records available.");
                            }
                            else if (availableEggs < 0)
                            {
                                Console.WriteLine("Warning: Egg inventory is negative. Please check your records.");
                            }

                            break;
                        }


                    case "5":
                        {
                            if (loggedInAccount.Role == "Customer")
                            {
                                Console.WriteLine("\n========== CUSTOMER POINT OF SALE ==========");
                            }
                            else
                            {
                                Console.WriteLine("\n========== RECORD EGG SALES ==========");
                            }

                            string saleDate;

                            if (loggedInAccount.Role == "Customer")
                            {
                                saleDate = DateTime.Now.ToString("yyyy-MM-dd");
                                Console.WriteLine("Purchase Date: " + saleDate);
                            }
                            else
                            {
                                Console.Write("Enter sale date (YYYY-MM-DD): ");
                                saleDate = Console.ReadLine();
                            }

                            DateTime saleDateValue;

                            try
                            {
                                saleDateValue = DateTime.Parse(saleDate);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid date. Please enter a valid date.");
                                break;
                            }

                            saleDate = saleDateValue.ToString("yyyy-MM-dd");

                            int totalGoodEggs = 0;
                            int totalEggsSold = 0;

                            for (int i = 0; i < productionRecords.Count; i++)
                            {
                                totalGoodEggs += productionRecords[i].GetGoodEggs();
                            }

                            for (int i = 0; i < eggSales.Count; i++)
                            {
                                totalEggsSold += eggSales[i].EggsSold;
                            }

                            int availableEggs = totalGoodEggs - totalEggsSold - GetReservedEggs(orders);

                            Console.WriteLine("Available Eggs: " + availableEggs);

                            if (availableEggs <= 0)
                            {
                                Console.WriteLine("No eggs are currently available.");
                                break;
                            }

                            Console.WriteLine("Price per egg: PHP " + EggPrice.ToString("F2"));
                            Console.Write("Enter number of eggs to purchase: ");
                            int eggsSold = 0;

                            try
                            {
                                eggsSold = int.Parse(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter a whole number.");
                                break;
                            }

                            if (eggsSold <= 0)
                            {
                                Console.WriteLine("Quantity must be greater than zero.");
                            }
                            else if (eggsSold > availableEggs)
                            {
                                Console.WriteLine("Not enough eggs in inventory.");
                            }
                            else
                            {
                                double pricePerEgg = EggPrice;
                                string receiptNumber = "REC-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                                EggSale sale1 = new EggSale(saleDate, eggsSold, pricePerEgg, receiptNumber);

                                eggSales.Add(sale1);

                                try
                                {
                                    SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                    Console.WriteLine("Sales data saved automatically!");
                                }
                                catch (Exception ex)
                                {
                                    // Saving failed: remove the new sale so nothing is reported as sold
                                    eggSales.Remove(sale1);
                                    Console.WriteLine("Error saving sales data: " + ex.Message);
                                    Console.WriteLine("The purchase was NOT completed. Please try again.");
                                    break;
                                }


                                if (loggedInAccount.Role == "Customer")
                                {
                                    Console.WriteLine("\nPurchase completed successfully!");
                                }
                                else
                                {
                                    Console.WriteLine("\nEgg sale recorded successfully!");
                                }

                                DisplayFarmRecord(sale1);

                                Console.WriteLine("Remaining Eggs: " + (availableEggs - eggsSold));
                            }

                            break;
                        }
                    case "6":
                        {
                            Console.WriteLine("\n--- RECORD OPERATING EXPENSES ---");
                            Console.Write("Enter expense date (YYYY-MM-DD): ");
                            string expenseDate = Console.ReadLine();

                            DateTime expenseDateValue;

                            try
                            {
                                expenseDateValue = DateTime.Parse(expenseDate);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid date. Please enter a valid date.");
                                break;
                            }

                            expenseDate = expenseDateValue.ToString("yyyy-MM-dd");

                            Console.Write("Enter expense name: ");
                            string expenseName = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(expenseName))
                            {
                                Console.WriteLine("Expense name cannot be empty.");
                                break;
                            }

                            Console.Write("Enter expense amount (PHP): ");
                            double expenseAmount;

                            try
                            {
                                expenseAmount = double.Parse(Console.ReadLine());

                                if (expenseAmount <= 0)
                                {
                                    Console.WriteLine("Expense amount must be greater than zero.");
                                }
                                else
                                {
                                    FarmExpense expense1 = new FarmExpense(expenseDate, expenseName, expenseAmount);
                                    expenses.Add(expense1);

                                    try
                                    {
                                        SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                        Console.WriteLine("Expense data saved automatically!");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Error saving expense data: " + ex.Message);
                                    }
                                    Console.WriteLine("\nExpense recorded successfully!");
                                    DisplayFarmRecord(expense1);
                                }
                            }
                            catch
                            {
                                Console.WriteLine("Invalid input. Please enter a number for the expense amount.");
                            }

                            break;
                        }



                    case "7":
                        {
                            Console.WriteLine("\n========== PRODUCTION REPORTS ==========");
                            Console.WriteLine("1. Date-Range Production Analysis");
                            Console.WriteLine("2. Weekly Production Summary");
                            Console.WriteLine("3. Monthly Production Summary");
                            Console.WriteLine("4. Average Daily Production");
                            Console.WriteLine("5. Production Rate per Flock");
                            Console.WriteLine("0. Back to Main Menu");
                            Console.WriteLine("========================================");

                            Console.Write("Select an option: ");
                            string reportChoice = Console.ReadLine();

                            switch (reportChoice)
                            {
                                case "1":
                                    {
                                        Console.Write("Enter start date (YYYY-MM-DD): ");
                                        string startDate = Console.ReadLine();

                                        Console.Write("Enter end date (YYYY-MM-DD): ");
                                        string endDate = Console.ReadLine();

                                        DateTime productionStartDateValue;
                                        DateTime productionEndDateValue;

                                        try
                                        {
                                            productionStartDateValue = DateTime.Parse(startDate);
                                            productionEndDateValue = DateTime.Parse(endDate);
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid date. Please enter valid dates.");
                                            break;
                                        }

                                        if (productionStartDateValue > productionEndDateValue)
                                        {
                                            Console.WriteLine("Start date cannot be after end date.");
                                            break;
                                        }

                                        List<ProductionRecord> filteredRecords = new List<ProductionRecord>();

                                        for (int i = 0; i < productionRecords.Count; i++)
                                        {
                                            DateTime recordDate = DateTime.Parse(productionRecords[i].Date);

                                            if (recordDate >= productionStartDateValue &&
                                                recordDate <= productionEndDateValue)
                                            {
                                                filteredRecords.Add(productionRecords[i]);
                                            }
                                        }

                                        if (filteredRecords.Count > 0)
                                        {
                                            int totalCollected = 0;
                                            int totalDamaged = 0;
                                            int totalUnsellable = 0;
                                            int totalGood = 0;

                                            Console.WriteLine("\n================ PRODUCTION RECORDS ================");
                                            Console.WriteLine("--------------------------------------------------------------------------");
                                            Console.WriteLine("{0,-15} {1,12} {2,12} {3,14} {4,12}",
                                                "Date", "Collected", "Damaged", "Unsellable", "Saleable");
                                            Console.WriteLine("--------------------------------------------------------------------------");

                                            for (int i = 0; i < filteredRecords.Count; i++)
                                            {
                                                Console.WriteLine("{0,-15} {1,12} {2,12} {3,14} {4,12}", filteredRecords[i].Date, filteredRecords[i].EggsCollected, filteredRecords[i].DamagedEggs, filteredRecords[i].UnsellableEggs, filteredRecords[i].GetGoodEggs());

                                                totalCollected += filteredRecords[i].EggsCollected;
                                                totalDamaged += filteredRecords[i].DamagedEggs;
                                                totalUnsellable += filteredRecords[i].UnsellableEggs;
                                                totalGood += filteredRecords[i].GetGoodEggs();
                                            }

                                            Console.WriteLine("--------------------------------------------------------------------------");

                                            int rangeDays = (productionEndDateValue.Date - productionStartDateValue.Date).Days + 1;
                                            double averageDailyOutput = (double)totalCollected / rangeDays;

                                            double totalFeedUsed = 0;

                                            for (int i = 0; i < feedRecords.Count; i++)
                                            {
                                                DateTime feedRecordDate = DateTime.Parse(feedRecords[i].Date);

                                                if (feedRecordDate >= productionStartDateValue &&
                                                    feedRecordDate <= productionEndDateValue)
                                                {
                                                    totalFeedUsed += feedRecords[i].FeedUsedKg;
                                                }
                                            }

                                            Console.WriteLine("\n================ PRODUCTION SUMMARY ================");
                                            Console.WriteLine("------------------------------------------");
                                            Console.WriteLine("{0,-30} {1,10}", "Description", "Quantity");
                                            Console.WriteLine("------------------------------------------");
                                            Console.WriteLine("{0,-30} {1,10}", "Total Eggs Collected", totalCollected);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Damaged Eggs", totalDamaged);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Unsellable Eggs", totalUnsellable);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Saleable Eggs", totalGood);
                                            Console.WriteLine("{0,-30} {1,10}", "Average Daily Production", averageDailyOutput.ToString("F2"));
                                            Console.WriteLine("{0,-30} {1,10}", "Total Feed Used (kg)", totalFeedUsed.ToString("F2"));

                                            if (totalCollected > 0)
                                            {
                                                double feedPer100Eggs = (totalFeedUsed / totalCollected) * 100;

                                                Console.WriteLine("{0,-30} {1,10}", "Feed per 100 Eggs (kg)", feedPer100Eggs.ToString("F2"));
                                            }
                                            else
                                            {
                                                Console.WriteLine("Feed efficiency cannot be calculated because no eggs were collected.");
                                            }

                                            Console.WriteLine("------------------------------------------");

                                            // EGG PRODUCTION GRAPHS (bar graph + frequency polygon, saved as PNG files)
                                            ProductionGraphs.CreateGraphs(filteredRecords, productionStartDateValue, productionEndDateValue);
                                        }
                                        else
                                        {
                                            Console.WriteLine("No production records available for this date range.");
                                        }

                                        break;
                                    }

                                case "2":
                                    {
                                        Console.WriteLine("\n========== WEEKLY PRODUCTION SUMMARY ==========");

                                        Console.Write("Enter any date within the week (YYYY-MM-DD): ");
                                        string selectedDate = Console.ReadLine();

                                        DateTime selectedDateValue;

                                        try
                                        {
                                            selectedDateValue = DateTime.Parse(selectedDate);
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid date. Please enter a valid date.");
                                            break;
                                        }

                                        // Calculate Monday and Sunday of the selected week
                                        int daysFromMonday = ((int)selectedDateValue.DayOfWeek + 6) % 7;

                                        DateTime weekStart = selectedDateValue.AddDays(-daysFromMonday);
                                        DateTime weekEnd = weekStart.AddDays(6);

                                        int totalCollected = 0;
                                        int totalDamaged = 0;
                                        int totalUnsellable = 0;
                                        int totalGood = 0;

                                        int recordCount = 0;

                                        for (int i = 0; i < productionRecords.Count; i++)
                                        {
                                            DateTime recordDate = DateTime.Parse(productionRecords[i].Date);

                                            if (recordDate >= weekStart && recordDate <= weekEnd)
                                            {
                                                totalCollected += productionRecords[i].EggsCollected;
                                                totalDamaged += productionRecords[i].DamagedEggs;
                                                totalUnsellable += productionRecords[i].UnsellableEggs;
                                                totalGood += productionRecords[i].GetGoodEggs();

                                                recordCount++;
                                            }
                                        }

                                        Console.WriteLine("\nWeek: " + weekStart.ToString("yyyy-MM-dd") +
                                            " to " + weekEnd.ToString("yyyy-MM-dd"));

                                        if (recordCount > 0)
                                        {
                                            double averageDailyProduction = (double)totalCollected / 7;

                                            Console.WriteLine("\n============== WEEKLY SUMMARY ==============");
                                            Console.WriteLine("{0,-30} {1,10}", "Description", "Quantity");
                                            Console.WriteLine("--------------------------------------------");

                                            Console.WriteLine("{0,-30} {1,10}", "Total Eggs Collected", totalCollected);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Damaged Eggs", totalDamaged);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Unsellable Eggs", totalUnsellable);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Saleable Eggs", totalGood);
                                            Console.WriteLine("{0,-30} {1,10}", "Average Daily Production", averageDailyProduction.ToString("F2"));

                                            Console.WriteLine("--------------------------------------------");

                                            // Bar graph: eggs collected for each day of this week
                                            ProductionGraphs.CreateWeeklyGraph(productionRecords, weekStart);
                                        }
                                        else
                                        {
                                            Console.WriteLine("No production records found for this week.");
                                        }

                                        break;
                                    }

                                case "3":
                                    {
                                        Console.WriteLine("\n========== MONTHLY PRODUCTION SUMMARY ==========");

                                        Console.Write("Enter Month (1-12): ");
                                        int selectedMonth;

                                        try
                                        {
                                            selectedMonth = int.Parse(Console.ReadLine());

                                            if (selectedMonth < 1 || selectedMonth > 12)
                                            {
                                                Console.WriteLine("Invalid month. Please enter 1-12.");
                                                break;
                                            }
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid month. Please enter a whole number.");
                                            break;
                                        }

                                        Console.Write("Enter Year: ");
                                        int selectedYear;

                                        try
                                        {
                                            selectedYear = int.Parse(Console.ReadLine());

                                            if (selectedYear < 1)
                                            {
                                                Console.WriteLine("Invalid year.");
                                                break;
                                            }
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid year. Please enter a whole number.");
                                            break;
                                        }

                                        int totalCollected = 0;
                                        int totalDamaged = 0;
                                        int totalUnsellable = 0;
                                        int totalGood = 0;
                                        int recordCount = 0;

                                        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

                                        for (int i = 0; i < productionRecords.Count; i++)
                                        {
                                            DateTime recordDate = DateTime.Parse(productionRecords[i].Date);

                                            if (recordDate.Month == selectedMonth &&
                                                recordDate.Year == selectedYear)
                                            {
                                                totalCollected += productionRecords[i].EggsCollected;
                                                totalDamaged += productionRecords[i].DamagedEggs;
                                                totalUnsellable += productionRecords[i].UnsellableEggs;
                                                totalGood += productionRecords[i].GetGoodEggs();

                                                recordCount++;
                                            }
                                        }

                                        string monthName = new DateTime(selectedYear, selectedMonth, 1).ToString("MMMM");

                                        Console.WriteLine("\n========== " + monthName.ToUpper() + " " + selectedYear + " ==========");

                                        if (recordCount > 0)
                                        {
                                            double averageDailyProduction = (double)totalCollected / daysInMonth;

                                            Console.WriteLine("--------------------------------------------");
                                            Console.WriteLine("{0,-30} {1,10}", "Description", "Quantity");
                                            Console.WriteLine("--------------------------------------------");

                                            Console.WriteLine("{0,-30} {1,10}", "Total Eggs Collected", totalCollected);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Damaged Eggs", totalDamaged);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Unsellable Eggs", totalUnsellable);
                                            Console.WriteLine("{0,-30} {1,10}", "Total Saleable Eggs", totalGood);
                                            Console.WriteLine("{0,-30} {1,10}", "Average Daily Production", averageDailyProduction.ToString("F2"));
                                            Console.WriteLine("--------------------------------------------");
                                            Console.WriteLine("Production Records: " + recordCount);
                                            Console.WriteLine("Days in Month: " + daysInMonth);

                                            // Bar graphs: daily production of this month + same month compared by year
                                            ProductionGraphs.CreateMonthlyGraphs(productionRecords, selectedMonth, selectedYear);
                                        }
                                        else
                                        {
                                            Console.WriteLine("No production records found for this month.");
                                        }

                                        break;
                                    }

                                case "4":
                                    {
                                        Console.WriteLine("\n========== AVERAGE DAILY PRODUCTION ==========");

                                        Console.Write("Enter start date (YYYY-MM-DD): ");
                                        string startDate = Console.ReadLine();

                                        Console.Write("Enter end date (YYYY-MM-DD): ");
                                        string endDate = Console.ReadLine();

                                        DateTime startDateValue;
                                        DateTime endDateValue;

                                        try
                                        {
                                            startDateValue = DateTime.Parse(startDate);
                                            endDateValue = DateTime.Parse(endDate);
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid date. Please enter valid dates.");
                                            break;
                                        }

                                        if (startDateValue > endDateValue)
                                        {
                                            Console.WriteLine("Start date cannot be after end date.");
                                            break;
                                        }

                                        int totalCollected = 0;
                                        int recordCount = 0;

                                        for (int i = 0; i < productionRecords.Count; i++)
                                        {
                                            DateTime recordDate = DateTime.Parse(productionRecords[i].Date);

                                            if (recordDate >= startDateValue && recordDate <= endDateValue)
                                            {
                                                totalCollected += productionRecords[i].EggsCollected;
                                                recordCount++;
                                            }
                                        }

                                        if (recordCount > 0)
                                        {
                                            int rangeDays = (endDateValue.Date - startDateValue.Date).Days + 1;
                                            double averageDailyProduction = (double)totalCollected / rangeDays;

                                            Console.WriteLine("\n========== AVERAGE PRODUCTION RESULT ==========");
                                            Console.WriteLine("Total Eggs Collected: " + totalCollected);
                                            Console.WriteLine("Production Records: " + recordCount);
                                            Console.WriteLine("Days in Range: " + rangeDays);
                                            Console.WriteLine("Average Daily Production: " + averageDailyProduction.ToString("F2"));
                                        }
                                        else
                                        {
                                            Console.WriteLine("No production records found for this date range.");
                                        }

                                        break;
                                    }


                                case "5":
                                    {
                                        Console.WriteLine("\n========== PRODUCTION RATE PER FLOCK ==========");

                                        if (flocks.Count == 0)
                                        {
                                            Console.WriteLine("No registered flocks available.");
                                            break;
                                        }

                                        Console.WriteLine("\n========== REGISTERED FLOCKS ==========");

                                        for (int i = 0; i < flocks.Count; i++)
                                        {
                                            Console.WriteLine((i + 1) + ". " + flocks[i].FlockID +
                                                " - " + flocks[i].NumberOfChickens + " Chickens");
                                        }

                                        Console.Write("\nEnter Flock ID: ");
                                        string reportFlockID = Console.ReadLine();

                                        Flock reportFlock = null;

                                        for (int i = 0; i < flocks.Count; i++)
                                        {
                                            if (flocks[i].FlockID.Trim().ToLower() == reportFlockID.Trim().ToLower())
                                            {
                                                reportFlock = flocks[i];
                                                break;
                                            }
                                        }

                                        if (reportFlock == null)
                                        {
                                            Console.WriteLine("Flock ID not found.");
                                            break;
                                        }

                                        if (reportFlock.NumberOfChickens <= 0)
                                        {
                                            Console.WriteLine("Invalid number of chickens in this flock.");
                                            break;
                                        }

                                        Console.Write("\nEnter start date (YYYY-MM-DD): ");
                                        string startDate = Console.ReadLine();

                                        Console.Write("Enter end date (YYYY-MM-DD): ");
                                        string endDate = Console.ReadLine();

                                        DateTime startDateValue;
                                        DateTime endDateValue;

                                        try
                                        {
                                            startDateValue = DateTime.Parse(startDate);
                                            endDateValue = DateTime.Parse(endDate);
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid date. Please enter valid dates.");
                                            break;
                                        }

                                        if (startDateValue > endDateValue)
                                        {
                                            Console.WriteLine("Start date cannot be after end date.");
                                            break;
                                        }

                                        int totalCollected = 0;
                                        int totalGood = 0;
                                        int recordCount = 0;

                                        for (int i = 0; i < productionRecords.Count; i++)
                                        {
                                            DateTime recordDate = DateTime.Parse(productionRecords[i].Date);

                                            if (productionRecords[i].FlockID.Trim().ToLower() == reportFlockID.Trim().ToLower() && recordDate >= startDateValue && recordDate <= endDateValue)
                                            {
                                                totalCollected += productionRecords[i].EggsCollected;
                                                totalGood += productionRecords[i].GetGoodEggs();
                                                recordCount++;
                                            }
                                        }

                                        if (recordCount > 0)
                                        {
                                            double productionRate = ((double)totalCollected / (reportFlock.NumberOfChickens * recordCount)) * 100;

                                            Console.WriteLine("\n========== FLOCK PRODUCTION RESULT ==========");
                                            Console.WriteLine("Flock ID: " + reportFlock.FlockID);
                                            Console.WriteLine("Number of Chickens: " + reportFlock.NumberOfChickens);
                                            Console.WriteLine("Total Eggs Collected: " + totalCollected);
                                            Console.WriteLine("Total Saleable Eggs: " + totalGood);
                                            Console.WriteLine("Production Records: " + recordCount);
                                            Console.WriteLine("Production Rate: " + productionRate.ToString("F2") + "%");
                                        }
                                        else
                                        {
                                            Console.WriteLine("No production records found for this flock and date range.");
                                        }

                                        break;
                                    }


                                case "0":
                                    break;

                                default:
                                    Console.WriteLine("Invalid option.");
                                    break;
                            }

                            break;
                        }


                    case "8":
                        {
                            Console.Write("Enter start date (YYYY-MM-DD): ");
                            string profitStartDate = Console.ReadLine();

                            Console.Write("Enter end date (YYYY-MM-DD): ");
                            string profitEndDate = Console.ReadLine();

                            DateTime profitStartDateValue;
                            DateTime profitEndDateValue;

                            try
                            {
                                profitStartDateValue = DateTime.Parse(profitStartDate);
                                profitEndDateValue = DateTime.Parse(profitEndDate);
                            }
                            catch
                            {
                                Console.WriteLine("Invalid date. Please enter valid dates.");
                                break;
                            }

                            if (profitStartDateValue > profitEndDateValue)
                            {
                                Console.WriteLine("Start date cannot be after end date.");
                                break;
                            }

                            double totalRevenue = 0;
                            double totalFeedCost = 0;
                            double totalOtherExpenses = 0;

                            for (int i = 0; i < eggSales.Count; i++)
                            {
                                DateTime saleRecordDate = DateTime.Parse(eggSales[i].Date);

                                if (saleRecordDate >= profitStartDateValue && saleRecordDate <= profitEndDateValue)
                                {
                                    totalRevenue += eggSales[i].GetTotalSales();
                                }
                            }

                            for (int i = 0; i < feedRecords.Count; i++)
                            {
                                DateTime feedRecordDate = DateTime.Parse(feedRecords[i].Date);

                                if (feedRecordDate >= profitStartDateValue && feedRecordDate <= profitEndDateValue)
                                {
                                    totalFeedCost += feedRecords[i].GetTotalFeedCost();
                                }
                            }

                            for (int i = 0; i < expenses.Count; i++)
                            {
                                DateTime expenseRecordDate = DateTime.Parse(expenses[i].Date);

                                if (expenseRecordDate >= profitStartDateValue && expenseRecordDate <= profitEndDateValue)
                                {
                                    totalOtherExpenses += expenses[i].Amount;
                                }
                            }

                            double totalExpenses = totalFeedCost + totalOtherExpenses;
                            double netProfit = totalRevenue - totalExpenses;

                            Console.WriteLine("\n========== PROFITABILITY REPORT ==========");
                            Console.WriteLine("------------------------------------------");
                            Console.WriteLine("{0,-30} {1,15}", "Description", "Amount (PHP)");
                            Console.WriteLine("------------------------------------------");
                            Console.WriteLine("{0,-30} {1,15}", "Sales Revenue", totalRevenue.ToString("F2"));
                            Console.WriteLine("{0,-30} {1,15}", "Feed Costs", totalFeedCost.ToString("F2"));
                            Console.WriteLine("{0,-30} {1,15}", "Other Operating Expenses", totalOtherExpenses.ToString("F2"));
                            Console.WriteLine("------------------------------------------");
                            Console.WriteLine("{0,-30} {1,15}", "Total Expenses", totalExpenses.ToString("F2"));
                            Console.WriteLine("{0,-30} {1,15}", "Net Profit/Loss", netProfit.ToString("F2"));
                            Console.WriteLine("------------------------------------------");

                            if (netProfit > 0)
                            {
                                Console.WriteLine("Business Status: PROFIT");
                            }
                            else if (netProfit < 0)
                            {
                                Console.WriteLine("Business Status: LOSS");
                            }
                            else
                            {
                                Console.WriteLine("Business Status: BREAK-EVEN");
                            }

                            Console.WriteLine("------------------------------------------");

                            break;
                        }

                    case "9":
                        Console.WriteLine("\n================ REGISTERED FLOCKS ================");

                        if (flocks.Count > 0)
                        {
                            Console.WriteLine("---------------------------------------------------");
                            Console.WriteLine("{0,-15} {1,-20} {2,-15}",
                                "Flock ID", "Number of Chickens", "Chicken Type");
                            Console.WriteLine("---------------------------------------------------");

                            for (int i = 0; i < flocks.Count; i++)
                            {
                                Console.WriteLine("{0,-15} {1,-20} {2,-15}", flocks[i].FlockID, flocks[i].NumberOfChickens, flocks[i].ChickenType);
                            }

                            Console.WriteLine("---------------------------------------------------");
                        }
                        else
                        {
                            Console.WriteLine("No flocks registered yet.");
                        }

                        break;

                    case "10":
                        Console.WriteLine("\n===== UPDATE FLOCK =====");

                        Console.Write("Enter Flock ID to update: ");
                        string searchFlockID = Console.ReadLine();

                        Flock flockToUpdate = null;

                        string trimmedSearchID = searchFlockID.Trim();

                        for (int i = 0; i < flocks.Count; i++)
                        {
                            string flockID = flocks[i].FlockID.Trim();

                            if (flockID.ToLower() == trimmedSearchID.ToLower())
                            {
                                flockToUpdate = flocks[i];
                                break;
                            }
                        }

                        if (flockToUpdate != null)
                        {
                            Console.Write("Enter new number of chickens: ");
                            int newChickenCount = 0;

                            try
                            {
                                newChickenCount = int.Parse(Console.ReadLine());

                                if (newChickenCount > 0)
                                {
                                    Console.Write("Enter new chicken type: ");
                                    string newChickenType = Console.ReadLine();

                                    if (string.IsNullOrWhiteSpace(newChickenType))
                                    {
                                        Console.WriteLine("Chicken type cannot be empty.");
                                        break;
                                    }

                                    flockToUpdate.NumberOfChickens = newChickenCount;
                                    flockToUpdate.ChickenType = newChickenType;

                                    try
                                    {
                                        SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                        Console.WriteLine("Flock updated and saved successfully!");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Error saving updated flock: " + ex.Message);
                                    }
                                    flockToUpdate.DisplayFlockInfo();

                                }
                                else
                                {
                                    Console.WriteLine("Invalid number. The chicken count must be greater than 0.");
                                }
                            }
                            catch
                            {
                                Console.WriteLine("Invalid number. The chicken count must be greater than 0.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Flock ID not found.");
                        }
                        break;

                    case "11":
                        Console.WriteLine("\n===== SEARCH FLOCK =====");

                        Console.Write("Enter Flock ID to search: ");
                        string searchID = Console.ReadLine();

                        string searchFlockID11 = searchID.Trim();

                        Flock foundFlock = null;

                        for (int i = 0; i < flocks.Count; i++)
                        {
                            string flockID = flocks[i].FlockID.Trim();

                            if (flockID.ToLower() == searchFlockID11.ToLower())
                            {
                                foundFlock = flocks[i];
                                break;
                            }
                        }

                        if (foundFlock != null)
                        {
                            Console.WriteLine("\nFlock found!");
                            foundFlock.DisplayFlockInfo();
                        }
                        else
                        {
                            Console.WriteLine("Flock ID not found.");
                        }
                        break;

                    case "12":
                        Console.WriteLine("\n===== REMOVE FLOCK =====");

                        Console.Write("Enter Flock ID to remove: ");
                        string removeFlockID = Console.ReadLine();

                        string removeSearchID = removeFlockID.Trim();

                        Flock flockToRemove = null;

                        for (int i = 0; i < flocks.Count; i++)
                        {
                            string flockID = flocks[i].FlockID.Trim();

                            if (flockID.ToLower() == removeSearchID.ToLower())
                            {
                                flockToRemove = flocks[i];
                                break;
                            }
                        }

                        if (flockToRemove != null)
                        {
                            flocks.Remove(flockToRemove);
                            try
                            {
                                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                Console.WriteLine("Flock removed and data saved successfully!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving data after removing flock: " + ex.Message);
                            }

                            Console.WriteLine("Flock removed successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Flock ID not found.");
                        }
                        break;

                    case "13":
                        {
                            try
                            {
                                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                                SaveOrderData(orders, payments);
                                SaveAccountData(accounts);

                                Console.WriteLine("Data saved successfully!");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving data: " + ex.Message);
                            }

                            break;
                        }

                    case "14":
                        {
                            Console.WriteLine("\n========== SALES RECORDS ==========");

                            if (eggSales.Count == 0)
                            {
                                Console.WriteLine("No sales records found.");
                                break;
                            }

                            double totalRevenue = 0;

                            Console.WriteLine("---------------------------------------------------------------");
                            Console.WriteLine("{0,-20}{1,-12}{2,10}{3,12}{4,14}", "Receipt No.", "Date", "Eggs Sold", "Price/Egg", "Total");
                            Console.WriteLine("---------------------------------------------------------------");

                            for (int i = 0; i < eggSales.Count; i++)
                            {
                                double saleTotal = eggSales[i].GetTotalSales();

                                Console.WriteLine("{0,-20}{1,-12}{2,10}{3,12:F2}{4,14:F2}", eggSales[i].ReceiptNumber, eggSales[i].Date, eggSales[i].EggsSold, eggSales[i].PricePerEgg, saleTotal);
                                totalRevenue += saleTotal;
                            }

                            Console.WriteLine("---------------------------------------------------------------");
                            Console.WriteLine("Total Sales Revenue: PHP " + totalRevenue.ToString("F2"));
                            Console.WriteLine("===============================================================");
                            break;
                        }

                    case "15":
                        {
                            Console.WriteLine("\n========== SALES REPORTS ==========");
                            Console.WriteLine("1. Daily Sales Report");
                            Console.WriteLine("2. Monthly Sales Report");
                            Console.WriteLine("3. Yearly Sales Report");
                            Console.WriteLine("0. Back to Main Menu");
                            Console.Write("\nSelect report type: ");

                            string reportChoice = Console.ReadLine();

                            switch (reportChoice)
                            {
                                case "1":
                                    {
                                        Console.Write("\nEnter date (YYYY-MM-DD): ");
                                        string reportDate = Console.ReadLine();

                                        DateTime parsedDate;

                                        try
                                        {
                                            parsedDate = DateTime.Parse(reportDate);
                                            reportDate = parsedDate.ToString("yyyy-MM-dd");
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid date. Please enter a valid date.");
                                            break;
                                        }

                                        double totalRevenue = 0;
                                        int totalEggsSold = 0;
                                        int transactionCount = 0;

                                        Console.WriteLine("\n========== DAILY SALES REPORT ==========");
                                        Console.WriteLine("Date: " + reportDate);
                                        Console.WriteLine("-----------------------------------------");

                                        for (int i = 0; i < eggSales.Count; i++)
                                        {
                                            if (eggSales[i].Date == reportDate)
                                            {
                                                totalRevenue += eggSales[i].GetTotalSales();
                                                totalEggsSold += eggSales[i].EggsSold;
                                                transactionCount++;
                                            }
                                        }

                                        Console.WriteLine("Number of Transactions: " + transactionCount);
                                        Console.WriteLine("Total Eggs Sold: " + totalEggsSold);
                                        Console.WriteLine("Total Sales Revenue: PHP " + totalRevenue.ToString("F2"));
                                        Console.WriteLine("=========================================");

                                        break;
                                    }
                                case "2":
                                    {
                                        Console.Write("\nEnter month (1-12): ");
                                        string monthInput = Console.ReadLine();

                                        Console.Write("Enter year (YYYY): ");
                                        string yearInput = Console.ReadLine();

                                        int month;
                                        int year;

                                        try
                                        {
                                            month = int.Parse(monthInput);
                                            year = int.Parse(yearInput);

                                            if (month < 1 || month > 12 || year < 1)
                                            {
                                                Console.WriteLine("Invalid month or year.");
                                                break;
                                            }
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid input. Please enter numbers only.");
                                            break;
                                        }
                                        double totalRevenue = 0;
                                        int totalEggsSold = 0;
                                        int transactionCount = 0;

                                        string reportMonth = year + "-" + month.ToString("00");

                                        Console.WriteLine("\n========== MONTHLY SALES REPORT ==========");
                                        Console.WriteLine("Month: " + reportMonth);
                                        Console.WriteLine("-------------------------------------------");

                                        for (int i = 0; i < eggSales.Count; i++)
                                        {
                                            if (eggSales[i].Date.Substring(0, 7) == reportMonth)
                                            {
                                                totalRevenue += eggSales[i].GetTotalSales();
                                                totalEggsSold += eggSales[i].EggsSold;
                                                transactionCount++;
                                            }
                                        }

                                        Console.WriteLine("Number of Transactions: " + transactionCount);
                                        Console.WriteLine("Total Eggs Sold: " + totalEggsSold);
                                        Console.WriteLine("Total Sales Revenue: PHP " + totalRevenue.ToString("F2"));
                                        Console.WriteLine("===========================================");

                                        break;
                                    }

                                case "3":
                                    {
                                        Console.Write("\nEnter year (YYYY): ");
                                        string yearInput = Console.ReadLine();

                                        int year;

                                        try
                                        {
                                            year = int.Parse(yearInput);

                                            if (year < 1)
                                            {
                                                Console.WriteLine("Invalid year.");
                                                break;
                                            }
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid year.");
                                            break;
                                        }

                                        double totalRevenue = 0;
                                        int totalEggsSold = 0;
                                        int transactionCount = 0;

                                        string reportYear = year.ToString();

                                        Console.WriteLine("\n========== YEARLY SALES REPORT ==========");
                                        Console.WriteLine("Year: " + reportYear);
                                        Console.WriteLine("------------------------------------------");

                                        for (int i = 0; i < eggSales.Count; i++)
                                        {
                                            if (eggSales[i].Date.Substring(0, 4) == reportYear)
                                            {
                                                totalRevenue += eggSales[i].GetTotalSales();
                                                totalEggsSold += eggSales[i].EggsSold;
                                                transactionCount++;
                                            }
                                        }

                                        Console.WriteLine("Number of Transactions: " + transactionCount);
                                        Console.WriteLine("Total Eggs Sold: " + totalEggsSold);
                                        Console.WriteLine("Total Sales Revenue: PHP " + totalRevenue.ToString("F2"));
                                        Console.WriteLine("==========================================");

                                        break;
                                    }

                                case "0":
                                    {
                                        break;
                                    }
                                default:
                                    {
                                        Console.WriteLine("Invalid selection.");
                                        break;
                                    }
                            }
                            break;
                        }

                    case "16":
                        {
                            Console.WriteLine("\n========== PLACE EGG PRE-ORDER ==========");

                            string customerName = loggedInAccount.FullName;
                            if (string.IsNullOrWhiteSpace(customerName))
                            {
                                customerName = loggedInAccount.Username;
                            }
                            customerName = customerName.Replace("|", " ").Trim();

                            Console.WriteLine("Customer: " + customerName + " (" + loggedInAccount.Username + ")");
                            Console.WriteLine("\nSelect Fulfillment Method:");
                            Console.WriteLine("1. Store Pickup");
                            Console.WriteLine("2. Home Delivery");
                            Console.Write("Select an option: ");
                            string fulfillChoice = Console.ReadLine();

                            string fulfillmentType = "";
                            string deliveryAddress = "";
                            double orderDeliveryFee = 0;
                            string dateLabel = "";

                            if (fulfillChoice == "1")
                            {
                                fulfillmentType = "Pickup";
                                dateLabel = "Pickup Date";
                                Console.Write("Enter Pickup Date (YYYY-MM-DD): ");
                            }
                            else if (fulfillChoice == "2")
                            {
                                fulfillmentType = "Delivery";
                                dateLabel = "Preferred Delivery Date";
                                orderDeliveryFee = DeliveryFee;

                                if (!string.IsNullOrWhiteSpace(loggedInAccount.Address))
                                {
                                    Console.WriteLine("Saved Address: " + loggedInAccount.Address);
                                    Console.Write("Use your saved address? (Y/N): ");
                                    string useSaved = Console.ReadLine();

                                    if (useSaved != null && useSaved.Trim().ToUpper() == "Y")
                                    {
                                        deliveryAddress = loggedInAccount.Address;
                                    }
                                }

                                if (string.IsNullOrWhiteSpace(deliveryAddress))
                                {
                                    Console.Write("Enter Complete Delivery Address: ");
                                    deliveryAddress = Console.ReadLine();
                                }

                                if (string.IsNullOrWhiteSpace(deliveryAddress))
                                {
                                    Console.WriteLine("Delivery address is required for Home Delivery.");
                                    break;
                                }

                                deliveryAddress = deliveryAddress.Replace("|", " ").Trim();

                                Console.WriteLine("Delivery Fee: PHP " + orderDeliveryFee.ToString("F2"));
                                Console.Write("Enter Preferred Delivery Date (YYYY-MM-DD): ");
                            }
                            else
                            {
                                Console.WriteLine("Invalid fulfillment method.");
                                break;
                            }

                            string scheduledDate = Console.ReadLine();
                            DateTime scheduledDateValue;

                            try
                            {
                                scheduledDateValue = DateTime.Parse(scheduledDate);

                                if (scheduledDateValue.Date <= DateTime.Today)
                                {
                                    Console.WriteLine(dateLabel + " must be a future date.");
                                    break;
                                }

                                scheduledDate = scheduledDateValue.ToString("yyyy-MM-dd");
                            }
                            catch
                            {
                                Console.WriteLine("Invalid date. Please enter a valid date (YYYY-MM-DD).");
                                break;
                            }

                            int availableEggs = GetAvailableEggs(productionRecords, eggSales, orders);

                            Console.WriteLine("Available Eggs: " + availableEggs);

                            if (availableEggs <= 0)
                            {
                                Console.WriteLine("No eggs are available for pre-order.");
                                break;
                            }

                            Console.WriteLine("Price per egg: PHP " + EggPrice.ToString("F2"));
                            Console.Write("Enter Quantity: ");
                            int orderQuantity;

                            try
                            {
                                orderQuantity = int.Parse(Console.ReadLine());
                            }
                            catch
                            {
                                Console.WriteLine("Invalid quantity.");
                                break;
                            }

                            if (orderQuantity <= 0 || orderQuantity > availableEggs)
                            {
                                Console.WriteLine("Invalid quantity or insufficient inventory.");
                                break;
                            }

                            double pricePerEgg = EggPrice;
                            double eggSubtotal = Math.Round(orderQuantity * pricePerEgg, 2, MidpointRounding.AwayFromZero);
                            double totalAmount = Math.Round(eggSubtotal + orderDeliveryFee, 2, MidpointRounding.AwayFromZero);

                            Console.WriteLine("\nEgg Subtotal:  PHP " + eggSubtotal.ToString("F2"));
                            if (fulfillmentType == "Delivery")
                            {
                                Console.WriteLine("Delivery Fee:  PHP " + orderDeliveryFee.ToString("F2"));
                            }
                            Console.WriteLine("Total Amount:  PHP " + totalAmount.ToString("F2"));
                            Console.WriteLine("1. Full Payment");
                            Console.WriteLine("2. Half Payment");
                            if (fulfillmentType == "Delivery")
                            {
                                Console.WriteLine("3. Cash on Delivery (COD)");
                            }
                            Console.Write("Select Payment Type: ");

                            string paymentChoice = Console.ReadLine();

                            string paymentType;
                            double amountPaid;
                            double remainingBalance;
                            string paymentStatus;

                            if (paymentChoice == "1")
                            {
                                paymentType = "Full";
                                amountPaid = totalAmount;
                                remainingBalance = 0;
                                paymentStatus = "Fully Paid";
                            }
                            else if (paymentChoice == "2")
                            {
                                paymentType = "Half";
                                amountPaid = Math.Round(totalAmount / 2, 2, MidpointRounding.AwayFromZero);
                                remainingBalance = Math.Round(totalAmount - amountPaid, 2, MidpointRounding.AwayFromZero);
                                paymentStatus = "Partially Paid";
                            }
                            else if (paymentChoice == "3" && fulfillmentType == "Delivery")
                            {
                                // COD: nothing is paid yet, the full amount is collected upon delivery
                                paymentType = "COD";
                                amountPaid = 0;
                                remainingBalance = totalAmount;
                                paymentStatus = "Unpaid";
                            }
                            else
                            {
                                Console.WriteLine("Invalid payment choice.");
                                break;
                            }

                            string orderNumber = "ORD-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
                            string orderDate = DateTime.Now.ToString("yyyy-MM-dd");

                            Order newOrder = new Order(
                                orderNumber,
                                customerName,
                                orderDate,
                                scheduledDate,
                                orderQuantity,
                                pricePerEgg,
                                "Pending",
                                loggedInAccount.Username,
                                fulfillmentType,
                                deliveryAddress,
                                orderDeliveryFee
                            );

                            Payment newPayment = new Payment(orderNumber, paymentType, amountPaid, remainingBalance, paymentStatus);

                            orders.Add(newOrder);
                            payments.Add(newPayment);

                            try
                            {
                                SaveOrderData(orders, payments);
                                Console.WriteLine("Pre-order saved to Orders.txt and Payments.txt.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error saving pre-order: " + ex.Message);
                            }

                            Console.WriteLine("\n========== PRE-ORDER CONFIRMATION ==========");
                            Console.WriteLine("Order Number:       " + orderNumber);
                            Console.WriteLine("Customer Name:      " + customerName);
                            Console.WriteLine("Order Date:         " + orderDate);
                            Console.WriteLine("Fulfillment Method: " + fulfillmentType);
                            Console.WriteLine(dateLabel + ":       " + scheduledDate);
                            if (fulfillmentType == "Delivery")
                            {
                                Console.WriteLine("Delivery Address:   " + deliveryAddress);
                            }
                            Console.WriteLine("Quantity:           " + orderQuantity);
                            Console.WriteLine("Price per Egg:      PHP " + pricePerEgg.ToString("F2"));
                            Console.WriteLine("Egg Subtotal:       PHP " + eggSubtotal.ToString("F2"));
                            if (fulfillmentType == "Delivery")
                            {
                                Console.WriteLine("Delivery Fee:       PHP " + orderDeliveryFee.ToString("F2"));
                            }
                            Console.WriteLine("Total Amount:       PHP " + totalAmount.ToString("F2"));
                            Console.WriteLine("Payment Type:       " + GetPaymentTypeLabel(paymentType));
                            Console.WriteLine("Amount Paid:        PHP " + amountPaid.ToString("F2"));
                            Console.WriteLine("Remaining Balance:  PHP " + remainingBalance.ToString("F2"));
                            Console.WriteLine("Payment Status:     " + paymentStatus);
                            Console.WriteLine("Order Status:       Pending");
                            Console.WriteLine("============================================");

                            break;
                        }

                    case "17":
                        {
                            if (UpdateOverdueOrders(orders))
                            {
                                try
                                {
                                    SaveOrderData(orders, payments);
                                }
                                catch
                                {
                                }
                            }

                            SyncLateFeeBalances(orders, payments);

                            Console.WriteLine("\n========== MY PRE-ORDERS ==========");
                            Console.WriteLine("Customer: " + loggedInAccount.FullName + " (" + loggedInAccount.Username + ")");

                            bool foundOrder = false;

                            for (int i = 0; i < orders.Count; i++)
                            {
                                bool matchesAccount = false;

                                if (!string.IsNullOrWhiteSpace(orders[i].CustomerUsername))
                                {
                                    if (orders[i].CustomerUsername.Trim().ToLower() == loggedInAccount.Username.Trim().ToLower())
                                    {
                                        matchesAccount = true;
                                    }
                                }
                                else if (orders[i].CustomerName.Trim().ToLower() == loggedInAccount.FullName.Trim().ToLower())
                                {
                                    matchesAccount = true;
                                }

                                if (matchesAccount)
                                {
                                    foundOrder = true;
                                    Payment orderPayment = FindPayment(payments, orders[i].OrderNumber);

                                    Console.WriteLine("\n----------------------------------------");
                                    Console.WriteLine("Order Number:       " + orders[i].OrderNumber);
                                    Console.WriteLine("Order Date:         " + orders[i].OrderDate);
                                    Console.WriteLine("Fulfillment Method: " + orders[i].FulfillmentType);

                                    if (orders[i].FulfillmentType == "Delivery")
                                    {
                                        Console.WriteLine("Delivery Date:      " + orders[i].PickupDate);
                                        Console.WriteLine("Delivery Address:   " + orders[i].DeliveryAddress);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Pickup Date:        " + orders[i].PickupDate);
                                    }

                                    Console.WriteLine("Quantity:           " + orders[i].Quantity);
                                    Console.WriteLine("Egg Subtotal:       PHP " + orders[i].GetEggSubtotal().ToString("F2"));
                                    if (orders[i].FulfillmentType == "Delivery")
                                    {
                                        Console.WriteLine("Delivery Fee:       PHP " + orders[i].DeliveryFee.ToString("F2"));
                                    }
                                    if (orders[i].RescheduleFee > 0)
                                    {
                                        Console.WriteLine("Rescheduling Fee:   PHP " + orders[i].RescheduleFee.ToString("F2"));
                                    }
                                    if (orders[i].GetLateFee() > 0)
                                    {
                                        Console.WriteLine("Late Fee (" + orders[i].GetDaysOverdue() + " day/s): PHP " + orders[i].GetLateFee().ToString("F2"));
                                    }
                                    Console.WriteLine("Total Amount:       PHP " + orders[i].GetTotalAmount().ToString("F2"));

                                    if (orderPayment != null)
                                    {
                                        Console.WriteLine("Payment Type:       " + GetPaymentTypeLabel(orderPayment.PaymentType));
                                        Console.WriteLine("Amount Paid:        PHP " + orderPayment.AmountPaid.ToString("F2"));
                                        Console.WriteLine("Remaining Balance:  PHP " + orderPayment.RemainingBalance.ToString("F2"));
                                        Console.WriteLine("Payment Status:     " + orderPayment.PaymentStatus);
                                    }

                                    Console.WriteLine("Order Status:       " + orders[i].OrderStatus);
                                }
                            }

                            if (!foundOrder)
                            {
                                Console.WriteLine("\nNo pre-orders found for your account.");
                            }
                            else
                            {
                                Console.WriteLine("----------------------------------------");
                            }

                            break;
                        }

                    case "18":
                        {
                            string orderMenuChoice = "";

                            // Stay in this menu until the user chooses 0
                            while (orderMenuChoice != "0")
                            {
                                if (UpdateOverdueOrders(orders))
                                {
                                    try
                                    {
                                        SaveOrderData(orders, payments);
                                    }
                                    catch
                                    {
                                    }
                                }

                                SyncLateFeeBalances(orders, payments);

                                SafeClear();

                                if (loggedInAccount.Role == "Admin")
                                {
                                    Console.WriteLine("\n========== MANAGE PRE-ORDERS & DELIVERIES (ADMIN / OWNER) ==========");
                                    Console.WriteLine(" 1. View All Pre-Orders");
                                    Console.WriteLine(" 2. View Delivery Orders");
                                    Console.WriteLine(" 3. View Overdue Pickup Orders");
                                    Console.WriteLine(" 4. Adjust Delivery Fee");
                                    Console.WriteLine(" 5. Update Order / Delivery Status");
                                    Console.WriteLine(" 6. Record Balance Payment");
                                    Console.WriteLine(" 7. Complete Pickup / Mark Delivered");
                                    Console.WriteLine(" 8. Handle Overdue Pickup (Extend / Complete / Cancel)");
                                    Console.WriteLine(" 9. Reschedule Failed Delivery");
                                    Console.WriteLine("10. Cancel Order");
                                    Console.WriteLine(" 0. Back to Main Menu");
                                }
                                else
                                {
                                    Console.WriteLine("\n========== MANAGE PRE-ORDERS & DELIVERIES (STAFF / WORKER) ==========");
                                    Console.WriteLine(" 1. View All Pre-Orders");
                                    Console.WriteLine(" 2. View Delivery Orders");
                                    Console.WriteLine(" 3. Update Pickup / Delivery Status");
                                    Console.WriteLine(" 4. Record Balance Payment");
                                    Console.WriteLine(" 5. Complete Pickup / Mark Delivered");
                                    Console.WriteLine(" 6. View Overdue Pickup Orders");
                                    Console.WriteLine(" 7. Reschedule Failed Delivery");
                                    Console.WriteLine(" 0. Back to Main Menu");
                                }

                                Console.Write("\nSelect an option: ");
                                orderMenuChoice = Console.ReadLine();

                                if (orderMenuChoice == null)
                                {
                                    orderMenuChoice = "0";
                                }

                                orderMenuChoice = orderMenuChoice.Trim();

                                // Map Staff menu choices (1-5) to the shared actions
                                string subAction = orderMenuChoice;

                                if (loggedInAccount.Role == "Staff")
                                {
                                    if (orderMenuChoice == "1") subAction = "1";
                                    else if (orderMenuChoice == "2") subAction = "2";
                                    else if (orderMenuChoice == "3") subAction = "5";
                                    else if (orderMenuChoice == "4") subAction = "6";
                                    else if (orderMenuChoice == "5") subAction = "7";
                                    else if (orderMenuChoice == "6") subAction = "3";
                                    else if (orderMenuChoice == "7") subAction = "9";
                                    else if (orderMenuChoice == "0") subAction = "0";
                                    else subAction = "INVALID";
                                }

                                switch (subAction)
                                {
                                    case "1":
                                        {
                                            DisplayAllOrdersTable(orders, payments);
                                            break;
                                        }

                                    case "2":
                                        {
                                            ViewDeliveryOrders(orders, payments);
                                            break;
                                        }

                                    case "3":
                                        {
                                            ViewOverdueOrders(orders, payments);
                                            break;
                                        }

                                    case "4":
                                        {
                                            AdjustDeliveryFee(orders, payments);
                                            break;
                                        }

                                    case "5":
                                        {
                                            UpdateOrderOrDeliveryStatus(loggedInAccount.Role, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                                            break;
                                        }

                                    case "6":
                                        {
                                            RecordBalancePaymentForOrder(orders, payments);
                                            break;
                                        }

                                    case "7":
                                        {
                                            CompleteOrDeliverFromList(loggedInAccount.Role, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                                            break;
                                        }

                                    case "8":
                                        {
                                            HandleOverduePickupOrder(flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                                            break;
                                        }

                                    case "9":
                                        {
                                            RescheduleFailedDeliveryOrder(flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                                            break;
                                        }

                                    case "10":
                                        {
                                            CancelActiveOrderFromList(flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                                            break;
                                        }

                                    case "0":
                                        break;

                                    default:
                                        Console.WriteLine("Invalid choice.");
                                        break;
                                }

                                if (orderMenuChoice != "0")
                                {
                                    Console.WriteLine();
                                    Console.WriteLine("Press Enter to return to the Manage Pre-Orders menu.");
                                    Console.ReadLine();
                                }
                            }

                            continue;
                        }

                    case "19":
                        {
                            Console.WriteLine("\n========== SET EGG PRICE ==========");
                            Console.WriteLine("Current price per egg: PHP " + EggPrice.ToString("F2"));
                            Console.Write("Enter new price per egg: PHP ");

                            double newEggPrice;

                            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out newEggPrice))
                            {
                                Console.WriteLine("Invalid price.");
                                break;
                            }

                            newEggPrice = Math.Round(newEggPrice, 2);

                            if (newEggPrice <= 0 || newEggPrice > 1000)
                            {
                                Console.WriteLine("Price must be greater than 0 and not more than PHP 1000.00.");
                                break;
                            }

                            double oldEggPrice = EggPrice;
                            EggPrice = newEggPrice;

                            try
                            {
                                SaveSettings();
                                Console.WriteLine("\nEgg price updated from PHP " + oldEggPrice.ToString("F2") + " to PHP " + EggPrice.ToString("F2") + ".");
                                Console.WriteLine("This applies to new sales and new pre-orders. Existing pre-orders keep the price they were placed at.");
                            }
                            catch (Exception ex)
                            {
                                EggPrice = oldEggPrice;
                                Console.WriteLine("Error saving the price, it was not changed: " + ex.Message);
                            }

                            break;
                        }

                    case "20":
                        {
                            Console.WriteLine("\n========== SET DELIVERY FEE ==========");
                            Console.WriteLine("Current delivery fee: PHP " + DeliveryFee.ToString("F2"));
                            Console.Write("Enter new delivery fee: PHP ");

                            double newDeliveryFee;

                            if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out newDeliveryFee))
                            {
                                Console.WriteLine("Invalid delivery fee.");
                                break;
                            }

                            newDeliveryFee = Math.Round(newDeliveryFee, 2);

                            if (newDeliveryFee < 0 || newDeliveryFee > 5000)
                            {
                                Console.WriteLine("Delivery fee must be between PHP 0.00 and PHP 5000.00.");
                                break;
                            }

                            double oldDeliveryFee = DeliveryFee;
                            DeliveryFee = newDeliveryFee;

                            try
                            {
                                SaveSettings();
                                Console.WriteLine("\nDelivery fee updated from PHP " + oldDeliveryFee.ToString("F2") + " to PHP " + DeliveryFee.ToString("F2") + ".");
                                Console.WriteLine("This applies to new delivery pre-orders.");
                            }
                            catch (Exception ex)
                            {
                                DeliveryFee = oldDeliveryFee;
                                Console.WriteLine("Error saving the delivery fee, it was not changed: " + ex.Message);
                            }

                            break;
                        }

                    case "21":
                        {
                            bool accountDeleted = DeleteCustomerAccount(loggedInAccount, accounts, orders, payments);

                            if (accountDeleted)
                            {
                                Console.WriteLine("\nPress Enter to return to the main menu.");
                                Console.ReadLine();
                                choice = "0";
                            }

                            break;
                        }

                    case "0":
                        Console.WriteLine("Logging out...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (choice != "0")
                {
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the menu.");
                    Console.ReadLine();
                }

            } while (choice != "0");

        }
    }

    // Maps each role's sequential menu number (starting at 1) to the internal case number.
    static string MapMenuChoice(string role, string menuChoice)
    {
        if (menuChoice == "0")
        {
            return "0";
        }

        if (role == "Admin")
        {
            if (menuChoice == "1") return "1";
            if (menuChoice == "2") return "9";
            if (menuChoice == "3") return "10";
            if (menuChoice == "4") return "11";
            if (menuChoice == "5") return "12";
            if (menuChoice == "6") return "4";
            if (menuChoice == "7") return "7";
            if (menuChoice == "8") return "8";
            if (menuChoice == "9") return "14";
            if (menuChoice == "10") return "15";
            if (menuChoice == "11") return "19";
            if (menuChoice == "12") return "20";
            if (menuChoice == "13") return "13";
            if (menuChoice == "14") return "2";
            if (menuChoice == "15") return "3";
            if (menuChoice == "16") return "5";
            if (menuChoice == "17") return "6";
            if (menuChoice == "18") return "18";
            return "INVALID";
        }
        else if (role == "Staff")
        {
            if (menuChoice == "1") return "5";
            if (menuChoice == "2") return "2";
            if (menuChoice == "3") return "3";
            if (menuChoice == "4") return "6";
            if (menuChoice == "5") return "18";
            if (menuChoice == "6") return "4";
            if (menuChoice == "7") return "7";
            if (menuChoice == "8") return "9";
            if (menuChoice == "9") return "13";
            return "INVALID";
        }
        else if (role == "Customer")
        {
            if (menuChoice == "1") return "4";
            if (menuChoice == "2") return "5";
            if (menuChoice == "3") return "16";
            if (menuChoice == "4") return "17";
            if (menuChoice == "5") return "21";
            return "INVALID";
        }

        return "INVALID";
    }

    // Main menu with the system title.
    static void ShowMainMenu(bool dataLoaded)
    {
        int width = 56;
        string line = new string('=', width);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(line);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine();
        Console.WriteLine(CenterText(SystemTitle, width));
        Console.WriteLine(CenterText("Egg Production  |  Sales  |  Pre-Orders", width));
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(line);
        Console.ResetColor();

        if (dataLoaded)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  Saved data: loaded automatically");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Saved data: COULD NOT BE LOADED - fix the text file and restart");
        }

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  1. Login");
        Console.WriteLine("  2. Exit System");
        Console.WriteLine();
        Console.WriteLine(line);
        Console.Write("Select an option: ");
    }

    // Loads every text file into the lists. Blank or incomplete lines are skipped.
    static void LoadFarmData(List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        flocks.Clear();
        productionRecords.Clear();
        feedRecords.Clear();
        eggSales.Clear();
        expenses.Clear();
        orders.Clear();
        payments.Clear();

        // Flock.txt : FlockID|NumberOfChickens|ChickenType
        if (File.Exists("Flock.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Flock.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 3)
                    {
                        continue;
                    }

                    flocks.Add(new Flock(data[0], int.Parse(data[1]), data[2]));
                }
            }
        }

        // Production.txt : Date|FlockID|EggsCollected|DamagedEggs|UnsellableEggs
        if (File.Exists("Production.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Production.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 5)
                    {
                        continue;
                    }

                    productionRecords.Add(new ProductionRecord(data[0], data[1], int.Parse(data[2]), int.Parse(data[3]), int.Parse(data[4])));
                }
            }
        }

        // Feed.txt : Date|FeedUsedKg|CostPerKg
        if (File.Exists("Feed.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Feed.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 3)
                    {
                        continue;
                    }

                    feedRecords.Add(new FeedRecord(
                        data[0],
                        double.Parse(data[1], CultureInfo.InvariantCulture),
                        double.Parse(data[2], CultureInfo.InvariantCulture)
                    ));
                }
            }
        }

        // EggSales.txt : Date|EggsSold|PricePerEgg|ReceiptNumber
        if (File.Exists("EggSales.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("EggSales.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 3)
                    {
                        continue;
                    }

                    string receiptNumber = "REC-OLD";

                    if (data.Length > 3)
                    {
                        receiptNumber = data[3];
                    }

                    double savedLateFee = 0;

                    if (data.Length > 4)
                    {
                        double.TryParse(data[4], NumberStyles.Float, CultureInfo.InvariantCulture, out savedLateFee);
                    }

                    eggSales.Add(new EggSale(
                        data[0],
                        int.Parse(data[1]),
                        double.Parse(data[2], CultureInfo.InvariantCulture),
                        receiptNumber,
                        savedLateFee
                    ));
                }
            }
        }

        // Expenses.txt : Date|ExpenseName|Amount
        if (File.Exists("Expenses.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Expenses.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 3)
                    {
                        continue;
                    }

                    expenses.Add(new FarmExpense(
                        data[0],
                        data[1],
                        double.Parse(data[2], CultureInfo.InvariantCulture)
                    ));
                }
            }
        }

        // Orders.txt and Payments.txt
        LoadOrderData(orders, payments);
    }

    // ---------------------------------------------------------------
    // Text files are saved as tables: a header line, a line of dashes,
    // then one row per record with every column padded to the same width.
    // Older files without a header still load normally.
    // ---------------------------------------------------------------

    // Writes a table text file. Column widths are worked out from the data, so nothing is cut off.
    static void WriteTableFile(string filePath, string[] headers, List<string[]> rows)
    {
        int[] widths = new int[headers.Length];

        for (int c = 0; c < headers.Length; c++)
        {
            widths[c] = headers[c].Length;
        }

        for (int r = 0; r < rows.Count; r++)
        {
            for (int c = 0; c < headers.Length; c++)
            {
                if (rows[r][c].Length > widths[c])
                {
                    widths[c] = rows[r][c].Length;
                }
            }
        }

        // Write to a temporary file first so a failed save never damages the real file
        string tempPath = filePath + ".tmp";

        using (StreamWriter writer = new StreamWriter(tempPath))
        {
            string headerLine = "";
            string dashLine = "";

            for (int c = 0; c < headers.Length; c++)
            {
                if (c > 0)
                {
                    headerLine = headerLine + " | ";
                    dashLine = dashLine + "-+-";
                }

                headerLine = headerLine + headers[c].PadRight(widths[c]);
                dashLine = dashLine + new string('-', widths[c]);
            }

            writer.WriteLine(headerLine.TrimEnd());
            writer.WriteLine(dashLine);

            for (int r = 0; r < rows.Count; r++)
            {
                string rowLine = "";

                for (int c = 0; c < headers.Length; c++)
                {
                    if (c > 0)
                    {
                        rowLine = rowLine + " | ";
                    }

                    // "|" separates the columns, so it cannot be part of the data
                    rowLine = rowLine + rows[r][c].Replace("|", " ").PadRight(widths[c]);
                }

                writer.WriteLine(rowLine.TrimEnd());
            }
        }

        if (File.Exists(filePath))
        {
            File.Replace(tempPath, filePath, null);
        }
        else
        {
            File.Move(tempPath, filePath);
        }
    }

    // Reads a text file and returns only the data rows as "a|b|c" lines with every
    // column trimmed. The header line and the line of dashes are skipped.
    static string ReadTableText(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);
        List<string> cleanedLines = new List<string>();

        int start = 0;

        // New format: header line followed by a line of dashes
        if (lines.Length >= 2 && lines[1].Trim().StartsWith("-"))
        {
            start = 2;
        }

        for (int i = start; i < lines.Length; i++)
        {
            if (lines[i].Trim() == "" || lines[i].Trim().StartsWith("-"))
            {
                continue;
            }

            string[] parts = lines[i].Split('|');
            string cleaned = "";

            for (int p = 0; p < parts.Length; p++)
            {
                if (p > 0)
                {
                    cleaned = cleaned + "|";
                }

                cleaned = cleaned + parts[p].Trim();
            }

            cleanedLines.Add(cleaned);
        }

        return string.Join("\n", cleanedLines);
    }

    // Cuts long text so it never pushes the next column, and always leaves a gap after it
    static string Fit(string text, int width)
    {
        if (text == null)
        {
            text = "";
        }

        if (text.Length > width - 1)
        {
            text = text.Substring(0, width - 2) + ".";
        }

        return text.PadRight(width);
    }

    // Right-aligns a money amount
    static string Money(double amount, int width)
    {
        return amount.ToString("F2").PadLeft(width);
    }

    static void SafeClear()
    {
        try
        {
            Console.Clear();
        }
        catch
        {
        }
    }

    static string CenterText(string text, int width)
    {
        if (text.Length >= width)
        {
            return text;
        }

        return new string(' ', (width - text.Length) / 2) + text;
    }

    static void DisplayFarmRecord(FarmRecord record)
    {
        record.DisplayRecordInfo();
    }

    // Order statuses used by the system:
    //   Pickup:   Pending -> Ready for Pickup -> Completed   (or Overdue)
    //   Delivery: Pending -> Delivered                       (or Delivery Failed)
    //   Any active order can be Cancelled.
    // An order is active while its status is Pending, Ready for Pickup, Overdue or Delivery Failed.
    // Completed, Delivered and Cancelled orders are finished.
    static bool IsOrderActive(string orderStatus)
    {
        return orderStatus == "Pending" || orderStatus == "Ready for Pickup" ||
               orderStatus == "Overdue" || orderStatus == "Delivery Failed";
    }

    // Automatically marks uncollected Pickup orders as Overdue when their scheduled pickup date has passed.
    // Returns true if any order was updated.
    static bool UpdateOverdueOrders(List<Order> orders)
    {
        bool changed = false;

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Pickup" &&
                (orders[i].OrderStatus == "Pending" || orders[i].OrderStatus == "Ready for Pickup"))
            {
                DateTime pickupDateValue;
                if (DateTime.TryParse(orders[i].PickupDate, out pickupDateValue))
                {
                    if (pickupDateValue.Date < DateTime.Today)
                    {
                        orders[i].OrderStatus = "Overdue";
                        changed = true;
                    }
                }
            }
        }

        return changed;
    }

    // Eggs set aside for active pre-orders that have not been completed, delivered, or cancelled yet.
    static int GetReservedEggs(List<Order> orders)
    {
        int reserved = 0;

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus))
            {
                reserved += orders[i].Quantity;
            }
        }

        return reserved;
    }

    // Saleable eggs - eggs sold - eggs reserved by active pre-orders.
    static int GetAvailableEggs(List<ProductionRecord> productionRecords, List<EggSale> eggSales, List<Order> orders)
    {
        int totalGoodEggs = 0;
        int totalEggsSold = 0;

        for (int i = 0; i < productionRecords.Count; i++)
        {
            totalGoodEggs += productionRecords[i].GetGoodEggs();
        }

        for (int i = 0; i < eggSales.Count; i++)
        {
            totalEggsSold += eggSales[i].EggsSold;
        }

        return totalGoodEggs - totalEggsSold - GetReservedEggs(orders);
    }


    // Settings.txt : EggPrice|8.00 and DeliveryFee|0.00
    static void LoadSettings()
    {
        try
        {
            if (File.Exists("Settings.txt"))
            {
                using (StringReader reader = new StringReader(ReadTableText("Settings.txt")))
                {
                    string line;

                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] data = line.Split('|');
                        double savedValue;

                        if (data.Length >= 2 && data[0] == "EggPrice" &&
                            double.TryParse(data[1], NumberStyles.Float, CultureInfo.InvariantCulture, out savedValue) &&
                            savedValue > 0)
                        {
                            EggPrice = savedValue;
                        }
                        else if (data.Length >= 2 && data[0] == "DeliveryFee" &&
                            double.TryParse(data[1], NumberStyles.Float, CultureInfo.InvariantCulture, out savedValue) &&
                            savedValue >= 0)
                        {
                            DeliveryFee = savedValue;
                        }
                    }
                }
            }
        }
        catch
        {
            // If the file cannot be read, the default values are used
        }
    }

    static void SaveSettings()
    {
        List<string[]> settingRows = new List<string[]>();

        settingRows.Add(new string[] { "EggPrice", EggPrice.ToString("F2", CultureInfo.InvariantCulture) });
        settingRows.Add(new string[] { "DeliveryFee", DeliveryFee.ToString("F2", CultureInfo.InvariantCulture) });

        WriteTableFile("Settings.txt", new string[] { "Setting", "Value" }, settingRows);
    }

    // Registers a new customer account and saves it to Account.txt.
    static void RegisterCustomerAccount(List<Account> accounts)
    {
        SafeClear();
        Console.WriteLine("\n===== REGISTER NEW CUSTOMER ACCOUNT =====");

        string username = "";
        bool usernameIsUnique = false;

        // Keep asking until the username is not used by any existing account
        while (!usernameIsUnique)
        {
            Console.Write("Enter Username (press Enter to cancel): ");
            username = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Username cannot be empty.");
                return;
            }

            username = username.Replace("|", "").Trim();

            if (UsernameExists(accounts, username))
            {
                Console.WriteLine("This username is already taken. Please enter a different username.\n");
            }
            else
            {
                usernameIsUnique = true;
            }
        }

        Console.Write("Enter Password: ");
        string password = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(password) || password.Contains("|"))
        {
            Console.WriteLine("Invalid password. Password cannot be empty or contain '|'.");
            return;
        }

        password = password.Trim();

        Console.Write("Enter Full Name: ");
        string fullName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("Full name cannot be empty.");
            return;
        }

        fullName = fullName.Replace("|", " ").Trim();

        Console.Write("Enter Contact Number: ");
        string contactNumber = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(contactNumber))
        {
            Console.WriteLine("Contact number cannot be empty.");
            return;
        }

        contactNumber = contactNumber.Trim();

        if (!IsValidPhilippineNumber(contactNumber))
        {
            Console.WriteLine("Invalid contact number. It must be 11 digits and start with 09 (example: 09171234567).");
            return;
        }

        Console.Write("Enter Default Address (optional, press Enter to skip) ");
        string address = Console.ReadLine();

        if (address == null)
        {
            address = "";
        }
        address = address.Replace("|", " ").Trim();

        Account newCustomer = new Account(username, password, "Customer", fullName, contactNumber, address);
        accounts.Add(newCustomer);

        try
        {
            SaveAccountData(accounts);
            Console.WriteLine("\nCustomer account registered and saved to Account.txt!");
            Console.WriteLine("You can now log in with your username and password.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving customer account: " + ex.Message);
        }
    }

    // Returns true if the username is already used (Alex, alex and ALEX count as the same)
    static bool UsernameExists(List<Account> accounts, string username)
    {
        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Username.Trim().ToLower() == username.Trim().ToLower())
            {
                return true;
            }
        }

        return false;
    }

    // Returns true if the order belongs to the customer account (same matching as "View My Pre-Orders").
    static bool OrderBelongsToAccount(Order order, Account account)
    {
        if (!string.IsNullOrWhiteSpace(order.CustomerUsername))
        {
            return order.CustomerUsername.Trim().ToLower() == account.Username.Trim().ToLower();
        }

        return order.CustomerName.Trim().ToLower() == account.FullName.Trim().ToLower();
    }

    // Lets a logged-in customer delete their own account.
    // Blocked while the customer has active orders or unpaid balances.
    // The login and personal details are removed from Account.txt. Order and payment records are kept, but the
    // customer's name, username and delivery address are cleared from the orders so they stay anonymous and
    // cannot be picked up by a new account that reuses the same username.
    // Returns true if the account was deleted.
    static bool DeleteCustomerAccount(Account account, List<Account> accounts, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== DELETE MY ACCOUNT ==========");

        if (account.Role != "Customer")
        {
            Console.WriteLine("Only customer accounts can be deleted here.");
            return false;
        }

        // The built-in guest account is created by the program on every start and is not stored in Account.txt
        if (account.Username.Trim().ToLower() == "customer")
        {
            Console.WriteLine("The built-in guest customer account cannot be deleted.");
            return false;
        }

        List<Order> myOrders = new List<Order>();
        List<string> activeOrderNumbers = new List<string>();
        List<string> unpaidOrderNumbers = new List<string>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (!OrderBelongsToAccount(orders[i], account))
            {
                continue;
            }

            myOrders.Add(orders[i]);

            if (IsOrderActive(orders[i].OrderStatus))
            {
                activeOrderNumbers.Add(orders[i].OrderNumber + " (" + orders[i].OrderStatus + ")");
            }

            Payment orderPayment = FindPayment(payments, orders[i].OrderNumber);

            if (orderPayment != null && orders[i].OrderStatus != "Cancelled" && Math.Round(orderPayment.RemainingBalance, 2) > 0)
            {
                unpaidOrderNumbers.Add(orders[i].OrderNumber + " (balance PHP " + orderPayment.RemainingBalance.ToString("F2") + ")");
            }
        }

        if (activeOrderNumbers.Count > 0 || unpaidOrderNumbers.Count > 0)
        {
            Console.WriteLine("Your account cannot be deleted right now.");

            if (activeOrderNumbers.Count > 0)
            {
                Console.WriteLine("\nActive orders:");

                for (int i = 0; i < activeOrderNumbers.Count; i++)
                {
                    Console.WriteLine("  - " + activeOrderNumbers[i]);
                }
            }

            if (unpaidOrderNumbers.Count > 0)
            {
                Console.WriteLine("\nUnpaid balances:");

                for (int i = 0; i < unpaidOrderNumbers.Count; i++)
                {
                    Console.WriteLine("  - " + unpaidOrderNumbers[i]);
                }
            }

            Console.WriteLine("\nPlease wait until these orders are completed, delivered or cancelled and fully paid, then try again.");
            return false;
        }

        Console.WriteLine("This will permanently delete:");
        Console.WriteLine("  - Your login (username and password)");
        Console.WriteLine("  - Your full name, contact number and default address");
        Console.WriteLine("  - Your name, username and delivery address on your past orders");
        Console.WriteLine("\nYour completed order history and payment records will be kept without your personal details.");
        Console.WriteLine("This cannot be undone.");

        Console.Write("\nEnter your password to continue (press Enter to cancel): ");
        string passwordInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(passwordInput))
        {
            Console.WriteLine("Account deletion cancelled.");
            return false;
        }

        if (passwordInput != account.Password)
        {
            Console.WriteLine("Incorrect password. Your account was not deleted.");
            return false;
        }

        Console.Write("Are you sure you want to delete your account? (Y/N): ");
        string confirmDelete = Console.ReadLine();

        if (confirmDelete == null || confirmDelete.Trim().ToUpper() != "Y")
        {
            Console.WriteLine("Account deletion cancelled.");
            return false;
        }

        // Clear the personal details from the kept orders (old values are remembered in case saving fails)
        string removedMarker = "deleted-" + Guid.NewGuid().ToString("N").Substring(0, 8);
        string[] oldNames = new string[myOrders.Count];
        string[] oldUsernames = new string[myOrders.Count];
        string[] oldAddresses = new string[myOrders.Count];

        for (int i = 0; i < myOrders.Count; i++)
        {
            oldNames[i] = myOrders[i].CustomerName;
            oldUsernames[i] = myOrders[i].CustomerUsername;
            oldAddresses[i] = myOrders[i].DeliveryAddress;

            myOrders[i].CustomerName = "Deleted Customer";
            myOrders[i].CustomerUsername = removedMarker;

            if (!string.IsNullOrWhiteSpace(myOrders[i].DeliveryAddress))
            {
                myOrders[i].DeliveryAddress = "Removed";
            }
        }

        int accountIndex = accounts.IndexOf(account);
        accounts.Remove(account);

        try
        {
            SaveOrderData(orders, payments);
            SaveAccountData(accounts);
        }
        catch (Exception ex)
        {
            for (int i = 0; i < myOrders.Count; i++)
            {
                myOrders[i].CustomerName = oldNames[i];
                myOrders[i].CustomerUsername = oldUsernames[i];
                myOrders[i].DeliveryAddress = oldAddresses[i];
            }

            accounts.Insert(accountIndex, account);

            try
            {
                SaveOrderData(orders, payments);
            }
            catch
            {
            }

            Console.WriteLine("Error deleting account. Nothing was changed: " + ex.Message);
            return false;
        }

        Console.WriteLine("\nYour account has been deleted. Your order history and payment records were kept without your personal details.");
        return true;
    }

    // Account.txt : Username|Password|Role|FullName|ContactNumber|Address
    static void SaveAccountData(List<Account> accounts)
    {
        List<string[]> accountRows = new List<string[]>();

        for (int i = 0; i < accounts.Count; i++)
        {
            if (accounts[i].Role == "Customer" && accounts[i].Username.Trim().ToLower() != "customer")
            {
                accountRows.Add(new string[]
                {
                    accounts[i].Username,
                    accounts[i].Password,
                    accounts[i].Role,
                    accounts[i].FullName,
                    accounts[i].ContactNumber,
                    accounts[i].Address
                });
            }
        }

        WriteTableFile("Account.txt", new string[] { "Username", "Password", "Role", "FullName", "ContactNumber", "Address" }, accountRows);
    }

    static void LoadAccountData(List<Account> accounts)
    {
        if (File.Exists("Account.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Account.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 4)
                    {
                        continue;
                    }

                    string username = data[0].Trim();
                    string password = data[1];
                    string role = data[2].Trim();
                    string fullName = data[3].Trim();
                    string contactNumber = data.Length > 4 ? data[4].Trim() : "";
                    string address = data.Length > 5 ? data[5].Trim() : "";

                    bool exists = false;

                    for (int i = 0; i < accounts.Count; i++)
                    {
                        if (accounts[i].Username.Trim().ToLower() == username.ToLower())
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (!exists)
                    {
                        accounts.Add(new Account(username, password, role, fullName, contactNumber, address));
                    }
                }
            }
        }
    }

    // Displays all pre-orders in a table.
    static void DisplayAllOrdersTable(List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== ALL PRE-ORDERS ==========");

        if (orders.Count == 0)
        {
            Console.WriteLine("No pre-orders found.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 128));
        Console.WriteLine(Fit("Order No.", 22) + Fit("Customer", 16) + Fit("Type", 9) + Fit("Sched Date", 11) +
            "Qty".PadLeft(5) + "Total".PadLeft(10) + "Paid".PadLeft(10) + "Balance".PadLeft(10) + "  " + Fit("Payment", 15) + Fit("Status", 16));
        Console.WriteLine(new string('-', 128));

        for (int i = 0; i < orders.Count; i++)
        {
            Payment listPayment = FindPayment(payments, orders[i].OrderNumber);

            double listPaid = 0;
            double listBalance = orders[i].GetTotalAmount();
            string listPayStatus = "No Payment";

            if (listPayment != null)
            {
                listPaid = listPayment.AmountPaid;
                listBalance = listPayment.RemainingBalance;
                listPayStatus = GetPaymentStatusLabel(listPayment);
            }

            Console.WriteLine(Fit(orders[i].OrderNumber, 22) + Fit(orders[i].CustomerName, 16) + Fit(orders[i].FulfillmentType, 9) +
                Fit(orders[i].PickupDate, 11) + orders[i].Quantity.ToString().PadLeft(5) + Money(orders[i].GetTotalAmount(), 10) +
                Money(listPaid, 10) + Money(listBalance, 10) + "  " + Fit(listPayStatus, 15) + Fit(orders[i].OrderStatus, 16));
        }

        Console.WriteLine(new string('-', 128));
        Console.WriteLine("Eggs currently reserved by active orders: " + GetReservedEggs(orders));
    }

    // Displays all delivery orders with delivery address and arrangement details.
    static void ViewDeliveryOrders(List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== DELIVERY ORDERS ==========");

        List<Order> deliveryOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Delivery")
            {
                deliveryOrders.Add(orders[i]);
            }
        }

        if (deliveryOrders.Count == 0)
        {
            Console.WriteLine("No delivery orders found.");
            return;
        }

        for (int i = 0; i < deliveryOrders.Count; i++)
        {
            Payment pay = FindPayment(payments, deliveryOrders[i].OrderNumber);

            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Order No.:          " + deliveryOrders[i].OrderNumber);
            Console.WriteLine("Customer:           " + deliveryOrders[i].CustomerName);
            Console.WriteLine("Delivery Date:      " + deliveryOrders[i].PickupDate);
            Console.WriteLine("Delivery Address:   " + deliveryOrders[i].DeliveryAddress);
            Console.WriteLine("Quantity:           " + deliveryOrders[i].Quantity);
            Console.WriteLine("Delivery Fee:       PHP " + deliveryOrders[i].DeliveryFee.ToString("F2"));

            if (deliveryOrders[i].RescheduleFee > 0)
            {
                Console.WriteLine("Rescheduling Fee:   PHP " + deliveryOrders[i].RescheduleFee.ToString("F2"));
            }

            Console.WriteLine("Total Amount:       PHP " + deliveryOrders[i].GetTotalAmount().ToString("F2"));

            if (pay != null)
            {
                Console.WriteLine("Payment Type:       " + GetPaymentTypeLabel(pay.PaymentType));
                Console.WriteLine("Amount Paid:        PHP " + pay.AmountPaid.ToString("F2"));
                Console.WriteLine("Remaining Balance:  PHP " + pay.RemainingBalance.ToString("F2"));
                Console.WriteLine("Payment Status:     " + pay.PaymentStatus);
            }

            Console.WriteLine("Delivery Status:    " + deliveryOrders[i].OrderStatus);
        }

        Console.WriteLine("----------------------------------------");
    }

    // Displays all overdue pickup orders (Admin).
    static void ViewOverdueOrders(List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== OVERDUE PICKUP ORDERS ==========");

        List<Order> overdueOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Pickup" && orders[i].OrderStatus == "Overdue")
            {
                overdueOrders.Add(orders[i]);
            }
        }

        if (overdueOrders.Count == 0)
        {
            Console.WriteLine("No overdue pickup orders.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 112));
        Console.WriteLine("{0,-5}{1,-22}{2,-16}{3,-14}{4,6}{5,11}{6,11}{7,11}  {8,-14}",
            "No.", "Order No.", "Customer", "Pickup Date", "Qty", "Total", "Paid", "Balance", "Payment");
        Console.WriteLine(new string('-', 112));

        for (int i = 0; i < overdueOrders.Count; i++)
        {
            Payment pay = FindPayment(payments, overdueOrders[i].OrderNumber);
            double paid = pay != null ? pay.AmountPaid : 0;
            double balance = pay != null ? pay.RemainingBalance : overdueOrders[i].GetTotalAmount();
            string payStatus = pay != null ? pay.PaymentStatus : "No Payment";

            Console.WriteLine("{0,-5}{1,-22}{2,-16}{3,-14}{4,6}{5,11:F2}{6,11:F2}{7,11:F2}  {8,-14}",
                (i + 1), overdueOrders[i].OrderNumber, overdueOrders[i].CustomerName, overdueOrders[i].PickupDate,
                overdueOrders[i].Quantity, overdueOrders[i].GetTotalAmount(), paid, balance, payStatus);
        }

        Console.WriteLine(new string('-', 112));
    }

    // Admin adjusts the delivery fee of an active delivery order. The order status does not change.
    static void AdjustDeliveryFee(List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== ADJUST DELIVERY FEE ==========");

        List<Order> deliveryToAdjust = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Delivery" &&
                IsOrderActive(orders[i].OrderStatus) &&
                orders[i].OrderStatus != "Delivered")
            {
                deliveryToAdjust.Add(orders[i]);
            }
        }

        if (deliveryToAdjust.Count == 0)
        {
            Console.WriteLine("No active delivery orders found.");
            return;
        }

        for (int i = 0; i < deliveryToAdjust.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + deliveryToAdjust[i].OrderNumber + " | " +
                deliveryToAdjust[i].CustomerName + " | Date: " + deliveryToAdjust[i].PickupDate +
                " | Fee: PHP " + deliveryToAdjust[i].DeliveryFee.ToString("F2") +
                " | Status: " + deliveryToAdjust[i].OrderStatus);
        }

        Console.Write("\nSelect delivery order number (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > deliveryToAdjust.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        Order targetOrder = deliveryToAdjust[selected - 1];
        Payment targetPayment = FindPayment(payments, targetOrder.OrderNumber);

        Console.WriteLine("\nOrder Number:     " + targetOrder.OrderNumber);
        Console.WriteLine("Customer:         " + targetOrder.CustomerName);
        Console.WriteLine("Delivery Address: " + targetOrder.DeliveryAddress);
        Console.WriteLine("Delivery Date:    " + targetOrder.PickupDate);
        Console.WriteLine("Current Fee:      PHP " + targetOrder.DeliveryFee.ToString("F2"));

        Console.Write("\nEnter delivery fee (press Enter to keep PHP " + targetOrder.DeliveryFee.ToString("F2") + "): ");
        string feeInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(feeInput))
        {
            Console.WriteLine("No changes made.");
            return;
        }

        double newFee;
        if (!double.TryParse(feeInput, NumberStyles.Float, CultureInfo.InvariantCulture, out newFee) || newFee < 0 || newFee > 5000)
        {
            Console.WriteLine("Invalid delivery fee. Must be between 0 and 5000.");
            return;
        }

        newFee = Math.Round(newFee, 2);
        double newTotal = Math.Round(targetOrder.GetEggSubtotal() + newFee + targetOrder.RescheduleFee, 2);

        if (targetPayment != null && newTotal < targetPayment.AmountPaid)
        {
            Console.WriteLine("Cannot set a fee that lowers total below amount already paid (PHP " + targetPayment.AmountPaid.ToString("F2") + ").");
            return;
        }

        targetOrder.DeliveryFee = newFee;

        if (targetPayment != null)
        {
            targetPayment.RemainingBalance = Math.Round(newTotal - targetPayment.AmountPaid, 2);

            if (targetPayment.RemainingBalance <= 0)
            {
                targetPayment.RemainingBalance = 0;
                targetPayment.PaymentStatus = "Fully Paid";
            }
            else if (targetPayment.AmountPaid > 0)
            {
                targetPayment.PaymentStatus = "Partially Paid";
            }
            else
            {
                targetPayment.PaymentStatus = "Unpaid";
            }
        }

        try
        {
            SaveOrderData(orders, payments);
            Console.WriteLine("\nDelivery fee updated!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving delivery fee: " + ex.Message);
        }
    }

    // Allows Admin or Staff to update order / delivery progress status.
    static void UpdateOrderOrDeliveryStatus(string role, List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== UPDATE ORDER / DELIVERY STATUS ==========");

        List<Order> activeOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus))
            {
                activeOrders.Add(orders[i]);
            }
        }

        if (activeOrders.Count == 0)
        {
            Console.WriteLine("No active orders found.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 100));
        Console.WriteLine("{0,-5}{1,-23}{2,-20}{3,-10}{4,-13}{5,10}  {6,-16}",
            "No.", "Order No.", "Customer", "Type", "Sched Date", "Late Fee", "Status");
        Console.WriteLine(new string('-', 100));

        for (int i = 0; i < activeOrders.Count; i++)
        {
            string lateFeeText = "-";

            if (activeOrders[i].GetLateFee() > 0)
            {
                lateFeeText = activeOrders[i].GetLateFee().ToString("F2");
            }

            Console.WriteLine("{0,-5}{1,-23}{2}{3,-10}{4,-13}{5,10}  {6,-16}",
                (i + 1), activeOrders[i].OrderNumber, Fit(activeOrders[i].CustomerName, 20),
                activeOrders[i].FulfillmentType, activeOrders[i].PickupDate, lateFeeText, activeOrders[i].OrderStatus);
        }

        Console.WriteLine(new string('-', 100));
        Console.Write("Select order number (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > activeOrders.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        Order targetOrder = activeOrders[selected - 1];

        if (targetOrder.FulfillmentType == "Pickup")
        {
            if (targetOrder.OrderStatus == "Overdue")
            {
                Console.WriteLine("\nThis pickup order is Overdue (the customer did not collect it on time).");

                if (role == "Admin")
                {
                    Console.WriteLine("To extend the pickup date or cancel it, use 'Handle Overdue Pickup'.");
                }

                Console.WriteLine("1. Completed (Customer Pickup)");
                Console.WriteLine("0. Back");
                Console.Write("Select an option: ");

                if (Console.ReadLine() == "1")
                {
                    CompleteOrDeliverOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                }

                return;
            }

            Console.WriteLine("\nCurrent Status: " + targetOrder.OrderStatus);
            Console.WriteLine("1. Pending");
            Console.WriteLine("2. Ready for Pickup");
            Console.WriteLine("3. Completed (Customer Pickup)");
            Console.Write("Select new status: ");

            string statusChoice = Console.ReadLine();

            if (statusChoice == "1")
            {
                targetOrder.OrderStatus = "Pending";
            }
            else if (statusChoice == "2")
            {
                targetOrder.OrderStatus = "Ready for Pickup";
            }
            else if (statusChoice == "3")
            {
                CompleteOrDeliverOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                return;
            }
            else
            {
                Console.WriteLine("Invalid status selection.");
                return;
            }
        }
        else
        {
            Console.WriteLine("\nCurrent Delivery Status: " + targetOrder.OrderStatus);
            Console.WriteLine("1. Pending");
            Console.WriteLine("2. Delivered");
            Console.WriteLine("3. Delivery Failed");
            Console.Write("Select new delivery status: ");

            string statusChoice = Console.ReadLine();

            if (statusChoice == "1")
            {
                targetOrder.OrderStatus = "Pending";
            }
            else if (statusChoice == "2")
            {
                CompleteOrDeliverOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
                return;
            }
            else if (statusChoice == "3")
            {
                targetOrder.OrderStatus = "Delivery Failed";
            }
            else
            {
                Console.WriteLine("Invalid status selection.");
                return;
            }
        }

        try
        {
            SaveOrderData(orders, payments);
            Console.WriteLine("Order status updated to: " + targetOrder.OrderStatus);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving status update: " + ex.Message);
        }
    }

    // Records a balance payment for any active (non-cancelled, non-completed, non-delivered) order.
    static void RecordBalancePaymentForOrder(List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== RECORD BALANCE PAYMENT ==========");
        Console.Write("Enter Customer Name (or press Enter to list all unpaid orders, 0 to go back): ");
        string balanceName = Console.ReadLine();

        if (balanceName != null && balanceName.Trim() == "0")
        {
            return;
        }

        string searchFilter = balanceName == null ? "" : balanceName.Trim().ToUpper();

        List<Order> unpaidOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus))
            {
                bool nameMatches = (searchFilter == "") || orders[i].CustomerName.ToUpper().Contains(searchFilter);

                if (nameMatches)
                {
                    Payment checkPayment = FindPayment(payments, orders[i].OrderNumber);

                    if (checkPayment != null && checkPayment.RemainingBalance > 0)
                    {
                        unpaidOrders.Add(orders[i]);
                    }
                }
            }
        }

        if (unpaidOrders.Count == 0)
        {
            Console.WriteLine("No outstanding balance was found.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 124));
        Console.WriteLine("{0,-5}{1,-22}{2,-16}{3,-10}{4,8}{5,12}{6,12}{7,14}  {8,-12}{9,-13}",
            "No.", "Order Number", "Customer Name", "Type", "Qty", "Total", "Paid", "Balance", "Sched Date", "Status");
        Console.WriteLine(new string('-', 124));

        for (int i = 0; i < unpaidOrders.Count; i++)
        {
            Payment listPayment = FindPayment(payments, unpaidOrders[i].OrderNumber);
            double listPaid = Math.Round(listPayment.AmountPaid, 2, MidpointRounding.AwayFromZero);
            double listBalance = Math.Round(unpaidOrders[i].GetTotalAmount() - listPaid, 2, MidpointRounding.AwayFromZero);

            Console.WriteLine("{0,-5}{1,-22}{2,-16}{3,-10}{4,8}{5,12:F2}{6,12:F2}{7,14:F2}  {8,-12}{9,-13}",
                (i + 1), unpaidOrders[i].OrderNumber, unpaidOrders[i].CustomerName,
                unpaidOrders[i].FulfillmentType, unpaidOrders[i].Quantity,
                unpaidOrders[i].GetTotalAmount(), listPaid, listBalance,
                unpaidOrders[i].PickupDate, unpaidOrders[i].OrderStatus);
        }

        Console.WriteLine(new string('-', 124));
        Console.Write("Select the number from the list (0 to go back): ");

        int selectedNumber;

        if (!int.TryParse(Console.ReadLine(), out selectedNumber) || selectedNumber < 0 || selectedNumber > unpaidOrders.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selectedNumber == 0)
        {
            return;
        }

        Order payOrder = unpaidOrders[selectedNumber - 1];
        Payment orderPay = FindPayment(payments, payOrder.OrderNumber);

        double paidSoFar = Math.Round(orderPay.AmountPaid, 2, MidpointRounding.AwayFromZero);
        double balanceDue = Math.Round(payOrder.GetTotalAmount() - paidSoFar, 2, MidpointRounding.AwayFromZero);

        Console.WriteLine("\n----- PAYMENT DETAILS -----");
        Console.WriteLine("Order Number:       " + payOrder.OrderNumber);
        Console.WriteLine("Customer Name:      " + payOrder.CustomerName);
        Console.WriteLine("Fulfillment Type:   " + payOrder.FulfillmentType);
        Console.WriteLine("Quantity:           " + payOrder.Quantity);
        Console.WriteLine("Scheduled Date:     " + payOrder.PickupDate);
        Console.WriteLine("Payment Type:       " + GetPaymentTypeLabel(orderPay.PaymentType));
        Console.WriteLine("Egg Subtotal:       PHP " + payOrder.GetEggSubtotal().ToString("F2"));
        if (payOrder.FulfillmentType == "Delivery")
        {
            Console.WriteLine("Delivery Fee:       PHP " + payOrder.DeliveryFee.ToString("F2"));
        }
        if (payOrder.RescheduleFee > 0)
        {
            Console.WriteLine("Rescheduling Fee:   PHP " + payOrder.RescheduleFee.ToString("F2"));
        }
        if (payOrder.GetLateFee() > 0)
        {
            Console.WriteLine("Late Fee (" + payOrder.GetDaysOverdue() + " day/s): PHP " + payOrder.GetLateFee().ToString("F2"));
        }
        Console.WriteLine("Total Amount:       PHP " + payOrder.GetTotalAmount().ToString("F2"));
        Console.WriteLine("Amount Paid:        PHP " + paidSoFar.ToString("F2"));
        Console.WriteLine("Remaining Balance:  PHP " + balanceDue.ToString("F2"));
        Console.WriteLine("Payment Status:     " + orderPay.PaymentStatus);
        Console.Write("\nEnter payment amount (0 to go back): PHP ");

        double payAmount;

        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out payAmount))
        {
            Console.WriteLine("Invalid amount.");
            return;
        }

        payAmount = Math.Round(payAmount, 2, MidpointRounding.AwayFromZero);

        if (payAmount == 0)
        {
            return;
        }

        if (payAmount < 0 || payAmount > balanceDue)
        {
            Console.WriteLine("Amount must be greater than 0 and not more than the remaining balance.");
            return;
        }

        orderPay.AmountPaid = Math.Round(paidSoFar + payAmount, 2, MidpointRounding.AwayFromZero);
        orderPay.RemainingBalance = Math.Round(balanceDue - payAmount, 2, MidpointRounding.AwayFromZero);

        if (orderPay.RemainingBalance <= 0)
        {
            orderPay.RemainingBalance = 0;
            orderPay.PaymentStatus = "Fully Paid";
        }
        else
        {
            orderPay.PaymentStatus = "Partially Paid";
        }

        try
        {
            SaveOrderData(orders, payments);
            Console.WriteLine("\nPayment recorded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving payment: " + ex.Message);
        }

        Console.WriteLine("Amount Paid:        PHP " + orderPay.AmountPaid.ToString("F2"));
        Console.WriteLine("Remaining Balance:  PHP " + orderPay.RemainingBalance.ToString("F2"));
        Console.WriteLine("Payment Status:     " + orderPay.PaymentStatus);
    }

    // Completes a pickup order or marks a delivery order as Delivered after verifying full payment.
    static void CompleteOrDeliverOrder(Order doneOrder, List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        // A cancelled order can never be completed or delivered
        if (doneOrder.OrderStatus == "Cancelled")
        {
            Console.WriteLine("This order was cancelled and cannot be completed or delivered.");
            return;
        }

        Payment donePayment = FindPayment(payments, doneOrder.OrderNumber);

        if (donePayment == null)
        {
            Console.WriteLine("Payment record not found for this order.");
            return;
        }

        if (!IsOrderActive(doneOrder.OrderStatus))
        {
            Console.WriteLine("This order is already " + doneOrder.OrderStatus + ".");
            return;
        }

        if (donePayment.RemainingBalance > 0)
        {
            Console.WriteLine("Cannot complete order. Remaining balance: PHP " + donePayment.RemainingBalance.ToString("F2"));
            if (donePayment.PaymentType == "COD")
            {
                Console.WriteLine("This is a Cash on Delivery order. Collect the payment upon delivery and record it using 'Record Balance Payment' first.");
            }
            else
            {
                Console.WriteLine("Record the balance payment first.");
            }
            return;
        }

        // The late fee must be read before the status changes (it only applies while the order is Overdue)
        double lateFeeCharged = doneOrder.GetLateFee();
        string oldStatus = doneOrder.OrderStatus;

        string doneReceipt = "REC-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
        EggSale preOrderSale = new EggSale(DateTime.Now.ToString("yyyy-MM-dd"), doneOrder.Quantity, doneOrder.PricePerEgg, doneReceipt, lateFeeCharged);

        int salesCountBefore = eggSales.Count;
        eggSales.Add(preOrderSale);

        // The delivery fee and the rescheduling fees are income too. They are recorded here, once,
        // when the order is completed or delivered (a cancelled order never reaches this point).
        double otherFees = Math.Round(doneOrder.DeliveryFee + doneOrder.RescheduleFee, 2, MidpointRounding.AwayFromZero);

        if (otherFees > 0)
        {
            RecordLateFeeIncome(eggSales, otherFees);
        }

        if (doneOrder.FulfillmentType == "Delivery")
        {
            doneOrder.OrderStatus = "Delivered";
        }
        else
        {
            doneOrder.OrderStatus = "Completed";
        }

        try
        {
            SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
            SaveOrderData(orders, payments);
            Console.WriteLine("\nOrder marked as " + doneOrder.OrderStatus + " and recorded as a sale!");
        }
        catch (Exception ex)
        {
            // Undo the changes so the sale and the fees cannot be counted twice later
            while (eggSales.Count > salesCountBefore)
            {
                eggSales.RemoveAt(eggSales.Count - 1);
            }

            doneOrder.OrderStatus = oldStatus;

            try
            {
                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                SaveOrderData(orders, payments);
            }
            catch
            {
            }

            Console.WriteLine("Error saving data: " + ex.Message);
            Console.WriteLine("The order was NOT completed. Please try again.");
            return;
        }

        DisplayFarmRecord(preOrderSale);
    }

    static void CompleteOrDeliverFromList(string role, List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== COMPLETE PICKUP / MARK DELIVERED ==========");

        List<Order> activeOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus))
            {
                activeOrders.Add(orders[i]);
            }
        }

        if (activeOrders.Count == 0)
        {
            Console.WriteLine("No active orders found.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 100));
        Console.WriteLine("{0,-5}{1,-23}{2,-20}{3,-10}{4,-13}{5,-17}{6,12}",
            "No.", "Order No.", "Customer", "Type", "Sched Date", "Status", "Balance");
        Console.WriteLine(new string('-', 100));

        for (int i = 0; i < activeOrders.Count; i++)
        {
            Payment pay = FindPayment(payments, activeOrders[i].OrderNumber);
            double bal = pay != null ? pay.RemainingBalance : activeOrders[i].GetTotalAmount();

            Console.WriteLine("{0,-5}{1,-23}{2}{3,-10}{4,-13}{5,-17}{6,12}",
                (i + 1), activeOrders[i].OrderNumber, Fit(activeOrders[i].CustomerName, 20),
                activeOrders[i].FulfillmentType, activeOrders[i].PickupDate, activeOrders[i].OrderStatus, bal.ToString("F2"));
        }

        Console.WriteLine(new string('-', 100));
        Console.Write("Select order number (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > activeOrders.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        Order doneOrder = activeOrders[selected - 1];

        CompleteOrDeliverOrder(doneOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
    }

    // Moves an order to a new date, sets it back to Pending and adds the PHP 50 rescheduling fee.
    // This is the ONLY place the fee is added. If the new date is the same as the current date
    // nothing changes and false is returned, so the same reschedule can never be charged twice.
    static bool RescheduleOrder(Order order, DateTime newDate)
    {
        // Only active orders can be rescheduled (a cancelled, completed or delivered order stays as it is)
        if (!IsOrderActive(order.OrderStatus))
        {
            return false;
        }

        string newDateText = newDate.ToString("yyyy-MM-dd");

        if (order.PickupDate == newDateText)
        {
            return false;
        }

        order.PickupDate = newDateText;
        order.OrderStatus = "Pending";
        order.RescheduleFee = Math.Round(order.RescheduleFee + Order.RescheduleFeeAmount, 2, MidpointRounding.AwayFromZero);

        return true;
    }

    // Recalculates the remaining balance and payment status from the order total.
    static void RecalculatePaymentBalance(Order order, Payment payment)
    {
        double newBalance = Math.Round(order.GetTotalAmount() - payment.AmountPaid, 2, MidpointRounding.AwayFromZero);

        if (newBalance < 0)
        {
            newBalance = 0;
        }

        payment.RemainingBalance = newBalance;

        if (newBalance <= 0)
        {
            payment.PaymentStatus = "Fully Paid";
        }
        else if (payment.AmountPaid > 0)
        {
            payment.PaymentStatus = "Partially Paid";
        }
        else
        {
            payment.PaymentStatus = "Unpaid";
        }
    }

    // Admin handles overdue pickup orders: extend date, complete, or cancel (no late fee added).
    static void HandleOverduePickupOrder(List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== HANDLE OVERDUE PICKUP ==========");

        List<Order> overdueOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Pickup" && orders[i].OrderStatus == "Overdue")
            {
                overdueOrders.Add(orders[i]);
            }
        }

        if (overdueOrders.Count == 0)
        {
            Console.WriteLine("No overdue pickup orders found.");
            return;
        }

        for (int i = 0; i < overdueOrders.Count; i++)
        {
            Payment pay = FindPayment(payments, overdueOrders[i].OrderNumber);
            double bal = pay != null ? pay.RemainingBalance : overdueOrders[i].GetTotalAmount();

            Console.WriteLine((i + 1) + ". " + overdueOrders[i].OrderNumber + " | " +
                overdueOrders[i].CustomerName + " | Scheduled: " + overdueOrders[i].PickupDate +
                " | Qty: " + overdueOrders[i].Quantity + " | Balance: PHP " + bal.ToString("F2"));
        }

        Console.Write("\nSelect overdue order number (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > overdueOrders.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        Order targetOrder = overdueOrders[selected - 1];

        Console.WriteLine("\nSelected Order: " + targetOrder.OrderNumber + " (" + targetOrder.CustomerName + ")");
        Console.WriteLine("1. Extend Pickup Date");
        Console.WriteLine("2. Mark as Completed");
        Console.WriteLine("3. Cancel Order");
        Console.WriteLine("0. Back");
        Console.Write("Select an action: ");

        string action = Console.ReadLine();

        if (action == "1")
        {
            Console.Write("Enter new pickup date (YYYY-MM-DD): ");
            string newDateInput = Console.ReadLine();
            DateTime newDate;

            if (!DateTime.TryParse(newDateInput, out newDate) || newDate.Date < DateTime.Today)
            {
                Console.WriteLine("Invalid date. New pickup date must be today or a future date.");
                return;
            }

            if (newDate.ToString("yyyy-MM-dd") == targetOrder.PickupDate)
            {
                Console.WriteLine("The new date is the same as the current pickup date. No reschedule was made and no fee was charged.");
                return;
            }

            Console.WriteLine("\nA rescheduling fee of PHP " + Order.RescheduleFeeAmount.ToString("F2") + " will be added to this order.");
            Console.Write("Confirm reschedule to " + newDate.ToString("yyyy-MM-dd") + "? (Y/N): ");
            string confirmReschedule = Console.ReadLine();

            if (confirmReschedule == null || confirmReschedule.Trim().ToUpper() != "Y")
            {
                Console.WriteLine("Reschedule cancelled. No fee was charged.");
                return;
            }

            // The total WITHOUT the late fee (read before the order changes). Anything paid above it is a paid late fee.
            double totalWithoutLateFee = Math.Round(targetOrder.GetTotalAmount() - targetOrder.GetLateFee(), 2, MidpointRounding.AwayFromZero);

            // Moves the date, sets the status to Pending and adds the PHP 50 rescheduling fee (once)
            if (!RescheduleOrder(targetOrder, newDate))
            {
                Console.WriteLine("No reschedule was made and no fee was charged.");
                return;
            }

            // A late fee the customer already paid is kept and recorded as income. An unpaid late fee is waived.
            Payment extendPayment = FindPayment(payments, targetOrder.OrderNumber);
            double lateFeePaid = 0;

            if (extendPayment != null)
            {
                lateFeePaid = Math.Round(extendPayment.AmountPaid - totalWithoutLateFee, 2, MidpointRounding.AwayFromZero);

                if (lateFeePaid > 0)
                {
                    extendPayment.AmountPaid = Math.Round(extendPayment.AmountPaid - lateFeePaid, 2, MidpointRounding.AwayFromZero);
                    RecordLateFeeIncome(eggSales, lateFeePaid);
                }
                else
                {
                    lateFeePaid = 0;
                }
            }

            // Updates the remaining balance so it includes the rescheduling fee
            SyncLateFeeBalances(orders, payments);

            try
            {
                if (lateFeePaid > 0)
                {
                    SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                }

                SaveOrderData(orders, payments);
                Console.WriteLine("Pickup date extended to " + targetOrder.PickupDate + " with no late fee.");
                Console.WriteLine("Rescheduling fee added: PHP " + Order.RescheduleFeeAmount.ToString("F2"));
                Console.WriteLine("New Total Amount:       PHP " + targetOrder.GetTotalAmount().ToString("F2"));

                if (extendPayment != null)
                {
                    Console.WriteLine("Remaining Balance:      PHP " + extendPayment.RemainingBalance.ToString("F2"));
                }

                if (lateFeePaid > 0)
                {
                    Console.WriteLine("The late fee already paid (PHP " + lateFeePaid.ToString("F2") + ") was kept and recorded as income.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving order: " + ex.Message);
            }
        }
        else if (action == "2")
        {
            CompleteOrDeliverOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
        }
        else if (action == "3")
        {
            CancelExistingOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
        }
    }

    // Admin reschedules or cancels a failed delivery order.
    static void RescheduleFailedDeliveryOrder(List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== RESCHEDULE FAILED DELIVERY ==========");

        List<Order> failedDeliveries = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType == "Delivery" && orders[i].OrderStatus == "Delivery Failed")
            {
                failedDeliveries.Add(orders[i]);
            }
        }

        if (failedDeliveries.Count == 0)
        {
            Console.WriteLine("No failed delivery orders found.");
            return;
        }

        for (int i = 0; i < failedDeliveries.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + failedDeliveries[i].OrderNumber + " | " +
                failedDeliveries[i].CustomerName + " | Date: " + failedDeliveries[i].PickupDate +
                " | Address: " + failedDeliveries[i].DeliveryAddress);
        }

        Console.Write("\nSelect failed delivery order (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > failedDeliveries.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        Order targetOrder = failedDeliveries[selected - 1];

        Console.WriteLine("\n1. Reschedule Delivery Date");
        Console.WriteLine("2. Cancel Order");
        Console.WriteLine("0. Back");
        Console.Write("Select an action: ");

        string action = Console.ReadLine();

        if (action == "1")
        {
            Console.Write("Enter new delivery date (YYYY-MM-DD): ");
            string newDateInput = Console.ReadLine();
            DateTime newDate;

            if (!DateTime.TryParse(newDateInput, out newDate) || newDate.Date < DateTime.Today)
            {
                Console.WriteLine("Invalid date. New delivery date must be today or a future date.");
                return;
            }

            if (newDate.ToString("yyyy-MM-dd") == targetOrder.PickupDate)
            {
                Console.WriteLine("The new date is the same as the current delivery date. No reschedule was made and no fee was charged.");
                return;
            }

            Console.WriteLine("\nA rescheduling fee of PHP " + Order.RescheduleFeeAmount.ToString("F2") + " will be added to this order.");
            Console.Write("Confirm reschedule to " + newDate.ToString("yyyy-MM-dd") + "? (Y/N): ");
            string confirmReschedule = Console.ReadLine();

            if (confirmReschedule == null || confirmReschedule.Trim().ToUpper() != "Y")
            {
                Console.WriteLine("Reschedule cancelled. No fee was charged.");
                return;
            }

            Payment reschedulePayment = FindPayment(payments, targetOrder.OrderNumber);

            // Remember the original values so everything can be restored if saving fails
            string oldPickupDate = targetOrder.PickupDate;
            string oldOrderStatus = targetOrder.OrderStatus;
            double oldRescheduleFee = targetOrder.RescheduleFee;
            double oldAmountPaid = 0;
            double oldRemainingBalance = 0;
            string oldPaymentStatus = "";

            if (reschedulePayment != null)
            {
                oldAmountPaid = reschedulePayment.AmountPaid;
                oldRemainingBalance = reschedulePayment.RemainingBalance;
                oldPaymentStatus = reschedulePayment.PaymentStatus;
            }

            // Moves the date, sets the status to Pending and adds the PHP 50 rescheduling fee (once)
            if (!RescheduleOrder(targetOrder, newDate))
            {
                Console.WriteLine("No reschedule was made and no fee was charged.");
                return;
            }

            if (reschedulePayment != null)
            {
                RecalculatePaymentBalance(targetOrder, reschedulePayment);
            }

            try
            {
                SaveOrderData(orders, payments);
                Console.WriteLine("Delivery rescheduled to " + targetOrder.PickupDate + " (Status: Pending).");
                Console.WriteLine("Rescheduling fee added: PHP " + Order.RescheduleFeeAmount.ToString("F2"));
                Console.WriteLine("New Total Amount:       PHP " + targetOrder.GetTotalAmount().ToString("F2"));

                if (reschedulePayment != null)
                {
                    Console.WriteLine("Remaining Balance:      PHP " + reschedulePayment.RemainingBalance.ToString("F2"));
                }
            }
            catch (Exception ex)
            {
                // Undo the reschedule so the screen and the files agree
                targetOrder.PickupDate = oldPickupDate;
                targetOrder.OrderStatus = oldOrderStatus;
                targetOrder.RescheduleFee = oldRescheduleFee;

                if (reschedulePayment != null)
                {
                    reschedulePayment.AmountPaid = oldAmountPaid;
                    reschedulePayment.RemainingBalance = oldRemainingBalance;
                    reschedulePayment.PaymentStatus = oldPaymentStatus;
                }

                Console.WriteLine("Error saving order: " + ex.Message);
                Console.WriteLine("The rescheduling failed. The order was restored to its original date, status and fees.");
            }
        }
        else if (action == "2")
        {
            CancelExistingOrder(targetOrder, flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
        }
    }

    static void CancelActiveOrderFromList(List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Console.WriteLine("\n========== CANCEL ORDER ==========");

        List<Order> activeOrders = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus))
            {
                activeOrders.Add(orders[i]);
            }
        }

        if (activeOrders.Count == 0)
        {
            Console.WriteLine("No active orders available to cancel.");
            return;
        }

        for (int i = 0; i < activeOrders.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + activeOrders[i].OrderNumber + " | " +
                activeOrders[i].CustomerName + " | " + activeOrders[i].FulfillmentType +
                " | Date: " + activeOrders[i].PickupDate + " | Status: " + activeOrders[i].OrderStatus);
        }

        Console.Write("\nSelect order number to cancel (0 to go back): ");
        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > activeOrders.Count)
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        if (selected == 0)
        {
            return;
        }

        CancelExistingOrder(activeOrders[selected - 1], flocks, productionRecords, feedRecords, eggSales, expenses, orders, payments);
    }

    static void CancelExistingOrder(Order cancelOrder, List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses, List<Order> orders, List<Payment> payments)
    {
        Payment cancelPayment = FindPayment(payments, cancelOrder.OrderNumber);

        if (!IsOrderActive(cancelOrder.OrderStatus))
        {
            Console.WriteLine("Only active orders can be cancelled. This order is " + cancelOrder.OrderStatus + ".");
            return;
        }

        // Overdue pickup orders: the late fee is kept and only the rest of the payment is refunded
        double lateFeeKept = cancelOrder.GetLateFee();
        double refundAmount = 0;

        if (cancelPayment != null)
        {
            if (lateFeeKept > cancelPayment.AmountPaid)
            {
                lateFeeKept = cancelPayment.AmountPaid;
            }

            refundAmount = Math.Round(cancelPayment.AmountPaid - lateFeeKept, 2, MidpointRounding.AwayFromZero);
        }
        else
        {
            lateFeeKept = 0;
        }

        if (lateFeeKept > 0)
        {
            Console.WriteLine("\nThis pickup order is overdue by " + cancelOrder.GetDaysOverdue() + " day/s.");
            Console.WriteLine("Amount Paid:        PHP " + cancelPayment.AmountPaid.ToString("F2"));
            Console.WriteLine("Late Fee Kept:      PHP " + lateFeeKept.ToString("F2"));
            Console.WriteLine("Refund to Customer: PHP " + refundAmount.ToString("F2"));
        }

        Console.Write("Cancel order " + cancelOrder.OrderNumber + " for " + cancelOrder.CustomerName + "? (Y/N): ");
        string confirmCancel = Console.ReadLine();

        if (confirmCancel == null || confirmCancel.Trim().ToUpper() != "Y")
        {
            Console.WriteLine("Cancellation aborted.");
            return;
        }

        
        string oldOrderStatus = cancelOrder.OrderStatus;
        double oldAmountPaid = 0;
        double oldRemainingBalance = 0;
        string oldPaymentStatus = "";
        int salesCountBefore = eggSales.Count;

        if (cancelPayment != null)
        {
            oldAmountPaid = cancelPayment.AmountPaid;
            oldRemainingBalance = cancelPayment.RemainingBalance;
            oldPaymentStatus = cancelPayment.PaymentStatus;
        }

        cancelOrder.OrderStatus = "Cancelled";

        if (cancelPayment != null)
        {
            // Nothing more is owed on a cancelled order
            cancelPayment.RemainingBalance = 0;

            if (lateFeeKept > 0)
            {
                RecordLateFeeIncome(eggSales, lateFeeKept);
            }

            // The refund goes back to the customer, so the payment record keeps only the money
            // the farm really keeps (the late fee, which was recorded as income above)
            cancelPayment.AmountPaid = Math.Round(lateFeeKept, 2, MidpointRounding.AwayFromZero);

            if (refundAmount > 0)
            {
                cancelPayment.PaymentStatus = "Refunded";
                Console.WriteLine("Refund to customer: PHP " + refundAmount.ToString("F2"));
            }
            else
            {
                cancelPayment.PaymentStatus = "Cancelled";
            }
        }

        try
        {
            if (lateFeeKept > 0)
            {
                SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
            }

            SaveOrderData(orders, payments);
            Console.WriteLine("Order cancelled. " + cancelOrder.Quantity + " eggs returned to available inventory.");
            Console.WriteLine("Available eggs now: " + GetAvailableEggs(productionRecords, eggSales, orders));
        }
        catch (Exception ex)
        {
           
            cancelOrder.OrderStatus = oldOrderStatus;

            if (cancelPayment != null)
            {
                cancelPayment.AmountPaid = oldAmountPaid;
                cancelPayment.RemainingBalance = oldRemainingBalance;
                cancelPayment.PaymentStatus = oldPaymentStatus;
            }

            while (eggSales.Count > salesCountBefore)
            {
                eggSales.RemoveAt(eggSales.Count - 1);
            }

            try
            {
                if (lateFeeKept > 0)
                {
                    SaveFarmData(flocks, productionRecords, feedRecords, eggSales, expenses);
                }

                SaveOrderData(orders, payments);
            }
            catch
            {
            }

            Console.WriteLine("Error saving data: " + ex.Message);
            Console.WriteLine("The order was NOT cancelled. Please try again.");
        }
    }

    // Asks for a customer name, lists that customer's pending orders and lets the user pick one.
    // Returns the chosen order, or null if nothing was chosen (a message is already shown).
    static Order SelectPendingOrderByName(List<Order> orders, List<Payment> payments)
    {
        Console.Write("Enter Customer Name (0 to go back): ");
        string nameInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nameInput))
        {
            Console.WriteLine("Customer name cannot be empty.");
            return null;
        }

        if (nameInput.Trim() == "0")
        {
            return null;
        }

        List<Order> matches = new List<Order>();

        for (int i = 0; i < orders.Count; i++)
        {
            if (IsOrderActive(orders[i].OrderStatus) &&
                orders[i].CustomerName.ToUpper().Contains(nameInput.Trim().ToUpper()))
            {
                matches.Add(orders[i]);
            }
        }

        if (matches.Count == 0)
        {
            Console.WriteLine("No active orders found for that name.");
            return null;
        }

        Console.WriteLine("\n" + new string('-', 112));
        Console.WriteLine("{0,-5}{1,-23}{2,-16}{3,-12}{4,-12}{5,6}{6,11}{7,11}  {8,-15}", "No.", "Order No.", "Customer", "Order Date", "Sched Date", "Qty", "Total", "Balance", "Payment");
        Console.WriteLine(new string('-', 112));

        for (int i = 0; i < matches.Count; i++)
        {
            Payment matchPayment = FindPayment(payments, matches[i].OrderNumber);

            double balance = matches[i].GetTotalAmount();
            string payStatus = "No Payment";

            if (matchPayment != null)
            {
                balance = matchPayment.RemainingBalance;
                payStatus = GetPaymentStatusLabel(matchPayment);
            }

            Console.WriteLine("{0,-5}{1,-23}{2,-16}{3,-12}{4,-12}{5,6}{6,11:F2}{7,11:F2}  {8,-15}", (i + 1), matches[i].OrderNumber, matches[i].CustomerName, matches[i].OrderDate, matches[i].PickupDate, matches[i].Quantity, matches[i].GetTotalAmount(), balance, payStatus);
        }

        Console.WriteLine(new string('-', 112));
        Console.Write("Select the number from the list (0 to go back): ");

        int selected;

        if (!int.TryParse(Console.ReadLine(), out selected) || selected < 0 || selected > matches.Count)
        {
            Console.WriteLine("Invalid selection.");
            return null;
        }

        if (selected == 0)
        {
            Console.WriteLine("Cancelled.");
            return null;
        }

        return matches[selected - 1];
    }

    // Returns the status if it is one of the valid order statuses. Otherwise the order is set to Pending
    // and a warning is remembered so the owner can fix the text file.
    static string CheckOrderStatus(string status, string orderNumber)
    {
        string[] validStatuses = { "Pending", "Ready for Pickup", "Overdue", "Delivery Failed", "Completed", "Delivered", "Cancelled" };

        for (int i = 0; i < validStatuses.Length; i++)
        {
            if (string.Equals(validStatuses[i], status.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return validStatuses[i];
            }
        }

        LoadWarning = LoadWarning + "Warning: order " + orderNumber + " has an unknown status '" + status + "'. It was set to Pending.\n";
        return "Pending";
    }

    // Records fee income that the farm keeps (late fee, delivery fee or rescheduling fees) as a sale line with 0 eggs
    static void RecordLateFeeIncome(List<EggSale> eggSales, double amount)
    {
        string feeReceipt = "FEE-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");

        eggSales.Add(new EggSale(DateTime.Now.ToString("yyyy-MM-dd"), 0, 0, feeReceipt, amount));
    }

    // Philippine mobile number: exactly 11 digits and starts with 09
    static bool IsValidPhilippineNumber(string number)
    {
        if (number == null || number.Length != 11)
        {
            return false;
        }

        if (!number.StartsWith("09"))
        {
            return false;
        }

        for (int i = 0; i < number.Length; i++)
        {
            if (!char.IsDigit(number[i]))
            {
                return false;
            }
        }

        return true;
    }

    // Keeps the remaining balance of pickup orders in line with the late fee.
    // The late fee grows PHP 10 per day while the order is Overdue and is removed if the pickup date is extended.
    static void SyncLateFeeBalances(List<Order> orders, List<Payment> payments)
    {
        for (int i = 0; i < orders.Count; i++)
        {
            if (orders[i].FulfillmentType != "Pickup" || !IsOrderActive(orders[i].OrderStatus))
            {
                continue;
            }

            Payment syncPayment = FindPayment(payments, orders[i].OrderNumber);

            if (syncPayment == null)
            {
                continue;
            }

            double newBalance = Math.Round(orders[i].GetTotalAmount() - syncPayment.AmountPaid, 2, MidpointRounding.AwayFromZero);

            if (newBalance < 0)
            {
                newBalance = 0;
            }

            if (Math.Abs(newBalance - syncPayment.RemainingBalance) > 0.001)
            {
                syncPayment.RemainingBalance = newBalance;

                if (newBalance <= 0)
                {
                    syncPayment.PaymentStatus = "Fully Paid";
                }
                else if (syncPayment.AmountPaid > 0)
                {
                    syncPayment.PaymentStatus = "Partially Paid";
                }
                else
                {
                    syncPayment.PaymentStatus = "Unpaid";
                }
            }
        }
    }

    // Readable payment type for displays. Full and Half are shown as stored; COD is spelled out.
    static string GetPaymentTypeLabel(string paymentType)
    {
        if (paymentType == "COD")
        {
            return "COD (Cash on Delivery)";
        }

        return paymentType;
    }

    // Short payment status for table columns. COD orders are tagged so they stand out from Full/Half orders.
    static string GetPaymentStatusLabel(Payment payment)
    {
        if (payment.PaymentType != "COD")
        {
            return payment.PaymentStatus;
        }

        if (payment.PaymentStatus == "Unpaid")
        {
            return "COD - Unpaid";
        }

        if (payment.PaymentStatus == "Partially Paid")
        {
            return "COD - Partial";
        }

        if (payment.PaymentStatus == "Fully Paid")
        {
            return "COD - Paid";
        }

        return payment.PaymentStatus;
    }

    static Payment FindPayment(List<Payment> payments, string orderNumber)
    {
        for (int i = 0; i < payments.Count; i++)
        {
            if (payments[i].OrderNumber == orderNumber)
            {
                return payments[i];
            }
        }

        return null;
    }

    static void SaveOrderData(List<Order> orders, List<Payment> payments)
    {
        List<string[]> orderRows = new List<string[]>();

        for (int i = 0; i < orders.Count; i++)
        {
            orderRows.Add(new string[]
            {
                orders[i].OrderNumber,
                orders[i].CustomerName,
                orders[i].OrderDate,
                orders[i].PickupDate,
                orders[i].Quantity.ToString(),
                orders[i].PricePerEgg.ToString("F2", CultureInfo.InvariantCulture),
                orders[i].OrderStatus,
                orders[i].CustomerUsername,
                orders[i].FulfillmentType,
                orders[i].DeliveryAddress,
                orders[i].DeliveryFee.ToString("F2", CultureInfo.InvariantCulture),
                orders[i].RescheduleFee.ToString("F2", CultureInfo.InvariantCulture)
            });
        }

        WriteTableFile("Orders.txt", new string[] { "OrderNumber", "CustomerName", "OrderDate", "ScheduledDate", "Quantity", "PricePerEgg", "OrderStatus", "Username", "FulfillmentType", "DeliveryAddress", "DeliveryFee", "RescheduleFee" }, orderRows);

        List<string[]> paymentRows = new List<string[]>();

        for (int i = 0; i < payments.Count; i++)
        {
            paymentRows.Add(new string[]
            {
                payments[i].OrderNumber,
                payments[i].PaymentType,
                payments[i].AmountPaid.ToString("F2", CultureInfo.InvariantCulture),
                payments[i].RemainingBalance.ToString("F2", CultureInfo.InvariantCulture),
                payments[i].PaymentStatus
            });
        }

        WriteTableFile("Payments.txt", new string[] { "OrderNumber", "PaymentType", "AmountPaid", "RemainingBalance", "PaymentStatus" }, paymentRows);
    }

    static void LoadOrderData(List<Order> orders, List<Payment> payments)
    {
        if (File.Exists("Orders.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Orders.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 7)
                    {
                        continue;
                    }

                    string loadedStatus = CheckOrderStatus(data[6], data[0]);

                    Order loadedOrder;

                    if (data.Length >= 11)
                    {
                        loadedOrder = new Order(data[0], data[1], data[2], data[3], int.Parse(data[4]), double.Parse(data[5], CultureInfo.InvariantCulture), loadedStatus, data[7], data[8], data[9], double.Parse(data[10], CultureInfo.InvariantCulture));
                    }
                    else
                    {
                        loadedOrder = new Order(data[0], data[1], data[2], data[3], int.Parse(data[4]), double.Parse(data[5], CultureInfo.InvariantCulture), loadedStatus);
                    }

                    // RescheduleFee is the 12th column. Older Orders.txt files do not have it, so the fee stays 0.
                    double loadedRescheduleFee;

                    if (data.Length >= 12 && double.TryParse(data[11], NumberStyles.Float, CultureInfo.InvariantCulture, out loadedRescheduleFee) && loadedRescheduleFee > 0)
                    {
                        loadedOrder.RescheduleFee = loadedRescheduleFee;
                    }

                    orders.Add(loadedOrder);
                }
            }
        }

        if (File.Exists("Payments.txt"))
        {
            using (StringReader reader = new StringReader(ReadTableText("Payments.txt")))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] data = line.Split('|');

                    if (data.Length < 5)
                    {
                        continue;
                    }

                    payments.Add(new Payment(data[0], data[1], double.Parse(data[2], CultureInfo.InvariantCulture), double.Parse(data[3], CultureInfo.InvariantCulture), data[4]));
                }
            }
        }
    }

    static void SaveFarmData(List<Flock> flocks, List<ProductionRecord> productionRecords, List<FeedRecord> feedRecords, List<EggSale> eggSales, List<FarmExpense> expenses)
    {
        //Save flock information
        List<string[]> flockRows = new List<string[]>();

        for (int i = 0; i < flocks.Count; i++)
        {
            flockRows.Add(new string[] { flocks[i].FlockID, flocks[i].NumberOfChickens.ToString(), flocks[i].ChickenType });
        }

        WriteTableFile("Flock.txt", new string[] { "FlockID", "NumberOfChickens", "ChickenType" }, flockRows);

        //Save production records
        List<string[]> productionRows = new List<string[]>();

        for (int i = 0; i < productionRecords.Count; i++)
        {
            productionRows.Add(new string[] { productionRecords[i].Date, productionRecords[i].FlockID, productionRecords[i].EggsCollected.ToString(), productionRecords[i].DamagedEggs.ToString(), productionRecords[i].UnsellableEggs.ToString() });
        }

        WriteTableFile("Production.txt", new string[] { "Date", "FlockID", "EggsCollected", "DamagedEggs", "UnsellableEggs" }, productionRows);

        //Save feed records
        List<string[]> feedRows = new List<string[]>();

        for (int i = 0; i < feedRecords.Count; i++)
        {
            feedRows.Add(new string[] { feedRecords[i].Date, feedRecords[i].FeedUsedKg.ToString(CultureInfo.InvariantCulture), feedRecords[i].CostPerKg.ToString(CultureInfo.InvariantCulture) });
        }

        WriteTableFile("Feed.txt", new string[] { "Date", "FeedUsedKg", "CostPerKg" }, feedRows);

        //Save egg sales
        List<string[]> salesRows = new List<string[]>();

        for (int i = 0; i < eggSales.Count; i++)
        {
            salesRows.Add(new string[] { eggSales[i].Date, eggSales[i].EggsSold.ToString(), eggSales[i].PricePerEgg.ToString("F2", CultureInfo.InvariantCulture), eggSales[i].ReceiptNumber, eggSales[i].LateFee.ToString("F2", CultureInfo.InvariantCulture) });
        }

        WriteTableFile("EggSales.txt", new string[] { "Date", "EggsSold", "PricePerEgg", "ReceiptNumber", "LateFee" }, salesRows);

        //Save operating expenses
        List<string[]> expenseRows = new List<string[]>();

        for (int i = 0; i < expenses.Count; i++)
        {
            expenseRows.Add(new string[] { expenses[i].Date, expenses[i].ExpenseName, expenses[i].Amount.ToString(CultureInfo.InvariantCulture) });
        }

        WriteTableFile("Expenses.txt", new string[] { "Date", "ExpenseName", "Amount" }, expenseRows);
    }


    static List<Account> CreateDefaultAccounts()
    {
        List<Account> accounts = new List<Account>();

        accounts.Add(new Account("admin", "admin123", "Admin"));
        accounts.Add(new Account("staff", "staff123", "Staff"));
        accounts.Add(new Account("customer", "customer123", "Customer", "Guest Customer", "", ""));

        return accounts;
    }
}