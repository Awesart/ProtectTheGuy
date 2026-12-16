using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerDataSO playerData;
    [SerializeField] Vector2ChannelSO mouseDirSO;
    [SerializeField] Transform bulletSpawnTransform;
    [SerializeField] Weapon weapon;

    Mouse mouse;
    Vector2 moveInput;
    Vector2 displacement;
    [SerializeField] bool fireClicked, fireCanceled;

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
        fireClicked = context.performed;
        fireCanceled = context.canceled;
    }

    //TODO: Can refactor this into the bulletTransformObj
    private void CalculateBulletPos(Vector3 pivotPos, float radius)
    {
        mouse = Mouse.current;
        Vector3 mousePos = mouse.position.value;

        var worldMousePoint = Camera.main.ScreenToWorldPoint(mousePos);

        //Had to normalize the vector between the mouse and the object
        Vector2 mouseDir = worldMousePoint - pivotPos;
        mouseDirSO.vector = mouseDir.normalized;

        bulletSpawnTransform.position = (Vector2)(pivotPos) + mouseDir.normalized * radius;

        float Angle = Vector2.Angle(worldMousePoint, pivotPos);

        Debug.Log(Angle);

        Debug.DrawLine(pivotPos, worldMousePoint);
    }

    // Update is called once per frame
    void Update()
    {

        CalculateBulletPos(transform.position, playerData.bulletSpawnRad);
        
        if (moveInput != Vector2.zero)
        {
            displacement = moveInput.normalized * playerData.moveSpeed * Time.deltaTime;
        }
        else
        {
            displacement = Vector2.zero;
        }

        if (fireClicked && !fireCanceled)
        {
            weapon.Shoot();
            displacement -= mouseDirSO.vector * weapon.shotRecoil;
        }


        transform.Translate(displacement);
    }


}
