using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Play : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _tooltip;

    private bool _canInput;
    private bool _isEnd;
    private VideoPlayer _video;
    private int i;

    private void Start()
    {
        _canInput = false;
        _isEnd = false;
        _video = GetComponent<VideoPlayer>();

        _tooltip.gameObject.SetActive(true);

        i = 0;
        StartCoroutine(Work(i));
    }

    private void Update()
    {
        if (_canInput && Input.GetKeyDown(KeyCode.Space))
        {
            _canInput = false;
            i += 1;
            StartCoroutine(Work(i));
        }

        if (_isEnd && Input.GetKeyUp(KeyCode.Space))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    IEnumerator Work(int i)
    {
        if (i == 0)
        {
            _video.Play();
            yield return new WaitForSeconds(1f); // 1
            _video.Pause();
            _canInput = true;
        }
        else if (i == 1)
        {
            _video.Play();
            yield return new WaitForSeconds(2.7f); // 3.7
            _video.Pause();
            _canInput = true;
        }
        else if (i == 2)
        {
            _video.Play();
            yield return new WaitForSeconds(2.1f); // 5.8
            _video.Pause();
            _canInput = true;
        }
        else if (i == 3)
        {
            _video.Play();
            yield return new WaitForSeconds(2.3f); // 8.1
            _video.Pause();
            _canInput = true;
        }
        else
        {
            _video.Play();
            yield return new WaitForSeconds(1.2f);
            _isEnd = true;
        }
    }
}
