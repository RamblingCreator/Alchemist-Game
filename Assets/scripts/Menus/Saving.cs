using System.Collections.Generic;
using UnityEngine;

/* public class Saving {

} */


public interface ISaveable {
    /* public Dictionary<string, string> GetSaveData();
    public void SetSaveData(Dictionary<string, string> input); */

    public string saveToJson();
    public void loadFromJson(string json);
}