package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.ActiveBase;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.CheckPointConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.SpendConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.TramsConfig;

import java.time.LocalDateTime;

public class THGreenActiveDto extends BaseDto {
    /**
     * 活动名称
     */
    private String name;
    /**
     * 活动说明链接地址
     */
    private LinkConfig linkUrl;
    /**
     * 绿色消费
     */
    
    private SpendConfig spendConfig;
    /**
     * 绿动有礼
     */
    
    private CheckPointConfig checkPointConfig;
    /**
     * 绿动有礼
     */
    
    private TramsConfig tramsConfig;

    /**
     * 旧物新生
     */
    
    private ActiveBase oldProperty;
    /**
     * 自带杯优惠
     */
    
    private ActiveBase cupOffer;
    /**
     * 低碳好礼
     */
    
    private ActiveBase lowCarbon;
    /**
     * 活动开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 活动结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;
    private Integer activeStatus=0;

    public String getTxtActiveStatus() {
        //1：正常 2:冻结 3:删除
        activeStatus=getBizStatus();
        switch (getBizStatus()) {
            case 1:
                var now = LocalDateTime.now();
                if (now.isBefore(begin)) {
                    activeStatus=4;
                    return "未开始";
                }
                if (now.isAfter(begin) && now.isBefore(end)) {
                    activeStatus=5;
                    return "进行中";
                }
                if (now.isAfter(end)) {
                    activeStatus=6;
                    return "已结束";
                }
                return "未启用";
            case 2:
                return "冻结";
            case 3:
                return "删除";
            default:
        }
        return "未启用";
    }

    public Integer getActiveStatus() {
        //1：正常 2:冻结 3:删除
        activeStatus=getBizStatus();
        switch (getBizStatus()) {
            case 1:
                var now = LocalDateTime.now();
                if (now.isBefore(begin)) {
                    activeStatus=4;
                }
                if (now.isAfter(begin) && now.isBefore(end)) {
                    activeStatus=5;
                }
                if (now.isAfter(end)) {
                    activeStatus=6;
                }
        }
        return activeStatus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public LinkConfig getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(LinkConfig linkUrl) {
        this.linkUrl = linkUrl;
    }


    public SpendConfig getSpendConfig() {
        return spendConfig;
    }

    public void setSpendConfig(SpendConfig spendConfig) {
        this.spendConfig = spendConfig;
    }

    public CheckPointConfig getCheckPointConfig() {
        return checkPointConfig;
    }

    public void setCheckPointConfig(CheckPointConfig checkPointConfig) {
        this.checkPointConfig = checkPointConfig;
    }

    public TramsConfig getTramsConfig() {
        return tramsConfig;
    }

    public void setTramsConfig(TramsConfig tramsConfig) {
        this.tramsConfig = tramsConfig;
    }

    public ActiveBase getOldProperty() {
        return oldProperty;
    }

    public void setOldProperty(ActiveBase oldProperty) {
        this.oldProperty = oldProperty;
    }

    public ActiveBase getCupOffer() {
        return cupOffer;
    }

    public void setCupOffer(ActiveBase cupOffer) {
        this.cupOffer = cupOffer;
    }

    public ActiveBase getLowCarbon() {
        return lowCarbon;
    }

    public void setLowCarbon(ActiveBase lowCarbon) {
        this.lowCarbon = lowCarbon;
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
}
