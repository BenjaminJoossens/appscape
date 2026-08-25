using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlendFollower : MonoBehaviour {

    public Transform leader;

    private Vector3 previousPosition;

    void Start() {
        previousPosition = leader.position;
    }

    void LateUpdate() {
        Vector3 leaderVelocity = (leader.position - previousPosition) / Time.deltaTime;
        float speed = leaderVelocity.magnitude;
        previousPosition = leader.position;

        float dynamicSharpness = Mathf.Clamp(speed * 0.01f, 0.05f, 0.5f); // Adjust these values as needed
        transform.position = Vector3.Lerp(transform.position, leader.position, dynamicSharpness);
    }
}