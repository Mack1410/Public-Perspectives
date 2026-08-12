using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TilePuzzleMaster : MonoBehaviour
{
    public GameObject yellowObject;
    public GameObject greenObject;
    public GameObject purpleObject;
    public GameObject blueObject;

    public GameObject yellowSlot;
    public GameObject greenSlot;
    public GameObject purpleSlot;
    public GameObject blueSlot;

    public GameObject yellowObjectSlotted;
    public GameObject greenObjectSlotted;
    public GameObject purpleObjectSlotted;
    public GameObject blueObjectSlotted;

    public bool isComplete = false;

    private void Update()
    {

    }

    public void SlotTile(GameObject tile, GameObject slot)
    {
        if(slot == yellowSlot)
        {
            yellowObjectSlotted = tile;
        }
        if(slot == greenSlot)
        {
            greenObjectSlotted = tile;
        }
        if(slot == purpleSlot)
        {
            purpleObjectSlotted = tile;
        }
        if (slot == blueSlot)
        {
            blueObjectSlotted = tile;
        }

        isComplete = CheckComplete();
    }

    public void UnslotTile(GameObject tile)
    {
        if (tile == yellowObjectSlotted)
        {
            yellowObjectSlotted = null;
        }
        if (tile == greenObjectSlotted)
        {
            greenObjectSlotted = null;
        }
        if (tile == purpleObjectSlotted)
        {
            purpleObjectSlotted = null;
        }
        if (tile == blueObjectSlotted)
        {
            blueObjectSlotted = null;
        }

        isComplete = CheckComplete();
    }

    bool CheckComplete()
    {
        if (yellowObject == yellowObjectSlotted && greenObject == greenObjectSlotted && purpleObject == purpleObjectSlotted && blueObject == blueObjectSlotted) return true;
        return false;
    }
}
