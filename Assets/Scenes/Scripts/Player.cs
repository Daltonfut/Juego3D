using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Vector2 inputMovimiento;
    public float velocidad = 4f;
    public CharacterController characterController;
    private Vector2 inputVista;

    public Camera camara;
    private float upDownVistaRango = 50f;
    private float rotacionVertical;

    private Vector3 movimientoActual;
    public float gravedad = -9.81f;

    [Header("Salto")]
    private bool inputJump = false;
    private bool estaEnSuelo = true;
    public float fuerzaSalto = 2.0f;

    [Header("Disparo")]
    public Transform puntoDisparo;
    public GameObject bala;
    public float fuerzaDisparo = 1500f;
    public float tasaDisparo = 0.5f;
    private float timepoEntreDisparos = 0;

    private void Update()
    {
        GestionaMovimiento();
        GestionaRotacion();
        GestionaSalto();
    }

    private void OnMove(InputValue teclasAWSDPulsadas)
    {
        inputMovimiento = teclasAWSDPulsadas.Get<Vector2>();
    }

    private void OnJump(InputValue inputValue)
    {
        if (characterController.isGrounded)
            inputJump = true;
    }

    private void AplicaRotacionHorizontal(float valorRotacion)
    {
        transform.Rotate(0, valorRotacion, 0);
    }

    private void AplicaRotacionVertical(float valorRotacion)
    {
        rotacionVertical = Mathf.Clamp(rotacionVertical - valorRotacion, -upDownVistaRango, upDownVistaRango);
        camara.transform.localRotation = Quaternion.Euler(rotacionVertical, 0, 0);
    }

    private void GestionaMovimiento()
    {
        Vector3 direccionMundo = CalculaDireccionMundo();
        movimientoActual.x = direccionMundo.x * velocidad;
        movimientoActual.z = direccionMundo.z * velocidad;
       
    }

    private void GestionaRotacion()
    {
        AplicaRotacionHorizontal(inputVista.x);
        AplicaRotacionVertical(inputVista.y);
    }

    private void OnLook(InputValue direccionRaton)
    {
        inputVista = direccionRaton.Get<Vector2>();
    }

    private Vector3 CalculaDireccionMundo()
    {
        Vector3 inputDirection = new Vector3(inputMovimiento.x, 0, inputMovimiento.y);
        return transform.TransformDirection(inputDirection).normalized;
    }

    private void GestionaSalto()
    {
        estaEnSuelo = characterController.isGrounded;

        if (estaEnSuelo && movimientoActual.y < 0)
            movimientoActual.y = -1f;

        if (inputJump && estaEnSuelo)
        {
            movimientoActual.y = MathF.Sqrt(fuerzaSalto * -2f * gravedad);
            inputJump = false;
        }

        movimientoActual.y += gravedad * Time.deltaTime;

      
        characterController.Move(movimientoActual * Time.deltaTime);
    }

    private void OnAttack(InputValue inputValue)
    {
        if (Time.time >= timepoEntreDisparos)
        {
            GameObject nuevaBala = Instantiate(bala, puntoDisparo.position, puntoDisparo.rotation);
            nuevaBala.GetComponent<Rigidbody>().AddForce(puntoDisparo.forward * fuerzaDisparo);
            timepoEntreDisparos = Time.time + tasaDisparo;
            Destroy(nuevaBala, 2);
        }
    }
}
