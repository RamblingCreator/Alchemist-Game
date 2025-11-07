using UnityEngine;
using System;

//[CreateAssetMenu(fileName = "ItemObject", menuName = "New Item/generic")]
[Serializable]
public class ItemObject {

    public int id = -1;

    public string name;
    public string description;
    public Mesh model;
    public Color color;
    public Vector2 colorPos;
    //public Material material;
    /* public GameObject inventoryImage; */
    public Sprite thumbnail;
    public Sprite extraThumbnail;
    



    /* public ItemObject(Color c, Mesh m) {
        material = new Material(Shader.Find("Standard"));
        material.color = c;
        model = m; 
    } */


    public virtual string getInfo() {
        return description;
    }

    /* public override string ToString() {
        return name;
    } */

    public virtual bool Equals(ItemObject other) {
        if (other == null) return false;
        if (other.GetType() != this.GetType()) return false;
        return other.id == this.id;
    }
}
