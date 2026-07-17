using BepInEx;
using HarmonyLib;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OC2RandomColor
{
    [BepInPlugin("dev.momo.overcooked.randomcolor", "随机位置 作者：mochan", "1.05")]
    [BepInProcess("Overcooked2.exe")]
    public class RandomColorPlugin : BaseUnityPlugin
    {
        private static RandomColorPlugin pluginInstance;
        private static Harmony patcher;
        private static readonly string[] PlayerNames = { "Player 1", "Player 2", "Player 3", "Player 4" };
        private static readonly List<GameObject> HiddenIndicatorRoots = new List<GameObject>();
        private static Coroutine pendingFootIndicatorHide;

        public void Awake()
        {
            pluginInstance = this;
            RandomColorSettings.BindConfig(Config);
            RandomColorSettings.hideFootIndicatorEnabled.SettingChanged += OnHideFootIndicatorSettingChanged;
            patcher = new Harmony("dev.momo.overcooked.randomcolor");
            patcher.PatchAll(typeof(Patch));
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ScheduleFootIndicatorHide();
        }

        private static void OnHideFootIndicatorSettingChanged(object sender, EventArgs args)
        {
            ScheduleFootIndicatorHide();
        }

        public static void ScheduleFootIndicatorHide()
        {
            if (pluginInstance == null) return;

            if (pendingFootIndicatorHide != null)
            {
                pluginInstance.StopCoroutine(pendingFootIndicatorHide);
                pendingFootIndicatorHide = null;
            }

            if (RandomColorSettings.hideFootIndicatorEnabled == null || !RandomColorSettings.hideFootIndicatorEnabled.Value)
            {
                RefreshFootIndicators();
                return;
            }

            pendingFootIndicatorHide = pluginInstance.StartCoroutine(HideFootIndicatorsAfterDelay());
        }

        private static IEnumerator HideFootIndicatorsAfterDelay()
        {
            yield return new WaitForSeconds(.5f);
            pendingFootIndicatorHide = null;
            RefreshFootIndicators();
        }

        public static void RefreshFootIndicators()
        {
            if (RandomColorSettings.hideFootIndicatorEnabled == null || !RandomColorSettings.hideFootIndicatorEnabled.Value)
            {
                RestoreFootIndicators();
                return;
            }

            for (int i = 0; i < PlayerNames.Length; i++)
            {
                GameObject player = GameObject.Find(PlayerNames[i]);
                if (player == null) continue;

                Transform idleIndicatorRoot = player.transform.Find("Throw_Indicators/Idle");
                if (idleIndicatorRoot == null || !idleIndicatorRoot.gameObject.activeSelf) continue;

                HideFootIndicatorRoot(idleIndicatorRoot.gameObject);
            }
        }

        private static void HideFootIndicatorRoot(GameObject indicatorRoot)
        {
            if (indicatorRoot == null || !indicatorRoot.activeSelf) return;

            indicatorRoot.SetActive(false);
            if (!HiddenIndicatorRoots.Contains(indicatorRoot))
                HiddenIndicatorRoots.Add(indicatorRoot);
        }

        private static void RestoreFootIndicators()
        {
            for (int i = 0; i < HiddenIndicatorRoots.Count; i++)
            {
                GameObject indicatorRoot = HiddenIndicatorRoots[i];
                if (indicatorRoot != null) indicatorRoot.SetActive(true);
            }
            HiddenIndicatorRoots.Clear();
        }
    }

}
