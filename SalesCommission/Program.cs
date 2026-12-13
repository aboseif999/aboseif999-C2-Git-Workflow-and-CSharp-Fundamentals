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
    // Rule 1: net sales = gross sales - returned products
    decimal netSales = grossSales - returnedProducts;

    // Rule 2: target achievement % = net sales / monthly target * 100
    decimal targetAchievement = netSales / monthlyTarget * 100m;

    // Rule 3: commission rate by target achievement
    decimal commissionRate;
    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100m)
    {
        commissionRate = 2m;
    }
    else if (targetAchievement < 150m)
    {
        commissionRate = 5m;
    }
    else
    {
        commissionRate = 8m;
    }

    decimal originalCommission = netSales * commissionRate / 100m;

        // Rule 4: return rate % = returned products / gross sales * 100
       decimal returnRate;
    if (grossSales > 0)
    {
        returnRate = returnedProducts / grossSales * 100m;
    }
    else
    {
        returnRate = 0m;
    }

    // Rule 5: more than 10% returns halves the commission
    decimal commissionDeduction = 0m;
    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 50m / 100m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    // Rule 6: performance bonus - 2,000 EGP when achievement is at least 150% and return rate at most 5%
    decimal performanceBonus = 0m;
    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }

        // Rule 7: final compensation = basic salary + final commission + performance bonus
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

        // Rule 8: performance status for managers
    string performanceStatus;
    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }
    // ========== REPORT ==========
Console.WriteLine("==================================================");
Console.WriteLine("          MONTHLY COMPENSATION REPORT");
Console.WriteLine("==================================================");
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Basic Salary: {basicSalary} EGP");
Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Gross Sales: {grossSales} EGP");
Console.WriteLine($"Returned Products: {returnedProducts} EGP");
Console.WriteLine($"Net Sales: {netSales} EGP");
Console.WriteLine($"Monthly Target: {monthlyTarget} EGP");
Console.WriteLine($"Target Achievement: {targetAchievement}%");
Console.WriteLine($"Return Rate: {returnRate}%");
Console.WriteLine("--------------------------------------------------");
Console.WriteLine($"Commission Rate: {commissionRate}%");
Console.WriteLine($"Original Commission: {originalCommission} EGP");
Console.WriteLine($"Commission Deduction: {commissionDeduction} EGP");
Console.WriteLine($"Final Commission: {finalCommission} EGP");
Console.WriteLine($"Performance Bonus: {performanceBonus} EGP");
Console.WriteLine($"Final Compensation: {finalCompensation} EGP");
Console.WriteLine($"Performance Status: {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}