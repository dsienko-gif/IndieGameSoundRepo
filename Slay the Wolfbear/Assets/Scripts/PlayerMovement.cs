using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _playerSpeed;
    private CharacterController _cC;
    [SerializeField] private Animator _camAnim;
    private Vector3 _inputVector;
    private Vector3 _moveVector;
    private bool _isWalking;
    [SerializeField] private float _gravity = -10f;
    
    void Start()
    {
        _cC = GetComponent<CharacterController>();
    }
    
    void Update()
    {
        GetInput();
        MovePlayer();
        CheckHeadBob();
        
        _camAnim.SetBool("isWalking", _isWalking);
    }

    void GetInput()
    {
        _inputVector = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        _inputVector.Normalize();
        _inputVector = transform.TransformDirection(_inputVector);
        
        _moveVector = (_inputVector * _playerSpeed) + (Vector3.up * _gravity);
    }

    void MovePlayer()
    {
        _cC.Move(_moveVector * Time.deltaTime);
    }

    private void CheckHeadBob()
    {
        if (_cC.velocity.magnitude > 0.1f)
        {
            _isWalking = true;
        }
        else
        {
            {
                _isWalking = false;
            }
        }
    }
}
