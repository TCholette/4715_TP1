using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RobotRescueHandler : MonoBehaviour
{
    [SerializeField] private int scoreGainPerRobot = 250;
    [SerializeField] private TextMeshProUGUI rescueText;
    [SerializeField] private TextMeshProUGUI rescueText2;
    private int _rescueAmount = 0;
    public int RescueAmount { get => _rescueAmount; }
    private List<RobotRescue> _allRobots = new();
    public int PrepareRobot(RobotRescue robot)
    {
        _allRobots.Add(robot);
        return _allRobots.Count-1;
    }

    public void KillRobots()
    {
        foreach (RobotRescue robot in _allRobots)
        {
            robot.BringBack();
        }
        _allRobots = new();
    }

    public void GainRobots()
    {
        foreach (RobotRescue robot in _allRobots)
        {
            _rescueAmount++;
            robot.PlaySoundEvent("event:/Interactions/Rescue").setParameterByNameWithLabel("rescueSuccess", "Success");
            Destroy(robot.gameObject);
            rescueText.text = "Robots Seccourus: " + _rescueAmount;
            rescueText2.text = rescueText.text;
            ScoreManager.Instance.AddScore(scoreGainPerRobot);
        }
        _allRobots = new();
    }
}
