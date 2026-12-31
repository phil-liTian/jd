package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.base.Activity;
import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 活动报名任务
 */
public class ActivityTask extends BaseGreenTask {
    /**
     * 标准活动信息
     */
    @Field("Activity")
    private Activity activity;

    /**
     * 跳转url
     */
    @Field("Url")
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

    public static class ActivityTaskReward {
        /**
         * 参与的活动信息
         */
        @Field("Activity")
        private Activity activity;

        public Activity getActivity() {
            return activity;
        }

        public void setActivity(Activity activity) {
            this.activity = activity;
        }
    }
}
