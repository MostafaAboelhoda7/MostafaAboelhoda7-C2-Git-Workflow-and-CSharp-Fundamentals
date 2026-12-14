// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}



if (isValid)
{
    // ========== CALCULATIONS ==========

    // Rule 1: net sales
    decimal netSales = grossSales - returnedProducts;

    // Rule 2: target achievement (always net sales, never gross)
    decimal targetAchievement = netSales / monthlyTarget * 100;

    // Rule 3: commission rate and original commission
    decimal commissionRatePercent;
    if (targetAchievement >= 150)
    {
        commissionRatePercent = 8;
    }
    else if (targetAchievement >= 100)
    {
        commissionRatePercent = 5;
    }
    else if (targetAchievement >= 50)
    {
        commissionRatePercent = 2;
    }
    else
    {
        commissionRatePercent = 0;
    }
    decimal originalCommission = netSales * commissionRatePercent / 100;

    // Rule 4: return rate (0% when gross sales is 0)
    decimal returnRate = 0;
    if (grossSales > 0)
    {
        returnRate = returnedProducts / grossSales * 100;
    }

    // Rule 5: return penalty (only above 10%)
    decimal commissionDeduction = 0;
    if (returnRate > 10)
    {
        commissionDeduction = originalCommission * 50 / 100;
    }
    decimal finalCommission = originalCommission - commissionDeduction;
    // Rule 6: performance bonus
    decimal performanceBonus = 0;
    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000;
    }

    // Rule 7: final compensation
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // Rule 8: performance status
    string performanceStatus;
    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }
    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("        SALES REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Gross Sales            : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products      : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales              : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target         : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement     : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate            : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate        : {commissionRatePercent}%");
    Console.WriteLine($"Original Commission    : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction   : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission       : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus      : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation     : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status     : {performanceStatus}");
    Console.WriteLine("==================================================");
}
else
{
    Console.WriteLine(errorMessage);
}