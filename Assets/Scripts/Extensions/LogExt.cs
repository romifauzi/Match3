using UnityEngine;

namespace Romi.Match3System
{
    public static class LogExt
    {
        public static void Log(object message)
        {
#if LOG_ENABLED
            Debug.Log(message);
#endif
        }

        public static void Log(string message)
        {
#if LOG_ENABLED
            Debug.Log(message);
#endif
        }
        public static void Log(object message, Object context)
        {
#if LOG_ENABLED
            Debug.Log(message, context);
#endif
        }
    }
}
