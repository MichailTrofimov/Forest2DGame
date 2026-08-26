using UnityEngine;

[DefaultExecutionOrder(100)]
public sealed class BackgroundFollowCamera : MonoBehaviour
{
    [System.Serializable]
    private struct Layer
    {
        public Transform transform;
        [Range(0f, 1f)] public float horizontalFollow;
    }

    [SerializeField] private Layer[] layers;

    private Vector3 cameraStartPosition;
    private Vector3[] layerStartPositions;

    private void Awake()
    {
        cameraStartPosition = transform.position;
        layerStartPositions = new Vector3[layers.Length];

        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i].transform != null)
                layerStartPositions[i] = layers[i].transform.position;
        }
    }

    private void LateUpdate()
    {
        Vector3 cameraDelta = transform.position - cameraStartPosition;

        for (int i = 0; i < layers.Length; i++)
        {
            Transform layerTransform = layers[i].transform;
            if (layerTransform == null)
                continue;

            Vector3 position = layerStartPositions[i];
            position.x += cameraDelta.x * layers[i].horizontalFollow;
            layerTransform.position = position;
        }
    }
}
