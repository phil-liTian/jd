package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 变更卡级记录
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
@Document(collection = "XTDUpdateCardLevelRecord")
public class XTDUpdateCardLevelRecord extends BaseMallIdEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * uid
     */
    @Field("UserId")
    private  Long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 升级之后卡等级ID
     */
    @Field("CardTypeIdAfter")
    private Integer cardTypeIdAfter;
    /**
     * 升级之后卡等级
     */
    @Field("CardTypeAfter")
    private String cardTypeAfter;
    /**
     * 升级之前卡等级ID
     */
    @Field("CardTypeIdBefore")
    private Integer cardTypeIdBefore;
    /**
     * 升级之前卡等级
     */
    @Field("CardTypeBefore")
    private String cardTypeBefore;
    /**
     * 是否调整卡级
     */
    @Field("IsUpdateCardLevel")
    private Boolean isUpdateCardLevel;
    /**
     * 标签ID
     */
    @Field("TagId")
    private Long tagId;
    /**
     * 标签名称
     */
    @Field("TagName")
    private String tagName;
    /**
     * 是否调整标签
     */
    @Field("IsAddTag")
    private  Boolean isAddTag;
    /**
     * 来源
     */
    @Field("Source")
    private String Source;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    /**
     * 明细ID
     */
    @Field(value = "RecordId")
    private long recordId;

    public long getRecordId() {
        return recordId;
    }

    public void setRecordId(long recordId) {
        this.recordId = recordId;
    }

    public String getSource() {
        return Source;
    }

    public void setSource(String source) {
        Source = source;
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

    public Integer getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Integer cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public String getCardTypeAfter() {
        return cardTypeAfter;
    }

    public void setCardTypeAfter(String cardTypeAfter) {
        this.cardTypeAfter = cardTypeAfter;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeBefore() {
        return cardTypeBefore;
    }

    public void setCardTypeBefore(String cardTypeBefore) {
        this.cardTypeBefore = cardTypeBefore;
    }

    public Boolean getUpdateCardLevel() {
        return isUpdateCardLevel;
    }

    public void setUpdateCardLevel(Boolean updateCardLevel) {
        isUpdateCardLevel = updateCardLevel;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public Boolean getAddTag() {
        return isAddTag;
    }

    public void setAddTag(Boolean addTag) {
        isAddTag = addTag;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}