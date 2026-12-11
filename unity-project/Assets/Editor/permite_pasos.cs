#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

public class permiso_pasos : IPostGenerateGradleAndroidProject
{
    private const string Permiso = "android.permission.ACTIVITY_RECOGNITION";
    private const string EspacioAndroid = "http://schemas.android.com/apk/res/android";

    public int callbackOrder => 1;

    public void OnPostGenerateGradleAndroidProject(string ruta)
    {
        string manifiesto = Path.Combine(ruta, "src", "main", "AndroidManifest.xml");
        var xml = new XmlDocument();
        xml.Load(manifiesto);

        foreach (XmlNode nodo in xml.DocumentElement.SelectNodes("uses-permission"))
        {
            if (((XmlElement)nodo).GetAttribute("name", EspacioAndroid) == Permiso) return;
        }

        XmlElement elemento = xml.CreateElement("uses-permission");
        elemento.SetAttribute("name", EspacioAndroid, Permiso);
        xml.DocumentElement.AppendChild(elemento);
        xml.Save(manifiesto);
    }
}
#endif
