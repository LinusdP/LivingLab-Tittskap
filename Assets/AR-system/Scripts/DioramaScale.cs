using UnityEngine;

/// <summary>
/// Läggs på dioramats rot-objekt. Anger vilken skala dioramats modeller är byggda i,
/// genom att peka på ett referensobjekt (t.ex. Cardboardbox som är skalad till 0.1).
/// Ljus (DioramaLight) och annat som behöver anpassas efter modellskalan läser av den här.
/// </summary>
[DisallowMultipleComponent]
public class DioramaScale : MonoBehaviour
{
    [Tooltip("Objektet vars skala är dioramats modellskala, t.ex. Cardboardbox (skala 0.1).")]
    public Transform scaleReference;

    /// <summary>Modellskalan i världen, t.ex. 0.1. Är 1 om ingen referens är satt.</summary>
    public float Scale => scaleReference != null ? Mathf.Abs(scaleReference.lossyScale.x) : 1f;

    /// <summary>Hittar modellskalan för ett objekt i dioramat (1 om dioramat saknar DioramaScale).</summary>
    public static float For(Component c)
    {
        var ds = c.GetComponentInParent<DioramaScale>(true);
        return ds != null ? ds.Scale : 1f;
    }
}
