namespace RESTComputer.Model
{
    public class ComputerRepositoryDatabase : IComputerRepository
    {
        private readonly ComputersDbContext _context;
        public ComputerRepositoryDatabase(ComputersDbContext context)
        {
            _context = context;
        }
        public Computer AddComputer(Computer computer)
        {
            if (computer == null)
            {
                throw new ArgumentNullException(nameof(computer));
            }
            _context.Computer.Add(computer);
            _context.SaveChanges();
            return computer;
        }
        public IEnumerable<Computer> GetAllComputers()
        {
            return _context.Computer.ToList();
        }
        public Computer? GetComputerById(int id)
        {
            return _context.Computer.Find(id);
        }
        public Computer? UpdateComputer(int id, Computer updatedComputer)
        {
            var computer = GetComputerById(id);
            if (computer != null)
            {
                computer.Model = updatedComputer.Model;
                computer.Price = updatedComputer.Price;
                _context.SaveChanges();
                return computer;
            }
            return null;
        }
        public Computer? DeleteComputer(int id)
        {
            var computer = GetComputerById(id);
            if (computer != null)
            {
                _context.Computer.Remove(computer);
                _context.SaveChanges();
                return computer;
            }
            return null;
        }
    }
}
