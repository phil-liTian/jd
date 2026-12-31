package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.ActiveBase;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.CheckPointConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.SpendConfig;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive.TramsConfig;

import java.time.LocalDateTime;

public class SaveTHGreenActiveRequest extends IdRequest {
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


    @Override
    public String validate() {
        if (StrUtil.isBlank(name)) {
            return "活动名称不能为空";
        }
        if (begin == null || end == null) {
            return "活动开始结束时间不能为空";
        }
        if (linkUrl == null || !StrUtil.isBlank(linkUrl.validate())) {
            return "请选择活动说明链接";
        }
        if (spendConfig == null || checkPointConfig == null || tramsConfig == null || oldProperty == null || cupOffer == null || lowCarbon == null) {
            return "参数错误";
        }
        checkPointConfig.initActiveTime(begin,end);
        String msg = spendConfig.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【绿色消费】%s", msg);
        }
        msg = checkPointConfig.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【绿动有礼】%s", msg);
        }
        msg = tramsConfig.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【低碳出行】%s", msg);
        }
        msg = oldProperty.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【旧物新生】%s", msg);
        }
        msg = cupOffer.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【自带杯优惠】%s", msg);
        }
        msg = lowCarbon.validate();
        if (!StrUtil.isBlank(msg)) {
            return String.format("【低碳好礼】%s", msg);
        }
        return super.validate();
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
