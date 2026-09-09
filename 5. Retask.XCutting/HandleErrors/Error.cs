using System.Net;

namespace Retask.XCutting.HandleErrors
{
    public sealed record Error(HttpStatusCode Code, string Description) { }
}
