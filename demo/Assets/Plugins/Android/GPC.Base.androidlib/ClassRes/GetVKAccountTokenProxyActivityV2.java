package com.gpc.sdk.unity;

import android.accounts.AccountManager;
import android.app.ProgressDialog;
import android.content.Intent;
import android.content.res.Resources;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;

import androidx.activity.ComponentActivity;
import androidx.activity.result.ActivityResultCallback;
import androidx.activity.result.ActivityResultLauncher;
import androidx.annotation.NonNull;
import androidx.fragment.app.FragmentActivity;

import com.unity3d.player.UnityPlayer;
import com.vk.id.AccessToken;
import com.vk.id.VKID;
import com.vk.id.VKIDAuthFail;
import com.vk.id.auth.AuthCodeData;
import com.vk.id.auth.VKIDAuthCallback;
import com.vk.id.auth.VKIDAuthParams;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashSet;
import java.util.List;
import java.util.TreeMap;
import java.util.Arrays;
import java.util.Collection;

public class GetVKAccountTokenProxyActivity extends ComponentActivity {
    private static final String TAG = "GetVKAccountTokenV2";
    
    private ProgressDialog progressDialog;
    private static GPCVKLoginUtils.VKAccountTokenListener vkAccountTokenListener;

    public static void fetchToken(GPCVKLoginUtils.VKAccountTokenListener listener) {
        Log.i(TAG, "fetchToken");
        vkAccountTokenListener = listener;
        Intent intent = new Intent();
        intent.setClass(UnityPlayer.currentActivity, GetVKAccountTokenProxyActivity.class);
        UnityPlayer.currentActivity.startActivity(intent);
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        showLoading();
        Log.i(TAG, "onCreate");
        showAccountPicker();
    }

    private void showLoading() {
        progressDialog = new ProgressDialog(this);
        if (!progressDialog.isShowing()) {
            //progressDialog.show();
        }
    }

    private void hideLoading() {
        if (progressDialog.isShowing()) {
           // progressDialog.dismiss();
        }
    }

    private void showAccountPicker() {
        HashSet scopes = new HashSet<>(Arrays.asList( "offline"));
        VKIDAuthParams.Builder builder = new VKIDAuthParams.Builder();
        builder.setScopes(scopes);
        VKID.Companion.getInstance().authorize(this, new VKIDAuthCallback() {

            @Override
            public void onFail(@NonNull VKIDAuthFail vkidAuthFail) {
                if (GetVKAccountTokenProxyActivity.this.vkAccountTokenListener != null) {
                    if (vkidAuthFail instanceof VKIDAuthFail.Canceled) {
                        GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_CANCELED, "");
                        Log.i(TAG, "VKAuthenticationResult.CANCELED");
                    } else {
                        Log.i(TAG, "VKAuthenticationResult.fail");
                        GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_OK, "");
                    }
                }
                GetVKAccountTokenProxyActivity.this.finish();
            }

            @Override
            public void onAuthCode(@NonNull AuthCodeData authCodeData, boolean b) {

            }

            @Override
            public void onAuth(@NonNull AccessToken accessToken) {
                Log.i(TAG, "VKAuthenticationResult.Success");
                if (GetVKAccountTokenProxyActivity.this.vkAccountTokenListener != null) {
                    GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_OK, accessToken.getIdToken());
                }
                GetVKAccountTokenProxyActivity.this.finish();
            }
        }, builder.build());

    }
}
