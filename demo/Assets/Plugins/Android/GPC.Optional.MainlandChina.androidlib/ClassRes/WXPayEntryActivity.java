// IntegrationTools Start
// IntegrationTools End

import android.content.res.Resources;
import android.util.Log;

public class WXPayEntryActivity extends GPCWXPayEntryActivityStub {
    @Override
    public String appId() {
        String packageName = getBaseContext().getPackageName();
        Resources resources = getBaseContext().getResources();

        int notificationTitle = resources.getIdentifier("wechat_app_id", "string", packageName);
        String wechat_app_id = getApplicationContext().getResources().getString(notificationTitle);
        //Log.i("WXPayEntryActivity", "wechat_app_id:"+wechat_app_id);
        return wechat_app_id;
    }
}
