using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(Camera))]
    public class ForwardCameraController : MonoBehaviour
    {
        public static ForwardCameraController Instance { get; private set; }

        [SerializeField] private Transform target;
        [SerializeField] private float lookAheadX = 1.2f;
        [SerializeField] private float smoothSpeed = 8f;
        [SerializeField] private float fixedY = 0f;
        [SerializeField] private bool lockY = false;
        [SerializeField] private float minCameraY = -0.05f;
        [SerializeField] private float maxCameraY = 1.15f;
        [SerializeField] private float maxWorldX = 200f;
        [SerializeField] private bool createLeftBoundaryWall = true;

        private Camera cachedCamera;
        private float highestReachedX;
        private BoxCollider2D leftBoundaryCollider;

        public float HalfWidth => cachedCamera != null ? cachedCamera.orthographicSize * cachedCamera.aspect : 8.9f;
        public float HalfHeight => cachedCamera != null ? cachedCamera.orthographicSize : 2.2f;
        public float LeftWorldEdge => transform.position.x - HalfWidth;
        public float TopWorldEdge => transform.position.y + HalfHeight;

        private void Awake()
        {
            Instance = this;
            cachedCamera = GetComponent<Camera>();
            if (cachedCamera != null)
            {
                cachedCamera.backgroundColor = new Color(0.05f, 0.07f, 0.08f, 1f);
            }
            highestReachedX = transform.position.x;

            if (createLeftBoundaryWall)
            {
                CreateLeftBoundaryWall();
            }
        }

        private void Start()
        {
            if (target == null)
            {
                GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    target = playerObj.transform;
                }
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float desiredX = Mathf.Min(maxWorldX, target.position.x + lookAheadX);
            if (desiredX > highestReachedX)
            {
                highestReachedX = desiredX;
            }

            float nextX = Mathf.Lerp(transform.position.x, highestReachedX, smoothSpeed * Time.deltaTime);
            nextX = Mathf.Max(transform.position.x, nextX);

            float desiredY = lockY ? fixedY : Mathf.Clamp(target.position.y + 0.35f, minCameraY, maxCameraY);
            float nextY = Mathf.Lerp(transform.position.y, desiredY, smoothSpeed * Time.deltaTime);
            transform.position = new Vector3(nextX, nextY, transform.position.z);

            UpdateLeftBoundaryWall();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        public void SetMaxWorldX(float value)
        {
            maxWorldX = value;
        }

        private void CreateLeftBoundaryWall()
        {
            GameObject wallObj = new GameObject("CameraLeftBoundary");
            wallObj.transform.SetParent(transform, false);
            leftBoundaryCollider = wallObj.AddComponent<BoxCollider2D>();
            leftBoundaryCollider.size = new Vector2(1f, 30f);
            UpdateLeftBoundaryWall();
        }

        private void UpdateLeftBoundaryWall()
        {
            if (leftBoundaryCollider == null)
            {
                return;
            }

            leftBoundaryCollider.transform.localPosition = new Vector3(-(HalfWidth + 0.5f), 0f, 10f);
        }
    }
}
