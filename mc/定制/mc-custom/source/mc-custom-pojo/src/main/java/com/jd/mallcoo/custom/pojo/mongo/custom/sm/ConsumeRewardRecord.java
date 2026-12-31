package com.jd.mallcoo.custom.pojo.mongo.custom.sm;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 * 查看账单奖励记录
 */
@Document("SMConsumeRewardRecord")
public class ConsumeRewardRecord extends BaseIDEntity {

    /**
     * 用户ID
     */
    @Field("UserID")
    private long userId;
    /**
     * 发送奖励是否成功
     */
    @Field("SendRewardSuccess")
    private  boolean sendRewardSuccess;
    /**
     * 奖励备注
     */
    @Field("Remarks")
    private  String remarks;

    /**
     *  抽奖ID
     */
    @Field("LotteryID")
    private long lotteryID ;
    /**
     *  抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐
     */
    @Field("LotteryType")
    private int lotteryType ;
    /**
     * 游戏地址
     */
    @Field("LotteryUrl")
    private String lotteryUrl;

    public String getLotteryUrl() {
        return lotteryUrl;
    }

    public void setLotteryUrl(String lotteryUrl) {
        this.lotteryUrl = lotteryUrl;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public boolean isSendRewardSuccess() {
        return sendRewardSuccess;
    }

    public void setSendRewardSuccess(boolean sendRewardSuccess) {
        this.sendRewardSuccess = sendRewardSuccess;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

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
}
