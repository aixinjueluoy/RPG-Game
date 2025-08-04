using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [SerializeField] private AudioSource[] sfx;
    [SerializeField] private AudioSource[] bgm;

    [SerializeField] private bool isPlayBGM;
    [SerializeField] private float minsfxDistance;
    private bool canPlaySFX;
    private int bgmIndex;

    public float defaultVolume;
    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }
    private void Start()
    {
        Invoke("AllowPlaySFX", .5f);
    }
    void Update()
    {
        if (!isPlayBGM)
            StopAllBGM();
        else
        {
            if (!bgm[bgmIndex].isPlaying)
                PlayBGM(bgmIndex);
        }
    }

    public void PlaySFX(int _index,Transform _sfxSource=null)
    {
        if (canPlaySFX == false)
            return;
        if(_sfxSource!=null)
        {
            if (Vector2.Distance(PlayerManager.instance.player.transform.position, _sfxSource.position) > minsfxDistance)
            {
                return;
            }
        }

        if(_index<sfx.Length)
        {
            sfx[_index].pitch = Random.Range(.8f, 1.1f);
            sfx[_index].Play();
        }
    }
    public void StopSFX(int _index) => sfx[_index].Stop();

    public void StopSFXWithTime(int _index) => StartCoroutine(DecreaseVolume(sfx[_index]));

    public IEnumerator DecreaseVolume(AudioSource _audio)
    {
        defaultVolume = _audio.volume;

        while(_audio.volume>.1f)
        {
            _audio.volume -= _audio.volume * .2f;
            yield return new WaitForSeconds(.15f);

            if(_audio.volume<.1f)
            {
                _audio.Stop();
                _audio.volume = defaultVolume;
                break;
            }
        }
    }
    public void PlayRandomBGM()
    {
        int index = Random.Range(0, bgm.Length);
        PlayBGM(index);
    }
    public void PlayBGM(int _index)
    {
        bgmIndex = _index;
        StopAllBGM();
        bgm[bgmIndex].Play();
        isPlayBGM = true;

    }
    private void StopAllBGM()
    {
        for (int i = 0; i < bgm.Length; i++)
        {
            bgm[i].Stop();
        }
    }
    private void AllowPlaySFX()
    {
        canPlaySFX = true;
    }
}
