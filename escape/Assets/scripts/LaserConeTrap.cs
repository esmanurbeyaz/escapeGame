using UnityEngine;

public class LaserConeTrap : MonoBehaviour
{
    public Transform laserStart;
    public Transform laserEnd;
    public MeshFilter laserMeshFilter;

    public float viewAngle = 30f;
    public float rotationSpeed = 60f;
    public float focusTurnSpeed = 120f;

    public float damageWaitTime = 3f;
    public int damageAmount = 1;

    private Mesh mesh;
    private Transform player;
    private float playerTimer = 0f;

    void Start()
    {
        mesh = new Mesh();

        if (laserMeshFilter != null)
        {
            laserMeshFilter.mesh = mesh;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        bool playerInside = IsPlayerInsideCone();

        if (playerInside)
        {
            FocusPlayer();

            playerTimer += Time.deltaTime;

            if (playerTimer >= damageWaitTime)
            {
                ItemCollector collector = player.GetComponentInParent<ItemCollector>();

                if (collector != null)
                {
                    collector.CanAzalt(damageAmount);
                }

                playerTimer = 0f;
            }
        }
        else
        {
            playerTimer = 0f;
            transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }

        DrawCone();
    }

    bool IsPlayerInsideCone()
    {
        if (player == null || laserStart == null || laserEnd == null)
            return false;

        Vector3 start = laserStart.position;
        Vector3 end = laserEnd.position;

        Vector3 baseDirection = end - start;
        baseDirection.y = 0f;

        float viewDistance = baseDirection.magnitude;

        if (viewDistance <= 0.1f)
            return false;

        baseDirection.Normalize();

        Vector3 directionToPlayer = player.position - start;
        directionToPlayer.y = 0f;

        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > viewDistance)
            return false;

        directionToPlayer.Normalize();

        float angleToPlayer = Vector3.Angle(baseDirection, directionToPlayer);

        if (angleToPlayer > viewAngle / 2f)
            return false;

        Vector3 rayStart = laserStart.position;
        Vector3 rayTarget = player.position + Vector3.up * 0.5f;
        Vector3 rayDirection = rayTarget - rayStart;

        if (Physics.Raycast(rayStart, rayDirection.normalized, out RaycastHit hit, viewDistance))
        {
            ItemCollector collector = hit.collider.GetComponentInParent<ItemCollector>();

            if (collector == null)
            {
                return false;
            }
        }

        Debug.DrawRay(rayStart, rayDirection.normalized * viewDistance, Color.red);

        return true;
    }

    void FocusPlayer()
    {
        if (player == null || laserStart == null || laserEnd == null)
            return;

        Vector3 baseDirection = laserEnd.position - laserStart.position;
        baseDirection.y = 0f;

        if (baseDirection.magnitude <= 0.1f)
            return;

        baseDirection.Normalize();

        Vector3 directionToPlayer = player.position - laserStart.position;
        directionToPlayer.y = 0f;

        if (directionToPlayer.magnitude <= 0.1f)
            return;

        directionToPlayer.Normalize();

        float angle = Vector3.SignedAngle(baseDirection, directionToPlayer, Vector3.up);

        float rotateAmount = Mathf.Clamp(
            angle,
            -focusTurnSpeed * Time.deltaTime,
            focusTurnSpeed * Time.deltaTime
        );

        transform.Rotate(Vector3.up, rotateAmount);
    }

    void DrawCone()
    {
        if (laserStart == null || laserEnd == null || laserMeshFilter == null)
            return;

        int rayCount = 30;
        float angleStep = viewAngle / rayCount;
        float startAngle = -viewAngle / 2f;

        Vector3 startPoint = laserStart.position;
        Vector3 endPointCenter = laserEnd.position;

        Vector3 baseDirection = endPointCenter - startPoint;
        baseDirection.y = 0f;

        float distance = baseDirection.magnitude;

        if (distance <= 0.1f)
            return;

        baseDirection.Normalize();

        Vector3[] vertices = new Vector3[rayCount + 2];
        int[] triangles = new int[rayCount * 3];

        vertices[0] = laserMeshFilter.transform.InverseTransformPoint(startPoint);

        for (int i = 0; i <= rayCount; i++)
        {
            float currentAngle = startAngle + angleStep * i;

            Vector3 direction = Quaternion.Euler(0, currentAngle, 0) * baseDirection;
            Vector3 coneEndPoint = startPoint + direction * distance;

            coneEndPoint.y = laserEnd.position.y;

            vertices[i + 1] = laserMeshFilter.transform.InverseTransformPoint(coneEndPoint);

            if (i < rayCount)
            {
                int t = i * 3;

                triangles[t] = 0;
                triangles[t + 1] = i + 1;
                triangles[t + 2] = i + 2;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}