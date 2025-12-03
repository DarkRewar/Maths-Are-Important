using UnityEngine;

public class CosAndSin : MonoBehaviour
{
    [SerializeField] private bool _useCos = true;
    [SerializeField] private bool _useSin = true;
    [SerializeField] private float _speed = 1;
    
    void Update()
    {
        Vector3 pos = new Vector3(
            _useCos ? Mathf.Cos(Time.time * _speed) : 0, 
            _useSin ? Mathf.Sin(Time.time * _speed) : 0, 
            0);
        transform.position = pos;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(5, 5, 200, 30), $"Cos: {Mathf.Cos(Time.time *  _speed)}");
        GUI.Label(new Rect(5, 35, 200, 30), $"Sin: {Mathf.Sin(Time.time * _speed)}");
    }
}
