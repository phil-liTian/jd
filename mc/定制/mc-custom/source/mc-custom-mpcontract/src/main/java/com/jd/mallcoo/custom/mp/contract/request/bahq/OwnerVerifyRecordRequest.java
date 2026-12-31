package com.jd.mallcoo.custom.mp.contract.request.bahq;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @Description 业主认证记录查询条件
 * @Author qianbingshun.1
 * @Date 2025/10/20 11:03
 **/
public class OwnerVerifyRecordRequest extends BasePageRequest {

    @ApiModelProperty(value = "商场ID")
    private Long mallID;

    @ApiModelProperty(value = "业主姓名")
    private String ownerName;

    @ApiModelProperty(value = "小区名称")
    private String communityName;

    @ApiModelProperty(value = "楼栋名称")
    private String buildingName;

    @ApiModelProperty(value = "楼层")
    private String floor;

    @ApiModelProperty(value = "室号")
    private String roomNo;

    @ApiModelProperty(value = "审核状态:0-审核中,1-审核不通过,2-审核通过")
    private Integer reviewStatus;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "记录创建时间-开始")
    private LocalDateTime createTimeStart;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "记录创建时间-结束")
    private LocalDateTime createTimeEnd;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "审核通过时间-开始")
    private LocalDateTime approveTimeStart;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "审核通过时间-结束")
    private LocalDateTime approveTimeEnd;

    @ApiModelProperty(value = "查询类型: 0 or null-全部记录, 1-有效认证的业主")
    private Integer queryType;

    @ApiModelProperty(value = "业主手机号")
    private String ownerPhone;

    @Override
    public Long getMallID() {
        return mallID;
    }

    @Override
    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }

    public String getBuildingName() {
        return buildingName;
    }

    public void setBuildingName(String buildingName) {
        this.buildingName = buildingName;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getRoomNo() {
        return roomNo;
    }

    public void setRoomNo(String roomNo) {
        this.roomNo = roomNo;
    }

    public Integer getReviewStatus() {
        return reviewStatus;
    }

    public void setReviewStatus(Integer reviewStatus) {
        this.reviewStatus = reviewStatus;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public LocalDateTime getApproveTimeStart() {
        return approveTimeStart;
    }

    public void setApproveTimeStart(LocalDateTime approveTimeStart) {
        this.approveTimeStart = approveTimeStart;
    }

    public LocalDateTime getApproveTimeEnd() {
        return approveTimeEnd;
    }

    public void setApproveTimeEnd(LocalDateTime approveTimeEnd) {
        this.approveTimeEnd = approveTimeEnd;
    }

    public Integer getQueryType() {
        return queryType;
    }

    public void setQueryType(Integer queryType) {
        this.queryType = queryType;
    }

    public String getOwnerPhone() {
        return ownerPhone;
    }

    public void setOwnerPhone(String ownerPhone) {
        this.ownerPhone = ownerPhone;
    }

}
