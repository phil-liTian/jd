package com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 小程序评论记录
 * @author liuxiaoqing45
 * @date 2022-07-26
 */
@Document(collection = "HJAppCommentRecord")
public class AppCommentRecord extends BaseIDEntity {
    //region 用户信息
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    //endregion
    //region 评论信息
    /**
     * 星极
     */
    @Field(value = "StarLevel")
    private int  starLevel;
    /**
     * 标签ID
     */
    @Field(value = "LabelId")
    private Integer labelId;
    /**
     * 标签名称
     */
    @Field(value = "LabelName")
    private String labelName;
    /**
     * 反馈详情
     */
    @Field(value = "Content")
    private String content;
    //endregion

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getStarLevel() {
        return starLevel;
    }

    public void setStarLevel(int starLevel) {
        this.starLevel = starLevel;
    }

    public Integer getLabelId() {
        return labelId;
    }

    public void setLabelId(Integer labelId) {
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
