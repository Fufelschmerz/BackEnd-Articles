namespace DevLabBlog.WebApi.Common.Endpoints.Interfaces;

internal interface IEndpoint
{
    void Add(IEndpointRouteBuilder endpointsBuilder);
}