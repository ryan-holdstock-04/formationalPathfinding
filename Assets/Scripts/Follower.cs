using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using System.Collections;

public class Follower : MonoBehaviour
{

    private const float SPEED = 5f;
    private const float LOOK_SPEED = 5f;

    private float radiusOfSatisfaction = .1f;
    private Vector3 target;

    [SerializeField] private float offset;
    [SerializeField] private float rotationOffset;
    [SerializeField] private Player player;

    private void Start()
    {
    }

    private Vector3 moveDir;
    private void Update()
    {

        // calculates the vector that represents the distance from the player the target is
        Vector3 targetOffset = player.transform.forward * offset;

        // rotates the previously calculated vector to get the direction from the player the target is
        Vector3 rotatedOffset = Quaternion.Euler(0, rotationOffset, 0) * targetOffset;

        // sets the target to the players position + the previously calculated vector, giving the final target position
        Vector3 target = player.transform.position + rotatedOffset;

        // checks to see if the target is in a wall or not (could not figure out but was not in rubric)
        bool checkValidTarget = Physics.CheckSphere(target, 1, player.wallLayer);

        // if (checkValidTarget)
        // {
        //     float randOffset = UnityEngine.Random.Range(0f, 1f);
        //     target += new Vector3(randOffset, 0, randOffset);
        // }

        // calculates the target direction (not normalized)
        Vector3 targetDir = new Vector3(target.x, 0, target.z) - new Vector3(transform.position.x, 0, transform.position.z);

        // checks if there is a wall in front of the follower
        bool checkFront = Physics.CheckSphere(transform.position + transform.forward, 1f, player.wallLayer);
        // checks if there is a wall between the follower and the target
        bool checkTarget = Physics.CheckSphere(transform.position + targetDir.normalized, 1f, player.wallLayer);
        
        // if there is a wall in front of the player, rotate it and set the moveDir to straight
        if (checkFront)
        {
            transform.Rotate(0, LOOK_SPEED, 0);
            moveDir = transform.forward;
        }

        // if there is no wall between the follower and the target, set moveDir to the direction of the target
        if (!checkTarget)
        {
            moveDir = targetDir.normalized;
        }

        // if the follower is not within the radius of satisfaction, move it
        if (targetDir.magnitude > radiusOfSatisfaction)
        {
            transform.position += moveDir * Time.deltaTime * SPEED;
        }

        //transform.rotation = Quaternion.LookRotation(moveDir);

        // lerp the rotation so that it is smooth
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(moveDir), Time.deltaTime * LOOK_SPEED);
        //transform.rotation = Quaternion.LookRotation(moveDir);


    }

}
