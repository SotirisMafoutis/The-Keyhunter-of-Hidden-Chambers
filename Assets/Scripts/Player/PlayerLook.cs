using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public Camera cam;
    private float xRotation = 0f;
    public float xSensitivity = 30f;
    private float ySensitivity = 30f;

    void Awake()
    {
        if (cam == null)
            cam = GetComponentInChildren<Camera>(true);
        if (cam != null) cam.enabled = true;
    }

    void Start()
    {
        Debug.Log("PlayerLook Awake!");
        if (cam == null)
            cam = GetComponentInChildren<Camera>(true);
        if (cam != null) cam.enabled = true;

        Debug.Log($"PlayerLook Start! cam={cam?.name} enabled={cam?.enabled}");

        float savedSensitivity = PlayerPrefs.GetFloat("Sensitivity", 30f);
        if (savedSensitivity <= 0f) savedSensitivity = 30f;
        xSensitivity = savedSensitivity;
        ySensitivity = savedSensitivity;
    }

    void Update()
    {
        float savedSensitivity = PlayerPrefs.GetFloat("Sensitivity", 30f);
        if (savedSensitivity <= 0f) savedSensitivity = 30f;
        xSensitivity = savedSensitivity;
        ySensitivity = savedSensitivity;
    }

    public void ProcessLook(Vector2 input)
    {
        if (cam == null) return;
        float mouseX = input.x;
        float mouseY = input.y;
        xRotation -= (mouseY * Time.deltaTime) * ySensitivity;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * xSensitivity);
    }
}