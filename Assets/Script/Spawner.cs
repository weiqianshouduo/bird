
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prehab;
    public float spawnRate;
    public float spawnTime;
    bool canChange = false;
    public float minHeight = -1;
    public float maxHeight = 3;

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if (GameManager.instance.scores == 0)
        {
            spawnRate = 1;
            canChange = false;
        }
        if (GameManager.instance.scores == 2 && canChange == false)
        {
            canChange = true;
            spawnRate = 0.05f;
            Debug.Log(1);
        }
    }
    private void OnEnable()
    {
        StartCoroutine(CreatePipe());

    }
    private void OnDisable()
    {
        CancelInvoke(nameof(Spawn));
    }
    IEnumerator CreatePipe()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(spawnRate);
        }
    }

    private void Spawn()
    {
        GameObject pipes = Instantiate(prehab, transform.position, Quaternion.identity);
        pipes.transform.position += Vector3.up * Random.Range(minHeight, maxHeight);
    }

}
