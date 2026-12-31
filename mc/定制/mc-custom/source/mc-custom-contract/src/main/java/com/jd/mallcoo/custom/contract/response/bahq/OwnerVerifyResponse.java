package com.jd.mallcoo.custom.contract.response.bahq;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Description 业主认证请求参数
 * @Author qianbingshun.1
 * @Date 2025/10/17 16:40
 **/
public class OwnerVerifyResponse {

    @ApiModelProperty("认证记录ID")
    private Long id;

    @ApiModelProperty("商场ID")
    private Long mallID;

    @ApiModelProperty(value = "业主姓名")
    private String ownerName;

    @ApiModelProperty(value = "身份证号")
    private String ownerIDNumber;

    @ApiModelProperty(value = "小区名称")
    private String communityName;

    @ApiModelProperty(value = "小区编码")
    private String communityCode;

    @ApiModelProperty(value = "楼栋名称")
    private String buildingName;

    @ApiModelProperty(value = "楼栋编码")
    private String buildingCode;

    @ApiModelProperty(value = "楼层")
    private String floor;

    @ApiModelProperty(value = "室号")
    private String roomNo;

    @ApiModelProperty(value = "附件地址")
    private List<String> affixes;

    @ApiModelProperty(value = "认证审核状态")
    private Integer reviewStatus;

    @ApiModelProperty(value = "认证审核状态")
    private String reviewStatusStr;

    @ApiModelProperty(value = "认证审核人姓名")
    private String reviewerName;

    @ApiModelProperty(value = "认证审核时间")
    private LocalDateTime reviewTime;

    @ApiModelProperty(value = "认证审核备注")
    private String reviewDesc;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getOwnerName() {
        return ownerName;
    }

    public void setOwnerName(String ownerName) {
        this.ownerName = ownerName;
    }

    public String getOwnerIDNumber() {
        return ownerIDNumber;
    }

    public void setOwnerIDNumber(String ownerIDNumber) {
        this.ownerIDNumber = ownerIDNumber;
    }

    public String getCommunityName() {
        return communityName;
    }

    public void setCommunityName(String communityName) {
        this.communityName = communityName;
    }

    public String getCommunityCode() {
        return communityCode;
    }

    public void setCommunityCode(String communityCode) {
        this.communityCode = communityCode;
    }

    public String getBuildingName() {
        return buildingName;
    }

    public void setBuildingName(String buildingName) {
        this.buildingName = buildingName;
    }

    public String getBuildingCode() {
        return buildingCode;
    }

    public void setBuildingCode(String buildingCode) {
        this.buildingCode = buildingCode;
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

    public List<String> getAffixes() {
        return affixes;
    }

    public void setAffixes(List<String> affixes) {
        this.affixes = affixes;
    }

    public Integer getReviewStatus() {
        return reviewStatus;
    }

    public void setReviewStatus(Integer reviewStatus) {
        this.reviewStatus = reviewStatus;
    }

    public String getReviewStatusStr() {
        return reviewStatusStr;
    }

    public void setReviewStatusStr(String reviewStatusStr) {
        this.reviewStatusStr = reviewStatusStr;
    }

    public String getReviewerName() {
        return reviewerName;
    }

    public void setReviewerName(String reviewerName) {
        this.reviewerName = reviewerName;
    }

    public LocalDateTime getReviewTime() {
        return reviewTime;
    }

    public void setReviewTime(LocalDateTime reviewTime) {
        this.reviewTime = reviewTime;
    }

    public String getReviewDesc() {
        return reviewDesc;
    }

    public void setReviewDesc(String reviewDesc) {
        this.reviewDesc = reviewDesc;
    }
}
