using UnityEngine;

// Convierte el Plane en un tablero de ajedrez con casillas de tamano conocido,
// para poder medir a ojo la velocidad del personaje (casillas por segundo = m/s).
public class tablero : MonoBehaviour
{
    [SerializeField] private float tamanoCasilla = 1f;
    [SerializeField] private int casillasPorLado = 100;
    [SerializeField] private Color colorA = Color.white;
    [SerializeField] private Color colorB = new Color(0.2f, 0.2f, 0.2f);

    private void Start()
    {
        // El Plane de Unity mide 10 x 10 unidades con escala 1.
        float lado = tamanoCasilla * casillasPorLado;
        transform.localScale = new Vector3(lado / 10f, 1f, lado / 10f);

        Texture2D textura = new Texture2D(2, 2);
        textura.SetPixels(new[] { colorA, colorB, colorB, colorA });
        textura.filterMode = FilterMode.Point;
        textura.wrapMode = TextureWrapMode.Repeat;
        textura.Apply();

        Material material = GetComponent<Renderer>().material;
        material.color = Color.white;
        material.mainTexture = textura;
        // La textura tiene 2x2 casillas, asi que se repite la mitad de veces.
        material.mainTextureScale = new Vector2(casillasPorLado / 2f, casillasPorLado / 2f);
    }
}
