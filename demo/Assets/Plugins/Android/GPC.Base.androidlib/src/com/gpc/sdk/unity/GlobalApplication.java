package com.gpc.sdk.unity;

import com.gpc.wrapper.sdk.module.operations.GPCUOperationsSDKWrapper;
import com.gpc.wrapper.util.backgroundcheck.SDKMultiDexApplication;

import com.gpc.operations.OperationsSDK;
import com.gpc.operations.OperationsSDKNotificationConfig;

import java.util.Map;
import android.util.Log;

// IntegrationTools GooglePlay Games import Start
// IntegrationTools GooglePlay Games import End

// IntegrationTools New VKSDK import Start
// IntegrationTools New VKSDK import End

public class GlobalApplication extends SDKMultiDexApplication {

    private static final String TAG = "GlobalApplication";

    private static GlobalApplication instance;

    @Override
    public void onCreate() {
        super.onCreate();
        Log.i(TAG, "GlobalApplication onCreate");
        instance = this;
        GPCUOperationsSDKWrapper.onCreate(this);
        
        if (cacheToken != null) {
            FCMOnNewToken(cacheToken);
            cacheToken = null;
        }
// IntegrationTools GooglePlay Games Initialize Start        
// IntegrationTools GooglePlay Games Initialize End

// IntegrationTools New VKSDK Initialize Start
// IntegrationTools New VKSDK Initialize End

    }

    public static GlobalApplication getInstance() {
        return instance;
    }

    private static String cacheToken = null;
    public static void onNewToken(String refreshedToken){
        Log.i(TAG, "onNewToken");
        if (instance == null) {
            cacheToken = refreshedToken;
        } else {
            instance.FCMOnNewToken(refreshedToken);
        }
    }

    public void FCMOnNewToken(String refreshedToken) {
        Log.i(TAG, "FCMOnNewToken");
// IntegrationTools FCMOnNewToken Start
// IntegrationTools FCMOnNewToken End
    }
    
    public void onMessageReceived(Map<String, String> remoteMessageData, int smallIcon, int largeIcon) {
        OperationsSDKNotificationConfig config = new OperationsSDKNotificationConfig();
        config.setSmallIcon(smallIcon);
        config.setLargeIcon(largeIcon);
        OperationsSDK.sharedInstance().didReceiveRemoteNotifications(this, remoteMessageData, config);
    }
}
