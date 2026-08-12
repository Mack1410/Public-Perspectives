using Player;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Unity.VisualScripting;
public class WitnessScreenInteractable : TriggerObject
{

    public PlayerControlRoot player;

    [SyncVar] public bool puzzleComplete = false;

    public GameObject puzzleStartPrefab;

    Canvas canvasComponent;

    GameObject puzzleStartGameObject;

    public Texture2D cursorTexture;
    private Vector2 cursorHotspot;

    public float lineMoveSpeed = 5;

    public Vector3 playerBodyPosition;
    public Vector3 playerBodyRotation;
    public float targetVerticalAngle;

    public List<WitnessPoint> pointsList;

    public List<WitnessPoint> lockCombination;

    public AudioSource failSound;
    public AudioSource successSound;

    private void Awake()
    {
        base.Awake();
        this.canvasComponent = GetComponent<Canvas>();
        cursorHotspot = new Vector2(cursorTexture.width / 2, cursorTexture.width / 2);
    }
    public void SetCursorTexture()
    {
        Cursor.SetCursor(cursorTexture, cursorHotspot, CursorMode.Auto);
    }

    public void UnsetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
    public override void OnStartClient()
    {
        base.OnStartClient();

        player = FindObjectOfType<PlayerControlRoot>();
    }

    public override void Trigger()
    {
        //If leaving screen
        if (player.isLocked)
        {
            UnlockPlayer();
            ResetPuzzle();
            player.interactCanvas.SetActive(true);
        }

        //If entering screen
        else if (!player.isLocked && !puzzleComplete)
        {
            LockPlayer();
            player.interactCanvas.SetActive(false);

            player.ZeroInputs();
            player.OverridePosition(playerBodyPosition);
            player.OverrideRotation(playerBodyRotation);
            player.OverrideCamera(targetVerticalAngle);
        }
    }
    void LockPlayer()
    {
        player.canLook = false;
        player.isLocked = true;
        player.UnlockMouse();
        SetCursorTexture();
    }

    void UnlockPlayer()
    {
        player.canLook = true;
        player.isLocked = false;

        player.LockMouse();
        UnsetCursor();
    }

    public void OnButtonClick(WitnessPoint startPoint)
    {
        if (pointsList.Count != 0) return;

        player.LockMouse();
        UnsetCursor();

        GameObject puzzleStart = Instantiate(puzzleStartPrefab, startPoint.transform.position, Quaternion.identity, this.gameObject.transform);
        //ServerManager.Spawn(puzzleStart);

        lineList.Add(puzzleStart.transform.Find("LineSegment").gameObject);
        SetCurrentLine(lineList.Last());

        pointsList.Add(startPoint);
        currentPoint = pointsList.Last();

        puzzleStartGameObject = puzzleStart;
    }

    public GameObject linePrefab;

    public void SpawnLine(Transform location)
    {
        GameObject newLine = Instantiate(linePrefab, location.position, Quaternion.identity, this.gameObject.transform);
        //ServerManager.Spawn(newLine);
        lineList.Add(newLine);
        SetCurrentLine(newLine);
    }

    //Vector2 tenUpdatesOfInput = Vector2.zero;
    //int currentUpdateOfInput = 0;
    //float angle;

    //Public only for editor inspection
    public WitnessPoint currentPoint;
    public WitnessPoint targetPoint;
    public int targetAngle;
    public GameObject currentLine;
    public GameObject currentLineEnd;

    public List<GameObject> lineList;

    public float lineIncrement = 0.025f;
    public float lineStopLength = 0.82f;
    public float angleChangeTolerance = 0.125f;

    private float angle = 0;

    void Update()
    {
        if (puzzleComplete == true || puzzleStartGameObject == null || player == null || !player.isLocked)
        {
            return;
        }

        Vector2 input = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        if (input.magnitude == 0.0f)
        {
            angle = 0;
            return;
        }

        angle = Mathf.Atan2(input.y, input.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360;

        CheckEndPuzzle();
    }
    private void FixedUpdate()
    {
        if (puzzleComplete == true || puzzleStartGameObject == null || player == null || !player.isLocked)
        {
            return;
        }

        if (targetPoint == null)
        {
            CheckSetTargetPoint(angle);
        }
        else
        {
            CheckTargetSwap(angle);
            TryMoveForward(angle);
            TryMoveBack(angle);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void UpdatePuzzleServer(float angle)
    {
        UpdatePuzzleObserver(angle);
    }

    [ObserversRpc]
    void UpdatePuzzleObserver(float angle)
    {
        if (targetPoint == null)
        {
            CheckSetTargetPoint(angle);
        }
        else if (currentLine != null && targetPoint != null)
        {
            CheckTargetSwap(angle);
            TryMoveForward(angle);
            TryMoveBack(angle);
        }

        CheckEndPuzzle();
    }

    void TryMoveForward(float angle)
    {
        Vector3 lineScale = currentLine.transform.localScale;

        if (pointsList.Count > 1 && targetPoint == pointsList[pointsList.Count - 2])
        {
            //currentLine.transform.localScale = new Vector3(lineScale.x, 0, lineScale.z);
            //SetCurrentLineScale(0.0001f, lineScale);

            DespawnLine(currentLine);
            SetCurrentLine(lineList.Last());

            GoBackOnTargetPoint();

            //currentLine.transform.localScale = new Vector3(lineScale.x, 1-lineIncrement, lineScale.z);
            SetCurrentLineScale(1-lineIncrement, lineScale);

            return;
        }

        if (currentLine.transform.localScale.y >= lineStopLength && PointInConnection(targetPoint))
        {
            return;
        }

        if (angle >= targetAngle - 15 && angle <= targetAngle + 15 && lineScale.y < 1)
        {
            //currentLine.transform.localScale = new Vector3(lineScale.x, lineScale.y + lineIncrement, lineScale.z);
            SetCurrentLineScale(lineScale.y + lineIncrement, lineScale);

            if (currentLine.transform.localScale.y >= 1)
            {
                //currentLine.transform.localScale = new Vector3(lineScale.x, 1, lineScale.z);
                SetCurrentLineScale(1, lineScale);

                currentPoint = targetPoint;

                SpawnNextPointLine(currentPoint.transform);

                pointsList.Add(currentPoint);

                ResetTargetPoint();
            }
        }
    }

    void SetCurrentLineScale(float newYValue, Vector3 lineScaleVector)
    {
        currentLine.transform.localScale = new Vector3(lineScaleVector.x, newYValue, lineScaleVector.z);
        
        if(newYValue == 0)
        {
            currentLineEnd.transform.localScale = Vector3.zero;
        }
        else
        {
            currentLineEnd.transform.localScale = new Vector3(1, 1 / currentLine.transform.localScale.y, 1);
        }
    }

    void SetCurrentLine(GameObject inputLine)
    {
        currentLine = inputLine;
        currentLineEnd = currentLine.transform.Find("EndPoint").gameObject;
    }

    void TryMoveBack(float angle)
    {
        Vector3 lineScale = currentLine.transform.localScale;
        if (angle >= (targetAngle + 180) % 360 - 15 && angle <= (targetAngle + 180) % 360 + 15 && lineScale.y > 0)
        {
            
            //currentLine.transform.localScale = new Vector3(lineScale.x, lineScale.y - lineIncrement, lineScale.z);
            SetCurrentLineScale(lineScale.y - lineIncrement, lineScale);

            if (currentLine.transform.localScale.y <= 0)
            {
                //currentLine.transform.localScale = new Vector3(lineScale.x, 0, lineScale.z);
                SetCurrentLineScale(0.0001f, lineScale);
            }

            return;
        }
    }

    bool PointInConnection(WitnessPoint point)
    {
        if (pointsList.Contains(point)) return true;

        return false;
    }

    void DespawnLine(GameObject line)
    {
        SetCurrentLineScale(0, Vector3.zero);
        lineList.Remove(line);
        //ServerManager.Despawn(line);
        line.SetActive(false);
    }

    void CheckTargetSwap(float angle)
    {
        if (currentLine.transform.localScale.y <= angleChangeTolerance)
        {
            CheckSetTargetPoint(angle);
        }
    }

    void GoBackOnTargetPoint()
    {
        //make current point back into target point
        targetPoint = pointsList.Last();

        //swap point targeting current point back into current point
        currentPoint = pointsList[pointsList.Count - 2];

        //get target angle for point we just left
        targetAngle = currentPoint.GetAngleFromPoint(targetPoint);

        //remove point we left from list
        pointsList.Remove(pointsList.Last());

    }

    void CheckSetTargetPoint(float angle)
    {
        if (targetPoint != null && targetPoint == currentPoint.AngleIsPossible(angle, out _)) return;

        targetPoint = currentPoint.AngleIsPossible(angle, out int targetAngle);

/*        //Check second to last element, previous point
        if(lineList.Count > 1 && targetPoint == lineList[lineList.Count - 2])
        {
            ResetTargetPoint();
            return;
        }*/

        this.targetAngle = targetAngle;

        if (targetPoint != null)
        {
            currentLine.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -90 + targetAngle));
        }
    }

    void SpawnNextPointLine(Transform location)
    {
        SpawnLine(location);
    }

    void ResetTargetPoint()
    {
        targetPoint = null;
        targetAngle = 0;
    }

    void ResetPuzzle()
    {
        currentPoint = null;
        targetPoint = null;
        targetAngle = 0;
        
        currentLine = null;
        currentLineEnd = null;

        foreach(GameObject line in lineList)
        {
            //ServerManager.Despawn(line);
            line.SetActive(false);
        }

        if(puzzleStartGameObject != null)
        {
            //ServerManager.Despawn(puzzleStartGameObject);
            puzzleStartGameObject.SetActive(false);
            puzzleStartGameObject = null;
        }

        pointsList.Clear();
        lineList.Clear();
    }

    void CheckEndPuzzle()
    {
        if (currentLine.transform.localScale.y >= 0.25 && targetPoint.isEndPoint)
        {
            if (lockCombination.SequenceEqual(pointsList))
            {
                FinishPuzzleServer();
                successSound.Play();
                player.interactCanvas.SetActive(true);
                UnlockPlayer();
            }

            else
            {
                ResetPuzzle();
                failSound.Play();
                LockPlayer();
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void FinishPuzzleServer()
    {
        puzzleComplete = true;
        FinishPuzzleObserver();
    }

    [ObserversRpc]
    void FinishPuzzleObserver()
    {
        canvasComponent.enabled = false;
        this.gameObject.tag = "Untagged";
        witnessDoorsTrigger.Trigger();
    }

    [ServerRpc(RequireOwnership = false)]
    void SpawnObject(GameObject obj)
    {
        ServerManager.Spawn(obj);
    }

    [ServerRpc(RequireOwnership = false)]
    void DespawnObject(GameObject obj)
    {
        ServerManager.Despawn(obj);
    }

    public TriggerWitnessDoors witnessDoorsTrigger;
}
