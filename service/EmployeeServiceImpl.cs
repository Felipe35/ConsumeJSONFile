using System.Text.Json;
public class EmployeeServiceImpl : IEmployeeService
{   
    private string projectRoot = Directory.GetParent(AppContext.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
    
    public void DeleteEmployee(Employee employee)
    {
        throw new NotImplementedException();
    }

    public Employee GetEmployee(int id)
    {
        string jsonText = JsonReader.GetInstance().Read("db", "employees.json");
        Employee? emp = null;

    if (string.IsNullOrWhiteSpace(jsonText))
        return null;


    List<Employee>? employees = JsonSerializer.Deserialize<List<Employee>>(jsonText);

    if (employees == null)// list is empty?
        return null;

    foreach (var e in employees)
    {
        if (e != null && e.Id == id)
        {
            emp = e;
            break; // employee founded
        }
    }

    return emp;// either null or emp

    }

    public void ListAll()
{
    string jsonText = JsonReader.GetInstance().Read("db", "employees.json");

    if (!string.IsNullOrWhiteSpace(jsonText))
    {
        List<Employee>? employees = JsonSerializer.Deserialize<List<Employee>>(jsonText);

        if (employees == null)
            throw new Exception("The file exists but the JSON is empty or is an invalid array.");

        Console.WriteLine($"Read {employees.Count} employees:");
        foreach (var e in employees)
        {
            if (e != null)
                Console.WriteLine($"- {e.Id}: {e.Name}");
        }
    }
    else
    {
        Console.WriteLine("Can not reead the file.");
    }
}

public Employee UpsertEmployee(Employee employee)
    {
        var reader = JsonReader.GetInstance();

   
    string jsonText = reader.Read("db", "employees.json").Trim();
    if (string.IsNullOrWhiteSpace(jsonText))
        jsonText = "[]";


    var employees = JsonSerializer.Deserialize<List<Employee>>(jsonText);
    if (employees == null)
        throw new Exception("JSON is not a valid array of employees.");

    // Keeps the id sequence in the json file
    Employee? existing = null;
    int maxId = 0;

    foreach (var e in employees)
    {
        if (e == null) continue;

        if (e.Id > maxId) maxId = e.Id;

        if (employee.Id > 0 && e.Id == employee.Id)
            existing = e;
    }

    if (existing == null)// if does not exist, create one
    {
        // new emp
        employee.Id = maxId + 1;
        employees.Add(employee);
        existing = employee;
    }
    else
    {
        existing.Name = employee.Name;
        
    }

    var options = new JsonSerializerOptions { WriteIndented = true };
    string updatedJson = JsonSerializer.Serialize(employees, options);
    reader.Write("db", "employees.json", updatedJson);

    return existing;
    }
}