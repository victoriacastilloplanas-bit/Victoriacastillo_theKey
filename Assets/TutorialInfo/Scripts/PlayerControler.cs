using UnityEngine;

public class PlayerControler : MonoBehaviour



{ 
    public GameManager gameManager;
    private CharacterController characterController;
    public float movespeed = 5f;
    public float gravity = -9.81f;
    public float verticalspeed;

    private float horizontalMove;
    private float verticalMove;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");
       
        if (characterController.isGrounded == true)
        {
            if (Input.GetKeyDown(KeyCode.Space)) 
            {
                verticalspeed = 5f;
            }
        }
        verticalspeed += gravity * Time.deltaTime;

        Vector3 direction = new Vector3(horizontalMove, verticalspeed, verticalMove);
        characterController.Move(direction * movespeed * Time.deltaTime);

    }
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {

        if (hit.gameObject.CompareTag("Collectable"))
        {
            Collectable_Controler collectable =
                hit.gameObject.GetComponent<Collectable_Controler>();
            if (!collectable.isCollected)
            {
                collectable.isCollected = true;
                gameManager.coinsCollected++;
                Destroy(hit.gameObject);
            }
        }
    }

}
