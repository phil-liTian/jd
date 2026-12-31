package com.jd.mallcoo.custom.contract.dto.sm;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
public class ConsumeRewardRecordDto {
    /**
     *  抽奖ID
     */
    @ApiModelProperty(value = "抽奖ID",name = "LotteryID")
    @JsonProperty("LotteryID")
    private long lotteryID ;
    /**
     *  抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐
     */
    @JsonProperty("LotteryType")
    @ApiModelProperty(value = "抽奖类型 1|刮刮乐 2|摇一摇 3|滚滚乐 4|大转盘 5|幸运大转盘 6|盲盒 7|砸金蛋 8|扭蛋机 9|幸运摇一摇 10|幸运刮刮乐",name = "LotteryType")
    private int lotteryType ;
    /**
     * 游戏地址
     */
    @JsonProperty("LotteryUrl")
    @ApiModelProperty(value = "游戏地址",name = "LotteryUrl")
    private String lotteryUrl;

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

    public String getLotteryUrl() {
        return lotteryUrl;
    }

    public void setLotteryUrl(String lotteryUrl) {
        this.lotteryUrl = lotteryUrl;
    }
}
