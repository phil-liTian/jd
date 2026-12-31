package com.jd.mallcoo.custom.mp.contract.dto.sklongstreet;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.GameModel;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;
import java.util.List;

public class SaveSKMarketingActivitiesConfigRequest extends IdRequest {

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
     * 上下架状态
     * 0：表示下架(默认值)
     * 1：表示上架
     */
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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

    @Override
    public String validate() {
        if(limitWeek==null||limitWeek==0){
            return "每周领取限制配置错误";
        }
        if(limitDay==null||limitDay==0){
            return "每天领取限制";
        }
        if(type!=0&&type!=1){
            return "营销方式错误";
        }
        if(gameModel==null){
            return "请配置奖励";
        }else {
           String msg= gameModel.validate();
           if(msg!=null&&!msg.isEmpty()){
                return  msg;
           }
        }
        if(skMarketingRuleConfigs==null||skMarketingRuleConfigs.isEmpty()){
            return "请配置营销规则";
        }
        for (SKMarketingRuleConfig skMarketingRuleConfig : skMarketingRuleConfigs) {
            String msg=skMarketingRuleConfig.validate();
            if(!StrUtil.isEmpty(msg)){
                return  msg;
            }
        }
        
        return super.validate();
    }
}
