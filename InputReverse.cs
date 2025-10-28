using UnityEngine;

[System.Serializable]
public class InputReverse : MonoBehaviour
{
    [Tooltip("If true, the input will be reversed.")]
    public bool invert = false;

    public float Process(float value)
    {
        return invert ? -value : value;
    }
}
