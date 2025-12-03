using UnityEngine;

[ExecuteInEditMode]
public class LerpWithCursor : MonoBehaviour
{
    [Header("Bindings")]
    [SerializeField] private Transform _target;
    [SerializeField] private Transform _posA;
    [SerializeField] private Transform _posB;
    
    [Header("Settings")]
    [SerializeField, Range(0f, 1f)] private float _percent = 0.5f;

    [SerializeField] private bool _lerpUnclamped;

    [SerializeField] private AnimationCurve _curve = AnimationCurve.Linear(0, 0, 1, 1);

    private void Update()
    {
        _target.position = _lerpUnclamped
         ? Vector3.LerpUnclamped(_posA.position, _posB.position, _curve.Evaluate(_percent))
         : Vector3.Lerp(_posA.position, _posB.position, _curve.Evaluate(_percent));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(_posA.position, _posB.position);
    }
}
