using System;
using UnityEngine;

public static class EffectSignals
{
    public static Action<Pair> OnSendPairUI;
    public static Action<Vector3> OnSendPos;
    public static Action<IMoving> OnSendMovObject;
    public static Action<float> OnDoorOpen;
    public static Action<int> OnPlaySound;

    public static void RaisePlaySound(int clip)
    {
        OnPlaySound?.Invoke(clip);
    }

    public static void RaiseDoorOpen(float delay)
    {
        OnDoorOpen?.Invoke(delay);
    }

    public static void RaiseSendPairUI(Pair pair)
    {
        OnSendPairUI?.Invoke(pair);
    }

    public static void RaiseSendPos(Vector3 pos)
    {
        OnSendPos?.Invoke(pos);
    }

    public static void RaiseSendMovObject(IMoving moving)
    {
        OnSendMovObject?.Invoke(moving);
    }
}

public class Pair
{
    private int _id;
    private int _value;

    public Pair() { }
    public Pair(int id, int value)
    {
        _id = id;
        _value = value;
    }

    public int ID { get { return _id; } }
    public int Value { get { return _value; } }
}
