package com.gpc.sdk.unity;

import static com.unity3d.player.UnityPlayer.UnitySendMessage;
import android.webkit.JavascriptInterface;
import android.util.Log;
import org.json.JSONObject;

public class GPCAndroidJavaScriptBridge {

    // 架构需要的字段
    public String name = "";
    public String nameSpace = "";

    @JavascriptInterface
    public void GPCJavaScriptBridge_JSToNative(String param) {
        Log.d("GPCJavaScriptBridge", "GPCJavaScriptBridge_JSToNative called with param: " + param);
        UnitySendMessage("UniWebViewAndroidStaticListener", "JavaScriptBridgeMessageReceived", buildMessage("GPCJavaScriptBridge_JSToNative", param));
    }

    private String buildMessage(String methodName, Object parameters) {
        try {
            JSONObject json = new JSONObject();
            json.put("name", name);
            json.put("nameSpace", nameSpace);
            json.put("method", methodName);
            if (parameters != null) {
                json.put("parameters", parameters);
            }
            return json.toString();
        } catch (Exception e) {
            return "{}"; // 返回空 JSON 对象作为 fallback
        }
    }
}
