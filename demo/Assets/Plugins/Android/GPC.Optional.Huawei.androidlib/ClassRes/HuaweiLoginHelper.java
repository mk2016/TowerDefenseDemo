package com.gpc.sdk.unity;

import android.app.Activity;
import android.content.Intent;
import android.util.Log;

import com.huawei.hmf.tasks.OnCanceledListener;
import com.huawei.hmf.tasks.OnFailureListener;
import com.huawei.hmf.tasks.OnSuccessListener;
import com.huawei.hmf.tasks.Task;
import com.huawei.hms.common.ApiException;
import com.huawei.hms.jos.JosApps;
import com.huawei.hms.jos.JosAppsClient;
import com.huawei.hms.jos.games.Games;
import com.huawei.hms.jos.games.PlayersClient;
import com.huawei.hms.jos.games.player.Player;
import com.huawei.hms.support.account.AccountAuthManager;
import com.huawei.hms.support.account.request.AccountAuthParams;
import com.huawei.hms.support.account.request.AccountAuthParamsHelper;
import com.huawei.hms.support.account.result.AuthAccount;
import com.huawei.hms.support.account.service.AccountAuthService;

import com.unity3d.player.UnityPlayer;

public class HuaweiLoginHelper {
    private static final String TAG = "HuaweiLoginHelper";
    public static int SIGN_CODE = 0x5b40;
    public static int CANCELED = -1;
    public static int FAILED = -2;


    private static void init(Activity activity) {
        JosAppsClient appsClient = JosApps.getJosAppsClient(activity);
        appsClient.init();
        Log.i(TAG, "init success");
    }

    public static void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "HuaweiLoginHelper onActivityResult requestCode:"+requestCode);
        if (requestCode == SIGN_CODE) {
            Task<AuthAccount> authAccountTask  = AccountAuthManager.parseAuthResultFromIntent(data);
            if (authAccountTask.isSuccessful()) {
                Log.d(TAG, "HuaweiLoginHelper success");
                AuthAccount authAccount = authAccountTask.getResult();
                Log.d(TAG, "IdToken:" + authAccount.getIdToken());
                getHuaweiGamePlayer(sListener, sActivity);
            } else {
                Log.d(TAG, "HuaweiLoginHelper unsuccess");
                Exception exception = authAccountTask.getException();
                if (null != exception) {
                    exception.printStackTrace();

                    Log.d(TAG, "HuaweiLoginHelper onActivityResult:" + exception.getMessage());
                    if (exception.getMessage() != null && (exception.getMessage().contains("2012") || exception.getMessage().contains("8"))) {
                        sListener.onFailed(CANCELED);
                        return;
                    }
                    sListener.onFailed(FAILED);

                } else {
                    Log.d(TAG, "HuaweiLoginHelper onFailed");
                    sListener.onFailed(FAILED);
                }
            }
        }
    }

    private static OnHuaweiLoginListener sListener;
    private static Activity sActivity;
    public static void huaweiLogin(final OnHuaweiLoginListener listener) {
        Log.d(TAG, "huaweiLogin ---");
        sListener = listener;
        sActivity = UnityPlayer.currentActivity;
        init(sActivity);
        AccountAuthParams authParams = new AccountAuthParamsHelper(AccountAuthParams.DEFAULT_AUTH_REQUEST_PARAM_GAME).setEmail().setIdToken().createParams();
        Task<AuthAccount> authAccountTask = AccountAuthManager.getService(sActivity, authParams).silentSignIn();
        authAccountTask.addOnSuccessListener(
            new OnSuccessListener<AuthAccount>() {
                @Override
                public void onSuccess(AuthAccount authAccount) {
                    Log.d(TAG, "signIn success");
                    Log.d(TAG, "display:" + authAccount.getDisplayName());
                    Log.d(TAG, "IdToken:" + authAccount.getIdToken());
                    getHuaweiGamePlayer(listener, sActivity);   // Obtain player information.
                }
            })
                .addOnCanceledListener(new OnCanceledListener() {
                    @Override
                    public void onCanceled() {
                        Log.d(TAG, "signIn Canceled:");
                    }
                })
                .addOnFailureListener(
                    new OnFailureListener() {
                        @Override
                        public void onFailure(Exception e) {
                            if (e instanceof ApiException) {
                                ApiException apiException = (ApiException) e;
                                Log.d(TAG, "signIn failed:" + apiException.getStatusCode());
                                Log.d(TAG, "start getSignInIntent");
                                AccountAuthParams authParams = new AccountAuthParamsHelper(AccountAuthParams.DEFAULT_AUTH_REQUEST_PARAM)
                                        .setAccessToken()
                                        .createParams();
                                AccountAuthService accountAuthService = AccountAuthManager.getService(sActivity, authParams);
                                sActivity.startActivityForResult(accountAuthService.getSignInIntent(), SIGN_CODE);
                            } else {
                                e.printStackTrace();
                                listener.onFailed(FAILED);
                            }
                        }
                    });
    }

    protected static void getHuaweiGamePlayer(final OnHuaweiLoginListener listener, Activity activity) {
         Log.d(TAG, "getHuaweiGamePlayer");

        // Call the getPlayersClient method for initialization.
        PlayersClient client = Games.getPlayersClient(activity);
        // Obtain player information.
        //参数为 true 表示返回 playerId 与 openId，false 或者不传只返回 openId
        Task<Player> task = client.getGamePlayer(true);
        task.addOnSuccessListener(new OnSuccessListener<Player>() {
            @Override
            public void onSuccess(Player player) {
                String accessToken = player.getAccessToken();
                String displayName = player.getDisplayName();
                String unionId = player.getUnionId();
                String openId = player.getOpenId();
                String playerId = player.getPlayerId();
                String playerLevel = player.getLevel() + "";
                String ts = player.getSignTs();
                String gameAuthSign = player.getPlayerSign();
                // The player information is successfully obtained. Your game is started after accessToken is verified.
                Log.d(TAG, "getHuaweiGamePlayer onSuccess");

                listener.onSuccess(openId, accessToken, displayName, gameAuthSign, ts, playerLevel, playerId, unionId);

            }
        }).addOnFailureListener(new OnFailureListener() {
            @Override
            public void onFailure(Exception e) {
                Log.d(TAG, "getHuaweiGamePlayer onFailure");
                e.printStackTrace();
                listener.onFailed(FAILED);
            }
        });
    }

    public interface OnHuaweiLoginListener {
        void onSuccess(String openId, String accessToken, String displayName, String gameAuthSign, String ts, String playerLevel, String playerId, String unionId);

        void onFailed(int errorCode);
    }

}
