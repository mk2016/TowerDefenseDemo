package com.gpc.sdk.unity;

import android.app.Activity;
import android.app.AlertDialog;
import android.app.Dialog;
import android.content.Context;
import android.content.DialogInterface;
import android.util.DisplayMetrics;
import android.view.View;
import android.view.WindowManager;

public class DialogTool
{
    public static final int NO_ICON = -1;  //无图标

    public static AlertDialog createMessageDialog(Context context, String message,
                                                  String btnName, DialogInterface.OnClickListener listener) {
        AlertDialog dialog ;
        dialog = new AlertDialog.Builder(context)
                .setMessage(message)
                .setPositiveButton(btnName, listener)
                .setCancelable(true).create();
        return dialog;
    }

    /**
     * 创建消息对话框 AlertDialog
     *
     * @param context  上下文对象
     * @param title    标题
     * @param message  消息内容
     * @param btnName  按钮名称
     * @param listener 按钮事件监听
     * @return AlertDialog
     */
    public static AlertDialog createMessageDialog(Context context, String title, String message,
                                                  String btnName, DialogInterface.OnClickListener listener) {
        AlertDialog dialog;
        dialog = new AlertDialog.Builder(context).setTitle(title)
                .setMessage(message)
                .setPositiveButton(btnName, listener)
                .setCancelable(true).create();
        return dialog;
    }

    /**
     * 创建消息对话框 Dialog
     *
     * @param context 上下文 必填
     * @param iconId 图标，如：R.drawable.icon 或 DialogTool.NO_ICON 必填
     * @param title 标题 必填
     * @param message 显示内容 必填
     * @param btnName 按钮名称 必填
     * @param listener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @return Dialog
     */
    public static Dialog createMessageDialog(Context context, String title, String message,
                                             String btnName, DialogInterface.OnClickListener listener, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        //设置对话框消息
        builder.setMessage(message);
        //设置按钮
        builder.setPositiveButton(btnName, listener);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }

    /**
     * 创建警示（确认、取消）对话框
     *
     * @param context 上下文 必填
     * @param title 标题 必填
     * @param message 显示内容 必填
     * @param positiveBtnName 确定按钮名称 必填
     * @param negativeBtnName 取消按钮名称 必填
     * @param positiveBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param negativeBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @return  Dialog
     */
    public static Dialog createConfirmDialog(Context context, String title, String message,
                                             String positiveBtnName, String negativeBtnName, DialogInterface.OnClickListener positiveBtnListener,
                                             DialogInterface.OnClickListener negativeBtnListener, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        //设置对话框消息
        builder.setMessage(message);
        //设置确定按钮
        builder.setPositiveButton(positiveBtnName, positiveBtnListener);
        //设置取消按钮
        builder.setNegativeButton(negativeBtnName, negativeBtnListener);
        //对方框外点对方框可消失
        builder.setCancelable(true);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }

    public static void showDialogWithFixedWidth(Activity activity, Dialog dialog) {
        dialog.show();
        DisplayMetrics dm = new DisplayMetrics();
        //获取屏幕信息
        activity.getWindowManager().getDefaultDisplay().getMetrics(dm);

        WindowManager.LayoutParams params = dialog.getWindow().getAttributes();
        //固定长度 防止 User ID 被换行
        params.width = 1150;
        dialog.getWindow().setAttributes(params);
    }

    /**
     * 创建单选对话框
     *
     * @param context 上下文 必填
     * @param iconId 图标，如：R.drawable.icon 或 DialogTool.NO_ICON 必填
     * @param title 标题 必填
     * @param itemsString 选择项 必填
     * @param positiveBtnName 确定按钮名称 必填
     * @param negativeBtnName 取消按钮名称 必填
     * @param positiveBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param negativeBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param itemClickListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @return  Dialog
     */
    public static Dialog createSingleChoiceDialog(Context context, String title, String[] itemsString,
                                                  String positiveBtnName, String negativeBtnName, DialogInterface.OnClickListener positiveBtnListener,
                                                  DialogInterface.OnClickListener negativeBtnListener, DialogInterface.OnClickListener itemClickListener, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        //设置单选选项, 参数0: 默认第一个单选按钮被选中
        builder.setSingleChoiceItems(itemsString, 0, itemClickListener);
        //设置确定按钮
        builder.setPositiveButton(positiveBtnName, positiveBtnListener);
        //设置确定按钮
        builder.setNegativeButton(negativeBtnName, negativeBtnListener);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }

    /**
     * 创建复选对话框
     *
     * @param context 上下文 必填
     * @param iconId 图标，如：R.drawable.icon 或 DialogTool.NO_ICON 必填
     * @param title 标题 必填
     * @param itemsString 选择项 必填
     * @param positiveBtnName 确定按钮名称 必填
     * @param negativeBtnName 取消按钮名称 必填
     * @param positiveBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param negativeBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param itemClickListener 监听器，需实现android.content.DialogInterface.OnMultiChoiceClickListener;接口 必填
     * @return  Dialog
     */
    public static Dialog createMultiChoiceDialog(Context context, String title, String[] itemsString,
                                                 String positiveBtnName, String negativeBtnName, DialogInterface.OnClickListener positiveBtnListener,
                                                 DialogInterface.OnClickListener negativeBtnListener, DialogInterface.OnMultiChoiceClickListener itemClickListener, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        //设置选项
        builder.setMultiChoiceItems(itemsString, null, itemClickListener);
        //设置确定按钮
        builder.setPositiveButton(positiveBtnName, positiveBtnListener);
        //设置确定按钮
        builder.setNegativeButton(negativeBtnName, negativeBtnListener);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }

    /**
     * 创建列表对话框
     *
     * @param context 上下文 必填
     * @param iconId 图标，如：R.drawable.icon 或 DialogTool.NO_ICON 必填
     * @param title 标题 必填
     * @param itemsString 列表项 必填
     * @param negativeBtnName 取消按钮名称 必填
     * @param negativeBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @return  Dialog
     */
    public static Dialog createListDialog(Context context, String title, String[] itemsString,
                                          String negativeBtnName, DialogInterface.OnClickListener negativeBtnListener,
                                          DialogInterface.OnClickListener itemClickListener, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        //设置列表选项
        builder.setItems(itemsString, itemClickListener);
        //设置确定按钮
        builder.setNegativeButton(negativeBtnName, negativeBtnListener);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }


    /**
     * 创建自定义（含确认、取消）对话框
     *
     * @param context 上下文 必填
     * @param iconId 图标，如：R.drawable.icon 或 DialogTool.NO_ICON 必填
     * @param title 标题 必填
     * @param positiveBtnName 确定按钮名称 必填
     * @param negativeBtnName 取消按钮名称 必填
     * @param positiveBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param negativeBtnListener 监听器，需实现android.content.DialogInterface.OnClickListener接口 必填
     * @param view 对话框中自定义视图 必填
     * @return  Dialog
     */
    public static Dialog createRandomDialog(Context context, String title, String positiveBtnName,
                                            String negativeBtnName, DialogInterface.OnClickListener positiveBtnListener,
                                            DialogInterface.OnClickListener negativeBtnListener, View view, int iconId)
    {
        Dialog dialog;
        AlertDialog.Builder builder = new AlertDialog.Builder(context);

        if (iconId != NO_ICON)
        {
            //设置对话框图标
            builder.setIcon(iconId);
        }
        //设置对话框标题
        builder.setTitle(title);
        builder.setView(view);
        //设置确定按钮
        builder.setPositiveButton(positiveBtnName, positiveBtnListener);
        //设置确定按钮
        builder.setNegativeButton(negativeBtnName, negativeBtnListener);
        //创建一个消息对话框
        dialog = builder.create();

        return dialog;
    }
}

