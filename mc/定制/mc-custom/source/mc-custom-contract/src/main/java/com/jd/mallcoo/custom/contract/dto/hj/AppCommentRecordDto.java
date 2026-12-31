package com.jd.mallcoo.custom.contract.dto.hj;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
public class AppCommentRecordDto {
    ////region 用户信息
    ///**
    // * 用户ID
    // */
    //@JsonProperty("UserId")
    //private long userId;
    ///**
    // * 会员卡号
    // */
    //@JsonProperty("CardNo")
    //private String cardNo;
    ///**
    // * 手机号
    // */
    //@JsonProperty("Mobile")
    //private String mobile;
    ////endregion
    //region 评论信息
    /**
     * 星极
     */
    @JsonProperty("StarLevel")
    private int starLevel;
    /**
     * 标签ID
     */
    @JsonProperty("LabelId")
    private String labelId;
    /**
     * 标签名称
     */
    @JsonProperty("LabelName")
    private String labelName;
    /**
     * 反馈详情
     */
    @JsonProperty("Content")
    private String content;
    //endregion
    //
    //public long getUserId() {
    //    return userId;
    //}
    //
    //public void setUserId(long userId) {
    //    this.userId = userId;
    //}
    //
    //public String getCardNo() {
    //    return cardNo;
    //}
    //
    //public void setCardNo(String cardNo) {
    //    this.cardNo = cardNo;
    //}
    //
    //public String getMobile() {
    //    return mobile;
    //}
    //
    //public void setMobile(String mobile) {
    //    this.mobile = mobile;
    //}

    public int getStarLevel() {
        return starLevel;
    }

    public void setStarLevel(int starLevel) {
        this.starLevel = starLevel;
    }

    public String getLabelId() {
        return labelId;
    }

    public void setLabelId(String labelId) {
        this.labelId = labelId;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
