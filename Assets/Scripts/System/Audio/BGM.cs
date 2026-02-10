using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMLooper : MonoBehaviour
{
    [SerializeField]
    private AudioClip bgmClip;

    [SerializeField]
    [Range(0f, 1f)]
    private float volume = 0.5f; // 0.0 (ミュート)から1.0 (最大音量)まで設定可能

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = bgmClip;
        audioSource.loop = true;
        audioSource.playOnAwake = true;
        audioSource.volume = volume; // 音量を設定
        audioSource.Play();
    }
}