namespace CleanCatalog.Application;

/// <summary>One use case. Commands change the catalog and queries only read it.</summary>
public interface IHandler<in TRequest, TResponse>
{
    Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
