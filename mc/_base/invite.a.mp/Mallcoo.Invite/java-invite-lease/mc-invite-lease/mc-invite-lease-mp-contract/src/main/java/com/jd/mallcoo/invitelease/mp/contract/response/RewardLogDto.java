package com.jd.mallcoo.invitelease.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.mp.contract.base.BaseDTO;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 奖励日志DTO
 * @author mallcoo
 */
@Schema(description = "奖励日志DTO")
public class RewardLogDto extends BaseDTO {

    @Schema(description = "奖励类型")
    @JsonProperty("RewardType")
    private Integer rewardType;

    @Schema(description = "奖励名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "奖励数量")
    @JsonProperty("Count")
    private Integer count;

    @Schema(description = "是否成功")
    @JsonProperty("IsSuccess")
    private boolean isSuccess;

    @Schema(description = "错误消息")
    @JsonProperty("ErrorMsg")
    private String errorMsg;

    public Integer getRewardType() {
        return rewardType;
    }

    public void setRewardType(Integer rewardType) {
        this.rewardType = rewardType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public boolean isSuccess() {
        return isSuccess;
    }

    public void setSuccess(boolean success) {
        isSuccess = success;
    }

    public String getErrorMsg() {
        return errorMsg;
    }

    public void setErrorMsg(String errorMsg) {
        this.errorMsg = errorMsg;
    }
}