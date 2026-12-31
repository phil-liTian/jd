package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/31 15:49
 * @Desc
 */
public class ExchangeSettingListRequest extends BasePageRequest {
    /**
     * 配置编号
     */
    private String settingNo;

    /**
     * 礼品ID
     */
    private List<Long> giftIds;

    /**
     * 配置名称
     */
    private String settingName;

    /**
     * 配置名称(模糊搜索)
     */
    private String settingNameLike;

    /**
     * 一级分类id
     */
    private List<Long> categorys;

    /**
     * 前端是否展示
     */
    private Boolean show;

    /**
     * 前端展示开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;

    /**
     * 前端展示结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showEndTime;

    /**
     * 兑换开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换展示结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime exchangeEndTime;

    /**
     * 是否需要分组码
     */
    private Boolean haveGroupCode;

    public Boolean getHaveGroupCode() {
        return haveGroupCode;
    }

    public void setHaveGroupCode(Boolean haveGroupCode) {
        this.haveGroupCode = haveGroupCode;
    }

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
    }

    public List<Long> getCategorys() {
        return categorys;
    }

    public void setCategorys(List<Long> categorys) {
        this.categorys = categorys;
    }

    public Boolean isShow() {
        return show;
    }

    public void setShow(Boolean show) {
        this.show = show;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public String getSettingNameLike() {
        return settingNameLike;
    }

    public void setSettingNameLike(String settingNameLike) {
        this.settingNameLike = settingNameLike;
    }

    public List<Long> getGiftIds() {
        return giftIds;
    }

    public void setGiftIds(List<Long> giftIds) {
        this.giftIds = giftIds;
    }
}
