using UnityEngine;

namespace TamQuoc.World
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class ParallaxBackground : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float parallaxMultiplier = 0.3f;
        [SerializeField] private Transform cameraTransform;

        private float tileWidth;
        private float startX;
        private float startCamX;
        private float initialYOffsetFromCam;
        private Transform[] tiles;

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            tileWidth = sr.bounds.size.x;
            startX = transform.position.x;
            startCamX = cameraTransform != null ? cameraTransform.position.x : 0f;
            initialYOffsetFromCam = cameraTransform != null
                ? transform.position.y - cameraTransform.position.y
                : transform.position.y;

            if (tileWidth <= 0.01f)
            {
                return;
            }

            CreateRepeatingTiles(sr);
        }

        private void LateUpdate()
        {
            if (cameraTransform == null || tileWidth <= 0.01f)
            {
                return;
            }

            float camDelta = cameraTransform.position.x - startCamX;
            float distance = camDelta * parallaxMultiplier;
            float relative = camDelta * (1f - parallaxMultiplier);
            float offsetFromCam = startX - startCamX;

            while (relative > offsetFromCam + tileWidth)
            {
                startX += tileWidth;
                offsetFromCam = startX - startCamX;
            }

            while (relative < offsetFromCam - tileWidth)
            {
                startX -= tileWidth;
                offsetFromCam = startX - startCamX;
            }

            float lockedY = cameraTransform.position.y + initialYOffsetFromCam;
            transform.position = new Vector3(startX + distance, lockedY, transform.position.z);
        }

        private void CreateRepeatingTiles(SpriteRenderer source)
        {
            int[] offsets = { -2, -1, 1, 2 };
            tiles = new Transform[offsets.Length];
            float localStep = Mathf.Abs(transform.localScale.x) > 0.0001f
                ? tileWidth / Mathf.Abs(transform.localScale.x)
                : tileWidth;

            for (int i = 0; i < offsets.Length; i++)
            {
                int offsetDir = offsets[i];
                GameObject clone = new GameObject($"{name}_Tile_{offsetDir}");
                clone.transform.SetParent(transform, false);
                clone.transform.localPosition = new Vector3(localStep * offsetDir, 0f, 0f);
                clone.transform.localScale = Vector3.one;

                SpriteRenderer cloneSr = clone.AddComponent<SpriteRenderer>();
                cloneSr.sprite = source.sprite;
                cloneSr.sortingLayerID = source.sortingLayerID;
                cloneSr.sortingOrder = source.sortingOrder;
                cloneSr.color = source.color;

                tiles[i] = clone.transform;
            }
        }
    }
}
