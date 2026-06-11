using UnityEngine;

[CreateAssetMenu(menuName = "Museo/LugarData")]
public class LugarData : ScriptableObject
{
    public string nombreLugar;

    [TextArea(3, 6)]
    public string descripcion;

    [TextArea(3, 6)]
    public string datosHistoricos;

    [TextArea(5, 10)]
    public string contextoLLM;
}