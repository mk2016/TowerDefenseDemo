package com.gpc.sdk.unity;

import android.content.Context;
import android.content.res.Resources;
import android.util.Log;

import com.gpc.wrapper.sdk.push.GPCGeTuiIntentService;
import com.gpc.wrapper.sdk.push.GPCPushMessageHandler;
import com.igexin.sdk.message.GTTransmitMessage;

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

    public MyGeTuiMessagingService() {
        Log.i(TAG, "MyGeTuiMessagingService");
    }

    @Override
    public void onCreate(){
        Log.i(TAG, "MyGeTuiMessagingService onCreate");
        String packageName = getBaseContext().getPackageName();
        Resources resources = getBaseContext().getResources();

        notificationSmallIconResourceId = resources.getIdentifier("notification_small_icon", "drawable", packageName);
        notificationLargeIconResourceId = resources.getIdentifier("notification_large_icon", "drawable", packageName);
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
    public void onReceiveMessageData(Context context, GTTransmitMessage msg){
        Log.i(TAG, "onReceiveMessageData");
        super.onReceiveMessageData(context, msg);
        Map<String, String> dataMap = getMessageData(msg.getPayload());
        GPCPushMessageHandler handler = getGPCPushMessageHandler();
        GlobalApplication.getInstance().onMessageReceived(dataMap, handler.notificationSmallIcon(), handler.notificationLargeIcon());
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
