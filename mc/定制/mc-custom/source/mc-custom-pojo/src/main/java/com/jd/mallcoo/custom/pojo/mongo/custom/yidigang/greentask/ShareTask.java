package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 助力分享任务
 */
public class ShareTask extends BaseGreenTask {

    /**
     * 每次助力奖励绿意值
     */
    @Field("Assistance")
    private Integer assistance;

    /**
     * 分享奖励次数上限
     */
    @Field("ShareLimit")
    private Integer shareLimit;

    /**
     * 助力奖励次数上限
     */
    @Field("AssistanceLimit")
    private Integer assistanceLimit;

    public Integer getAssistance() {
        return assistance;
    }

    public void setAssistance(Integer assistance) {
        this.assistance = assistance;
    }

    public Integer getShareLimit() {
        return shareLimit;
    }

    public void setShareLimit(Integer shareLimit) {
        this.shareLimit = shareLimit;
    }

    public Integer getAssistanceLimit() {
        return assistanceLimit;
    }

    public void setAssistanceLimit(Integer assistanceLimit) {
        this.assistanceLimit = assistanceLimit;
    }

    public static class ShareTaskReward{
        /**
         * 发放类型
         * 1：分享者
         * 2:助力者
         */
        @Field("Type")
        private Integer type;
        /**
         * 关联用户id
         * 譬如：A给B助力，给A发放奖励此处记录B的用户id
         * 给B发放奖励，此处记录A的用户id
         * type字段表示，当前奖励记录的类型
         */
        @Field("UserId")
        private Long userId;
        @Field("UserName")
        private String userName;

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public Long getUserId() {
            return userId;
        }

        public void setUserId(Long userId) {
            this.userId = userId;
        }

        public String getUserName() {
            return userName;
        }

        public void setUserName(String userName) {
            this.userName = userName;
        }
    }
}
