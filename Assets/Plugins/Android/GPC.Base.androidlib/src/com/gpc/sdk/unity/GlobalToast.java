package com.gpc.sdk.unity;

import android.app.Application;
import android.os.Handler;
import android.os.Looper;
import android.util.Log;
import android.widget.Toast;

import com.gpc.wrapper.sdk.error.GPCException;

public class GlobalToast {
    private static final String TAG = "GlobalToast";

    private static GlobalToast instance;

    private Toast toast;
    private boolean isInited = false;
    private Handler mainHandler = new Handler(Looper.getMainLooper());

    public static synchronized GlobalToast sharedInstance() {
        if (instance == null) {
            instance = new GlobalToast();
        }

        return instance;
    }

    public void init(Application application) {
        toast = Toast.makeText(application, "", Toast.LENGTH_SHORT);
        isInited = true;
    }

    public void show(final String message) {
        if (Looper.getMainLooper() != Looper.myLooper()) {
            mainHandler.post(new Runnable() {
                @Override
                public void run() {
                    showMessage(message);
                }
            });
        } else {
            showMessage(message);
        }
    }

    private void showMessage(final String message) {
        if (isInited) {
            toast.setText(message);
            toast.show();
        } else {
            Log.w(TAG, "Not Initialized");
        }
    }

    public void show(final int resId) {
        if (Looper.getMainLooper() != Looper.myLooper()) {
            mainHandler.post(new Runnable() {
                @Override
                public void run() {
                    showMessage(resId);
                }
            });
        } else {
            showMessage(resId);
        }
    }

    private void showMessage(final int resId) {
        if (isInited) {
            toast.setText(resId);
            toast.show();
        } else {
            Log.w(TAG, "Not Initialized");
        }
    }

    public void show(final GPCException ex) {
        if (Looper.getMainLooper() != Looper.myLooper()) {
            mainHandler.post(new Runnable() {
                @Override
                public void run() {
                    showMessage(ex);
                }
            });
        } else {
            showMessage(ex);
        }
    }

    private void showMessage(final GPCException ex) {
        if (isInited) {
            toast.setText("Error:"+ex.getCode());
            toast.show();
        } else {
            Log.w(TAG, "Not Initialized");
        }
    }
}

