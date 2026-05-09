package com.gpc.sdk.unity;

import android.accounts.AccountManager;
import android.app.ProgressDialog;
import android.content.Intent;
import android.content.res.Resources;
import android.os.Bundle;
import android.text.TextUtils;
import android.util.Log;
import android.os.CancellationSignal;
import androidx.fragment.app.FragmentActivity;
import androidx.credentials.Credential;
import androidx.credentials.CredentialManager;
import androidx.credentials.CredentialManagerCallback;
import androidx.credentials.GetCredentialRequest;
import androidx.credentials.GetCredentialResponse;
import androidx.credentials.exceptions.GetCredentialCancellationException;
import androidx.credentials.exceptions.GetCredentialException;
import com.google.android.libraries.identity.googleid.GetSignInWithGoogleOption;
import com.google.android.libraries.identity.googleid.GoogleIdTokenCredential;

import com.google.android.gms.common.AccountPicker;
import com.google.android.gms.common.api.ApiException;
import com.google.android.gms.tasks.Task;
import com.unity3d.player.UnityPlayer;
import java.util.concurrent.BlockingQueue;
import java.util.concurrent.Executor;
import java.util.concurrent.LinkedBlockingQueue;
import java.util.concurrent.ThreadFactory;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.atomic.AtomicInteger;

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


    public static void fetchTokenLegacy(GPCGooglePlayLoginUtils.GoogleAccountTokenListener listener) {
        sGoogleAccountTokenListener = listener;
        Intent intent = new Intent();
        intent.putExtra(IS_USE_LEGACY, true);
        intent.setClass(UnityPlayer.currentActivity, GetGoogleAccountTokenProxyActivity.class);
        UnityPlayer.currentActivity.startActivityForResult(intent, REQ_GET_GOOGLE_ACCOUNT_TOKEN);
    }

    public static void fetchToken(GPCGooglePlayLoginUtils.GoogleAccountTokenListener listener) {
        Log.i(TAG, "fetchToken - v2");
        sGoogleAccountTokenListener = listener;
        
        Intent intent = new Intent();
        intent.putExtra(IS_USE_LEGACY, false);
        intent.setClass(UnityPlayer.currentActivity, GetGoogleAccountTokenProxyActivity.class);
        UnityPlayer.currentActivity.startActivityForResult(intent, REQ_GET_GOOGLE_ACCOUNT_TOKEN);
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Log.i(TAG, "onCreate v2");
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
            
        GetSignInWithGoogleOption option = new GetSignInWithGoogleOption.Builder(googleToken)
                        .build();
        GetCredentialRequest request = new GetCredentialRequest.Builder().addCredentialOption(option).build();
        CancellationSignal cancellationSignal = new CancellationSignal();
        cancellationSignal.setOnCancelListener(new CancellationSignal.OnCancelListener() {
            @Override
            public void onCancel() {
                GlobalToast.sharedInstance().show("Google login canceled");
                onComplete(RESULT_CANCELED, "");
            }
        });
        CredentialManager credentialManager = CredentialManager.create(this);
        credentialManager.getCredentialAsync(this, request, cancellationSignal, GetGoogleAccountTokenProxyActivity.instanceExecutor(), new CredentialManagerCallback<GetCredentialResponse, GetCredentialException>() {
            @Override
            public void onResult(GetCredentialResponse getCredentialResponse) {
                runOnUiThread(() -> {
                    Credential credential = getCredentialResponse.getCredential();
                    if (GoogleIdTokenCredential.TYPE_GOOGLE_ID_TOKEN_CREDENTIAL.equals(credential.getType())) {
                        try {
                            GoogleIdTokenCredential googleIdTokenCredential = GoogleIdTokenCredential
                                    .createFrom(credential.getData());
                            String token = googleIdTokenCredential.getIdToken();
                            Log.d(TAG, "GoogleIdToken: " + token);
                            onComplete(RESULT_OK, token);
                        } catch (Exception e) {
                            GlobalToast.sharedInstance().show("Google login failed: " + e.getMessage());
                            onComplete(RESULT_OK, "");
                        }
                    }
                });
            }

            @Override
            public void onError(GetCredentialException e) {
                if (e instanceof GetCredentialCancellationException) {  
                    GlobalToast.sharedInstance().show("Google login canceled");
                    onComplete(RESULT_CANCELED, "");
                } else {
                    GlobalToast.sharedInstance().show("Google login failed: " + e.getMessage());
                    onComplete(RESULT_OK, "");
                }
            }
        });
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
       
        onComplete(RESULT_OK, "");
    }

    private void getGoogleAccountTokenLegacy() {
        new Thread(new Runnable() {
            @Override
            public void run() {
                // Bind to the selected account
                Log.e(TAG, "getGooleAccountTokenLegacy(email):" + email);
              

                onComplete(RESULT_OK, "");
            }
        }).start();
    }
    
    
    private static final int CPU_COUNT = Runtime.getRuntime().availableProcessors();
    private static final int CORE_POOL_SIZE = CPU_COUNT + 1;
    private static final int MAXIMUM_POOL_SIZE = CPU_COUNT * 2 + 1;
    private static final int KEEP_ALIVE = 1;
    private static final BlockingQueue<Runnable> sPoolWorkQueue = new LinkedBlockingQueue<Runnable>(128);
    private static final ThreadFactory sThreadFactory = new ThreadFactory() {
        private final AtomicInteger mCount = new AtomicInteger(1);

        public Thread newThread(Runnable r) {
            return new Thread(r, "Demo Work Thread #" + mCount.getAndIncrement());
        }
    };

    private static final Executor THREAD_POOL_EXECUTOR
            = new ThreadPoolExecutor(CORE_POOL_SIZE, MAXIMUM_POOL_SIZE, KEEP_ALIVE,
            TimeUnit.SECONDS, sPoolWorkQueue, sThreadFactory);

    public static Executor instanceExecutor() {
        return THREAD_POOL_EXECUTOR;
    }

    public static void execute(Runnable runnable) {
        GetGoogleAccountTokenProxyActivity.instanceExecutor().execute(runnable);
    }

}
