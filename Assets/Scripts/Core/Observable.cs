using System;
using System.Collections.Generic;

public class Observable<T> {
    private T _value;

    public T Value {
        get => _value;
        set => SetValue(value);
    }

    public event Action<T> OnValueChanged;

    public Observable(T value = default) {
        _value = value;
    }

    public void SetValue(T newValue) {
        if (EqualityComparer<T>.Default.Equals(_value, newValue))
            return;

        _value = newValue;
        OnValueChanged?.Invoke(_value);
    }

    public void SetValueWithoutNotify(T newValue) {
        _value = newValue;
    }

    public void Subscribe(Action<T> callback, bool notifyImmediately = true) {
        OnValueChanged += callback;

        if (notifyImmediately)
            callback(_value);
    }

    public void Unsubscribe(Action<T> callback) {
        OnValueChanged -= callback;
    }

    public static implicit operator T(Observable<T> observable)
        => observable.Value;
}