using FishNet.Object;
using KinematicCharacterController.Examples;
using KinematicCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using FishNet.Component.Transforming;


namespace Player
{
    public struct PlayerCharacterInputs
    {
        public float forwardInput;
        public float rightInput;
        public float xRotation;
        public float yRotation;
        public Quaternion cameraRotation;
        public bool jumpDown;
    }

    [RequireComponent(typeof(PlayerBody))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(PlayerCamera))]
    [RequireComponent(typeof(TransformInterpolate))]

    [RequireComponent(typeof(NetworkTransform))]
    [RequireComponent(typeof(NetworkObject))]
    public class PlayerControlRoot : NetworkBehaviour
    {
        public PlayerBody Player;
        public PlayerCamera Camera;
        public GameObject interactCanvas;

        public bool canJump = false;

        private Vector3 playerInput;
        private Vector3 lookInputVector;

        PlayerCharacterInputs characterInputs = new PlayerCharacterInputs();

        public bool canLook = true;
        public bool isLocked = false;

        public bool isClimbing = false;

        // Start is called before the first frame update
        public override void OnStartClient()
        {
            base.OnStartClient();

            LockMouse();

            if(IsHost)
            {
                SetPlayerColorServer(this.gameObject);
            }

            //Leave just graphical object to accept other player's transform, no functionality or physics is needed
            if (!IsOwner)
            {
                Destroy(GetComponent<ObjectViewer>());
                Destroy(GetComponent<PlayerControlRoot>());
                Destroy(GetComponent<PlayerCamera>());
                Destroy(GetComponent<PlayerBody>());
                Destroy(GetComponent<Rigidbody>());
                Destroy(GetComponent<TransformInterpolate>()); //Networking should handle interpolation of clone
                interactCanvas.SetActive(false);

                PortalTraveller newComponent = gameObject.AddComponent<PortalTraveller>();
                newComponent.graphicsClone = transform.Find("CloneRoot").gameObject;
            }
        }

        [ServerRpc(RequireOwnership = false)]
        void SetPlayerColorServer(GameObject player)
        {
            SetPlayerColorObservers(player);
        }

        [ObserversRpc]
        void SetPlayerColorObservers(GameObject player)
        {
            player.GetComponent<SetColorScript>().SetBodyColor(new Color32(143, 0, 254, 1));
        }

        //Take Input in Update
        void Update()
        {
            if (!IsOwner) return;

            if (!isLocked && !isClimbing)
            {            
                HandleCharacterInput();
            }

            if(isClimbing)
            {
                HandleCharacterClimbing();
            }

            if(canLook)
            {
                HandleCameraInput();
            }
        }

        //Move Rigidbody Player with Physics
        void FixedUpdate()
        {
            if (!IsOwner) return;
            Player.UpdateLastInput(characterInputs);
            Player.UpdateMovement(playerInput);
        }

        //Move Camera last to prevent desync from player
        private void LateUpdate()
        {
            if (!IsOwner) return;
            Camera.UpdateWithInput(lookInputVector);
        }

        //Take and save Rotation-dependent character movement
        private void HandleCharacterInput()
        {
            // Build the CharacterInputs struct
            characterInputs.forwardInput = Input.GetAxisRaw("Vertical");
            characterInputs.rightInput = Input.GetAxisRaw("Horizontal");
            if (canJump) characterInputs.jumpDown = Input.GetButtonDown("Jump");

            playerInput = transform.forward * characterInputs.forwardInput + transform.right * characterInputs.rightInput;
            playerInput = Vector3.ClampMagnitude(playerInput, 1f);
        }

        private void HandleCharacterClimbing()
        {
            characterInputs.forwardInput = Input.GetAxisRaw("Vertical");
            playerInput = transform.up * characterInputs.forwardInput;
            playerInput = Vector3.ClampMagnitude(playerInput, 1f);

        }

        public void ResyncInput()
        {
            playerInput = transform.forward * characterInputs.forwardInput + transform.right * characterInputs.rightInput;
            playerInput = Vector3.ClampMagnitude(playerInput, 1f);
        }

        //Take and save screen space mouse rotation
        private void HandleCameraInput()
        {
            // Create the look input vector for the camera
            characterInputs.xRotation = Input.GetAxisRaw("Mouse X");
            characterInputs.yRotation = Input.GetAxisRaw("Mouse Y");

            lookInputVector = new Vector3(characterInputs.xRotation, characterInputs.yRotation, 0f);
        }

        public void UnlockMouse()
        {
            Cursor.lockState = CursorLockMode.Confined;
        }

        public void LockMouse()
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        public void ZeroInputs()
        {
            lookInputVector = Vector3.zero;
            playerInput = Vector3.zero;
        }

        public void OverrideCamera(float targetVerticalAngle)
        {
            Camera.OverrideVerticalRotation(targetVerticalAngle);
        }

        public void OverridePosition(Vector3 targetLocationPosition)
        {
            Player.OverridePosition(targetLocationPosition);
        }

        public void OverrideRotation(Vector3 targetRotation)
        {
            Player.OverrideRotation(targetRotation);
        }

    }
}
