package com.jd.mallcoo.invitelease.service.core.client.game.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 发送用户机会项信息
 * //
 * // 摘要:
 * //     抽奖ID
 * public long LotteryID { get; set; }
 * //
 * // 摘要:
 * //     抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐
 * public int LotteryType { get; set; }
 * //
 * // 摘要:
 * //     赠送机会次数
 * public int Count { get; set; }
 */
public class SendUserChanceItem {
    
    @JsonProperty("LotteryID")
    private long lotteryId;
    
    @JsonProperty("LotteryType")
    private int lotteryType;
    
    @JsonProperty("Count")
    private int count;

    public long getLotteryId() {
        return lotteryId;
    }

    public void setLotteryId(long lotteryId) {
        this.lotteryId = lotteryId;
    }

    public int getLotteryType() {
        return lotteryType;
    }

    public void setLotteryType(int lotteryType) {
        this.lotteryType = lotteryType;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }
}