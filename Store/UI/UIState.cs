using Fluxor;
namespace blazor.fluxor.demo.Store.UI;

[FeatureState]
public record UIState
{
    public int PendingOperations { get; init; }
    public bool IsLoading => PendingOperations > 0;
    public UIState() { }
}