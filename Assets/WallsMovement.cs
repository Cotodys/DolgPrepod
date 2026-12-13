using UnityEngine;

public class WallsMovement : MonoBehaviour
{
    [SerializeField] private Transform _posA;
    [SerializeField] private Transform _posB;
    [SerializeField] private Transform _wall;
    [SerializeField] private float _speed = 2.0f;
    private bool _isPosA = true;
    private bool _isPosB = false;

    private void Awake()
    {
        _wall.transform.position = _posA.transform.position;
    }

    private void Update()
    {
        PosA();
        PosB();
    }

    private void PosA()
    {
        if (_isPosA)
        {
            _wall.transform.position += Vector3.down * _speed * Time.deltaTime;
            if (_wall.position.y <= _posB.position.y)
            {
                _isPosB = true;
                _isPosA = false;
            }
        }
    }

    private void PosB()
    {
        if (_isPosB)
        {
            _wall.transform.position += Vector3.up * _speed * Time.deltaTime;
            if (_wall.position.y >= _posA.position.y)
            {
                _isPosA = true;
                _isPosB = false;
            }
        }
    }
}
