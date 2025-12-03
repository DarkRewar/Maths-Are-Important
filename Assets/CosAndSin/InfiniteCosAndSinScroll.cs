using UnityEngine;

public class InfiniteCosAndSinScroll : MonoBehaviour
{
    public enum MathMethod
    {
        Cos,
        Sin
    }
    
    [Header("Bindings")]
    [SerializeField] private Camera _camera;
    
    [Header("Settings")]
    [SerializeField] private MathMethod _method;

    [SerializeField] private float _speed = 1f;

    void Update()
    {
        _camera.transform.position = new Vector3(Time.time * _speed, 0, -10);
        
        Vector3 newPos = transform.position;
        newPos.x = Time.time * _speed;
        newPos.y = _method == MathMethod.Cos 
            ? Mathf.Cos(Time.time * _speed)
            : Mathf.Sin(Time.time * _speed);
        transform.position = newPos;
    }

    void OnGUI()
    {
        string label = _method == MathMethod.Cos 
            ? $"Cos(0) = {Mathf.Cos(0)} | Cos(PI) = {Mathf.Cos(Mathf.PI)}" 
            : $"Sin(0) = {Mathf.Sin(0)} | Sin(1) = {Mathf.Sin(1)}";
        GUI.Label(new Rect(5, 5, 200, 30), label);
    }
}
