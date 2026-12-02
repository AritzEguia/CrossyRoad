using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Configuracion de Generacion")]
    public GameObject ObjetoVida;
    public Transform player;
    public float spawnInterval = 4f;
    public int maxAttempts = 10;
    public Transform t1;
    public Transform t2;
    public Transform t3;
    public Transform t4;
    public Transform t5;

    [Header("Limites del mapa")]

    [Header("Filtros de Terreno y Obstaculos")]
    public string groundTag = "Suelo";
    public LayerMask obstacleLayer;
    public float checkRadius = 0.4f;

    [Header("Límites del Mapa (Cuadrícula)")]
    public int minX = -4;
    public int maxX = 4;
    public float minSpawnDistanceZ = 5f;
    public float maxSpawnDistanceZ = 15f;
    public float spawnHeightY = 0.5f;
    private float timer; 


    void Start()
    {
        SpawnObjetoVida();
    }

    void Update()
    {
        if (player == null) return;
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            TrySpawnItem();
            timer = 0f;
        }
    }

    private void SpawnObjetoVida()
    {
        int pos = Random.Range(1, 6);
        if (pos == 1)
        {
            Instantiate(ObjetoVida, new Vector3(t1.transform.position.x, 0.5f, t1.transform.position.z), Quaternion.identity);
        }
        else if (pos == 2)
        {
            Instantiate(ObjetoVida, new Vector3(t2.transform.position.x, 0.5f, t2.transform.position.z), Quaternion.identity);
        }
        else if (pos == 3)
        {
            Instantiate(ObjetoVida, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
        }
        else if (pos == 4)
        {
            Instantiate(ObjetoVida, new Vector3(t3.transform.position.x, 0.5f, t3.transform.position.z), Quaternion.identity);
        }
        else if (pos == 5)
        {
            Instantiate(ObjetoVida, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
        else if (pos == 6)
        {
            Instantiate(ObjetoVida, new Vector3(t5.transform.position.x, 0.5f, t5.transform.position.z), Quaternion.identity);
        }
    }
    void TrySpawnItem()
{
    for(int i = 0; i < maxAttempts; i++)
    {
        int randomX = Random.Range(minX, maxX + 1);
        int randomZ = Mathf.RoundToInt(player.position.z + Random.Range(minSpawnDistanceZ, maxSpawnDistanceZ));

        Vector3 spawnPosition = new Vector3(randomX, spawnHeightY, randomZ);

        if (IsValidPosition(spawnPosition))
        {
            Instantiate(ObjetoVida, spawnPosition, Quaternion.identity);
            break; // Sale del bucle en cuanto logra colocar uno
        }
    }
}
bool IsValidPosition(Vector3 position)
{
    RaycastHit hit;
    if (Physics.Raycast(position + Vector3.up * 2f, Vector3.down, out hit, 5f))
    {
        // Si el suelo debajo NO tiene el tag de suelo descarta
        if (!hit.collider.CompareTag("Suelo"))
        {
            return false;
        }
    }
    else
    {
        // Si no hay suelo debajo descarta
        return false;
    }

    // 2. Comprueba si hay algún obstáculo (árbol, roca) en esa casilla
    bool hasObstacle = Physics.CheckSphere(position, checkRadius, obstacleLayer);
    if (hasObstacle)
    {
        return false;
    }

    return true; // Es carril de suelo y está libre
    }

}
