package com.jd.mallcoo.custom.contract.dto.tianhuan;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;
import com.jd.mallcoo.custom.contract.dto.comm.LinkConfig;
import com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class THGreenActiveDto extends BaseDto {


    public Long mallid;
    /**
     * 活动名称
     */

    private String name;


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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 活动结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime end;

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }

    private List<ToBeClicked> toBeClickeds;

    public List<ToBeClicked> getToBeClickeds() {
        return toBeClickeds;
    }

    public void setToBeClickeds(List<ToBeClicked> toBeClickeds) {
        this.toBeClickeds = toBeClickeds;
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

    public List<Long> getRewardIds() {
        List<Long> result = new ArrayList<>();
        if (spendConfig.getStatus()) {
            result.add(spendConfig.getSpendTimesRewardId());
        }
        if (checkPointConfig.getStatus()) {
            for (CheckPointStep checkPointStep : checkPointConfig.getCheckPointSteps()) {
                result.add(checkPointStep.getRewardId());
            }

        }
        if (tramsConfig.getStatus()) {
            result.add(tramsConfig.getRewardId());
        }
        return result;
    }
}
