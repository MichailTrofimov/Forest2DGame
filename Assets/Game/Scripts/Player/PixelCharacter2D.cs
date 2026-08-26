using UnityEngine;

public class PixelCharacter2D : MonoBehaviour
{
    [SerializeField] private Transform bodyRoot;

    private void Reset()
    {
        bodyRoot = transform;
    }

    private void Awake()
    {
        if (bodyRoot == null) 
        {
            bodyRoot = transform;
        }
    }
}
