using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public enum Status
    {
        RUNNING,
        FINISHED,
        PAUSED
    }
    public static Status GameStatus;
    [SerializeField] private AudioClip _holeSound;
    private AudioSource _audioSource;

    private void Awake()
    {
        GameStatus = Status.PAUSED;
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        GameStatus = Status.RUNNING;
        Hole.OnWin += Win;
    }
    
    private void OnDisable()
    {
        Hole.OnWin -= Win;
    }

    private void Win()
    {
        GameStatus = Status.FINISHED;
        _audioSource.PlayOneShot(_holeSound);
    }
}
