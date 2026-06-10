using Fluxor;

namespace blazor.fluxor.demo.Store.UI;

public static class UIReducer
{
    [ReducerMethod]
    public static UIState OnLoadingStarted(
        UIState state, LoadingStartedAction action)
            => state with { PendingOperations = state.PendingOperations + 1 };

    [ReducerMethod]
    public static UIState OnLoadingEnded(
        UIState state, LoadingEndedAction action)
            => state with { PendingOperations = Math.Max(0, state.PendingOperations - 1) };
}
