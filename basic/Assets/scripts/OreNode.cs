using System;
using UnityEngine;

namespace OreMiningGame
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class OreNode : MonoBehaviour
    {
        [Header("Ore Stats")]
        public OreKind kind = OreKind.Coal;
        public float maxHp = 20f;
        public int goldValue = 5;
        public float hitRadius = 0.65f;

        private float currentHp;
        private Vector3 baseScale;
        private float punchTimer;
        private SpriteRenderer spriteRenderer;
        private CircleCollider2D circleCollider;
        private Color baseColor = Color.white;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            circleCollider = GetComponent<CircleCollider2D>();
            baseScale = transform.localScale;
        }

        public void Configure(OreKind oreKind, float hp, int rewardGold, float radius, Color tint, Vector3 scale)
        {
            kind = oreKind;
            maxHp = hp;
            currentHp = hp;
            goldValue = rewardGold;
            hitRadius = radius;
            baseColor = tint;
            baseScale = scale;
            transform.localScale = baseScale;

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            spriteRenderer.color = baseColor;

            if (circleCollider == null)
            {
                circleCollider = GetComponent<CircleCollider2D>();
            }
            circleCollider.radius = hitRadius;
            circleCollider.isTrigger = true;
        }

        public bool ApplyDamage(float amount)
        {
            if (currentHp <= 0f)
            {
                return false;
            }

            currentHp -= amount;
            punchTimer = 0.12f;

            if (currentHp <= 0f)
            {
                currentHp = 0f;
                return true;
            }

            return false;
        }

        private void Update()
        {
            if (punchTimer <= 0f)
            {
                return;
            }

            punchTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(punchTimer / 0.12f);
            transform.localScale = baseScale * (1f + 0.18f * t);
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(baseColor, Color.white, t * 0.7f);
            }

            if (punchTimer <= 0f)
            {
                transform.localScale = baseScale;
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = baseColor;
                }
            }
        }
    }
}
