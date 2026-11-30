using UnityEngine;

namespace TamQuoc.World
{
    public class AutoDespawnLeft : MonoBehaviour
    {
        [SerializeField] private float despawnMargin = 2.0f;

        private Camera mainCam;

        private void Start()
        {
            mainCam = Camera.main;
        }

        private void Update()
        {
            float leftEdge;
            if (ForwardCameraController.Instance != null)
            {
                leftEdge = ForwardCameraController.Instance.LeftWorldEdge;
            }
            else if (mainCam != null)
            {
                leftEdge = mainCam.transform.position.x - (mainCam.orthographicSize * mainCam.aspect);
            }
            else
            {
                return;
            }

            if (transform.position.x < leftEdge - despawnMargin)
            {
                Destroy(gameObject);
            }
        }
    }
}
