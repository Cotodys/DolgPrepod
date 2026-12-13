using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Vector3 _offset = new Vector3(0f, 1f, -10f);
    [SerializeField] private Transform _player;

    private void LateUpdate()
    {
        Vector3 targetPosition = _player.position + _offset;

        transform.position = targetPosition;
    }
}