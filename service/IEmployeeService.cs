public interface IEmployeeService
{
    void ListAll();
    Employee GetEmployee(int id);
    Employee UpsertEmployee(Employee employee);
    void DeleteEmployee(Employee employee);
}