using UnityEngine;

public class PadVirtualMovil : MonoBehaviour
{
    public enum AccionPad
    {
        AlternarLuz,
        EncenderLuz,
        ApagarLuz,
        Interactuar,
        AlternarPausa,
        PausarJuego,
        ReanudarJuego
    }

    [SerializeField] private PlayerMovement scriptMovimiento;
    [SerializeField] private PlayerAim scriptCamara;
    [SerializeField] private LightSrcComponent lampara;
    [SerializeField] private MonoBehaviour objetivoInteractuable;
    [SerializeField] private GameObject menuPausa;
    [SerializeField] private bool pausarTiempoAlAbrir = true;

    private Vector2 entradaMovimiento = Vector2.zero;
    private Vector2 entradaCamara = Vector2.zero;
    private bool estaPausado = false;

    public Vector2 EntradaMovimiento
    {
        get { return entradaMovimiento; }
        set { entradaMovimiento = value; }
    }

    public Vector2 EntradaCamara
    {
        get { return entradaCamara; }
        set { entradaCamara = value; }
    }

    public PlayerMovement ScriptMovimiento
    {
        get { return scriptMovimiento; }
        set { scriptMovimiento = value; }
    }

    public PlayerAim ScriptCamara
    {
        get { return scriptCamara; }
        set { scriptCamara = value; }
    }

    public MonoBehaviour ObjetivoInteractuable
    {
        get { return objetivoInteractuable; }
        set { objetivoInteractuable = value; }
    }

    public GameObject MenuPausa
    {
        get { return menuPausa; }
        set { menuPausa = value; }
    }

    public bool EstaPausado
    {
        get { return estaPausado; }
        set { estaPausado = value; }
    }

    private void Start()
    {
        if (menuPausa != null)
        {
            menuPausa.SetActive(false);
        }
    }

    private void Update()
    {
        switch (estaPausado)
        {
            case true:
                return;
            case false:
                NotificarScripts();
                break;
        }
    }

    private void NotificarScripts()
    {
        if (scriptMovimiento == null && scriptCamara == null)
        {
            return;
        }
    }

    public void EjecutarAccion(AccionPad accion)
    {
        switch (accion)
        {
            case AccionPad.AlternarLuz:
                AlternarLampara();
                break;
            case AccionPad.EncenderLuz:
                if (lampara != null)
                {
                    lampara.IsOn = true;
                }
                break;
            case AccionPad.ApagarLuz:
                if (lampara != null)
                {
                    lampara.IsOn = false;
                }
                break;
            case AccionPad.Interactuar:
                InteractuarConObjetivo();
                break;
            case AccionPad.AlternarPausa:
                AlternarPausa();
                break;
            case AccionPad.PausarJuego:
                PausarJuego();
                break;
            case AccionPad.ReanudarJuego:
                ReanudarJuego();
                break;
        }
    }

    public void EstablecerMovimiento(Vector2 direccion)
    {
        entradaMovimiento = direccion;
    }

    public void EstablecerCamara(Vector2 direccion)
    {
        entradaCamara = direccion;
    }

    public void AlternarLampara()
    {
        if (lampara == null)
        {
            return;
        }
        switch (lampara.IsOn)
        {
            case true:
                lampara.IsOn = false;
                break;
            case false:
                lampara.IsOn = true;
                break;
        }
    }

    public void InteractuarConObjetivo()
    {
        if (objetivoInteractuable == null)
        {
            return;
        }
        IInteractable interactuable = objetivoInteractuable as IInteractable;
        if (interactuable != null)
        {
            interactuable.Interact();
        }
    }

    public void AlternarPausa()
    {
        switch (estaPausado)
        {
            case true:
                ReanudarJuego();
                break;
            case false:
                PausarJuego();
                break;
        }
    }

    public void PausarJuego()
    {
        estaPausado = true;
        if (menuPausa != null)
        {
            menuPausa.SetActive(true);
        }
        if (pausarTiempoAlAbrir == true)
        {
            Time.timeScale = 0f;
        }
    }

    public void ReanudarJuego()
    {
        estaPausado = false;
        if (menuPausa != null)
        {
            menuPausa.SetActive(false);
        }
        if (pausarTiempoAlAbrir == true)
        {
            Time.timeScale = 1f;
        }
    }
}