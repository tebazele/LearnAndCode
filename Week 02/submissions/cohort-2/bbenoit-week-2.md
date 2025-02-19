# Changes to Codebase

### Before Changes

```
public class SpawnPed : MonoBehaviour
{
 
    public GameObject[] spawners;
    public PathCreator[] pedPaths;
    public Material[] pedMats;
    Queue<GameObject> spawnQueue = new Queue<GameObject>();
    float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(Spawn());
    }
 
    IEnumerator Spawn()
    {
        float rand = Random.Range(12, 25);
        if (spawnQueue.Count > 0)
        {
            int pickapath = Random.Range(0, pedPaths.Length - 1);
            GameObject obj = spawnQueue.Dequeue();
            int matIndex = Random.Range(0, pedMats.Length);
            obj.GetComponentInChildren<SkinnedMeshRenderer>().material = pedMats[matIndex];
            PathCreator path = pedPaths[pickapath];
            GameObject spawnObject = Instantiate(obj);
            PathFollower pedFollower = spawnObject.GetComponent<PathFollower>();
            pedFollower.pathCreator = path;
            pedFollower.speed = 0.5f;
        }
        yield return new WaitForSeconds(rand);
        StartCoroutine(Spawn());
    }
}
```

### After Changes

```
public class SpawnPedestrian : MonoBehaviour
{
 
    public GameObject[] pedestrianSpawners;
    public PathCreator[] pedestrianPaths;
    public Material[] pedestrianMats;//materials are colloquially known as mats
    Queue<GameObject> pedestrianSpawnQueue = new Queue<GameObject>();
    float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnPedestrian()); 
    }
 
    IEnumerator SpawnPedestrian()
    {
        float randomWaitTime = Random.Range(12, 25);
        if (pedestrianSpawnQueue.Count > 0)
        {
            int randomPathIndex = Random.Range(0, pedPaths.Length - 1);
            GameObject pedestrianGameObject = pedestrianSpawnQueue.Dequeue();
            int randomMatIndex = Random.Range(0, pedestrianMats.Length);
            pedestrianGameObject.GetComponentInChildren<SkinnedMeshRenderer>().material = pedestrianMats[randomMatIndex];
            PathCreator path = pedestrianPaths[randomPathIndex];
            GameObject pedestrianGameObjectToSpawn = Instantiate(pedestrianGameObject);
            PathFollower pedestrianPathFollower = pedestrianGameObjectToSpawn.GetComponent<PathFollower>();
            pedestrianFollower.pathCreator = path;
            pedestrianFollower.speed = 0.5f;
        }
        yield return new WaitForSeconds(randomWaitTime);
        StartCoroutine(SpawnPedestrian());
    }
}
```

# Explanations

In my codebase, I tried to provide more clarity on the purpose of these variable names. The IEnumerator is a coroutine that's purpose is to spawn pedestrians. There are a lot of filler variables that didn't have any explicit meaning associated to them. When dealing with Objects and Game Objects, it can be confusing as to what "thing" you're working with. I believe that going from "GameObject obj" to "GameObject pedestrianGameObjectToSpawn" provides a lot more clarity. By making these names more specific, it makes it easier to scan across the codebase and understand what is going on quicker. Even if it does not immediately inform a reader what is going on, it makes it easier to decode a specific variable so that the reader to learn quicker.