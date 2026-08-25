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
import androidx.fragment.app.FragmentActivity;

import com.unity3d.player.UnityPlayer;
import com.vk.api.sdk.VK;
import com.vk.api.sdk.auth.VKAuthenticationResult;
import com.vk.api.sdk.auth.VKScope;

import java.util.Arrays;
import java.util.Collection;


public class GetVKAccountTokenProxyActivity extends ComponentActivity {
    private static final String TAG = "GetVKAccountToken";

    private ActivityResultLauncher<Collection<VKScope>> activityResultLauncher;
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
        activityResultLauncher = VK.login(this, new ActivityResultCallback<VKAuthenticationResult>() {
            @Override
            public void onActivityResult(VKAuthenticationResult result) {
                if (result instanceof  VKAuthenticationResult.Success) {
                    Log.i(TAG, "VKAuthenticationResult.Success");
                    GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_OK, ((VKAuthenticationResult.Success) result).getToken().getAccessToken());
                } else {
                    if (((VKAuthenticationResult.Failed) result).getException().isCanceled()) {
                        GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_CANCELED, "");
                        Log.i(TAG, "VKAuthenticationResult.CANCELED");
                    } else {
                        Log.i(TAG, "VKAuthenticationResult.fail");
                        GetVKAccountTokenProxyActivity.this.vkAccountTokenListener.onComplete(RESULT_OK, "");
                    }
                }
                GetVKAccountTokenProxyActivity.this.finish();
            }
        });

        activityResultLauncher.launch(Arrays.asList(new VKScope[]{VKScope.OFFLINE, VKScope.WALL, VKScope.PHOTOS}));
    }
}
