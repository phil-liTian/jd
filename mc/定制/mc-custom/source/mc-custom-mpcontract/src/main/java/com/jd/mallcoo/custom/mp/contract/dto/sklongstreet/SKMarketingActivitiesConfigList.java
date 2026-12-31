package com.jd.mallcoo.custom.mp.contract.dto.sklongstreet;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.GameModel;

import java.time.LocalDateTime;
import java.util.List;

public class SKMarketingActivitiesConfigList extends BaseDto {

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
     * 1：表示步数营销规则
     * 2：表示步数+消费金额营销规则
     */
    private Integer type;
    /**
     * 结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime end;
    /**
     * 营销规则集合
     */
    private List<SKMarketingRuleConfig> skMarketingRuleConfigs;
    /**
     * 游戏信息
     */
    private GameModel gameModel;
    /**
     * 启用时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime startTime;

    /**
     * 上下架状态
     * 0：表示下架(默认值)
     * 1：表示上架
     */
    private Integer status;
    /**
     * 人工操作状态
     * 0：表示下架(默认值)
     * 1：表示上架
     */
    private Integer operationStatus;

    public Integer getOperationStatus() {
        return operationStatus;
    }

    public void setOperationStatus(Integer operationStatus) {
        this.operationStatus = operationStatus;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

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
