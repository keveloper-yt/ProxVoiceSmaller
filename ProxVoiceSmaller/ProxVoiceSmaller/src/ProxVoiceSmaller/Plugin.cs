using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Permissions;
using BepInEx;
using BepInEx.Logging;
using Microsoft.CodeAnalysis;
using UnityEngine;

namespace NoMoreAudioFiltersMod
{
    [BepInPlugin("com.keveloper.proxvoicesmaller", "proxvoicesmaller", "1.0.0.0")]
    [BepInProcess("PEAK.exe")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Logger;

        private void Awake()
        {
            //IL_0021: Unknown result type (might be due to invalid IL or missing references)
            //IL_0027: Expected O, but got Unknown
            Logger.LogInfo((object)"proxvoicesmaller loaded!");
            GameObject val = new GameObject("proxvoicesmaller:@keveloper");
            UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(object)val);
            val.AddComponent<RemoveAudioFiltersComponent>();
            Logger.LogInfo((object)"component added!");
        }
    }
    public class NoMoreAudioFiltersTag : MonoBehaviour
    {
    }
    public class RemoveAudioFiltersComponent : MonoBehaviour
    {
        private float interval = 5f;

        private float timer = 0f;

        private void Loopuj_Postaci()
        {
            foreach (Character allCharacter in Character.AllCharacters)
            {
                Transform root = ((Component)allCharacter.refs.helperObjects).transform.root;
                if (root.childCount >= 3)
                {
                    Transform child = root.GetChild(2);
                    AudioSource componentInChildren = ((Component)child).GetComponentInChildren<AudioSource>();
                    if (!((UnityEngine.Object)(object)componentInChildren == (UnityEngine.Object)null) && !((UnityEngine.Object)(object)((Component)componentInChildren).GetComponent<NoMoreAudioFiltersTag>() != (UnityEngine.Object)null) && !(componentInChildren.maxDistance <= 300f))
                    {
                        componentInChildren.bypassEffects = true;
                        componentInChildren.bypassReverbZones = true;
                        componentInChildren.bypassListenerEffects = true;
                        componentInChildren.maxDistance = 10f;
                        componentInChildren.minDistance = 5f;
                        componentInChildren.dopplerLevel = 0f;
                        componentInChildren.reverbZoneMix = 0f;
                        componentInChildren.spread = 0f;
                        componentInChildren.rolloffMode = (AudioRolloffMode)1;
                        Plugin.Logger.LogInfo((object)("For loop result: " + ((UnityEngine.Object)((Component)componentInChildren).gameObject.transform.parent).name + " - " + ((UnityEngine.Object)((Component)componentInChildren).gameObject).name));
                        RemoveFilters(componentInChildren);
                        ((Component)componentInChildren).gameObject.AddComponent<NoMoreAudioFiltersTag>();
                    }
                }
            }
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0f;
                Loopuj_Postaci();
            }
        }

        private void RemoveFilters(AudioSource src)
        {
            Behaviour[] components = ((Component)src).GetComponents<Behaviour>();
            foreach (Behaviour val in components)
            {
                if ((val is AudioReverbFilter || val is AudioEchoFilter || val is AudioDistortionFilter || val is AudioLowPassFilter || val is AudioHighPassFilter || val is AudioChorusFilter) && val.enabled)
                {
                    val.enabled = false;
                    Plugin.Logger.LogInfo((object)("Wyłączono filtr " + ((object)val).GetType().Name + " z " + ((UnityEngine.Object)((Component)src).gameObject).name));
                }
            }
            src.bypassEffects = true;
        }
    }
}