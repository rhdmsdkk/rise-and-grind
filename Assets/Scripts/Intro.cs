using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class Intro : MonoBehaviour
{
    [SerializeField] string _introText;
    [SerializeField] TextMeshProUGUI _textComponent;
    [SerializeField] VideoPlayer _video;

    private void Start()
    {
        _textComponent.text = _introText;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _video.gameObject.SetActive(true);

            gameObject.SetActive(false);
        }
    }
}
