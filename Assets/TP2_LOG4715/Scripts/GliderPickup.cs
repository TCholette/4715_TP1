using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GliderPickup : MonoBehaviour
{
    [SerializeField] private GliderSelector _selector;
    [SerializeField] private int _index;
    [SerializeField] private int _prev;
    [SerializeField] private int _next;
    [SerializeField] private List<Sprite> tutorialImages;
    [SerializeField] private List<float> imagesX;
    [SerializeField] private List<float> imagesY;
    [SerializeField] private List<string> tutorialStrings;

    private int _currentIndex = 0;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            _selector.GainGlider(_index, _prev, _next);
            StartCoroutine(SetPickupPopup());
        }
    }


    private IEnumerator SetPickupPopup()
    {
        //Deactivate glider image
        GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 0f, 0f);
           
        //Remove previous tutos/zone indicators
        UiFader.Instance.FadeText(0f, 0f);
        UiFader.Instance.FadePicture(0f, 0f);

        //Fade in tutos and darkscreen
        UiFader.Instance.FadeDarkscreen(2f, 0.8f);
        UiFader.Instance.FadeText(2f, 1f, tutorialStrings[_currentIndex]);
        UiFader.Instance.FadePicture(2f, 1f, tutorialImages[_currentIndex], yScale: imagesX[_currentIndex], xScale: imagesY[_currentIndex]);

        PlayerEventManager.Instance.DeactivatePlayer();

        yield return new WaitForSeconds(0.5f);


        //Wait on any key, then close tutos and darkscreen
        while (true)
        {
            yield return null;
            if (Input.anyKeyDown)
            {
                UiFader.Instance.FadePicture(2f, 0f);
                UiFader.Instance.FadeText(2f, 0f);

                _currentIndex++;
                //Remove pickup object
                if (_currentIndex < tutorialImages.Count) {
                    StartCoroutine(SetPickupPopup());
                    break;
                }
                else
                {
                    UiFader.Instance.FadeDarkscreen(0.5f, 0f);
                    yield return new WaitForSeconds(0.5f);
                    Destroy(gameObject);
                    PlayerEventManager.Instance.ReactivatePlayer();
                    break;
                }
            }
        }

    }
}
