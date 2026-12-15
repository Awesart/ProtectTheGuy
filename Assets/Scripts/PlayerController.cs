using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerDataSO playerData;

    Mouse mouse;
    Vector2 moveInput;
    Vector2 displacement;

    private void Awake()
    {
        mouse = Mouse.current;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnFire(InputAction.CallbackContext context)
    {
        mouse = Mouse.current;
        var mousePos = mouse.position.value;

        var worldPoint = Camera.main.ScreenToWorldPoint(mousePos);

        Debug.DrawLine(transform.position, worldPoint);
    }

    // Update is called once per frame
    void Update()
    {
        if(moveInput != Vector2.zero)
        {
            displacement = moveInput * playerData.moveSpeed * Time.deltaTime;
        }
        else
        {
            displacement = Vector2.zero;
        }

            transform.Translate(displacement);
    }


}
