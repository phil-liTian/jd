package com.jd.mallcoo.custom.contract.base.sm;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-10-14
 */
public class DeleteRewardRecordRequest extends BaseMallIDRequest {
    /**
     *  抽奖ID
     */
    @JsonProperty("LotteryID")
    private long lotteryID ;
    /**
     *  抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐
     */
    @JsonProperty("LotteryType")
    private int lotteryType ;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    private long userId;

    public long getLotteryID() {
        return lotteryID;
    }

    public void setLotteryID(long lotteryID) {
        this.lotteryID = lotteryID;
    }

    public int getLotteryType() {
        return lotteryType;
    }

    public void setLotteryType(int lotteryType) {
        this.lotteryType = lotteryType;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
