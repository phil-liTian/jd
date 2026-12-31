package com.jd.mallcoo.custom.mp.contract.response.yidigang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.UserTypeManager;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import java.math.BigDecimal;
import java.util.List;

public class QryConfigRes extends BaseDto {

    /**
     * 单次最大续租时长
     */
    private Integer durationMonth;

    /**
     * 可以续租开始日
     */
    private Integer beginReletDay;

    /**
     * 可以续租结束日
     */
    private Integer endReletDay;

    /**
     * 月租车业务头图
     */
    private String topPhoto;
    private Integer unbindTime;

    /**
     * 租车用户分类管理
     */
    @ApiModelProperty(value = "租车用户分类管理")
    private List<UserTypeManager> userTypeManagerList;

    private UserTypeManager userTypeManagerOne;

    private UserTypeManager userTypeManagerTwo;

    private UserTypeManager userTypeManagerThree;

    public Integer getUnbindTime() {
        return unbindTime;
    }

    public void setUnbindTime(Integer unbindTime) {
        this.unbindTime = unbindTime;
    }

    public UserTypeManager getUserTypeManagerOne() {
        return userTypeManagerOne;
    }

    public void setUserTypeManagerOne(UserTypeManager userTypeManagerOne) {
        this.userTypeManagerOne = userTypeManagerOne;
    }

    public UserTypeManager getUserTypeManagerTwo() {
        return userTypeManagerTwo;
    }

    public void setUserTypeManagerTwo(UserTypeManager userTypeManagerTwo) {
        this.userTypeManagerTwo = userTypeManagerTwo;
    }

    public UserTypeManager getUserTypeManagerThree() {
        return userTypeManagerThree;
    }

    public void setUserTypeManagerThree(UserTypeManager userTypeManagerThree) {
        this.userTypeManagerThree = userTypeManagerThree;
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
