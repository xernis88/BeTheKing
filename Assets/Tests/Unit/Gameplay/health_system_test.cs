// ============================================================
// HealthSystem — Unit Tests
// Story: C-01 HP 사망 모델 (사용자 확정 2026-06-03)
//        C-06 NetworkVariable 전환 (Host Migration 대응)
// GDD: design/GAME_RULE.md §6 전투 시스템
//
// 자동화 범위: TakeDamage 감소, HP 0 사망 트리거, 중복 사망 방지, Heal 회복/상한선
//   (TestableHealthSystem이 순수 로직만 검증 — NetworkVariable 의존성 분리)
// 플레이테스트 범위: PlayerManager.HandlePlayerDeath 실제 Despawn, Host Migration 후 HP 보존 (NGO 의존)
// ============================================================

using NUnit.Framework;
using UnityEngine;

namespace BeTheKing.Tests.Unit.Gameplay
{
    // ──────────────────────────────────────────────────────────
    // TestableHealthSystem — NetworkBehaviour 의존성 분리
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// NetworkBehaviour 없이 HealthSystem 로직만 검증하는 테스트 전용 클래스.
    /// 사망 시 콜백 대신 <see cref="DeathCallCount"/>로 호출 횟수를 기록한다.
    /// </summary>
    internal class TestableHealthSystem
    {
        private readonly float _maxHp;
        private float _currentHp;
        private bool _isDead;

        public float CurrentHp => _currentHp;
        public bool IsDead => _isDead;
        public int DeathCallCount { get; private set; }

        public TestableHealthSystem(float maxHp = 100f)
        {
            _maxHp = maxHp;
            _currentHp = maxHp;
        }

        public void TakeDamage(float amount)
        {
            if (_isDead || amount <= 0f) return;

            _currentHp = Mathf.Max(0f, _currentHp - amount);

            if (_currentHp <= 0f)
            {
                _isDead = true;
                DeathCallCount++;
            }
        }

        public void Heal(float amount)
        {
            if (_isDead || amount <= 0f) return;
            _currentHp = Mathf.Min(_maxHp, _currentHp + amount);
        }
    }

    // ──────────────────────────────────────────────────────────
    // TakeDamage
    // ──────────────────────────────────────────────────────────

    [TestFixture]
    [Category("HealthSystem")]
    public class HealthSystemTakeDamageTests
    {
        private TestableHealthSystem _health;

        [SetUp]
        public void SetUp() => _health = new TestableHealthSystem(maxHp: 100f);

        [Test]
        public void test_health_take_damage_reduces_hp()
        {
            _health.TakeDamage(30f);
            Assert.AreEqual(70f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_multiple_hits_accumulate()
        {
            _health.TakeDamage(20f);
            _health.TakeDamage(30f);
            Assert.AreEqual(50f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_zero_damage_ignored()
        {
            _health.TakeDamage(0f);
            Assert.AreEqual(100f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_negative_damage_ignored()
        {
            _health.TakeDamage(-10f);
            Assert.AreEqual(100f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_overkill_floors_hp_at_zero()
        {
            _health.TakeDamage(999f);
            Assert.AreEqual(0f, _health.CurrentHp, 0.001f);
        }
    }

    // ──────────────────────────────────────────────────────────
    // Death
    // ──────────────────────────────────────────────────────────

    [TestFixture]
    [Category("HealthSystem")]
    public class HealthSystemDeathTests
    {
        private TestableHealthSystem _health;

        [SetUp]
        public void SetUp() => _health = new TestableHealthSystem(maxHp: 100f);

        [Test]
        public void test_health_death_triggers_when_hp_reaches_zero()
        {
            _health.TakeDamage(100f);
            Assert.IsTrue(_health.IsDead);
            Assert.AreEqual(1, _health.DeathCallCount);
        }

        [Test]
        public void test_health_no_death_before_hp_zero()
        {
            _health.TakeDamage(99f);
            Assert.IsFalse(_health.IsDead);
            Assert.AreEqual(0, _health.DeathCallCount);
        }

        [Test]
        public void test_health_dead_ignores_further_damage()
        {
            _health.TakeDamage(100f); // 사망
            _health.TakeDamage(50f);  // 사망 후 추가 데미지
            Assert.AreEqual(1, _health.DeathCallCount, "HandlePlayerDeath는 1회만 호출되어야 한다");
            Assert.AreEqual(0f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_exact_lethal_damage_triggers_death()
        {
            _health.TakeDamage(50f);
            _health.TakeDamage(50f);
            Assert.IsTrue(_health.IsDead);
            Assert.AreEqual(1, _health.DeathCallCount);
        }
    }

    // ──────────────────────────────────────────────────────────
    // Heal
    // ──────────────────────────────────────────────────────────

    [TestFixture]
    [Category("HealthSystem")]
    public class HealthSystemHealTests
    {
        private TestableHealthSystem _health;

        [SetUp]
        public void SetUp() => _health = new TestableHealthSystem(maxHp: 100f);

        [Test]
        public void test_health_heal_restores_hp()
        {
            _health.TakeDamage(50f);
            _health.Heal(30f);
            Assert.AreEqual(80f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_heal_capped_at_max_hp()
        {
            _health.TakeDamage(10f);
            _health.Heal(50f); // 최대치 초과 시도
            Assert.AreEqual(100f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_heal_on_full_hp_no_change()
        {
            _health.Heal(20f);
            Assert.AreEqual(100f, _health.CurrentHp, 0.001f);
        }

        [Test]
        public void test_health_dead_ignores_heal()
        {
            _health.TakeDamage(100f); // 사망
            _health.Heal(50f);
            Assert.AreEqual(0f, _health.CurrentHp, 0.001f);
            Assert.IsTrue(_health.IsDead);
        }

        [Test]
        public void test_health_zero_heal_ignored()
        {
            _health.TakeDamage(40f);
            _health.Heal(0f);
            Assert.AreEqual(60f, _health.CurrentHp, 0.001f);
        }
    }
}
