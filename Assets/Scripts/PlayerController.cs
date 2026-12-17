using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerDataSO playerData;
    [SerializeField] Vector2ChannelSO mouseDirSO;
    [SerializeField] Vector2ChannelSO mousePosSO; 
    [SerializeField] Transform bulletSpawnTransform;
    [SerializeField] Weapon weapon;

    public Mouse mouse;
    Vector2 moveInput;
    Vector2 displacement;
    [SerializeField] bool fireClicked, fireCanceled;
    bool flipped;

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
        mousePosSO.vector = worldMousePoint;

        //Had to normalize the vector between the mouse and the object
        Vector2 mouseDir = worldMousePoint - pivotPos;
        mouseDirSO.vector = mouseDir;

        bulletSpawnTransform.position = (Vector2)(pivotPos) + mouseDir.normalized * radius;

        Debug.DrawLine(pivotPos, worldMousePoint);
    }

    // Update is called once per frame
    void Update()
    {

        CalculateBulletPos(transform.position, playerData.bulletSpawnRad);

        if (mouseDirSO.vector.x < 0 && !flipped)
        {
            
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
            flipped = true;
        }

        if (flipped && mouseDirSO.vector.normalized.x > 0)
        {
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
            flipped = false;
        }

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
            weapon.Attack();
            displacement -= mouseDirSO.vector.normalized * weapon.shotRecoil;
        }


        transform.Translate(displacement);
    }


}
