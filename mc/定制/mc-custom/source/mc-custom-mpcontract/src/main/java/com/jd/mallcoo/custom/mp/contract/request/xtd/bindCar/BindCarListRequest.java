package com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 新天地 - 车牌绑定请求对象
 * @author liuxiaoqing45
 * @date 2024-11-19
 */
public class BindCarListRequest extends BasePageRequest {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 会员卡号
     */
    @JsonProperty("UserId")
    private Long userId;
    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
    /**
     * 是否绑定
     */
    @JsonProperty("IsBind")
    private  Boolean hasBind;
    /**
     * 集团Id
     */
    @JsonProperty("QueryMallID")
    private Long queryMallId;
    /**
     * 集团Id
     */
    @JsonProperty("GroupId")
    private Long groupId;
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "绑定开始时间",name ="TimeStart" )
    @JsonProperty(value = "BindTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "绑定结束时间",name ="TimeEnd" )
    @JsonProperty(value = "BindTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeEnd;
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "绑定开始时间",name ="TimeStart" )
    @JsonProperty(value = "UnBindTimeStart")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unBindTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "解绑结束时间",name ="TimeEnd" )
    @JsonProperty(value = "UnBindTimeEnd")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unBindTimeEnd;

    public Long getQueryMallId() {
        return queryMallId;
    }

    public void setQueryMallId(Long queryMallId) {
        this.queryMallId = queryMallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public LocalDateTime getBindTimeStart() {
        return bindTimeStart;
    }

    public void setBindTimeStart(LocalDateTime bindTimeStart) {
        this.bindTimeStart = bindTimeStart;
    }

    public LocalDateTime getBindTimeEnd() {
        return bindTimeEnd;
    }

    public void setBindTimeEnd(LocalDateTime bindTimeEnd) {
        this.bindTimeEnd = bindTimeEnd;
    }

    public LocalDateTime getUnBindTimeStart() {
        return unBindTimeStart;
    }

    public void setUnBindTimeStart(LocalDateTime unBindTimeStart) {
        this.unBindTimeStart = unBindTimeStart;
    }

    public LocalDateTime getUnBindTimeEnd() {
        return unBindTimeEnd;
    }

    public void setUnBindTimeEnd(LocalDateTime unBindTimeEnd) {
        this.unBindTimeEnd = unBindTimeEnd;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Boolean getHasBind() {
        return hasBind;
    }

    public void setHasBind(Boolean hasBind) {
        this.hasBind = hasBind;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }
}