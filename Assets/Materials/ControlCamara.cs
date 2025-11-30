using UnityEngine;
using Cinemachine;
using UnityEngine.InputSystem;

public class CamaraDefinitiva : MonoBehaviour
{
    [Header("Referencias")]
    public CinemachineFreeLook freeLookCamera;

    [Header("Ajustes de Velocidad")]
    // Valores probados que funcionan bien para ratón
    public float velocidadX = 200f;
    public float velocidadY = 2f;

    [Header("Opciones")]
    public bool invertirY = false;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (freeLookCamera == null)
            freeLookCamera = GetComponent<CinemachineFreeLook>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        freeLookCamera.m_XAxis.Value += delta.x * velocidadX * Time.deltaTime;

        float yMove = delta.y * (velocidadY / 1000f) * 10f;

        if (invertirY)
            freeLookCamera.m_YAxis.Value += yMove;
        else
            freeLookCamera.m_YAxis.Value -= yMove;

        freeLookCamera.m_YAxis.Value = Mathf.Clamp(freeLookCamera.m_YAxis.Value, 0f, 1f);
    }
}