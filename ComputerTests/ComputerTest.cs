using System;
using System.Diagnostics.Metrics;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using RESTComputer.Model;
using Xunit;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ComputerTests
{
    public class ComputerTest
    {
        bool useDatabase = true;
        IComputerRepository repo;
        public ComputerTest()
        {
            if(useDatabase)
            {
                var options = new DbContextOptionsBuilder<ComputersDbContext>();
                options.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Computer;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
                ComputersDbContext _dbContext = new(options.Options);
                _dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE dbo.Computer");
                repo = new ComputerRepositoryDatabase(_dbContext);
            }
            else
            {
                repo = new ComputerRepositoryList(includeData: false);
            }
        }

        [Fact]
        public void AddComputer_AssignsId_And_CanBeRetrieved()
        {
            var c = new Computer { Model = "TestModel", Price = 123 };
            var added = repo.AddComputer(c);

            Assert.True(added.ID > 0);
            var fetched = repo.GetComputerById(added.ID);
            Assert.NotNull(fetched);
            Assert.Equal("TestModel", fetched!.Model);
            Assert.Equal(123, fetched.Price);
        }

        [Fact]
        public void GetAll_ReturnsAllAddedComputers()
        {
            var a = repo.AddComputer(new Computer { Model = "A", Price = 10 });
            var b = repo.AddComputer(new Computer { Model = "B", Price = 20 });

            var all = repo.GetAllComputers().ToList();
            Assert.Contains(all, x => x.ID == a.ID && x.Model == "A");
            Assert.Contains(all, x => x.ID == b.ID && x.Model == "B");
        }

        [Fact]
        public void UpdateComputer_ChangesValues()
        {
            var original = repo.AddComputer(new Computer { Model = "Old", Price = 50 });

            var updated = repo.UpdateComputer(original.ID, new Computer { Model = "New", Price = 150 });
            Assert.NotNull(updated);
            Assert.Equal(original.ID, updated!.ID);
            Assert.Equal("New", updated.Model);
            Assert.Equal(150, updated.Price);

            var fetched = repo.GetComputerById(original.ID);
            Assert.Equal("New", fetched!.Model);
            Assert.Equal(150, fetched.Price);
        }

        [Fact]
        public void DeleteComputer_RemovesAndReturnsDeleted()
        {
            var added = repo.AddComputer(new Computer { Model = "ToDelete", Price = 999 });

            var deleted = repo.DeleteComputer(added.ID);
            Assert.NotNull(deleted);
            Assert.Equal(added.ID, deleted!.ID);

            var fetched = repo.GetComputerById(added.ID);
            Assert.Null(fetched);
        }
    }
}
