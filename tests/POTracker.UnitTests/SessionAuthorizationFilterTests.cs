using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using POTracker.Security;

namespace POTracker.UnitTests;

public sealed class SessionAuthorizationFilterTests
{
    [Theory]
    [InlineData("Viewer", 403)]
    [InlineData("Production", 403)]
    [InlineData("Admin", 200)]
    public void UserDirectoryExcelRequiresAdmin(string role, int expectedStatus)
    {
        var http = new DefaultHttpContext();
        var session = new TestSession();
        session.SetString("UserName", "test-user");
        session.SetString("Role", role);
        http.Features.Set<ISessionFeature>(new TestSessionFeature { Session = session });
        http.Request.Method = HttpMethods.Get;

        var descriptor = new ActionDescriptor();
        descriptor.RouteValues["controller"] = "AdminUsersExcelApi";
        descriptor.RouteValues["action"] = "GetUsers";
        var context = new AuthorizationFilterContext(
            new ActionContext(http, new RouteData(), descriptor),
            new List<IFilterMetadata>());

        new SessionAuthorizationFilter().OnAuthorization(context);

        if (expectedStatus == 200)
            Assert.Null(context.Result);
        else
            Assert.Equal(expectedStatus, Assert.IsType<ObjectResult>(context.Result).StatusCode);
    }

    private sealed class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> _values = new();
        public bool IsAvailable => true;
        public string Id { get; } = Guid.NewGuid().ToString("N");
        public IEnumerable<string> Keys => _values.Keys;
        public void Clear() => _values.Clear();
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => _values.Remove(key);
        public void Set(string key, byte[] value) => _values[key] = value;
        public bool TryGetValue(string key, [NotNullWhen(true)] out byte[]? value) =>
            _values.TryGetValue(key, out value);
    }

    private sealed class TestSessionFeature : ISessionFeature
    {
        public ISession Session { get; set; } = null!;
    }
}
