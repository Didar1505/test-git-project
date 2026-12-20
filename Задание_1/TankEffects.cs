using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

public sealed class TankEffects : MonoBehaviour
{
    [SerializeField] private Material spriteMaterial;
    [SerializeField] private Sprite[] explosionFrames;
    [SerializeField] private Sprite[] muzzleFrames;

    public static TankEffects Active { get; private set; }

    private ObjectPool<SpriteRenderer> sprites;

    private void Awake()
    {
        sprites = new ObjectPool<SpriteRenderer>(
            CreateRenderer,
            actionOnRelease: renderer => renderer.enabled = false,
            actionOnDestroy: renderer => Destroy(renderer.gameObject)
        );
        Active = this;
    }

    private void OnDestroy()
    {
        if (Active == this)
            Active = null;
    }

    public void ShowExplosion(Vector3 position)
    {
        Play(explosionFrames, position, Quaternion.identity, 1.5f, 0.07f);
    }

    public void ShowMuzzleFlash(Transform muzzle)
    {
        Vector3 position = muzzle.position + muzzle.up * 0.10f;
        Play(muzzleFrames, position, muzzle.rotation, 1.4f, 0.04f);
    }

    private void Play(Sprite[] frames, Vector3 position, Quaternion rotation, float scale, float secondsPerFrame)
    {
        if (frames == null || frames.Length == 0)
            return;

        SpriteRenderer renderer = sprites.Get();
        renderer.transform.SetPositionAndRotation(position, rotation);
        renderer.transform.localScale = Vector3.one * scale;
        StartCoroutine(Animate(renderer, frames, secondsPerFrame));
    }

    private SpriteRenderer CreateRenderer()
    {
        var effect = new GameObject("Tank effect");
        effect.transform.SetParent(transform, false);
        var renderer = effect.AddComponent<SpriteRenderer>();
        renderer.sharedMaterial = spriteMaterial;
        renderer.sortingOrder = 10;
        renderer.enabled = false;
        return renderer;
    }

    private IEnumerator Animate(SpriteRenderer renderer, Sprite[] frames, float secondsPerFrame)
    {
        var delay = new WaitForSeconds(secondsPerFrame);
        renderer.enabled = true;
        for (int i = 0; i < frames.Length; i++)
        {
            renderer.sprite = frames[i];
            renderer.color = i == frames.Length - 1 ? new Color(1f, 1f, 1f, 0.55f) : Color.white;
            yield return delay;
        }

        sprites.Release(renderer);
    }
}