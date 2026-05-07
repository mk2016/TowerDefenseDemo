package com.gpc.sdk.unity;

import android.content.Context;
import android.content.res.Resources;
import android.util.Log;

import com.gpc.wrapper.sdk.push.GPCGeTuiIntentService;
import com.gpc.wrapper.sdk.push.GPCPushMessageHandler;
import com.igexin.sdk.message.GTTransmitMessage;
import com.gpc.sdk.unity.GlobalApplication;

import org.json.JSONException;

import java.util.HashMap;
import java.util.Iterator;
import java.util.Map;
import java.util.Random;

public class MyGeTuiMessagingService extends GPCGeTuiIntentService {

    private static final String TAG = "MyGeTuiMessagingService";

    private int notificationSmallIconResourceId;
    private int notificationLargeIconResourceId;
    private int notificationTitleResourceId;
    private int defaultLargeIconResourceId;

    public MyGeTuiMessagingService() {
        Log.i(TAG, "MyGeTuiMessagingService");
    }

    @Override
    public void onCreate(){
        Log.i(TAG, "MyGeTuiMessagingService onCreate");
        String packageName = getBaseContext().getPackageName();
        Resources resources = getBaseContext().getResources();

        notificationSmallIconResourceId = resources.getIdentifier("notification_small_icon", "drawable", packageName);
        defaultLargeIconResourceId = resources.getIdentifier("notification_large_icon", "drawable", packageName);
        notificationLargeIconResourceId = defaultLargeIconResourceId;

        int appNameResourceId = resources.getIdentifier("gpc_sdk_app_name_key", "string", packageName);
        if (appNameResourceId == 0) {
            Log.i(TAG, "app name resource id no found!");
        }

        String appNameKey = getApplicationContext().getResources().getString(appNameResourceId);
        notificationTitleResourceId = resources.getIdentifier(appNameKey, "string", packageName);

        if (notificationLargeIconResourceId == 0) {
            Log.i(TAG, "notification large resource id no found!");
        }

        if (notificationSmallIconResourceId == 0) {
            Log.i(TAG, "notification small resource id no found!");
        }

        if (notificationTitleResourceId == 0) {
            Log.i(TAG, "notification title resource id no found!");
        }
    }

    @Override
    public void onReceiveClientId(Context context, String clientId) {
        Log.i(TAG, "onReceiveClientId: " + clientId);
        super.onReceiveClientId(context, clientId);
//        GlobalApplication.getInstance().FCMOnNewToken(clientId);
    }
        
    @Override
    public void onReceiveMessageData(Context context, GTTransmitMessage msg){
        Log.i(TAG, "onReceiveMessageData");
        
        notificationLargeIconResourceId = defaultLargeIconResourceId;
        Map<String, String> pushData = getMessageData(msg.getPayload());

        try {
            Log.i(TAG, "Message data payload: " + pushData);

            if (pushData.containsKey("ex_icon_name")){
                String iconName = pushData.get("ex_icon_name").toString();
                Log.i(TAG, "iconName: " + iconName);

                if (iconName != null && iconName.length() > 0){
                    String packageName = getBaseContext().getPackageName();
                    Resources resources = getBaseContext().getResources();
                    int iconResourceId = resources.getIdentifier(iconName, "drawable", packageName);
                    Log.i(TAG, "iconResourceId: " + iconResourceId);
                    if (iconResourceId != 0){
                        notificationLargeIconResourceId = iconResourceId;
                    }
                    Log.i(TAG, "iconResourceId - " + iconName + " : " + iconResourceId);
                }
            }
        } catch (Exception e) {
            Log.e(TAG, "onMessageReceived process error: ", e);
        }   
        
        super.onReceiveMessageData(context, msg);
        GPCPushMessageHandler handler = getGPCPushMessageHandler();
        GlobalApplication.getInstance().onMessageReceived(pushData, handler.notificationSmallIcon(), handler.notificationLargeIcon());
    }

    @Override
    public GPCPushMessageHandler getGPCPushMessageHandler() {

        return new GPCPushMessageHandler(getApplicationContext()) {

            @Override
            protected String notificationTitle() {
                return getApplicationContext().getResources().getString(notificationTitleResourceId);
            }

            @Override
            public int notificationLargeIcon() {
                return notificationLargeIconResourceId;
            }

            @Override
            public int notificationSmallIcon() {
                return notificationSmallIconResourceId;
            }

            @Override
            protected int notificationId() {
                return randomIntValue();
            }

            @Override
            protected boolean areNotificationsEnabledInGame() {
                return false;
            }

            private int randomIntValue() {
                Random rand = new Random();
                int ret = rand.nextInt(50000);
                Log.i(TAG, "randomIntValue:" + ret);
                return ret;
            }
        };
    }
}
