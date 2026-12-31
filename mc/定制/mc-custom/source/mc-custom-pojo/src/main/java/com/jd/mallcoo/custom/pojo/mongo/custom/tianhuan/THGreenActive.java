package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan;

import com.jd.mallcoo.auto.annotation.AutoRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BusinessLongEntity;
import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive.ActiveBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive.CheckPointConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive.SpendConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive.TramsConfig;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "THGreenActive")
@AutoRepository
public class THGreenActive extends BusinessLongEntity {
    /**
     * 活动名称
     */
    @Field("Name")
    private String name;

    @Field("LinkUrl")
    private LinkConfig linkUrl;
    /**
     * 绿色消费
     */
    @Field("SpendConfig")
    private SpendConfig spendConfig;
    /**
     * 绿动有礼
     */
    @Field("CheckPointConfig")
    private CheckPointConfig checkPointConfig;
    /**
     * 绿动有礼
     */
    @Field("TramsConfig")
    private TramsConfig tramsConfig;

    /**
     * 旧物新生
     */
    @Field("OldProperty")
    private ActiveBase oldProperty;
    /**
     * 自带杯优惠
     */
    @Field("CupOffer")
    private ActiveBase cupOffer;
    /**
     * 低碳好礼
     */
    @Field("LowCarbon")
    private ActiveBase lowCarbon;
    /**
     * 活动开始时间
     */
    @Field("Begin")
    private LocalDateTime begin;
    /**
     * 活动结束时间
     */
    @Field("End")
    private LocalDateTime end;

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
