using BrokeProtocol.Collections;
using BrokeProtocol.Entities;
using BrokeProtocol.GameSource.Types;
using BrokeProtocol.Required;
using System.Collections;
using UnityEngine;

namespace BrokeProtocol.GameSource
{
    public enum DamageSource
    {
        None,
        Attacker,
        HitPoint
    }

    public static class Utility
    {
        // Keep the public array mutable for plugins that override the defaults.
        public static DamageSource[] DamageSourceMap = CreateDamageSourceMap();

        private static DamageSource[] CreateDamageSourceMap()
        {
            var map = new DamageSource[System.Enum.GetValues(typeof(DamageIndex)).Length];
            map[(int)DamageIndex.Melee] = DamageSource.Attacker;
            map[(int)DamageIndex.Gun] = DamageSource.Attacker;
            map[(int)DamageIndex.Random] = DamageSource.HitPoint;
            map[(int)DamageIndex.Collision] = DamageSource.HitPoint;
            map[(int)DamageIndex.Stun] = DamageSource.Attacker;
            return map;
        }

        public static void StartDestroyDelay(this ShEntity entity, float delay) => entity.StartCoroutine(DestroyDelay(entity, delay));

        public static IEnumerator DestroyDelay(this ShEntity entity, float delay)
        {
            //Wait 2 frames so an activate is already sent
            yield return null;
            yield return new WaitForSeconds(delay);
            if (entity.go)
            {
                entity.Destroy();
            }
        }

        public static IEnumerator RespawnDelay(this ShEntity entity)
        {
            var respawnTime = Time.time + entity.svEntity.RespawnTime;

            while (entity && entity.IsDead)
            {
                if (Time.time > respawnTime)
                {
                    entity.svEntity.Respawn();
                    yield break;
                }
                yield return null;
            }
        }

        public const float slowSpeedSqr = 6f * 6f;

        public const string adminPermission = "admin";
        public const string allPermission = "all";

        public static GameSourceEntity GameEntity(this ShEntity entity) => Manager.pluginEntities[entity];
        public static GameSourcePlayer GamePlayer(this ShPlayer player) => Manager.pluginPlayers[player];

        public static LimitQueue<ShPlayer> chatted = new(8, 20f);

        public static LimitQueue<string> accountWipe = new(0, 5f);

        public static LimitQueue<ShPlayer> healed = new(3, 60f);

        public static LimitQueue<ShPlayer> unstuck = new(1, 45f);

        public static bool ValidCredential(this string credential) =>
            !string.IsNullOrWhiteSpace(credential) && credential.Length >= 3 && credential.Length <= 16;
    }
}
