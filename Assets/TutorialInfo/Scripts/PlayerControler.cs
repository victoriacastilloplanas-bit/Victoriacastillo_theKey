using UnityEngine;

public class PlayerControler : MonoBehaviour



{
    private CharacterController characterController;
    public float movespeed = 5f;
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
        Vector3 direction = new Vector3(horizontalMove, 0, verticalMove);
        characterController.Move(direction * movespeed * Time.deltaTime);


    }
}
