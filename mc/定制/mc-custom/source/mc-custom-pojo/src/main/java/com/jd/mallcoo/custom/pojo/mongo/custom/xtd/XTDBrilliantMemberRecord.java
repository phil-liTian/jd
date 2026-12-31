package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地-朗廷会员记录
 */
@Document(collection = "XTDBrilliantMemberRecord")
public class XTDBrilliantMemberRecord extends BaseIDEntity {

    /// <summary>
    /// 记录单号
    /// </summary>
    @Field(value = "RecordNo")
    private String recordNo;

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }


    /**
     * 1:增加卡级
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 活动ID
     */
    @Field(value = "ActivityId")
    private String activityId;

    /**
     * XTD_手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * XTD_uid
     */
    @Field("UserId")
    private  Long userId;
    /**
     * XTD_会员卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 升级之前卡等级ID
     */
    @Field("CardTypeId")
    private Long cardTypeId;

    /**
     * 升级之前卡等级
     */
    @Field("CardLevel")
    private Integer cardLevel;

    /**
     * 升级之前卡等级
     */
    @Field("CardTitle")
    private String cardTitle;


    /**
     * 升级之后卡等级ID
     */
    @Field("CardTypeIdAfter")
    private Long cardTypeIdAfter;

    /**
     * 升级之后卡等级
     */
    @Field("CardLevelAfter")
    private Integer cardLevelAfter;

    /**
     * 升级之后卡等级
     */
    @Field("CardTitleAfter")
    private String cardTitleAfter;

    /**
     * 是否调整卡级 成功
     */
    @Field("IsUpdateCardLevel")
    private Boolean isUpdateCardLevel;


    //todo 朗廷 会员信息
    /**
     * 直客通会员id
     */
    @Field("MemberId")
    private String memberId;

    /**
     * 会员手机号
     */
    @Field("MemberMobile")
    private String memberMobile;

    /**
     * 直客通会员等级
     */
    @Field("MemberLevel")
    private String memberLevel;

    /**
     * 会员名称
     */
    @Field("MemberName")
    private String memberName;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getActivityId() {
        return activityId;
    }

    public void setActivityId(String activityId) {
        this.activityId = activityId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }


    public Integer getCardLevel() {
        return cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Integer getCardLevelAfter() {
        return cardLevelAfter;
    }

    public void setCardLevelAfter(Integer cardLevelAfter) {
        this.cardLevelAfter = cardLevelAfter;
    }

    public String getCardTitleAfter() {
        return cardTitleAfter;
    }

    public void setCardTitleAfter(String cardTitleAfter) {
        this.cardTitleAfter = cardTitleAfter;
    }

    public Boolean getUpdateCardLevel() {
        return isUpdateCardLevel;
    }

    public void setUpdateCardLevel(Boolean updateCardLevel) {
        isUpdateCardLevel = updateCardLevel;
    }

    public String getMemberId() {
        return memberId;
    }

    public void setMemberId(String memberId) {
        this.memberId = memberId;
    }

    public String getMemberMobile() {
        return memberMobile;
    }

    public void setMemberMobile(String memberMobile) {
        this.memberMobile = memberMobile;
    }

    public String getMemberLevel() {
        return memberLevel;
    }

    public void setMemberLevel(String memberLevel) {
        this.memberLevel = memberLevel;
    }

    public String getMemberName() {
        return memberName;
    }

    public void setMemberName(String memberName) {
        this.memberName = memberName;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
