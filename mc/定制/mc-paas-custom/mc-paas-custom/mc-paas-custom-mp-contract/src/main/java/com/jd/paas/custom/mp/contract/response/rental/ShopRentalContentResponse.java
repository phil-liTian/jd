package com.jd.paas.custom.mp.contract.response.rental;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import com.jd.paas.custom.mp.contract.response.dto.ImageFileDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ShopRentalContentResponse extends BaseDTO {

//    /*id*/
//    @ApiModelProperty(value = "内容ID")
//    private long id;
//
//    public long getId() {
//        return id;
//    }
//
//    public void setId(long id) {
//        this.id = id;
//    }

    /*内容标题*/
    @ApiModelProperty(value = "内容标题")
    private String title;

    /*分类ID*/
    @ApiModelProperty(value = "分类ID")
    private Integer configID;

    public String getStartTimeStr() {
        return startTimeStr;
    }

    public void setStartTimeStr(String startTimeStr) {
        this.startTimeStr = startTimeStr;
    }

    public String getEndTimeStr() {
        return endTimeStr;
    }

    public void setEndTimeStr(String endTimeStr) {
        this.endTimeStr = endTimeStr;
    }

    /*内容标题*/
    @ApiModelProperty(value = "分类标题")
    private String configName;

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*展示开始时间*/
    @ApiModelProperty(value = "展示开始时间")
    private LocalDateTime startTime;
    @ApiModelProperty(value = "展示开始时间")
    private String startTimeStr;

    /*展示结束时间*/
    @ApiModelProperty(value = "展示结束时间")
    private LocalDateTime endTime;
    @ApiModelProperty(value = "展示结束时间")
    private String endTimeStr;

    /*字段一名称：*/
    @ApiModelProperty(value = "字段一名称")
    private String fieldOneName;

    /*字段一内容：*/
    @ApiModelProperty(value = "字段一内容")
    private String fieldOneContent;

    /*字段二名称：*/
    @ApiModelProperty(value = "字段二名称")
    private String fieldTwoName;

    /*字段二内容：*/
    @ApiModelProperty(value = "字段二内容")
    private String fieldTwoContent;

    /*字段三名称：*/
    @ApiModelProperty(value = "字段三名称")
    private String fieldThreeName;

    /*字段三内容：*/
    @ApiModelProperty(value = "字段三内容")
    private String fieldThreeContent;

    /*详情图片*/
    @ApiModelProperty(value = "详情图片")
    private String detailImage;

    /*列表图片*/
    @ApiModelProperty(value = "列表图片")
    private String listImage;

    /*创建时间*/
    @ApiModelProperty(value = "创建时间")
    private String createTimeStr;

    /*修改时间*/
    @ApiModelProperty(value = "修改时间")
    private String updateTimeStr;

    /*详情图片*/
    @ApiModelProperty(value = "详情图片列表")
    private List<ImageFileDto> detailImageList;

    public List<ImageFileDto> getDetailImageList() {
        return detailImageList;
    }

    public void setDetailImageList(List<ImageFileDto> detailImageList) {
        this.detailImageList = detailImageList;
    }


    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }
//    /*类型描述*/
//    @ApiModelProperty(value = "类型描述")
//    private String updateTimeStr;


    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Integer getConfigID() {
        return configID;
    }

    public void setConfigID(Integer configID) {
        this.configID = configID;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getFieldOneName() {
        return fieldOneName;
    }

    public void setFieldOneName(String fieldOneName) {
        this.fieldOneName = fieldOneName;
    }

    public String getFieldOneContent() {
        return fieldOneContent;
    }

    public void setFieldOneContent(String fieldOneContent) {
        this.fieldOneContent = fieldOneContent;
    }

    public String getFieldTwoName() {
        return fieldTwoName;
    }

    public void setFieldTwoName(String fieldTwoName) {
        this.fieldTwoName = fieldTwoName;
    }

    public String getFieldTwoContent() {
        return fieldTwoContent;
    }

    public void setFieldTwoContent(String fieldTwoContent) {
        this.fieldTwoContent = fieldTwoContent;
    }

    public String getFieldThreeName() {
        return fieldThreeName;
    }

    public void setFieldThreeName(String fieldThreeName) {
        this.fieldThreeName = fieldThreeName;
    }

    public String getFieldThreeContent() {
        return fieldThreeContent;
    }

    public void setFieldThreeContent(String fieldThreeContent) {
        this.fieldThreeContent = fieldThreeContent;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getListImage() {
        return listImage;
    }

    public void setListImage(String listImage) {
        this.listImage = listImage;
    }
}