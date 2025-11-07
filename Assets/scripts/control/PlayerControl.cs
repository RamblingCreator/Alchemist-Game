using UnityEngine;
using UnityEngine.InputSystem; // Import the Input System namespace

public class PlayerControl : MonoBehaviour {
    public float moveSpeed;
    public float rotateSpeed;
    public float burstSpeed;
    public GameObject projectile;

    private bool m_Charging;
    private Vector2 m_Rotation;
    private Vector2 m_Look;
    private Vector2 m_Move;
    public GameObject magic;

    public void OnMove(InputAction.CallbackContext context) {
        m_Move = context.ReadValue<Vector2>();
        /* Debug.Log(m_Move); */
    }

    public void Update() {
        // Update orientation first, then move. Otherwise move orientation will lag
        // behind by one frame.
        
        
        /* transform.Rotate(0, Mathf.Atan(m_Move.y/m_Move.x), 0); */
        
        Move(m_Move);
        
    }


/* 

        

 */


    private void Move(Vector2 direction) {
        if (direction.sqrMagnitude < 0.01)
            return;

        Vector3 angles = transform.eulerAngles;
        float facing = -90+Mathf.Rad2Deg*Mathf.Atan(m_Move.y/m_Move.x);
        facing = Vector2.Angle(Vector2.up, direction); // in degrees


        facing = -90+Mathf.Rad2Deg*Mathf.Atan2(m_Move.y, -m_Move.x);
        /* Debug.Log(facing+"   "+direction); */
        transform.eulerAngles = new Vector3(angles.x, facing, angles.z);
        

        /* var scaledMoveSpeed = moveSpeed * Time.deltaTime;
        // For simplicity's sake, we just keep movement in a single plane here. Rotate
        // direction according to world Y rotation of player.
        var move = Quaternion.Euler(0, transform.eulerAngles.y, 0) * new Vector3(direction.x, 0, direction.y);
        transform.position += move * scaledMoveSpeed; */

        Vector2 delta = direction * moveSpeed * Time.deltaTime;
        Vector3 newPos = new Vector3();
        newPos.x =transform.position.x + delta.x;
        newPos.z = transform.position.z + delta.y;
        transform.position = newPos;

    }

      public  void OnMagic (InputAction.CallbackContext context) {
        
        Instantiate(magic, transform.position, transform.rotation);
    }

     public void OnInteract (InputAction.CallbackContext context) {
        
        //check for nearby objects
        
    }

}