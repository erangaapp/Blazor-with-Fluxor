namespace blazor.fluxor.demo.Store.Counter;

public record IncrementCounterAction(int Increment = 1);
public record DecrementCounterAction(int Decrement = 1);

