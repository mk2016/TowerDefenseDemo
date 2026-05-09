package com.gpc.sdk.unity;

import android.accounts.AccountManager;
import android.app.ProgressDialog;
import android.content.Intent;
import android.content.res.Resources;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;

import androidx.fragment.app.FragmentActivity;

import com.google.android.gms.auth.GoogleAuthUtil;
import com.google.android.gms.auth.UserRecoverableAuthException;
import com.google.android.gms.auth.api.signin.GoogleSignIn;
import com.google.android.gms.auth.api.signin.GoogleSignInAccount;
import com.google.android.gms.auth.api.signin.GoogleSignInClient;
import com.google.android.gms.auth.api.signin.GoogleSignInOptions;
import com.google.android.gms.common.AccountPicker;
import com.google.android.gms.common.api.ApiException;
import com.google.android.gms.tasks.Task;
import com.unity3d.player.UnityPlayer;

public class GetGoogleAccountTokenProxyActivity extends FragmentActivity {
    private static final String TAG = "GetGoogleAccountToken";

    private static final String OAUTH2 = "oauth2:";
    private static final String USER_INFO_SCOPE = "https://www.googleapis.com/auth/userinfo.profile";
    private static final String EMAIL_INFO_SCOPE = "https://www.googleapis.com/auth/userinfo.email";
    private static final String SCOPES = OAUTH2 + USER_INFO_SCOPE + " " + EMAIL_INFO_SCOPE;

    private static final int REQ_GET_GOOGLE_ACCOUNT_TOKEN = 55664;
    private static final int REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED_LEGACY = 55665;
    private static final int REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED = 55666;
    private static final int REQUEST_AUTHORIZATION = 55667;
    private static final String IS_USE_LEGACY = "is_use_legacy";

    private boolean isUseLegacy = false;
    private String email;

    private static GPCGooglePlayLoginUtils.GoogleAccountTokenListener sGoogleAccountTokenListener;

    private ProgressDialog progressDialog;
    private GoogleSignInOptions gso;
    private GoogleSignInClient googleSignInClient;


    public static void fetchTokenLegacy(GPCGooglePlayLoginUtils.GoogleAccountTokenListener listener) {
        sGoogleAccountTokenListener = listener;
        Intent intent = new Intent();
        intent.putExtra(IS_USE_LEGACY, true);
        intent.setClass(UnityPlayer.currentActivity, GetGoogleAccountTokenProxyActivity.class);
        UnityPlayer.currentActivity.startActivityForResult(intent, REQ_GET_GOOGLE_ACCOUNT_TOKEN);
    }

    public static void fetchToken(GPCGooglePlayLoginUtils.GoogleAccountTokenListener listener) {
        Log.i(TAG, "fetchToken");
        sGoogleAccountTokenListener = listener;
        Intent intent = new Intent();
        intent.putExtra(IS_USE_LEGACY, false);
        intent.setClass(UnityPlayer.currentActivity, GetGoogleAccountTokenProxyActivity.class);
        UnityPlayer.currentActivity.startActivityForResult(intent, REQ_GET_GOOGLE_ACCOUNT_TOKEN);
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Log.i(TAG, "onCreate");
        showLoading();

        isUseLegacy = getIntent().getBooleanExtra(IS_USE_LEGACY, false);

        if (!isUseLegacy) {
            showAccountPicker();
        } else {
            showAccountPickerLegacy();
        }
    }

    private void showLoading() {
        progressDialog = new ProgressDialog(this);
        if (!progressDialog.isShowing()) {
            progressDialog.show();
        }
    }

    private void hideLoading() {
        if (progressDialog.isShowing()) {
            progressDialog.dismiss();
        }
    }

    private void showAccountPicker() {
        String packageName = getBaseContext().getPackageName();
        Resources resources = getBaseContext().getResources();

        int googleWebClientId = resources.getIdentifier("google_web_client_id", "string", packageName);
        if (googleWebClientId == 0) {
            Log.e(TAG, "app name resource id no found!");
            return;
        }
        
        String googleToken = getApplicationContext().getResources().getString(googleWebClientId);

        gso = new GoogleSignInOptions.Builder(GoogleSignInOptions.DEFAULT_SIGN_IN)
                // client_id 记得要填对，不懂可以联系技术部 SDK 开发人员（以下的client_id仅仅是 GPCSDKDemo 的，游戏研发不能使用）。
                .requestIdToken(googleToken)
                .requestEmail()
                .build();

        googleSignInClient = GoogleSignIn.getClient(this, gso);
        Intent signInIntent = googleSignInClient.getSignInIntent();
        startActivityForResult(signInIntent, REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED);
    }

    private void showAccountPickerLegacy() {
        Intent intent = AccountPicker.newChooseAccountIntent(null, null, new String[]{"com.google"},
                false, null, null, null, null);
        startActivityForResult(intent, REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED_LEGACY);
    }

    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.e(TAG, "onActivityResult====" + requestCode + "=====" + resultCode);
        hideLoading();

        parseResult(requestCode, resultCode, data);
    }

    private void onComplete(int activityResultCode, String token) {
        if (sGoogleAccountTokenListener != null) {
            sGoogleAccountTokenListener.onComplete(activityResultCode, token);
        }

        finish();
    }

    private void parseResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "resultCode=" + resultCode);
        if (requestCode == REQUEST_AUTHORIZATION && resultCode == RESULT_OK) {
            getGoogleAccountTokenLegacy();
        } else if (requestCode == REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED_LEGACY && resultCode == RESULT_OK) {
            email = data.getStringExtra(AccountManager.KEY_ACCOUNT_NAME);
            getGoogleAccountTokenLegacy();
        } else if (requestCode == REQ_SELECT_GOOGLE_ACCOUNT_REQUIRED) {
            getGoogleAccountToken(data);
        } else {
            onComplete(resultCode, "");
        }
    }

    private void getGoogleAccountToken(Intent data) {
        try {
            Task<GoogleSignInAccount> task = GoogleSignIn.getSignedInAccountFromIntent(data);
            GoogleSignInAccount account = task.getResult(ApiException.class);
            // 获取idToken，获取后请调用登陆接口，调用登陆接口前，请设置好这个token的类型。
            String idToken = account.getIdToken();
            Log.d(TAG, "idToken=" + idToken);
            googleSignInClient.signOut();

            if (!TextUtils.isEmpty(idToken)) {
                onComplete(RESULT_OK, idToken);
                return;
            }
        } catch (ApiException e) {
            // The ApiException status code indicates the detailed failure reason.
            // Please refer to the GoogleSignInStatusCodes class reference for more information.
            Log.e(TAG, "", e);
            Log.w(TAG, "signInResult:failed code=" + e.getStatusCode());
            if (e.getStatusCode() == 12501) {
                onComplete(RESULT_CANCELED, "");
                return;
            }
            
            if (e.getStatusCode() == 12502) {
                return;
            }
        }

        onComplete(RESULT_OK, "");
    }

    private void getGoogleAccountTokenLegacy() {
        new Thread(new Runnable() {
            @Override
            public void run() {
                // Bind to the selected account
                Log.e(TAG, "getGooleAccountTokenLegacy(email):" + email);
                String token = null;
                try {
                    token = GoogleAuthUtil.getToken(GetGoogleAccountTokenProxyActivity.this, email, SCOPES);
                    Log.i(TAG, "get google play account token: " + token);
                    GoogleAuthUtil.invalidateToken(GetGoogleAccountTokenProxyActivity.this, token);
                    if (!TextUtils.isEmpty(token)) {
                        onComplete(RESULT_OK, token);
                        return;
                    }
                } catch (UserRecoverableAuthException ex) {
                    // Need to open authority activity for the first time
                    GetGoogleAccountTokenProxyActivity.this.startActivityForResult(ex.getIntent(), REQUEST_AUTHORIZATION);
                    return;
                } catch (Exception ex) {
                    ex.printStackTrace();
                }

                onComplete(RESULT_OK, "");
            }
        }).start();
    }
}
