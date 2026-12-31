package com.jd.mallcoo.custom.pojo.mongo.custom.wushang;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@Document(collection = "WSBonusChange")
public class WSBonusChange extends BaseMallIdEntity {
    /**
     * 事件ID
     */
    @Field("EventID")
    private String eventID ;
    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID ;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo ;
    /**
     * 变更积分
     */
    @Field("GetBonus")
    private Double getBonus ;
    /**
     * 变更后积分
     */
    @Field("AfterBonus")
    private Double afterBonus ;
    /**
     * 积分动作
     */
    @Field("BonusAction")
    private Integer bonusAction ;
    /**
     * 业务单号
     */
    @Field("RefID")
    private String refID ;
    /**
     * 积分变更备注
     */
    @Field("Desc")
    private String desc ;
    /**
     * 积分变动时间
     */
    @Field("BonusTime")
    private LocalDateTime bonusTime ;
    /**
     * 状态
     * 0：未处理
     * 1：已处理
     * -1：处理失败
     */
    @Field("Status")
    private Integer status;

    @Field("ErrorMsg")
    private String errorMsg;

    @Field("Code")
    private Integer code;
    private String getErrorMsg() {
        return errorMsg;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public void setErrorMsg(String errorMsg) {
        if(!StrUtil.isBlank(errorMsg)){
            this.setStatus(-1);
        }
        this.errorMsg = errorMsg;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getEventID() {
        return eventID;
    }

    public void setEventID(String eventID) {
        this.eventID = eventID;
    }

    public Long getUserID() {
        return userID;
    }

    public void setUserID(Long userID) {
        this.userID = userID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Double getGetBonus() {
        return getBonus;
    }

    public void setGetBonus(Double getBonus) {
        this.getBonus = getBonus;
    }

    public Double getAfterBonus() {
        return afterBonus;
    }

    public void setAfterBonus(Double afterBonus) {
        this.afterBonus = afterBonus;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRefID() {
        return refID;
    }

    public void setRefID(String refID) {
        this.refID = refID;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }
}
