using Microsoft.EntityFrameworkCore;
using Moq;
using VehiclesManagement.Persistence.Models;

namespace VehiclesManagement.Test
{
    public static class TestData
    {
        public static void Create(Mock<VehiclesManagementContext> mockContext)
        {
            var productList = MockPersonList().AsQueryable();
            var mockProduct = new Mock<DbSet<Person>>();
            mockProduct.As<IQueryable<Person>>().Setup(m => m.Provider).Returns(productList.Provider);
            mockProduct.As<IQueryable<Person>>().Setup(m => m.Expression).Returns(productList.Expression);
            mockProduct.As<IQueryable<Person>>().Setup(m => m.ElementType).Returns(productList.ElementType);
            mockProduct.As<IQueryable<Person>>().Setup(m => m.GetEnumerator()).Returns(productList.GetEnumerator());
            mockContext.Setup(c => c.Persons).Returns(mockProduct.Object);
        }

        public static List<Person> MockPersonList()
        {
            return new List<Person>() {
                new Person(){
                    PersonId = Guid.Parse("f0eeca31-0bd5-44f8-8952-5362fa77d137"),
                    PersonName = "Name 1"
                },
                new Person(){
                    PersonId = Guid.Parse("ccac715d-8b4f-47f0-8591-031a9a5671a4"),
                    PersonName = "Name 2"
                },
                new Person(){
                    PersonId = Guid.Parse("884951c1-79ff-4f6e-b284-94dcc25ee575"),
                    PersonName = "Name 3"
                },
            };
        }
    }
}
