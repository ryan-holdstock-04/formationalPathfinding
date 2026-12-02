using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{

    [SerializeField] private const float SPEED = 5f;
    [SerializeField] private const float LOOK_SPEED = 5f;

    [SerializeField] private float radiusOfSatisfaction = .1f;
    [SerializeField] private Transform target;

    [SerializeField] private Camera cam;

    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask groundLayerMask;

    [SerializeField] private GameObject obstacle;
    [SerializeField] public LayerMask wallLayer;

    private void Start()
    {
        gameInput.OnClickAction += GameInput_OnClickAction;
        gameInput.OnRightClickAction += GameInput_OnRightClickAction;
    }

    private void GameInput_OnRightClickAction(object sender, EventArgs e)
    {
        // casts a ray from the camera to the ground and spawns the obstacle at the position it hits
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        //Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow, 10f);
        float rayMaxDistance = 100f;
        bool hitFloor = Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, rayMaxDistance, groundLayerMask);
        if (hitFloor)
        {
            Instantiate(obstacle, hit.point, Quaternion.LookRotation(transform.position - hit.point));
        }
        //Debug.Log(hit.point);
    }

    private void GameInput_OnClickAction(object sender, EventArgs e)
    {
        // casts a ray from the camera to the ground and sets the target location to where it hits
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        //Debug.DrawRay(ray.origin, ray.direction * 10, Color.yellow, 10f);
        float rayMaxDistance = 100f;
        bool hitFloor = Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit, rayMaxDistance, groundLayerMask);
        if (hitFloor) { target.position = hit.point; }
        //Debug.Log(hit.point);
    }
    private Vector3 moveDir;
    private void Update()
    {

        // checks if the target is in a wall or not
        bool checkValidTarget = Physics.CheckSphere(target.transform.position, .5f, wallLayer);

        // gets the direction to the target not normalized
        Vector3 targetDir = new Vector3(target.position.x, 0, target.position.z) - new Vector3(transform.position.x, 0, transform.position.z);


        if (checkValidTarget)
        {
            //target.position = target.position + (targetDir.normalized * 1f);         
        }

        // checks if a wall is in front of the player
        bool checkFront = Physics.CheckSphere(transform.position + transform.forward, 1f, wallLayer);
        // checks if there are no walls between the player and the target
        bool checkTarget = Physics.CheckSphere(transform.position + targetDir.normalized, 1f, wallLayer);
        
        // if there is a wall in front, rotate the player and move forwards
        if (checkFront)
        {
            transform.Rotate(0, LOOK_SPEED, 0);
            moveDir = transform.forward;
        }

        // if there is no wall between player and target, move player towards target
        if (!checkTarget)
        {
            moveDir = targetDir.normalized;
        }

        // if not within the radius of satisfaction, move
        if (targetDir.magnitude > radiusOfSatisfaction)
        {
            transform.position += moveDir * Time.deltaTime * SPEED;
        }

        //transform.rotation = Quaternion.LookRotation(moveDir);

        // lerp rotation so that it's smooth
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(moveDir), Time.deltaTime * LOOK_SPEED);

    }

}
