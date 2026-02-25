using UnityEngine;

public class SettingTag : MonoBehaviour
{
    void Start(){
        int childCount = transform.childCount;

        for (int i =0; i < childCount; i++){
            GameObject child = transform.GetChild(i).gameObject;
            child.tag = this.gameObject.tag;
        }

    }
}