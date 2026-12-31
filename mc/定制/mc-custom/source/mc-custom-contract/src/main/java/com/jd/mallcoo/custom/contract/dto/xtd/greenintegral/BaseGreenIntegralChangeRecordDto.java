package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-08-19
 */
public class BaseGreenIntegralChangeRecordDto {
    /**
     *记录ID
     */
    @ApiModelProperty(value = "记录ID",name = "Id")
    @JsonProperty("Id")
    private long id;
    /**
     * 积分类型
     * 1:消费
     */
    @ApiModelProperty(value = "积分类型(1：消费绿心，2：iTiandi积分兑换，3:公益捐赠)",name = "Type")
    @JsonProperty("Type")
    private Integer type;
    /**
     * 积分
     */
    @ApiModelProperty(value = "积分",name = "Integral")
    @JsonProperty("Integral")
    private long integral;
    /**
     * 原因
     */
    @ApiModelProperty(value = "原因",name = "Reason")
    @JsonProperty("Reason")
    private String reason;
    /**
     *变更时间
     */
    @ApiModelProperty(value = "变更时间",name = "CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 积分类型
     * 1:消费
     */
    @ApiModelProperty(value = "积分类型",name = "TypeName")
    @JsonProperty("TypeName")
    private String typeName;
    
    public String getTypeName() {
        return typeName;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
        switch (type)
        {
            case 1:
                this.typeName="消费绿心";
                break;
            case 2:
                this.typeName="iTiandi积分兑换";
                break;
            case 3:
                this.typeName="公益捐赠";
                break;
            case 4:
                this.typeName="任务奖励";
                break;
            case 5:
                this.typeName="礼品兑换";
                break;
            case 6:
                this.typeName="活动扣减";
                break;
            default:
                this.typeName="";
                break;
        }
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
