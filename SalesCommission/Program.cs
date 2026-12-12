// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    // Rule 1: net sales = gross sales - returned products
    decimal netSales = grossSales - returnedProducts;

    // ========== REPORT ==========
    Console.WriteLine($"Employee: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");
}
else
{
    Console.WriteLine(errorMessage);
}