package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-11-18
 */
public class BaseInviteNewActivityDto extends BaseEntityDto {
    /**
     * 活动名称
     */
    @JsonProperty(value = "Name")
    private String name;
    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    private String background;
    /**
     * 图片
     */
    @JsonProperty(value = "Pictures")
    private List<String> pictures;
    /**
     * 规则
     */
    @JsonProperty(value = "Rule")
    private String rule;
    /**
     * 列表图
     */
    @JsonProperty(value = "MainPicture")
    private String mainPicture;
    /**
     * 状态
     * 1：正常
     * 0：冻结
     * -1：删除
     * -2：草稿
     */
    @JsonProperty(value = "Status")
    private int status;

    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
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
