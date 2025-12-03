using Unity.Mathematics;
using UnityEngine;

public class NoiseMapGenerator : MonoBehaviour
{
    public enum NoiseType
    {
        Perlin,
        PerlinVariant,
        Simplex
    }
    
    [Header("Prefabs")]
    [SerializeField] private GameObject _tilePrefab;
    
    [Header("Settings")]
    [SerializeField] private Vector2Int _tileSize = new Vector2Int(30, 30);
    [SerializeField] private float _scaleFactor = 0.1f;
    [SerializeField] private int _height = 10;
    
    [SerializeField] private NoiseType _noiseType = NoiseType.Perlin;

    private static float2 Float2One = new float2(1, 1);
    
    void Start()
    {
        GenerateMap();
    }

    private void GenerateMap()
    {
        for (int i = 0; i < _tileSize.x; i++)
        {
            for (int j = 0; j < _tileSize.y; j++)
            {
                GameObject tile = Instantiate(_tilePrefab, transform);
                float noiseValue = _noiseType switch
                {
                    NoiseType.Perlin => noise.cnoise(new float2(i, j) * _scaleFactor),
                    NoiseType.PerlinVariant => noise.pnoise(new float2(i, j) * _scaleFactor, Float2One),
                    NoiseType.Simplex => noise.snoise(new float2(i, j) * _scaleFactor),
                };
                float height = _height *noiseValue;
                tile.transform.position = new Vector3(i, Mathf.FloorToInt(height), j);
            }
        }
    }
}
