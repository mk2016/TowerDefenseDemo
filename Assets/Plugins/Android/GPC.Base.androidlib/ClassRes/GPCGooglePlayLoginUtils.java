package com.gpc.sdk.unity;

import com.unity3d.player.UnityPlayer;

import android.util.Log;
import android.widget.Toast;
import android.content.Intent;
import android.net.Uri;

public class GPCGooglePlayLoginUtils {
	private static final String TAG = "GPCGooglePlayLoginUtils";

	public static void fetchGoogleTokenLegacy(GoogleAccountTokenListener listener) {
		GetGoogleAccountTokenProxyActivity.fetchTokenLegacy(listener);
	}

	public static void fetchGoogleToken(GoogleAccountTokenListener listener) {
		GetGoogleAccountTokenProxyActivity.fetchToken(listener);
	}

	public interface GoogleAccountTokenListener {
		void onComplete(int activityResultCode, String token);
	}
}