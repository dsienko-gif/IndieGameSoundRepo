using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private float _sensitivity = 1.5f;
    [SerializeField] private float _smoothing = 10f;
     private float _xMousePos;
     private float _smoothedMousePos;
     private float _currentLookingPos;

     private void Start()
     {
         Cursor.lockState = CursorLockMode.Locked;
         Cursor.visible = false;
     }
     
     void Update()
    {
        GetInput();
        ModifyInput();
        MovePlayer();
    }

    void GetInput()
    {
        _xMousePos = Input.GetAxisRaw("Mouse X");
    }

    void ModifyInput()
    {
        _xMousePos *= _sensitivity * _smoothing;
        _smoothedMousePos = Mathf.Lerp(_smoothedMousePos, _xMousePos, 1f / _smoothing);
    }

    void MovePlayer()
    {
        _currentLookingPos += _smoothedMousePos;
        transform.localRotation = Quaternion.AngleAxis(_currentLookingPos, transform.up);
    }
}
