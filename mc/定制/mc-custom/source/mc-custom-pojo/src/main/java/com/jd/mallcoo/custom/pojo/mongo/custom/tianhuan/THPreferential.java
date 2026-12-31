package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;

/**
 * 优惠
 */
@Document(collection = "THPreferential")
public class THPreferential extends BaseMallIdEntity {
    /**
     * 优惠id
     */
    @Field("PreferentialId")
    private Long preferentialId;

    /**
     * 优惠名称
     */
    @Field("PreferentialName")
    private String preferentialName;
    /**
     * 优惠副标题
     */
    @Field("PreferentialSubTitle")
    private String preferentialSubTitle;

    /**
     *各等级权重
     */
    @Field("CardWeight")
    private HashMap<Integer,Integer> cardWeight;

    /**
     * 优惠图片
     */
    @Field("PreferentialImg")
    private String preferentialImg;
    /**
     * 优惠小图
     */
    @Field("PreferentialSmallImg")
    private String preferentialSmallImg;

    /**
     * 开始时间
     */
    private LocalDateTime startTime;
    /**
     * 结束时间
     */
    private LocalDateTime endTime;
    /**
     * -1：删除
     * 0：冻结
     * 1：正常
     * 2：即将开始
     * -2：已结束
     * @return
     */
    @Field("Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getPreferentialId() {
        return preferentialId;
    }

    public void setPreferentialId(Long preferentialId) {
        this.preferentialId = preferentialId;
    }

    public String getPreferentialName() {
        return preferentialName;
    }

    public void setPreferentialName(String preferentialName) {
        this.preferentialName = preferentialName;
    }

    public String getPreferentialSubTitle() {
        return preferentialSubTitle;
    }

    public void setPreferentialSubTitle(String preferentialSubTitle) {
        this.preferentialSubTitle = preferentialSubTitle;
    }

    public HashMap<Integer, Integer> getCardWeight() {
        return cardWeight;
    }

    public void setCardWeight(HashMap<Integer, Integer> cardWeight) {
        this.cardWeight = cardWeight;
    }

    public String getPreferentialImg() {
        return preferentialImg;
    }

    public void setPreferentialImg(String preferentialImg) {
        this.preferentialImg = preferentialImg;
    }

    public String getPreferentialSmallImg() {
        return preferentialSmallImg;
    }

    public void setPreferentialSmallImg(String preferentialSmallImg) {
        this.preferentialSmallImg = preferentialSmallImg;
    }

    public Integer weight(Integer CardTypeID){
        if(cardWeight.containsKey(CardTypeID)){
            return cardWeight.get(CardTypeID);
        }
        return 0;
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
}
