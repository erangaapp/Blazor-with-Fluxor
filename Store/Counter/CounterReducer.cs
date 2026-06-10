using Fluxor;

namespace blazor.fluxor.demo.Store.Counter;

public static class CounterReducer
{
    [ReducerMethod]
    public static CounterState OnIncrementAction(
        CounterState state, IncrementCounterAction action) 
            => state with { Count = state.Count + action.Increment };

    [ReducerMethod]
    public static CounterState OnDecrementAction(
        CounterState state, DecrementCounterAction action)
            => state with { Count = state.Count - action.Decrement };
}


