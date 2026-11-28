using EventHub.API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace EventHub.Tests;

public class HealthCheckTests
{
    [Fact]
    public void HealthController_GetStatus_ReturnsHealthyStatus()
    {
        // Arrange
        var controller = new HealthController();

        // Act
        var result = controller.GetStatus();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(okResult.Value);

        // Verify status property value via reflection or JSON check
        var statusProperty = okResult.Value.GetType().GetProperty("status");
        Assert.NotNull(statusProperty);
        var statusValue = statusProperty.GetValue(okResult.Value)?.ToString();

        Assert.Equal("Healthy", statusValue);
    }
}
