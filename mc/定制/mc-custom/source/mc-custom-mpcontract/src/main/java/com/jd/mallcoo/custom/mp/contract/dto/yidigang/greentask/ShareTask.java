package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

/**
 * 助力分享任务
 */
public class ShareTask extends BaseGreenTask {

    /**
     * 每次助力奖励绿意值
     */
    
    private Integer assistance;

    /**
     * 分享奖励次数上限
     */
    
    private Integer shareLimit;

    /**
     * 助力奖励次数上限
     */
    
    private Integer assistanceLimit;

    @Override
    public String validate() {
        if(getGreenValue()==null||getGreenValue()<=0){
            return "分享赠送的绿意值不能为空";
        }

        if(assistance==null||assistance<=0){
            return "助力赠送的绿意值不能为空";
        }

        if(shareLimit==null||shareLimit<=0){
            return "分享奖励次数上限不能为空";
        }
        if(assistanceLimit==null||assistanceLimit<=0){
            return "助力奖励次数上限不能为空";
        }
        return super.validate();
    }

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

    public static class ShareTaskReward implements IGreenDetail{
        /**
         * 发放类型
         * 1：分享者
         * 2:助力者
         */
        private Integer type;
        /**
         * 关联用户id
         * 譬如：A给B助力，给A发放奖励此处记录B的用户id
         * 给B发放奖励，此处记录A的用户id
         * type字段表示，当前奖励记录的类型
         */
        
        private Long userId;
        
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

        @Override
        public String Description() {
            if(type==1){
                return String.format("分享被%s【%d】助力",userName,userId);
            }
            if(type==2){
                return String.format("助力了%s【%d】的分享",userName,userId);
            }
            return "";
        }
    }
}
