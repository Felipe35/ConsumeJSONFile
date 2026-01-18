using System.Text.Json;
public class Program
{
    

    static void Main(string[] args)
    {
     IEmployeeService service = new EmployeeServiceImpl();
     Console.WriteLine("List all employees");
     service.ListAll();
     
     Console.WriteLine("Get an employee");
     Employee emp = service.GetEmployee(2);
     if(emp != null)
        {
            Console.WriteLine("emp founded: " + emp.Name);
        }
        else
        {
            Console.WriteLine("emp no founded!");        
        }
    Console.WriteLine("Create a new employee");
    Employee laura = new Employee();
    laura.Name = "laura";
    service.UpsertEmployee(laura);

    Console.WriteLine("List all employees + new employee added");
    service.ListAll();

    Console.WriteLine("Update existing employee");
    Employee updateLaura = new Employee();
    updateLaura.Id = laura.Id;
    updateLaura.Name = "Laura Victoria";
    service.UpsertEmployee(updateLaura);

    Console.WriteLine("List all employees + update employee");
    service.ListAll();
    

    }
}




