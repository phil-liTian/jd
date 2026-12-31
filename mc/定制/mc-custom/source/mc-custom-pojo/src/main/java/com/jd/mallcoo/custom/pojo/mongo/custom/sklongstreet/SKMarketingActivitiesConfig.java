package com.jd.mallcoo.custom.pojo.mongo.custom.sklongstreet;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.common.GameModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "SKMarketingActivitiesConfig")
public class SKMarketingActivitiesConfig extends BaseMallIdEntity {
    public SKMarketingActivitiesConfig(){
        status=0;
        operationStatus=1;
    }

    /**
     * 每周领取限制
     */
    @Field("LimitWeek")
    private Integer limitWeek;
    /**
     * 每天领取限制
     */
    @Field("LimitDay")
    private Integer limitDay;

    /**
     * 活动说明
     */
    @Field("Description")
    private String description;
    /**
     * 0：表示步数营销规则
     * 1：表示步数+消费金额营销规则
     */
    @Field("Type")
    private Integer type;
    /**
     * 结束时间
     */
    @Field("End")
    private LocalDateTime end;
    /**
     * 营销规则集合
     */
    @Field("SkMarketingRuleConfigs")
    private List<SKMarketingRuleConfig> skMarketingRuleConfigs;
    /**
     * 游戏信息
     */
    @Field("GameModel")
    private GameModel gameModel;
    /**
     * 启用时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;
    /**
     * 上下架状态
     * 0：表示下架(默认值)
     * 1：表示上架
     */
    @Field("Status")
    private Integer status;

    /**
     * 人工操作状态
     * 0：表示下架(默认值)
     * 1：表示上架
     */
    @Field("OperationStatus")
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
}
