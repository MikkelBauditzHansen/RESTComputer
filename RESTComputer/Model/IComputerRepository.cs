
namespace RESTComputer.Model
{
    public interface IComputerRepository
    {
        Computer AddComputer(Computer computer);
        Computer? DeleteComputer(int id);
        IEnumerable<Computer> GetAllComputers();
        Computer? GetComputerById(int id);
        Computer? UpdateComputer(int id, Computer updatedComputer);
    }
}