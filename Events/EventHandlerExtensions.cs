// utilla fixed new version (imcrab)
using System;
using UnityEngine;

namespace Utilla
{
    public static class EventHandlerExtensions
    {
        public static void SafeInvoke(this EventHandler handler, object sender, EventArgs e)
        {
            if (handler == null) return;

            foreach (EventHandler subscriber in handler.GetInvocationList())
            {
                try
                {
                    subscriber(sender, e);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
        }

        public static void SafeInvoke<T>(this EventHandler<T> handler, object sender, T e) where T : EventArgs
        {
            if (handler == null) return;

            foreach (EventHandler<T> subscriber in handler.GetInvocationList())
            {
                try
                {
                    subscriber(sender, e);
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
        }
    }
}
