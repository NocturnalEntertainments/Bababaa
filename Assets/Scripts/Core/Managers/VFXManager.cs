using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public class VFX
{
    public string name;
    public GameObject prefab;
}

public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance { get; private set; }

    [Header("VFX Library")]
    [SerializeField] private VFX[] vfxClips;

    private Dictionary<string, GameObject> vfxDictionary;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        vfxDictionary = new Dictionary<string, GameObject>();
        foreach (VFX vfx in vfxClips)
        {
            if (!vfxDictionary.ContainsKey(vfx.name))
                vfxDictionary.Add(vfx.name, vfx.prefab);
        }
    }

    public void PlayVFX(string name, Vector3 position, Quaternion rotation)
    {
        if (vfxDictionary.TryGetValue(name, out GameObject prefab))
        {
            GameObject vfxInstance = Instantiate(prefab, position, rotation);
            Destroy(vfxInstance, 2f);
        }
        else
        {
            Debug.LogWarning("VFXManager: VFX not found: " + name);
        }
    }
}
