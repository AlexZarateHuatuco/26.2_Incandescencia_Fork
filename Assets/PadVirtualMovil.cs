using UnityEngine;
using UnityEngine.UI;

public class PadVirtualMovil : MonoBehaviour
{
    public enum AccionPad
    {
        AlternarLuz,
        Interactuar
    }

    private PlayerAim playerAim;
    private PlayerSelfLight playerSelfLight;
    private LightSrcComponent lightSrc;
    private PlayerPickupCollector pickupCollector;

    [SerializeField] private Button luzButton;
    [SerializeField] private Button interactuarButton;

    private void Awake()
    {
        BuscarComponentesJugador();
    }

    private void Start()
    {
        if (luzButton != null)
        {
            luzButton.onClick.AddListener(AlternarLuz);
        }

        if (interactuarButton != null)
        {
            interactuarButton.onClick.AddListener(Interactuar);
        }
    }

    private void Update()
    {
        if (lightSrc == null || pickupCollector == null)
        {
            BuscarComponentesJugador();
        }
    }

    public void BuscarComponentesJugador()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        for (int i = 0; i < players.Length; i++)
        {
            GameObject player = players[i];
            if (player != null && player.GetComponent<Player>() != null)
            {
                
                playerSelfLight = player.GetComponent<PlayerSelfLight>();
                lightSrc = player.GetComponent<LightSrcComponent>();
                pickupCollector = player.GetComponent<PlayerPickupCollector>();
                return;
            }
        }
    }

    public void EjecutarAccion(AccionPad accion)
    {
        switch (accion)
        {
            case AccionPad.AlternarLuz:
                AlternarLuz();
                break;

            case AccionPad.Interactuar:
                Interactuar();
                break;
        }
    }

    public void AlternarLuz()
    {
        if (lightSrc == null)
        {
            BuscarComponentesJugador();
        }

        if (lightSrc == null)
        {
            return;
        }

        switch (lightSrc.IsOn)
        {
            case true:
                lightSrc.IsOn = false;
                break;

            case false:
                lightSrc.IsOn = true;
                break;
        }
    }

    public void EstablecerEstadoLuz(bool encendida)
    {
        if (lightSrc == null)
        {
            BuscarComponentesJugador();
        }

        if (lightSrc == null)
        {
            return;
        }

        lightSrc.IsOn = encendida;
    }

    public void Interactuar()
    {
        if (pickupCollector == null)
        {
            BuscarComponentesJugador();
        }

        if (pickupCollector == null)
        {
            return;
        }

        pickupCollector.Interact();
    }
}