using UnityEngine;
using UnityEditor;
using System.Xml;
using System.Collections.Generic;
using System.IO;

public class XMLSpriteSlicer : EditorWindow
{
    [MenuItem("Assets/Slice Sprite using XML")]
    public static void SliceSprite()
    {
        // 1. Validasi: Mengambil texture yang sedang dipilih di Project Window
        Texture2D tex = Selection.activeObject as Texture2D;
        if (tex == null)
        {
            Debug.LogError("Pilih file gambarnya (.png) terlebih dahulu di tab Project!");
            return;
        }

        string texPath = AssetDatabase.GetAssetPath(tex);
        // Mencari file XML dengan nama yang identik dengan file PNG
        string xmlPath = texPath.Replace(".png", ".xml");

        if (!File.Exists(xmlPath))
        {
            Debug.LogError("File XML tidak ditemukan! Pastikan nama file XML sama dengan nama gambar (" + xmlPath + ")");
            return;
        }

        // 2. Konfigurasi Importir: Mengubah texture agar bisa dipotong (Multiple)
        TextureImporter ti = AssetImporter.GetAtPath(texPath) as TextureImporter;
        ti.isReadable = true; // Wajib true agar script bisa membaca dimensi asli gambar
        ti.spriteImportMode = SpriteImportMode.Multiple;
        AssetDatabase.ImportAsset(texPath, ImportAssetOptions.ForceUpdate);

        // 3. Parsing XML: Membaca data koordinat tiap sprite
        XmlDocument xml = new XmlDocument();
        xml.Load(xmlPath);
        XmlNodeList nodes = xml.SelectNodes("//SubTexture");

        if (nodes == null || nodes.Count == 0)
        {
            Debug.LogError("Tag <SubTexture> tidak ditemukan dalam XML!");
            return;
        }

        List<SpriteMetaData> spriteMetaData = new List<SpriteMetaData>();

        foreach (XmlNode node in nodes)
        {
            // Ambil data atribut dari node XML
            string name = node.Attributes["name"].Value.Replace(".png", "");
            int x = int.Parse(node.Attributes["x"].Value);
            int y = int.Parse(node.Attributes["y"].Value);
            int width = int.Parse(node.Attributes["width"].Value);
            int height = int.Parse(node.Attributes["height"].Value);

            SpriteMetaData smd = new SpriteMetaData();
            smd.name = name;
           
            /* RUMUS KOORDINAT:
               XML biasanya menggunakan 0,0 di Kiri-Atas (Top-Left).
               Unity menggunakan 0,0 di Kiri-Bawah (Bottom-Left).
               Maka Y Unity = Total Tinggi Gambar - Koordinat Y XML - Tinggi Sprite itu sendiri.
            */
            smd.rect = new Rect(x, tex.height - y - height, width, height);
            smd.pivot = new Vector2(0.5f, 0.5f); // Set pivot ke tengah (Center)
            smd.alignment = (int)SpriteAlignment.Center;
           
            spriteMetaData.Add(smd);
        }

        // 4. Finalisasi: Memasukkan metadata ke dalam texture
        ti.spritesheet = spriteMetaData.ToArray();
        EditorUtility.SetDirty(ti);
        ti.SaveAndReimport();

        Debug.Log("Sukses! " + spriteMetaData.Count + " sprite berhasil dipotong dari XML.");
    }
}