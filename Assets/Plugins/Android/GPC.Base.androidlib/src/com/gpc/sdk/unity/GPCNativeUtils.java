package com.gpc.sdk.unity;

import com.unity3d.player.UnityPlayer;

import android.util.Log;
import android.widget.Toast;
import android.content.Intent;
import android.net.Uri;

public class GPCNativeUtils {
    
	private static final String TAG = "GPCNativeUtils";
    
    private static Toast toast = null;
    
	public static void showToast(final String message) {
		UnityPlayer.currentActivity.
				runOnUiThread(new Runnable() {
					@Override
					public void run() {
						try {
							if (toast == null) {
								toast = Toast.makeText(UnityPlayer.currentActivity, message, Toast.LENGTH_SHORT);
							} else {
								toast.setText(message);
							}
							toast.show();
						} catch (Exception e) {
							Log.e(TAG, "showToast", e);
						}
					}
				});
	}

	public static void openBrowser(String url){
		try {
			Uri uri = Uri.parse(url);
			Intent intent = new Intent(Intent.ACTION_VIEW, uri);
			UnityPlayer.currentActivity.startActivity(intent);
		} catch (Exception ex) {
			ex.printStackTrace();
		}
	}
}