using UnityEngine;
using System.Collections.Generic;

public class ArenaManager : MonoBehaviour
{
    public List<Transform> seekerSpawnPoints;
    public List<Transform> patrolPoints;
    public GameObject seekerPrefab;

    public Transform playerTransform;
    public CharacterController playerController;
    public Vector3 playerSpawnPoint;

    public GameObject mapFull;
    public GameObject mapBroken;

    private bool usingMapFull = true;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) SpawnSeeker();
        if (Input.GetKeyDown(KeyCode.R)) WipeSeekers();
        if (Input.GetKeyDown(KeyCode.C)) SwapMaps();

        if (playerTransform.position.y < 20)
        {
            playerController.enabled = false;
            playerTransform.position = playerSpawnPoint;
            playerController.enabled = true;
        }
    }

    private void SpawnSeeker()
    {
        GameObject newSeeker = Instantiate(seekerPrefab, seekerSpawnPoints[Random.Range(0, seekerSpawnPoints.Count)].position, Quaternion.identity, transform);
        newSeeker.transform.eulerAngles = new Vector3(0, 180, 0);
    }

    private void WipeSeekers()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    private void SwapMaps()
    {
        mapFull.SetActive(!usingMapFull);
        mapBroken.SetActive(usingMapFull);
        usingMapFull = !usingMapFull;
    }
}
