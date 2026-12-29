using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    public class DebugScript : MonoBehaviour
    {
        [SerializeField] TMPro.TMP_InputField timeScale;

        // Start is called before the first frame update
        void Start()
        {
            timeScale.onEndEdit.AddListener(ChangeTimeScale);
        }

        void ChangeTimeScale(string input)
        {
            if (float.TryParse(input, out float timeScale))
            {
                Time.timeScale = timeScale;
            }
        }
    }
}
