using Microsoft.AspNetCore.Mvc;
using Moq;
using VehiclesManagement.API.Api.Person;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Person;
using VehiclesManagement.Contract.Responses;
using VehiclesManagement.Persistence.Models;

namespace VehiclesManagement.Test
{
    public class PersonControllerTest
    {
        private readonly Mock<IPersonService> _serviceMock;
        private readonly GetPersonController _getPersonController;
        private readonly AddPersonController _addPersonController;
        private readonly UpdatePersonController _updatePersonController;
        private readonly DeletePersonController _deletePersonController;
        private readonly GetAllPersonController _getAllPersonController;

        public PersonControllerTest()
        {
            _serviceMock = new Mock<IPersonService>();
            _getPersonController = new GetPersonController(_serviceMock.Object);
            _addPersonController = new AddPersonController(_serviceMock.Object);
            _updatePersonController = new UpdatePersonController(_serviceMock.Object);
            _deletePersonController = new DeletePersonController(_serviceMock.Object);
            _getAllPersonController = new GetAllPersonController(_serviceMock.Object);
        }

        [Fact]
        public async Task Get_Person_ReturnsOk_WithPerson()
        {
            var personId = Guid.NewGuid();
            var personResponse = new PersonResponse() { 
                PersonId = personId,
                PersonName = "Test",
            };

            _serviceMock
                .Setup(r => r.GetPersonById(personId))
                .ReturnsAsync(personResponse);

            var result = await _getPersonController.GetPerson(personId);

            OkObjectResult objectResponse = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, objectResponse.StatusCode);
            Assert.Equal(personResponse, objectResponse.Value);
        }

        [Fact]
        public async Task Add_Person_ReturnsOK()
        {
            var request = new AddPersonRequest()
            {
                personName = "Test"
            };

            _serviceMock
                .Setup(r => r.AddPerson(request));

            var result = await _addPersonController.AddPerson(request);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task Update_Person_ReturnsOK()
        {
            var request = new UpdatePersonRequest()
            {
                personId = Guid.NewGuid(),
                personName = "Test"
            };

            _serviceMock
                .Setup(r => r.UpdatePerson(request));

            var result = await _updatePersonController.UpdatePerson(request);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_Person_ReturnsOK()
        {
            Guid personId = Guid.NewGuid();

            _serviceMock
                .Setup(r => r.DeletePerson(personId));

            var result = await _deletePersonController.Delete(personId);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task GetAll_Person_ReturnsOK_WithPersonList()
        {
            var responses = new List<PersonResponse>() {
                new PersonResponse{
                    PersonId = Guid.NewGuid(),
                    PersonName = "Test 1",
                },
                new PersonResponse{
                    PersonId = Guid.NewGuid(),
                    PersonName = "Test 2",
                }
            };

            _serviceMock
                .Setup(r => r.GetPersons())
                .ReturnsAsync(responses);

            var result = await _getAllPersonController.GetAllPerson();

            OkObjectResult objectResponse = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, objectResponse.StatusCode);
            Assert.Equal(responses, objectResponse.Value);
        }
    }
}
