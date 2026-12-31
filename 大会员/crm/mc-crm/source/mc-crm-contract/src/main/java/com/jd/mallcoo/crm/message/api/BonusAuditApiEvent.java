package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.converter.AuditStatusEnumValueConverter;
import com.jd.mallcoo.crm.common.converter.EnumValueConvert;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

import java.time.LocalDateTime;

/**
 * 积分审核 API 事件
 *
 * @author yuanchengman
 * @date 2021-07-30
 */
public class BonusAuditApiEvent extends BaseApiMsg {

    /**
     * 积分单号
     */
    @JsonProperty("RefID")
    private String refId;

    /**
     * 积分类型
     */
    @JsonProperty("BonusAction")
    private Integer bonusAction;

    /**
     * 最终获得积分值
     */
    @JsonProperty("Bonus")
    private Integer bonus;

    /**
     * 会员当前可用积分值
     */
    @JsonProperty("CurrentBonus")
    private Integer currentBonus;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     * 对应线上状态 0:正常积分|1:已通过|-1:已关闭|2:待审核|3:作废
     */
    @JsonProperty("BonusVerifyStatus")
    @EnumValueConvert(AuditStatusEnumValueConverter.class)
    private Integer auditStatus;

    /**
     * 审核时间
     */
    @JsonProperty("BonusVerifyTime")
    private LocalDateTime auditTime;

    /**
     * 备注
     */
    @JsonProperty("Desc")
    @UrlEncode
    private String remark;

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public Integer getBonus() {
        return bonus;
    }

    public void setBonus(Integer bonus) {
        this.bonus = bonus;
    }

    public Integer getCurrentBonus() {
        return currentBonus;
    }

    public void setCurrentBonus(Integer currentBonus) {
        this.currentBonus = currentBonus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
