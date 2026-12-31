package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;


import com.jd.mallcoo.custom.contract.base.Activity;

/**
 * 活动报名任务
 */
public class ActivityTask extends BaseGreenTask {
    /**
     * 标准活动信息
     */
    
    private Activity activity;

    /**
     * 跳转url
     */
    
    private String url;
    private ActivityTaskReward reward;

    public ActivityTaskReward getReward() {
        return reward;
    }

    public void setReward(ActivityTaskReward reward) {
        this.reward = reward;
    }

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


        private Long recipient;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }
    }
}
