using Azure;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using VehiclesManagement.API.Api.Person;
using VehiclesManagement.Business.Services;
using VehiclesManagement.Data.Models;

namespace VehiclesManagement.Test
{
    public class PersonControllerTest
    {
        private readonly Mock<IPersonService> _serviceMock;
        private readonly GetPersonController _controller;

        public PersonControllerTest()
        {
            _serviceMock = new Mock<IPersonService>();
            _controller = new GetPersonController(_serviceMock.Object);
        }

        [Fact]
        public async Task Get_WhenUserExists_ReturnsOkWithUser()
        {
            var userId = Guid.NewGuid();
            var userDto = new Person() { 
                PersonId = userId,
                PersonName = "Test",
            };

            //_serviceMock
            //    .Setup(r => r.GetPersonById(userId))
            //    .ReturnsAsync(userDto);

            //var result = await _controller.GetPerson(userId);

            //ObjectResult objectResponse = Assert.IsType<ObjectResult>(result);
            //Assert.Equal(200, objectResponse.StatusCode);
        }
    }
}
