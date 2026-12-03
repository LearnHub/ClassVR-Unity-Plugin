using UnityEngine;

namespace ClassVR.Platform.Android {
  /// <summary>
  ///  Utility class for querying Android system properties
  /// </summary>
  public static class SystemProperties {
    /// <summary>
    /// Gets the string stored in persist.sys.locale
    /// </summary>
    /// <returns>The system locale, or null off Android</returns>
    public static string GetSysLocale() {
#if !UNITY_EDITOR && UNITY_ANDROID
      var sysPropsClass = new AndroidJavaClass("com.classvr.cvr_unity_java.SystemProperties");
      return sysPropsClass.CallStatic<string>("getSysLocale");
#else
      return null;
#endif
    }
  }
}
