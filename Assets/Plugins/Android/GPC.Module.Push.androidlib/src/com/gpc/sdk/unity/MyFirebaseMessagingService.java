/**
 * Copyright 2016 Google Inc. All Rights Reserved.
 * <p>
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 * <p>
 * http://www.apache.org/licenses/LICENSE-2.0
 * <p>
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

package com.gpc.sdk.unity;

import android.content.Context;
import android.content.res.Resources;
import android.util.Log;
import android.app.Application;

import com.google.firebase.messaging.RemoteMessage;
import com.gpc.wrapper.sdk.push.GPCFCMMessagingService;
import com.gpc.wrapper.sdk.push.GPCPushMessageHandler;
import com.gpc.wrapper.sdk.bridge.GPCBridgeNotificationManager;

import java.util.Map;
import java.util.HashMap;
import java.util.Random;

public class MyFirebaseMessagingService extends GPCFCMMessagingService {

    private static final String TAG = "MyFirebaseMsgService";
    public static final String ACTION_TSH_NOTIFICATION = "ACTION_TSH_NOTIFICATION";
    // 为 QA 提供测试使用，请研发删除。
    public static boolean pushInGameForQa = false;

    private int notificationSmallIconResourceId;
    private int notificationLargeIconResourceId;
    private int notificationTitleResourceId;
    private int defaultLargeIconResourceId;

    public MyFirebaseMessagingService() {
          Log.i(TAG, "MyFirebaseMessagingService");
    }
    
    @Override
    public void onCreate() {
//        super.onCreate();
        Log.i(TAG, "MyFirebaseMessagingService onCreate");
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
    public void onNewToken(String refreshedToken) {
        Log.i(TAG, "onNewToken: " + refreshedToken);
        super.onNewToken(refreshedToken);
        GlobalApplication.getInstance().FCMOnNewToken(refreshedToken);
    }

    @Override
    public void onMessageReceived(RemoteMessage remoteMessage) {
        Log.i(TAG, "onMessageReceived");

        notificationLargeIconResourceId = defaultLargeIconResourceId;
        
        try {
            Map<String, String> pushData = remoteMessage.getData();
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

        super.onMessageReceived(remoteMessage);
        GPCPushMessageHandler handler = getGPCPushMessageHandler();
        GlobalApplication.getInstance().onMessageReceived(remoteMessage.getData(), handler.notificationSmallIcon(), handler.notificationLargeIcon());

//        Map<String, String> param = new HashMap();
//        param.put("smallIcon", handler.notificationSmallIcon() + "");
//        param.put("largeIcon", handler.notificationLargeIcon() + "");
//
//        Log.i(TAG, "handler.notificationSmallIcon() : " + handler.notificationSmallIcon());
//        Log.i(TAG, "handler.notificationLargeIcon() : " + handler.notificationLargeIcon());
//        Log.i(TAG, "remoteMessage.getData() : " + remoteMessage.getData());

//        GPCBridgeNotificationManager.sharedInstance().postNotification("GPCBridgeNotifyDidReceiveRemoteNotification", param, remoteMessage.getData());
    }

    @Override
    public GPCPushMessageHandler getGPCPushMessageHandler() {
        return new GPCPushMessageHandler(getApplicationContext()) {

            private int randomIntValue() {
                Random rand = new Random();
                int ret = rand.nextInt(50000);
                Log.i(TAG, "randomIntValue:" + ret);
                return ret;
            }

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
            
            /**
             * <p> 
             * <b>Note: 如果不在游戏内通知，请一定返回false。</b>
             * </p>
             */
            @Override
            protected boolean areNotificationsEnabledInGame(){
                return pushInGameForQa;
            }

            /**
             * <p>
             * <b>Note:如果不自定义处理消息显示，请一定返回false。</b>
             * </p>
             */
            @Override
            protected boolean generateNotification(Context context, String message, String messageId, String messageState, Class<?> forActivity) {
                return super.generateNotification(context, message, messageId, messageState, forActivity);
            }
        };
    }
}
