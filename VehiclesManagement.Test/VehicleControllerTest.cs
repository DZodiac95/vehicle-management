using Microsoft.AspNetCore.Mvc;
using Moq;
using VehiclesManagement.API.Api.Vehicle;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Contract.Requests.Vehicle;
using VehiclesManagement.Contract.Responses;

namespace VehiclesManagement.Test
{
    public class VehicleControllerTest
    {
        private readonly Mock<IVehicleService> _vehicleServiceMock;
        private readonly AddVehicleController _addVehicleControllerMock;
        private readonly UpdateVehicleController _updateVehiclecontrollerMock;
        private readonly GetAllVehicleController _getAllVehiclecontrollerMock;
        private readonly GetVehicleByIdController _getVehicleByIdcontrollerMock;
        private readonly DeleteVehicleController _deleteVehiclecontrollerMock;

        public VehicleControllerTest() { 
            _vehicleServiceMock = new Mock<IVehicleService>();
            _addVehicleControllerMock = new AddVehicleController(_vehicleServiceMock.Object);
            _updateVehiclecontrollerMock = new UpdateVehicleController(_vehicleServiceMock.Object);
            _getAllVehiclecontrollerMock = new GetAllVehicleController(_vehicleServiceMock.Object);
            _getVehicleByIdcontrollerMock = new GetVehicleByIdController(_vehicleServiceMock.Object);
            _deleteVehiclecontrollerMock = new DeleteVehicleController(_vehicleServiceMock.Object);
        }

        [Fact]
        public async Task Get_Vehicle_ReturnsOk_WithVehicle()
        {
            var vehicleId = Guid.NewGuid();
            var personId = Guid.NewGuid();
            var vehicleTypeId = Guid.NewGuid();
            var vehicleResponse = new VehicleResponse()
            {
                VehicleId = vehicleId,
                PersonId = personId,
                VehicleTypeId = vehicleTypeId,
                VehicleLicensePlate = "Test"
            };

            _vehicleServiceMock
                .Setup(r => r.GetVehicleById(vehicleId))
                .ReturnsAsync(vehicleResponse);

            var result = await _getVehicleByIdcontrollerMock.GetVehicleById(vehicleId);

            OkObjectResult objectResponse = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, objectResponse.StatusCode);
            Assert.Equal(vehicleResponse, objectResponse.Value);
        }

        [Fact]
        public async Task Add_Vehicle_ReturnsOK()
        {
            var request = new AddVehicleRequest()
            {
                personId = Guid.NewGuid(),
                vehicleTypeId = Guid.NewGuid(),
                vehicleLicensePlate = "Test"
            };

            _vehicleServiceMock
                .Setup(r => r.AddVehicle(request));

            var result = await _addVehicleControllerMock.AddVehicle(request);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task Update_Vehicle_ReturnsOK()
        {
            var request = new UpdateVehicleRequest()
            {
                vehicleId = Guid.NewGuid(),
                personId = Guid.NewGuid(),
                vehicleTypeId = Guid.NewGuid(),
                vehicleLicensePlate = "Test"
            };

            _vehicleServiceMock
                .Setup(r => r.UpdateVehicle(request));

            var result = await _updateVehiclecontrollerMock.UpdateVehicle(request);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task Delete_Vehicle_ReturnsOK()
        {
            Guid vehicle = Guid.NewGuid();

            _vehicleServiceMock
                .Setup(r => r.DeleteVehicle(vehicle));

            var result = await _deleteVehiclecontrollerMock.DeleteVehicle(vehicle);

            OkResult objectResponse = Assert.IsType<OkResult>(result);
            Assert.Equal(200, objectResponse.StatusCode);
        }

        [Fact]
        public async Task GetAll_Vehicle_ReturnsOK_WithVehicleList()
        {
            var responses = new List<VehicleResponse>() {
                new VehicleResponse{
                    PersonId = Guid.NewGuid(),
                    VehicleId = Guid.NewGuid(),
                    VehicleLicensePlate = "Test",
                    VehicleTypeId = Guid.NewGuid()
                },
                new VehicleResponse{
                    PersonId = Guid.NewGuid(),
                    VehicleId = Guid.NewGuid(),
                    VehicleLicensePlate = "Test 2",
                    VehicleTypeId = Guid.NewGuid()
                }
            };

            _vehicleServiceMock
                .Setup(r => r.GetVehicles())
                .ReturnsAsync(responses);

            var result = await _getAllVehiclecontrollerMock.GetAllVehicle();

            OkObjectResult objectResponse = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, objectResponse.StatusCode);
            Assert.Equal(responses, objectResponse.Value);
        }
    }
}
