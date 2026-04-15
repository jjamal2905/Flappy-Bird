using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private float heightOffset = 0.8f;
    [SerializeField] private float poolSize = 10;

    private float timer;
    private Camera mainCamera;
    private Queue<PipeController> pipepool = new Queue<PipeController>();
    private List<PipeController> allPipes = new List<PipeController>();

    private void Awake()
    {
        mainCamera = Camera.main;
        SetSpawnPosition();
        CreatePool();
    }
    private void Update()
    {
        if(GameManager.Instance.GameState != GameState.Playing)
           return;

        timer += Time.deltaTime;

        while (timer >= spawnRate)
        {
            SpawnPipe();
            timer -= spawnRate;
        }
    } 

    private void SetSpawnPosition()
    {
        float screenRight = mainCamera.orthographicSize * mainCamera.aspect;

        float spawnX = screenRight + 0.5f;
        Vector3 pos = transform.position;
        pos.x = spawnX;

        transform.position = pos;
    }
    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject pipeObj = Instantiate(pipePrefab);
            pipeObj.SetActive(false);

            PipeController pipe = pipeObj.GetComponent<PipeController>();
            pipe.Initialize(this);

            pipepool.Enqueue(pipe);
            allPipes.Add(pipe);
        }
    }
    private void SpawnPipe()
    {
        if (pipepool.Count == 0){
            Debug.Log("Pool is empty!");
            return;
        }

        PipeController pipe = pipepool.Dequeue();
        
        float randomY = Random.Range(-heightOffset, heightOffset);
        pipe.transform.position = transform.position + new Vector3(0, randomY, 0);

        pipe.gameObject.SetActive(true);
    }
    public void ReturnToPool(PipeController pipe)
    {
        pipe.gameObject.SetActive(false);
        pipepool.Enqueue(pipe);
    }
    public void ResetSpawner()
    {
        timer = 0f;
        pipepool.Clear();

        foreach (PipeController pipe in allPipes)
        {
            pipe.gameObject.SetActive(false);
            pipepool.Enqueue(pipe);
        }
    }
    
}
