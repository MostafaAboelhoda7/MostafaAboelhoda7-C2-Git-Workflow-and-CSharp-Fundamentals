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

    // ========== REPORT ==========
    Console.WriteLine("==================================================");
    Console.WriteLine("        SALES REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name          : {employeeName}");
    Console.WriteLine($"Basic Salary           : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");


}