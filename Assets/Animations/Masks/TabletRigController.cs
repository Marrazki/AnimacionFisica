
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class TabletRigController : MonoBehaviour
{
    [Header("Rigs")]
    public Rig rigManos;
    public Rig rigCabeza;

    [Header("Estado")]
    public bool consultandoTablet;
    public bool moviendose;

    public void SetConsultandoTablet(bool estado)
    {
        consultandoTablet = estado;
        ActualizarRigs();
    }

    public void SetMoviendose(bool estado)
    {
        moviendose = estado;
        ActualizarRigs();
    }

    private void ActualizarRigs()
    {
        if (rigManos != null)
            rigManos.weight = consultandoTablet ? 1f : 0f;

        if (rigCabeza != null)
            rigCabeza.weight =
                consultandoTablet && !moviendose ? 1f : 0f;
    }
}
