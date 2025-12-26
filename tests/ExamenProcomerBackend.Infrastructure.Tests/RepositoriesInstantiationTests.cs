using FluentAssertions;
using ExamenProcomerBackend.Infrastructure.Data;
using ExamenProcomerBackend.Infrastructure.Repositories;
using ExamenProcomerBackend.Application.Interfaces;
using Xunit;

namespace ExamenProcomerBackend.Infrastructure.Tests
{
    public class RepositoriesInstantiationTests
    {
        [Fact]
        public void CanInstantiate_ProfesorRepositories_WithDapperContext()
        {
            var ctx = new DapperContext("Server=(local);Database=Fake;User Id=sa;Password=Passw0rd;");

            var cmdRepo = new ProfesorCommandRepository(ctx);
            var qryRepo = new ProfesorQueryRepository(ctx);

            cmdRepo.Should().NotBeNull();
            qryRepo.Should().NotBeNull();

            cmdRepo.Should().BeAssignableTo<IProfesorCommandRepository>();
            qryRepo.Should().BeAssignableTo<IProfesorQueryRepository>();
        }
    }
}
