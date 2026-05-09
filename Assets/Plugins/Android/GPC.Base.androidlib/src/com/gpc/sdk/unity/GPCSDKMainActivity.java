package com.gpc.sdk.unity;

import android.view.WindowManager;
import android.content.Intent;
import android.os.Bundle;
import android.util.Log;
import com.gpc.wrapper.unity.USDKActivity;

public class GPCSDKMainActivity extends USDKActivity {
    private static final String TAG = "GPCSDKMainActivity";

    @Override
    protected void onResume() {
        super.onResume();
    }

    @Override
    protected void onPause() {
        super.onPause();
    }

    @Override
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
        Log.d(TAG, "GPCSDKMainActivity onActivityResult");
        super.onActivityResult(requestCode, resultCode, data);
        
        // IntegrationTools Start
        // IntegrationTools End
    }
}
