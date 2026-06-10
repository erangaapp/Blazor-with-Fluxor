using Fluxor;

namespace blazor.fluxor.demo.Store.Counter;

[FeatureState]
public record CounterState
{
    public int Count { get; init; }

    public CounterState() { }
}
