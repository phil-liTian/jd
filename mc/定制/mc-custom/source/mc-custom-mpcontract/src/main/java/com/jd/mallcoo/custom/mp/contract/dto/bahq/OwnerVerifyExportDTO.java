package com.jd.mallcoo.custom.mp.contract.dto.bahq;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @Description 业主认证记录导出
 * @Author qianbingshun.1
 * @Date 2025/10/20 15:09
 **/
public class OwnerVerifyExportDTO {

    @ApiModelProperty("商场ID")
    @ExcelAttribute(order = 0, headerName = "商场ID")
    @ExcelProperty(value = "商场ID")
    private Long mallID;

    @ApiModelProperty(value = "业主姓名")
    @ExcelAttribute(order = 1, headerName = "业主姓名")
    @ExcelProperty(value = "业主姓名")
    private String ownerName;

    @ApiModelProperty(value = "身份证号")
    @ExcelAttribute(order = 2, headerName = "身份证号")
    @ExcelProperty(value = "身份证号")
    private String ownerIDNumber;

    @ApiModelProperty(value = "业主手机号")
    @ExcelAttribute(order = 3, headerName = "业主手机号")
    @ExcelProperty(value = "业主手机号")
    private String ownerPhone;

    @ApiModelProperty(value = "小区名称")
    @ExcelAttribute(order = 4, headerName = "小区名称")
    @ExcelProperty(value = "小区名称")
    private String communityName;

    @ApiModelProperty(value = "楼栋名称")
    @ExcelAttribute(order = 5, headerName = "楼栋")
    @ExcelProperty(value = "楼栋")
    private String buildingName;

    @ApiModelProperty(value = "楼层")
    @ExcelAttribute(order = 6, headerName = "楼层")
    @ExcelProperty(value = "楼层")
    private String floor;

    @ApiModelProperty(value = "室号")
    @ExcelAttribute(order = 7, headerName = "商场ID")
    @ExcelProperty(value = "商场ID")
    private String roomNo;

    @ApiModelProperty(value = "认证审核状态")
    @ExcelAttribute(order = 8, headerName = "认证审核状态")
    @ExcelProperty(value = "认证审核状态")
    private String reviewStatusStr;

    @ApiModelProperty(value = "认证审核人ID")
    @ExcelAttribute(order = 9, headerName = "认证审核人ID")
    @ExcelProperty(value = "认证审核人ID")
    private Long reviewerId;

    @ApiModelProperty(value = "认证审核人姓名")
    @ExcelAttribute(order = 10, headerName = "认证审核人姓名")
    @ExcelProperty(value = "认证审核人姓名")
    private String reviewerName;

    @ApiModelProperty(value = "认证审核时间")
    @ExcelAttribute(order = 11, headerName = "认证审核时间")
    @ExcelProperty(value = "认证审核时间")
    private String reviewTime;

    @ApiModelProperty(value = "认证审核备注")
    @ExcelAttribute(order = 12, headerName = "认证审核备注")
    @ExcelProperty(value = "认证审核备注")
    private String reviewDesc;

    @ApiModelProperty(value = "业主系统用户ID")
    @ExcelAttribute(order = 13, headerName = "业主系统用户ID")
    @ExcelProperty(value = "业主系统用户ID")
    private String ownerUid;

    @ApiModelProperty(value = "业主系统用户名")
    @ExcelAttribute(order = 14, headerName = "业主系统用户名")
    @ExcelProperty(value = "业主系统用户名")
    private String ownerUsername;

    @ApiModelProperty(value = "创建时间")
    @ExcelAttribute(order = 15, headerName = "创建时间")
    @ExcelProperty(value = "创建时间")
    private String createTime;

    @ApiModelProperty(value = "更新时间")
    @ExcelAttribute(order = 16, headerName = "更新时间")
    @ExcelProperty(value = "更新时间")
    private String updateTime;

    @ApiModelProperty("删除人ID")
    @ExcelAttribute(order = 17, headerName = "删除人ID")
    @ExcelProperty(value = "删除人ID")
    private String removerId;

    @ApiModelProperty("删除人")
    @ExcelAttribute(order = 18, headerName = "删除人")
    @ExcelProperty(value = "删除人")
    private String remover;

    @ApiModelProperty("业主删除时间")
    @ExcelAttribute(order = 19, headerName = "业主删除时间")
    @ExcelProperty(value = "业主删除时间")
    private String removeTime;

    @ApiModelProperty(value = "附件地址")
    @ExcelAttribute(order = 20, headerName = "附件地址")
    @ExcelProperty(value = "附件地址")
    private String affixUrl;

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

    public String getReviewStatusStr() {
        return reviewStatusStr;
    }

    public void setReviewStatusStr(String reviewStatusStr) {
        this.reviewStatusStr = reviewStatusStr;
    }

    public Long getReviewerId() {
        return reviewerId;
    }

    public void setReviewerId(Long reviewerId) {
        this.reviewerId = reviewerId;
    }

    public String getReviewerName() {
        return reviewerName;
    }

    public void setReviewerName(String reviewerName) {
        this.reviewerName = reviewerName;
    }

    public String getReviewTime() {
        return reviewTime;
    }

    public void setReviewTime(String reviewTime) {
        this.reviewTime = reviewTime;
    }

    public String getReviewDesc() {
        return reviewDesc;
    }

    public void setReviewDesc(String reviewDesc) {
        this.reviewDesc = reviewDesc;
    }

    public String getOwnerUid() {
        return ownerUid;
    }

    public void setOwnerUid(String ownerUid) {
        this.ownerUid = ownerUid;
    }

    public String getOwnerUsername() {
        return ownerUsername;
    }

    public void setOwnerUsername(String ownerUsername) {
        this.ownerUsername = ownerUsername;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }

    public String getRemoverId() {
        return removerId;
    }

    public void setRemoverId(String removerId) {
        this.removerId = removerId;
    }

    public String getRemover() {
        return remover;
    }

    public void setRemover(String remover) {
        this.remover = remover;
    }

    public String getRemoveTime() {
        return removeTime;
    }

    public void setRemoveTime(String removeTime) {
        this.removeTime = removeTime;
    }

    public String getAffixUrl() {
        return affixUrl;
    }

    public void setAffixUrl(String affixUrl) {
        this.affixUrl = affixUrl;
    }

    public String getOwnerPhone() {
        return ownerPhone;
    }

    public void setOwnerPhone(String ownerPhone) {
        this.ownerPhone = ownerPhone;
    }

}
