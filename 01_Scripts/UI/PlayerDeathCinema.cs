using System;
using _01_Scripts.System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _01_Scripts.UI
{
    public class PlayerDeathCinema : MonoBehaviour
    {
        private SpriteRenderer _spriteRenderer;
        private Material _material;
        private HealthSystem _healthSystem;
        [SerializeField] DeathCinema deathCinemaImage;
        
        private void Awake()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _material = _spriteRenderer.material;
            _healthSystem = GetComponent<HealthSystem>();
            deathCinemaImage.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _healthSystem.OnDead += DeathCinema;
        }

        private void DeathCinema()
        {
            _material.DOFloat(1f, "_GlitchFade", 1.3f);
            _material.DOFloat(1f, "_GlitchMaskMin", 1.3f)
                .OnComplete(() =>
                {
                    deathCinemaImage.gameObject.SetActive(true);
                    Time.timeScale = 1;
                });
        }
        
        private void OnDestroy()
        {
            _healthSystem.OnDead += DeathCinema;
        }
    }
}