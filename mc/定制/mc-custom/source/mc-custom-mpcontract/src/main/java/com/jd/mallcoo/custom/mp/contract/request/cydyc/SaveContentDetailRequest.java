package com.jd.mallcoo.custom.mp.contract.request.cydyc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ImageFile;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

public class SaveContentDetailRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /*内容标题*/
    @ApiModelProperty(value = "内容标题")
    private String title;

    /*分类ID*/
    @ApiModelProperty(value = "分类ID")
    @NotNull(message = "分类ID不能为空")
    private Integer configID;

    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        if (configID <= 0){
            return "分类ID不能为空";
        }
        return null;
    }


    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*展示开始时间*/
    @ApiModelProperty(value = "展示开始时间")
    private String startTime;

    /*展示结束时间*/
    @ApiModelProperty(value = "展示结束时间")
    private String endTime;

    /*展示开始时间*/
    @ApiModelProperty(value = "展示开始时间")
    private String startTimeStr;

    /*展示结束时间*/
    @ApiModelProperty(value = "展示结束时间")
    private String endTimeStr;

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

    /*详情图片*/
    @ApiModelProperty(value = "详情图片列表")
    private List<ImageFile> detailImageList;

    public List<ImageFile> getDetailImageList() {
        return detailImageList;
    }

    public void setDetailImageList(List<ImageFile> detailImageList) {
        this.detailImageList = detailImageList;
    }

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

    public String getStartTime() {
        return startTime;
    }

    public void setStartTime(String startTime) {
        this.startTime = startTime;
    }

    public String getEndTime() {
        return endTime;
    }

    public void setEndTime(String endTime) {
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
