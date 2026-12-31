package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;


/**
 * 写字楼认证任务
 */
public class OfficeSpaceTask extends BaseGreenTask {

    /**
     * 其他时间段内认证赠送的绿意值
     */
    
    private Integer otherGreenValue;
    public OfficeSpaceReward reward;

    public OfficeSpaceReward getReward() {
        return reward;
    }

    public void setReward(OfficeSpaceReward reward) {
        this.reward = reward;
    }

    public Integer getOtherGreenValue() {
        return otherGreenValue;
    }

    public void setOtherGreenValue(Integer otherGreenValue) {
        this.otherGreenValue = otherGreenValue;
    }


    public static class OfficeSpaceReward{
        private Long recipient;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }
    }
}
