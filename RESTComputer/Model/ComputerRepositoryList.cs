namespace RESTComputer.Model
{
    public class ComputerRepositoryList : IComputerRepository
    {
        private List<Computer> computers = new List<Computer>();
        private int nextId = 1;

        public ComputerRepositoryList(bool includeData = true)
        {
            if (includeData)
            {
                // Initialize with some sample data
                AddComputer(new Computer { Model = "Dell XPS 13", Price = 999 });
                AddComputer(new Computer { Model = "MacBook Pro", Price = 1299 });
                AddComputer(new Computer { Model = "HP Spectre x360", Price = 1099 });
            }

        }

        public Computer AddComputer(Computer computer)
        {
            computer.ID = nextId++;
            computers.Add(computer);
            return computer;
        }

        public IEnumerable<Computer> GetAllComputers()
        {
            return computers;
        }

        public Computer? GetComputerById(int id)
        {
            return computers.FirstOrDefault(c => c.ID == id);
        }

        public Computer? UpdateComputer(int id, Computer updatedComputer)
        {
            var computer = GetComputerById(id);
            if (computer != null)
            {
                computer.Model = updatedComputer.Model;
                computer.Price = updatedComputer.Price;
                return computer;
            }
            return null;
        }

        public Computer? DeleteComputer(int id)
        {
            var computer = GetComputerById(id);
            if (computer != null)
            {
                computers.Remove(computer);
                return computer;
            }
            return null;
        }
    }
}
