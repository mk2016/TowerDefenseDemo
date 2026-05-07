package com.gpc.sdk.unity;

import com.unity3d.player.UnityPlayer;

import android.util.Log;
import android.widget.Toast;
import android.content.Intent;
import android.net.Uri;

public class GPCVKLoginUtils {
	private static final String TAG = "GPCVKLoginUtils";

    public static void fetchVKToken(VKAccountTokenListener listener) {
        GetVKAccountTokenProxyActivity.fetchToken(listener);
    }
    
    public interface VKAccountTokenListener {
        void onComplete(int activityResultCode, String token);
    }
}