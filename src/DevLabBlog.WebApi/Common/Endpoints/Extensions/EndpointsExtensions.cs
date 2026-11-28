using DevLabBlog.WebApi.Common.Endpoints.Interfaces;

namespace DevLabBlog.WebApi.Common.Endpoints.Extensions;

internal static class EndpointsExtensions
{
    extension(IEndpointRouteBuilder endpointsBuilder)
    {
        internal IEndpointRouteBuilder Add<T>() where T : IEndpoint, new()
        {
            var endpointsProvider = new T();
            endpointsProvider.Add(endpointsBuilder);
            return endpointsBuilder;
        }
    }
}