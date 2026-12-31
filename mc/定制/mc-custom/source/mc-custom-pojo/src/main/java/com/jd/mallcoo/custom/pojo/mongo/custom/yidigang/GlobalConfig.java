package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 全局配置
 */

@Document(collection = "GlobalConfig")
public class GlobalConfig extends BaseMallIdEntity {

    /**
     * 单次最大续租时长
     */
    @Field(value = "DurationMonth")
    private Integer durationMonth;

    /**
     * 可以续租开始日
     */
    @Field(value = "BeginReletDay")
    private Integer beginReletDay;

    /**
     * 可以续租结束日
     */
    @Field(value = "EndReletDay")
    private Integer endReletDay;

    /**
     * 月租车业务头图
     */
    @Field(value = "TopPhoto")
    private String topPhoto;

    /**
     * 租车用户分类管理
     */
    @Field(value = "UserTypeManagerList")
    private List<UserTypeManager> userTypeManagerList;

    /**
     * 每月解绑车牌次数
     */
    @Field(value = "UnbindTime")
    private Integer unbindTime;

    public Integer getUnbindTime() {
        if (unbindTime == null) {
            unbindTime = 0;
        }
        return unbindTime;
    }

    public void setUnbindTime(Integer unbindTime) {
        this.unbindTime = unbindTime;
    }

    public Integer getDurationMonth() {
        return durationMonth;
    }

    public void setDurationMonth(Integer durationMonth) {
        this.durationMonth = durationMonth;
    }

    public Integer getBeginReletDay() {
        return beginReletDay;
    }

    public void setBeginReletDay(Integer beginReletDay) {
        this.beginReletDay = beginReletDay;
    }

    public Integer getEndReletDay() {
        return endReletDay;
    }

    public void setEndReletDay(Integer endReletDay) {
        this.endReletDay = endReletDay;
    }

    public String getTopPhoto() {
        return topPhoto;
    }

    public void setTopPhoto(String topPhoto) {
        this.topPhoto = topPhoto;
    }

    public List<UserTypeManager> getUserTypeManagerList() {
        return userTypeManagerList;
    }

    public void setUserTypeManagerList(List<UserTypeManager> userTypeManagerList) {
        this.userTypeManagerList = userTypeManagerList;
    }

}
