using UnityEngine;
using DG.Tweening;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private float rotateDuration = 0.12f;
    [SerializeField] private Ease rotateEase = Ease.OutQuad;

    [Header("Balls")]
    [SerializeField] private Transform redBall;
    [SerializeField] private Transform blueBall;

    private bool isRotating;
    private float targetZ;

    public Transform RedBall => redBall;
    public Transform BlueBall => blueBall;

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        bool tapped = Input.GetMouseButtonDown(0)
                      || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

        if (tapped && !IsPointerOverUI())
        {
            Rotate();
        }
    }

    private void Rotate()
    {
        if (isRotating) return;
        isRotating = true;

        targetZ += 180f;
        transform.DOLocalRotate(new Vector3(0f, 0f, targetZ), rotateDuration, RotateMode.Fast)
            .SetEase(rotateEase)
            .OnComplete(() => isRotating = false);
    }

    private bool IsPointerOverUI()
    {
        var es = UnityEngine.EventSystems.EventSystem.current;
        if (es == null) return false;

        if (Input.touchCount > 0)
            return es.IsPointerOverGameObject(Input.GetTouch(0).fingerId);

        return es.IsPointerOverGameObject();
    }
}
