using System;
using System.Collections;
using UnityEngine;

namespace TabletopHub.Core.Lobby
{
    public static class DelayRunner
    {
        private sealed class Host : MonoBehaviour { }

        private static Host _host;

        public static void Run(float seconds, Action action)
        {
            if (_host == null)
            {
                var go = new GameObject("DelayRunner");
                UnityEngine.Object.DontDestroyOnLoad(go);
                _host = go.AddComponent<Host>();
            }
            _host.StartCoroutine(RunRoutine(seconds, action));
        }

        private static IEnumerator RunRoutine(float seconds, Action action)
        {
            yield return new WaitForSeconds(seconds);
            action?.Invoke();
        }
    }
}
