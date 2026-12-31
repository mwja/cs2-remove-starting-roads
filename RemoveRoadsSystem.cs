using System.Collections.Generic;
using Colossal.Serialization.Entities;
using Game;
using Household = Game.Citizens.Household;
using Game.Common;
using Game.Net;
using Game.Objects;
using Game.SceneFlow;
using Game.Tools;
using Unity.Collections;
using Unity.Entities;

namespace RemoveStartingRoads
{
    /// <summary>
    /// Deletes every road edge (roads and highways, not tracks) the same way the game's bulldozer does:
    /// the edge and its props get Deleted, junctions left with no edges are deleted, and the rest are marked Updated.
    /// It only runs right after a new city is started, or when asked from the options, and never in a city with people.
    /// </summary>
    public partial class RemoveRoadsSystem : GameSystemBase
    {
        private static bool s_Requested;
        public static void RequestRemoval() { s_Requested = true; }

        private ToolOutputBarrier m_Barrier;
        private EntityQuery m_RoadQuery;
        private EntityQuery m_HouseholdQuery;
        private int m_Countdown = -1;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_Barrier = World.GetOrCreateSystemManaged<ToolOutputBarrier>();
            m_RoadQuery = GetEntityQuery(new EntityQueryDesc
            {
                All = new[] { ComponentType.ReadOnly<Edge>(), ComponentType.ReadOnly<Road>() },
                // Owner: roads that belong to a building or asset are left to their owner
                None = new[] { ComponentType.ReadOnly<Deleted>(), ComponentType.ReadOnly<Temp>(), ComponentType.ReadOnly<Owner>() },
            });
            m_HouseholdQuery = GetEntityQuery(ComponentType.ReadOnly<Household>());
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            s_Requested = false;
            m_Countdown = -1;
            if (purpose == Purpose.NewGame && mode == GameMode.Game && Mod.Settings != null && Mod.Settings.RemoveOnNewGame)
            {
                Mod.Log.Info("New city started: removing the map's roads");
                m_Countdown = 10; // let the first frames settle
            }
        }

        protected override void OnUpdate()
        {
            if (s_Requested)
            {
                s_Requested = false;
                if (GameManager.instance.gameMode == GameMode.Game) m_Countdown = 0;
                else Mod.Log.Info("Remove now ignored: no city is open");
            }
            if (m_Countdown < 0) return;
            if (m_Countdown-- > 0) return;
            m_Countdown = -1;

            int households = m_HouseholdQuery.CalculateEntityCount();
            if (households > 0)
            {
                Mod.Log.Warn($"Not removing roads: this city already has {households} households");
                return;
            }
            RemoveAll();
        }

        private void RemoveAll()
        {
            EntityManager em = EntityManager;
            NativeArray<Entity> edges = m_RoadQuery.ToEntityArray(Allocator.Temp);
            try
            {
                var doomed = new HashSet<Entity>();
                for (int i = 0; i < edges.Length; i++) doomed.Add(edges[i]);
                var nodesSeen = new HashSet<Entity>();
                EntityCommandBuffer ecb = m_Barrier.CreateCommandBuffer();
                int nodesDeleted = 0;

                for (int i = 0; i < edges.Length; i++)
                {
                    Entity e = edges[i];
                    Edge edge = em.GetComponentData<Edge>(e);
                    foreach (Entity node in new[] { edge.m_Start, edge.m_End })
                    {
                        if (!nodesSeen.Add(node) || !em.Exists(node)) continue;
                        bool keep = false;
                        if (em.HasBuffer<ConnectedEdge>(node))
                        {
                            DynamicBuffer<ConnectedEdge> connected = em.GetBuffer<ConnectedEdge>(node, true);
                            for (int j = 0; j < connected.Length; j++)
                            {
                                Entity other = connected[j].m_Edge;
                                if (doomed.Contains(other) || !em.Exists(other)) continue;
                                keep = true; // something else (a track, a path) still uses this junction
                                ecb.AddComponent<Updated>(other);
                            }
                        }
                        if (keep) ecb.AddComponent<Updated>(node);
                        else { DeleteWithSubObjects(em, ecb, node); nodesDeleted++; }
                    }
                    DeleteWithSubObjects(em, ecb, e);
                }
                Mod.Log.Info($"Removed {edges.Length} road segments and {nodesDeleted} junctions");
            }
            finally
            {
                edges.Dispose();
            }
        }

        private static void DeleteWithSubObjects(EntityManager em, EntityCommandBuffer ecb, Entity e)
        {
            if (em.HasBuffer<SubObject>(e))
            {
                DynamicBuffer<SubObject> subs = em.GetBuffer<SubObject>(e, true);
                for (int k = 0; k < subs.Length; k++)
                {
                    Entity s = subs[k].m_SubObject;
                    if (!em.Exists(s)) continue;
                    ecb.AddComponent<Updated>(s);
                    ecb.AddComponent<BatchesUpdated>(s);
                    ecb.AddComponent<Deleted>(s);
                }
            }
            ecb.AddComponent<Updated>(e);
            ecb.AddComponent<BatchesUpdated>(e);
            ecb.AddComponent<Deleted>(e);
        }
    }
}
