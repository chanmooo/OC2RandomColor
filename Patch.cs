using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Team17.Online;
using Team17.Online.Multiplayer.Messaging;

namespace OC2RandomColor
{
    public static class Patch
    {
        private const int NativeChefAvatarCount = 61;
        private static readonly System.Random random = new System.Random();
        private static readonly Dictionary<User, uint> originalPlayerEntityIds = new Dictionary<User, uint>();
        private static readonly Dictionary<User, uint> originalChefAvatars = new Dictionary<User, uint>();
        private static readonly Dictionary<User, uint> roundColourOverrides = new Dictionary<User, uint>();
        private static MethodInfo refreshSelectedChefDataMethod;
        private static MethodInfo multiplayerIsServerMethod;

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CampaignKitchenLoaderManager), "AssignChefEntities")]
        public static bool CampaignKitchenLoaderManagerAssignChefEntitiesPatch(CampaignKitchenLoaderManager __instance, FastList<User> users)
        {
            if (!IsServer()) return true;
            if (users == null || users.Count <= 0) return true;

            if (HasRoundState())
                RestoreRoundState();

            int playerCount = Math.Min(users.Count, 4);
            if (RandomColorSettings.randomColorEnabled != null && RandomColorSettings.randomColorEnabled.Value)
                BuildRoundColourOverrides(users, playerCount);
            if (RandomColorSettings.randomSkinEnabled != null && RandomColorSettings.randomSkinEnabled.Value)
                RandomizeChefAvatars(users, playerCount);

            if (RandomColorSettings.randomEnabled == null || !RandomColorSettings.randomEnabled.Value || users.Count <= 1) return true;

            PlayerIDProvider[] providers = PlayerIDProvider.s_AllProviders.ToArray();
            int count = Math.Min(Math.Min(users.Count, providers.Length), 4);
            if (count <= 1) return true;

            Array.Sort(providers, (x, y) => x.GetID() - y.GetID());
            SaveDefaultPlayerEntityIds(users, providers, count);

            int[] indexes = new int[count];
            for (int i = 0; i < count; i++)
                indexes[i] = i;

            for (int i = count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(0, i + 1);
                int temp = indexes[i];
                indexes[i] = indexes[swapIndex];
                indexes[swapIndex] = temp;
            }

            for (int i = 0; i < count; i++)
            {
                EntitySerialisationEntry entry = EntitySerialisationRegistry.GetEntry(providers[indexes[i]].gameObject);
                if (entry == null) continue;

                users._items[i].EntityID = entry.m_Header.m_uEntityID;
            }

            return false;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UserData), "Initialise")]
        public static void UserDataInitialisePostfix(UserData __instance, User user)
        {
            if (__instance == null || user == null) return;
            if (roundColourOverrides.Count <= 0) return;
            if (!roundColourOverrides.ContainsKey(user)) return;

            __instance.colour = roundColourOverrides[user];
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(ScoreScreenOutroFlowroutine), "Setup")]
        public static void ScoreScreenOutroFlowroutineSetupPrefix()
        {
            if (!IsServer()) return;
            RestoreRoundState();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(CompetitiveScoreScreenFlowroutine), "Setup")]
        public static void CompetitiveScoreScreenFlowroutineSetupPrefix()
        {
            if (!IsServer()) return;
            RestoreRoundState();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SurvivalModeOutroFlowroutine), "Setup")]
        public static void SurvivalModeOutroFlowroutineSetupPrefix()
        {
            if (!IsServer()) return;
            RestoreRoundState();
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameModes.Horde.HordeOutroFlowroutine), "Setup")]
        public static void HordeOutroFlowroutineSetupPrefix()
        {
            if (!IsServer()) return;
            RestoreRoundState();
        }

        private static bool HasRoundState()
        {
            return originalPlayerEntityIds.Count > 0 || originalChefAvatars.Count > 0 || roundColourOverrides.Count > 0;
        }

        private static void RestoreRoundState()
        {
            roundColourOverrides.Clear();
            RestoreChefAvatars();
            RestorePlayerEntityIds();
        }

        private static void SaveDefaultPlayerEntityIds(FastList<User> users, PlayerIDProvider[] providers, int count)
        {
            for (int i = 0; i < count; i++)
            {
                User user = users._items[i];
                if (user == null || originalPlayerEntityIds.ContainsKey(user)) continue;

                EntitySerialisationEntry entry = EntitySerialisationRegistry.GetEntry(providers[i].gameObject);
                if (entry == null) continue;

                originalPlayerEntityIds.Add(user, entry.m_Header.m_uEntityID);
            }
        }

        private static void BuildRoundColourOverrides(FastList<User> users, int count)
        {
            roundColourOverrides.Clear();
            if (count <= 1) return;

            uint[] colours = new uint[count];
            for (int i = 0; i < count; i++)
            {
                User user = users._items[i];
                if (user == null) continue;

                colours[i] = user.Colour;
            }

            for (int i = count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(0, i + 1);
                uint temp = colours[i];
                colours[i] = colours[swapIndex];
                colours[swapIndex] = temp;
            }

            for (int i = 0; i < count; i++)
            {
                User user = users._items[i];
                if (user == null) continue;

                roundColourOverrides[user] = colours[i];
            }
        }

        private static void RandomizeChefAvatars(FastList<User> users, int count)
        {
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                User user = users._items[i];
                if (user == null) continue;

                if (!originalChefAvatars.ContainsKey(user))
                    originalChefAvatars.Add(user, user.SelectedChefAvatar);

                user.SelectedChefAvatar = (uint)random.Next(0, NativeChefAvatarCount);
                RefreshSelectedChefData(user);
            }
        }

        private static void RestoreChefAvatars()
        {
            foreach (KeyValuePair<User, uint> entry in originalChefAvatars)
            {
                if (entry.Key == null) continue;

                entry.Key.SelectedChefAvatar = entry.Value;
                RefreshSelectedChefData(entry.Key);
            }
            originalChefAvatars.Clear();
        }

        private static void RestorePlayerEntityIds()
        {
            foreach (KeyValuePair<User, uint> entry in originalPlayerEntityIds)
            {
                if (entry.Key == null) continue;

                entry.Key.EntityID = entry.Value;
            }
            originalPlayerEntityIds.Clear();
        }

        private static void RefreshSelectedChefData(User user)
        {
            if (user == null) return;

            if (refreshSelectedChefDataMethod == null)
                refreshSelectedChefDataMethod = AccessTools.Method(typeof(User), "RefreshSelectedChefData");

            if (refreshSelectedChefDataMethod != null)
                refreshSelectedChefDataMethod.Invoke(user, null);
        }

        private static bool IsServer()
        {
            MultiplayerController multiplayer = GameUtils.RequestManager<MultiplayerController>();
            if (multiplayer == null) return true;

            if (multiplayerIsServerMethod == null)
                multiplayerIsServerMethod = AccessTools.Method(typeof(MultiplayerController), "IsServer");
            if (multiplayerIsServerMethod == null) return false;

            return (bool)multiplayerIsServerMethod.Invoke(multiplayer, null);
        }
    }
}
