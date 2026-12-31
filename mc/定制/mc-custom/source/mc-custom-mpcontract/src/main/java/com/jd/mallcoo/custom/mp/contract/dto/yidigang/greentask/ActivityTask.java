package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;


import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.Activity;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;

/**
 * 活动报名任务
 */
public class ActivityTask extends BaseGreenTask {
    /**
     * 任务
     */

    private Activity activity;
    private String url;

    public Activity getActivity() {
        return activity;
    }

    public void setActivity(Activity activity) {
        this.activity = activity;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    @Override
    public String validate() {
        if(activity==null){
            return "活动配置错误";
        }
        if(StrUtil.isEmpty(url)){
            return "跳转链接错误";
        }
        if(getGreenValue()==null||getGreenValue()==0) {
            return "奖励绿意值不能为空";
        }
        return super.validate();
    }

    public static class ActivityTaskReward implements IGreenDetail{
        /**
         * 参与的活动信息
         */
        
        private Activity activity;

        public Activity getActivity() {
            return activity;
        }

        public void setActivity(Activity activity) {
            this.activity = activity;
        }

        @Override
        public String Description() {
            return String.format("参与活动%s",activity.getName());
        }
    }
}
