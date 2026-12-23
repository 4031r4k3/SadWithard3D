using UnityEngine;

public class RoomBehavior : MonoBehaviour
{
    public GameObject[] walls; // 0 - north 1 - south 2 - east 3 - west
    public GameObject[] doors;
    public bool[] testStatus;

    private void Start()
    {
        UpdateRoom(testStatus);
    }

    private void UpdateRoom(bool[] statusOfRoom) // true = door, false = wall
    {
        for (int i = 0; i < statusOfRoom.Length; i++)
        {
            doors[i].SetActive(statusOfRoom[i]);
            walls[i].SetActive(!statusOfRoom[i]);
        }
    }
}
