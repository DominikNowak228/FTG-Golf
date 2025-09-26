using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(LineRenderer))]
public class Controls : MonoBehaviour
{
    [SerializeField] private AudioClip _puttSound;
    private AudioSource _audioSource;
    private LineRenderer _lineRenderer;
    [SerializeField] private TMP_Text _hitsText;
    [SerializeField] private float _maxForce;
    [SerializeField] private float _additionalForce;
    private Ball _ball;
    private Camera _camera;
    private Vector3 _hitStartPos;
    private Vector3 _lastPosition;
    private int _hits;
    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _lineRenderer = GetComponent<LineRenderer>();
        _camera = Camera.main;
        _hits = 0;
    }

    private void Start()
    {
        _ball = FindObjectOfType<Ball>();
        _lastPosition = _ball.transform.position;
    }

    private void OnEnable()
    {
        Ball.onBallLast += ResetBallPosition;
    }
    private void OnDisable()
    {
        Ball.onBallLast -= ResetBallPosition;
    }
    private void Update()
    {
        HandleControls();
    }

    private void HandleControls()
    {
        if (_ball.IsMoving()) return;
        if (Input.GetMouseButtonDown(0)) OnHitStart();
        if (Input.GetMouseButton(0)) OnHitDrag();
        if (Input.GetMouseButtonUp(0)) OnHitRelease();
    }

    private void OnHitRelease()
    {
        Vector3 hitRelesePos = _camera.ScreenToWorldPoint(Input.mousePosition);
        hitRelesePos.z = 0;

        Vector3 force = _hitStartPos - hitRelesePos;
        force = Vector3.ClampMagnitude(force, _maxForce) * _additionalForce;

        _lastPosition = _ball.transform.position;
        _ball.Rigidbody.AddForce(force, ForceMode2D.Impulse);

        _lineRenderer.positionCount = 0;
        _hits++;
        _hitsText.text = $"{_hits} Hits";

        _audioSource.PlayOneShot(_puttSound);
    }

    private void OnHitDrag()
    {
        Vector3 hitDragPos = _camera.ScreenToWorldPoint(Input.mousePosition);
        hitDragPos.z = 0;
        Vector3 lineEndPos = hitDragPos - _hitStartPos;
        float distance = Vector3.Distance(_hitStartPos, hitDragPos);
        float force = Mathf.Clamp(distance, 0, _maxForce);
        lineEndPos = lineEndPos.normalized * force;

        _lineRenderer.positionCount = 2;
        _lineRenderer.SetPosition(1, _ball.transform.position + lineEndPos);
    }

    private void OnHitStart()
    {
        _hitStartPos = _camera.ScreenToWorldPoint(Input.mousePosition);
        _hitStartPos.z = 0;
        _lineRenderer.positionCount = 1;
        _lineRenderer.SetPosition(0, _ball.transform.position);
    }

    private void ResetBallPosition()
    {
        _ball.transform.position = _lastPosition;
        _ball.Rigidbody.velocity = Vector2.zero;
    }
}
