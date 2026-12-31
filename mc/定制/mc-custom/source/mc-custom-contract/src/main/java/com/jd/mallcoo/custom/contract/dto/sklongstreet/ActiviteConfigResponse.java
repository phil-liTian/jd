package com.jd.mallcoo.custom.contract.dto.sklongstreet;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;
import com.jd.mallcoo.custom.contract.base.GameModel;

import java.time.LocalDateTime;
import java.util.List;

public class ActiviteConfigResponse extends BaseDto {
    /**
     * 每周领取限制
     */
    private Integer limitWeek;
    /**
     * 每天领取限制
     */
    private Integer limitDay;

    /**
     * 活动说明
     */
    private String description;
    /**
     * 0：表示步数营销规则
     * 1：表示步数+消费金额营销规则
     */
    private Integer type;
    /**
     * 开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;
    /**
     * 营销规则集合
     */
    private List<SKMarketingRuleConfig> skMarketingRuleConfigs;
    /**
     * 游戏信息
     */
    private GameModel gameModel;

    public Integer getLimitWeek() {
        return limitWeek;
    }

    public void setLimitWeek(Integer limitWeek) {
        this.limitWeek = limitWeek;
    }

    public Integer getLimitDay() {
        return limitDay;
    }

    public void setLimitDay(Integer limitDay) {
        this.limitDay = limitDay;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }

    public List<SKMarketingRuleConfig> getSkMarketingRuleConfigs() {
        return skMarketingRuleConfigs;
    }

    public void setSkMarketingRuleConfigs(List<SKMarketingRuleConfig> skMarketingRuleConfigs) {
        this.skMarketingRuleConfigs = skMarketingRuleConfigs;
    }

    public GameModel getGameModel() {
        return gameModel;
    }

    public void setGameModel(GameModel gameModel) {
        this.gameModel = gameModel;
    }
}
