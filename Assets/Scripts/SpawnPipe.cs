using System.Collections;
using UnityEngine;

public class SpawnPipe : MonoBehaviour
{
    [SerializeField] GameObject prefab;

    [SerializeField] float heighOffset = 1f;
    [SerializeField] float spawnRate = 3f;

    void Start()
    {
        StartCoroutine(Spawn());
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);

            float yPos = Random.Range(-heighOffset, heighOffset);

            Vector2 spawnPosition = new Vector2(transform.position.x, yPos);

            Instantiate(prefab, spawnPosition, Quaternion.identity);
        }
    }
}
