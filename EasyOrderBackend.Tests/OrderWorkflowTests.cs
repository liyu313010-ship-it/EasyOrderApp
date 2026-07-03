using EasyOrderBackend.Constants;

namespace EasyOrderBackend.Tests;

public class OrderWorkflowTests
{
    [Theory]
    [InlineData(OrderStatus.Submitted, OrderStatus.Preparing)]
    [InlineData(OrderStatus.Preparing, OrderStatus.Served)]
    [InlineData(OrderStatus.Paid, OrderStatus.Completed)]
    public void AllowsExpectedAdminTransitions(string current, string next) =>
        Assert.True(OrderWorkflow.CanAdminTransition(current, next));

    [Theory]
    [InlineData(OrderStatus.Submitted, OrderStatus.Paid)]
    [InlineData(OrderStatus.Served, OrderStatus.Paid)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Preparing)]
    public void RejectsInvalidAdminTransitions(string current, string next) =>
        Assert.False(OrderWorkflow.CanAdminTransition(current, next));

    [Fact]
    public void OnlyServedOrdersCanSettle()
    {
        Assert.True(OrderWorkflow.CanSettle(OrderStatus.Served));
        Assert.False(OrderWorkflow.CanSettle(OrderStatus.Submitted));
    }
}
