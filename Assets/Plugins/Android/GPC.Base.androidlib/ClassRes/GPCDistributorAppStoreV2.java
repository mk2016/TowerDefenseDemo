package com.gpc.sdk.unity;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.net.Uri;
import android.os.Build;
import android.text.TextUtils;
import android.view.Gravity;
import android.view.View;
import android.widget.TextView;
import androidx.annotation.NonNull;

import com.google.android.play.core.review.ReviewInfo;
import com.google.android.play.core.review.ReviewManager;
import com.google.android.play.core.review.ReviewManagerFactory;

import com.gpc.wrapper.sdk.utils.common.GPCLocalizationHelper;
import com.gpc.wrapper.util.LocalStorage;
import com.gpc.wrapper.util.LogUtils;
import com.gpc.wrapper.sdk.apprating.DistributorAppStore.GPCAppRatingConfirmationListener;
import com.unity3d.player.UnityPlayer;

import java.util.ArrayList;
import java.util.List;

public class GPCDistributorAppStoreV2 {
    
    private static final String TAG = "GPCDistributorAppStoreV2";

    private static final int RATE_MAX_TIME_PRE_YEAR_KEY = 3;
    private static final String RATE_TIME_PRE_YEAR_KEY = "rate_time_pre_year";
    private static final String RATE_CACHE_FILE_NAME = "rate_cache";

    private String gameID;
    private String name;
    private String bundleId;
    private String webURL;
    private LocalStorage localStorage;

    public GPCDistributorAppStoreV2(String name, String gameID, String bundleId, String webURL) {
        localStorage = new LocalStorage(
                UnityPlayer.currentActivity.getApplicationContext(),
                RATE_CACHE_FILE_NAME
        );
        this.name = name;
        this.gameID = gameID;
        this.bundleId = bundleId;
        this.webURL = webURL;
    }

    /**
     * 打开应用商店（不需要确认）
     */
    public void openStore() {
        LogUtils.i(TAG, "openStore v2");
        boolean isMarketInstall = isMarketInstall(bundleId);
        if (isMarketInstall) {
            openStore(getAppPackageName(), bundleId);
        } else {
            openBrowser();
        }
    }

    public boolean canUseInAppRattingDailog() { 
        LogUtils.i(TAG, "canUseInAppRattingDailog v2");
        boolean isMarketInstall = isMarketInstall(bundleId);
        return isMarketInstall && Build.VERSION.SDK_INT >= 21;
    }

    public void openInAppRattingDailog() {
        LogUtils.i(TAG, "openInAppRattingDailog v2");
        int times = localStorage.readInt(RATE_TIME_PRE_YEAR_KEY);
        LogUtils.i(TAG, "openInAppRattingDailog times : " + times);
        if (times >= 3) {
            openStore();
        } else {
            LogUtils.i(TAG, "openInAppRattingDailog open inApp");
            localStorage.writeInt(RATE_TIME_PRE_YEAR_KEY, (++times));
            final ReviewManager manager = ReviewManagerFactory.create(UnityPlayer.currentActivity);
            manager.requestReviewFlow().addOnCompleteListener(task ->{
                LogUtils.i(TAG, "openInAppRattingDailog requestReviewFlow completed : " + task.isSuccessful());
                if (task.isSuccessful()) {
                    ReviewInfo reviewInfo = task.getResult();
                    manager.launchReviewFlow(UnityPlayer.currentActivity, reviewInfo).addOnCompleteListener(task1 ->{

                    });
                }
            });
        }
    }

    /**
     * 打开应用商店（需要确认）
     */
    public void openStoreWithConfirmation(final GPCAppRatingConfirmationListener listener) {
        LogUtils.i(TAG, "openStoreWithConfirmation v2");
        AlertDialog dialog = new AlertDialog.Builder(UnityPlayer.currentActivity)
                .setMessage(String.format(GPCLocalizationHelper.localStringByKey(UnityPlayer.currentActivity, gameID, "goto_market_tip"), name))
                .setNegativeButton(GPCLocalizationHelper.localStringByKey(UnityPlayer.currentActivity, gameID, "rate_later"), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        listener.onCancel();
                    }
                })
                .setPositiveButton(GPCLocalizationHelper.localStringByKey(UnityPlayer.currentActivity, gameID, "rate"), new DialogInterface.OnClickListener() {
                    @Override
                    public void onClick(DialogInterface dialog, int which) {
                        listener.onOK();
                        openStore();
                    }
                }).create();

        dialog.setCancelable(true);
        dialog.show();
        
         TextView messageText = dialog.findViewById(android.R.id.message);
         if (messageText != null){
             if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.JELLY_BEAN_MR1) {
                 LogUtils.i(TAG, "openStoreWithConfirmation —— set center");
                 messageText.setGravity(Gravity.CENTER);
                 messageText.setTextAlignment(View.TEXT_ALIGNMENT_CENTER);
             }
         }else{
             LogUtils.i(TAG, "openStoreWithConfirmation —— messageText is null");
         }
    }

    /**
     * 通过应用包名与商店包名打开商店中的应用页
     * @param appPkgName 应用包名
     * @param marketPkgName 商店包名
     */
    private void openStore(String appPkgName, String marketPkgName) {
        try {
            LogUtils.i(TAG, "openStore : " + appPkgName + " , " + marketPkgName);
            if (TextUtils.isEmpty(appPkgName)) {
                return;
            }
            
            Uri uri = Uri.parse("market://details?id=" + appPkgName);
            Intent intent = new Intent(Intent.ACTION_VIEW, uri);
            if (!TextUtils.isEmpty(marketPkgName)) {
                intent.setPackage(marketPkgName);
            }

            intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
            UnityPlayer.currentActivity.startActivity(intent);

        } catch (Exception e) {
            e.printStackTrace();
            openBrowser();
        }
    }

    /**
     * 获取当前应用的包名
     * @return
     */
    private String getAppPackageName() {
        return UnityPlayer.currentActivity.getPackageName();
    }

    /**
     * 验证当前手机是否有安装指定包名的应用商城
     * @param packageName
     * @return
     */
    private boolean isMarketInstall(String packageName) {
        PackageManager pm = UnityPlayer.currentActivity.getPackageManager();
        List<PackageInfo> packageInfos = pm.getInstalledPackages(0);
        List<String> pkgNames = new ArrayList<>();

        if (packageInfos != null) {
            for (PackageInfo packageInfo :packageInfos) {
                pkgNames.add(packageInfo.packageName);
            }
        }

        return pkgNames.contains(packageName);
    }

    /**
     * 通过浏览器打开应用商城
     */
    private void openBrowser() {
        Intent intent = new Intent();
        intent.setAction("android.intent.action.VIEW");
        Uri contentURL = Uri.parse(webURL);
        intent.setData(contentURL);

        UnityPlayer.currentActivity.startActivity(intent);
    }

//    public interface GPCAppRatingConfirmationListener {
//        void onCancel();
//        void onOK();
//    }
}
