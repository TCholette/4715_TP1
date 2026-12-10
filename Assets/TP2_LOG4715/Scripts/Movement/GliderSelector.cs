using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GliderSelector : MonoBehaviour
{
   [SerializeField] private PlatformerCharacter2D _character;

    [SerializeField] private List<Image> _uiIndicators;
    [SerializeField] private List<GameObject> _gliderObjects;
    [SerializeField] private List<Sprite> _gliderSprites;
    [SerializeField] private List<Image> _gliderSelectors;

    [SerializeField] private int _selectedIndex = 0;
    [SerializeField] private GameObject _selector;

    private Coroutine _timeSlowRoutine;

    private Dictionary<int, (Sprite sprite, int prev, int next)> availableGliders = new();


    public void GainGlider(int index, int prev, int next)
    {
        availableGliders.Add(index, (_gliderSprites[index], prev, next));
        SetActiveGlider(index);
        _gliderSelectors[index].gameObject.SetActive(true);

    }

    public void SetActiveGlider(int gliderIndex) {
        if (!availableGliders.ContainsKey(gliderIndex))
        {
            Debug.LogError("Error, glider did not exist");
            return;
        }
        _selectedIndex = gliderIndex;
        GameObject glider = _gliderObjects[gliderIndex];
        _character.SwitchGlider(glider.GetComponent<AbsGlider>());
        _uiIndicators[1].sprite = availableGliders[gliderIndex].sprite;
        if (availableGliders.Count > 1)
        {
            if (availableGliders.ContainsKey(availableGliders[gliderIndex].next))
            {
                _uiIndicators[2].sprite = availableGliders[availableGliders[gliderIndex].next].sprite;
            }
            else
            {
                _uiIndicators[2].sprite = availableGliders[availableGliders[gliderIndex].prev].sprite;
            }
        }
        if (availableGliders.Count > 2)
        {
            _uiIndicators[0].sprite = availableGliders[availableGliders[gliderIndex].prev].sprite;
        }
    }

    public void SwitchToNextGlider(float direction = 1) {
        int nextGliderIndex = 0;
        if (availableGliders.Count <= 1)
        {
            return;
        }
        if (direction > 0)
        {
            if (availableGliders.ContainsKey(availableGliders[_selectedIndex].next))
            {
                nextGliderIndex = availableGliders[_selectedIndex].next;
            }
            else
            {
                nextGliderIndex = availableGliders[_selectedIndex].prev;
            }
        }
        else
        {
            if (availableGliders.ContainsKey(availableGliders[_selectedIndex].prev))
            {
                nextGliderIndex = availableGliders[_selectedIndex].prev;
            }
            else
            {
                nextGliderIndex = availableGliders[_selectedIndex].next;
            }
        }
        SetActiveGlider(nextGliderIndex);
    }

    public void OnGlideSwitchMenu(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            _selector.SetActive(true);
            if (_timeSlowRoutine == null) {
                _timeSlowRoutine = StartCoroutine(TimeSlowRoutine());
                InputSystem.actions.FindActionMap("Player").Disable();
                EventSystem.current.SetSelectedGameObject(_gliderSelectors[_selectedIndex].gameObject);
            }
        }
        else if (input.canceled)
        {
            _selector.SetActive(false);
            if (_timeSlowRoutine != null) {
                StopCoroutine(_timeSlowRoutine);
                _timeSlowRoutine = null;
                InputSystem.actions.FindActionMap("Player").Enable();
            }
            Time.timeScale = 1;
        }
    }

    public void OnGlideSwitch(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            SwitchToNextGlider((int)input.ReadValue<float>());
        }
    }

    public void OnNumberedGlideSwitch(InputAction.CallbackContext input) {
        if (input.performed) {
            _selectedIndex = (int)input.ReadValue<float>(); 
            if (availableGliders.ContainsKey(_selectedIndex))
            {
                SetActiveGlider(_selectedIndex);
            }
        }
    }

    public AbsGlider GetCurrentGlider()
    {
        return _gliderObjects[_selectedIndex].GetComponent<AbsGlider>();
    }

    private IEnumerator TimeSlowRoutine() {
        Time.timeScale = 0.15f;
        yield return new WaitForSeconds(2 * 0.15f);
        Time.timeScale = 1;
    }
}
