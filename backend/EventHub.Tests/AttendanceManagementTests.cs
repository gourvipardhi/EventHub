
using EventHub.API.Models;
using EventHub.API.DTOs.Attendance;
using EventHub.API.DTOs.Dashboard;
using EventHub.API.DTOs.Reports;
using Xunit;

namespace EventHub.Tests;

public class AttendanceManagementTests
{
    [Fact]
    public void NewBooking_AttendedAt_ShouldBeNull()
    {
        var booking = new Booking();

        Assert.Null(booking.AttendedAt);
    }

    [Fact]
    public void Booking_CanStoreAttendanceTimestamp()
    {
        var now = DateTime.UtcNow;

        var booking = new Booking
        {
            AttendedAt = now
        };

        Assert.Equal(now, booking.AttendedAt);
    }

    [Fact]
    public void NewBooking_ReminderSentAt_ShouldBeNull()
    {
        var booking = new Booking();

        Assert.Null(booking.ReminderSentAt);
    }

    [Fact]
    public void AttendanceResponse_DefaultIsAttended_ShouldBeFalse()
    {
        var response = new AttendanceResponseDto();

        Assert.False(response.IsAttended);
    }

    [Fact]
    public void AttendanceResponse_DefaultAttendedAt_ShouldBeNull()
    {
        var response = new AttendanceResponseDto();

        Assert.Null(response.AttendedAt);
    }

    [Fact]
    public void Dashboard_DefaultTotalAttendance_ShouldBeZero()
    {
        var dashboard = new DashboardStatsDto();

        Assert.Equal(0, dashboard.TotalAttendance);
    }

    [Fact]
    public void EventReport_DefaultTotalAttendance_ShouldBeZero()
    {
        var report = new EventReportDto();

        Assert.Equal(0, report.TotalAttendance);
    }

    [Fact]
    public void EventReport_DefaultAttendancePercentage_ShouldBeZero()
    {
        var report = new EventReportDto();

        Assert.Equal(0m, report.AttendancePercentage);
    }

    [Fact]
    public void ParticipantReport_DefaultIsAttended_ShouldBeFalse()
    {
        var report = new ParticipantReportDto();

        Assert.False(report.IsAttended);
    }

    [Fact]
    public void ParticipantReport_DefaultAttendedAt_ShouldBeNull()
    {
        var report = new ParticipantReportDto();

        Assert.Null(report.AttendedAt);
    }
}
