using Player;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public Transform CameraFollowPoint;

    private new Transform transform;

    private PlayerBody Player;
    private PlayerControlRoot Root;
    private Camera Camera;

    public float LookSensitivity = 1;

    public float RotationSharpness = 1000f;

    public Vector3 PlanarDirection;
    private float _targetVerticalAngle = 0f;

    private Vector3 _currentFollowPosition;

    private void Awake()
    {
        PlanarDirection = CameraFollowPoint.forward;

        Camera = Camera.main;
        Player = GetComponent<PlayerBody>();
        Root = GetComponent<PlayerControlRoot>();
        transform = Camera.transform;
        transform.rotation = Player.transform.rotation;

        _currentFollowPosition = CameraFollowPoint.position;
    }
    public void UpdateWithInput(Vector3 lookInputVector)
    {
        // Process rotation input
        Quaternion rotationFromInput = Quaternion.Euler(CameraFollowPoint.up * (lookInputVector.x * LookSensitivity));
        PlanarDirection = rotationFromInput * PlanarDirection;
        PlanarDirection = Vector3.Cross(CameraFollowPoint.up, Vector3.Cross(PlanarDirection, CameraFollowPoint.up));
        Quaternion planarRot = Quaternion.LookRotation(PlanarDirection, CameraFollowPoint.up);

        _targetVerticalAngle -= (lookInputVector.y * LookSensitivity);
        _targetVerticalAngle = Mathf.Clamp(_targetVerticalAngle, -90, 90);
        Quaternion verticalRot = Quaternion.Euler(_targetVerticalAngle, 0, 0);
        Quaternion targetRotation = Quaternion.Slerp(transform.rotation, planarRot * verticalRot, 1f - Mathf.Exp(-RotationSharpness * Time.deltaTime));

        // Apply rotation
        transform.rotation = targetRotation;

        transform.position = CameraFollowPoint.position;
    }

    public void OverrideVerticalRotation(float verticalRotationAngle)
    {
        _targetVerticalAngle = verticalRotationAngle;

        Resync();
    }

    public void UpdateFollow()
    {
        transform.position = CameraFollowPoint.position;
    }

    public void Resync()
    {
        transform.position = CameraFollowPoint.position;
        PlanarDirection = CameraFollowPoint.forward;
    }
}
