package com.jd.mallcoo.custom.pojo.mongo.custom.cydyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户租赁内容表
 */
@Document(collection = "ShopRentalContent")
public class ShopRentalContent extends BaseMallIdEntity {

    /*内容标题*/
    @Field(value = "Title")
    private String title;

    /*分类ID*/
    @Field(value = "ConfigID")
    private Integer configID;

    /*权重*/
    @Field(value = "Rank")
    private Integer rank;

    /*展示开始时间*/
    @Field(value = "StartTime")
    private LocalDateTime startTime;

    /*展示结束时间*/
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /*字段一名称：*/
    @Field(value = "FieldOneName")
    private String fieldOneName;

    /*字段一内容：*/
    @Field(value = "FieldOneContent")
    private String fieldOneContent;

    /*字段二名称：*/
    @Field(value = "FieldTwoName")
    private String fieldTwoName;

    /*字段二内容：*/
    @Field(value = "FieldTwoContent")
    private String fieldTwoContent;

    /*字段三名称：*/
    @Field(value = "FieldThreeName")
    private String fieldThreeName;

    /*字段三内容：*/
    @Field(value = "FieldThreeContent")
    private String fieldThreeContent;

    /*详情图片*/
    @Field(value = "DetailImage")
    private String detailImage;

    /*列表图片*/
    @Field(value = "ListImage")
    private String listImage;


    /*详情图片列表*/
    @Field(value = "DetailImageList")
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

