package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 *Style Ⅱ 街区=》邀新有礼
 * @author liuxiaoqing45
 * @date 2022-11-10
 */
@Document(collection = "XTDInviteNewActivity")
public class InviteNewActivity extends BaseMallIdEntity {
    /**
     * 活动编号
     */
    @Field(value = "ActivityNo")
    private String activityNo;
    /**
     * 活动名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 背景图
     */
    @Field(value = "Background")
    private String background;
    /**
     * 图片
     */
    @Field(value = "Pictures")
    private List<String> pictures;
    /**
     * 规则
     */
    @Field(value = "Rule")
    private String rule;
    /**
     * 列表图
     */
    @Field(value = "MainPicture")
    private String mainPicture;
    /**
     * 状态
     * 1：正常
     * 0：冻结
     * -1：删除
     * -2：草稿
     */
    @Field(value = "Status")
    private int status;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private long rank;

    //region 领取奖励
    /**
     * 领取奖励
     */
    @Field(value = "ReceiveReward")
    private InviteNewActivityReward receiveReward;
    //endregion
    //region 核销奖励
    /**
     * 领取奖励
     */
    @Field(value = "WriteOffReward")
    private InviteNewActivityReward writeOffReward;
    //endregion


    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public InviteNewActivityReward getReceiveReward() {
        return receiveReward;
    }

    public void setReceiveReward(InviteNewActivityReward receiveReward) {
        this.receiveReward = receiveReward;
    }

    public InviteNewActivityReward getWriteOffReward() {
        return writeOffReward;
    }

    public void setWriteOffReward(InviteNewActivityReward writeOffReward) {
        this.writeOffReward = writeOffReward;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }

    public List<String> getPictures() {
        return pictures;
    }

    public void setPictures(List<String> pictures) {
        this.pictures = pictures;
    }

    public String getRule() {
        return rule;
    }

    public void setRule(String rule) {
        this.rule = rule;
    }

    public String getMainPicture() {
        return mainPicture;
    }

    public void setMainPicture(String mainPicture) {
        this.mainPicture = mainPicture;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
