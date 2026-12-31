package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.GradeChangeTypeConverter;
import com.jd.mallcoo.crm.mp.export.converters.GradeTypeConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;

import java.time.LocalDateTime;

public class GradeRecordProjectExport {
    /**
     * 记录id
     */
    @ExcelIgnore
    private Long id;
    /**
     * 会员卡号
     */
    @ExcelProperty("会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
    @ExcelProperty("手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 升降时间
     */
    @ExcelProperty(value = "升降时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 升降类型
     */
    @ExcelProperty(value = "变更类型",converter = GradeTypeConverter.class)
    private Integer gradeType;
    /**
     * 操作人
     */
    @ExcelProperty("操作人")
    private String creater;
    /**
     * 调整前卡等级id
     */
    @ExcelProperty("调整前卡等级id")
    private Long cardTypeBeforeId;
    /**
     * 调整前
     */
    @ExcelProperty("调整前")
    private String titleBefore;
    /**
     * 调整后卡等级id
     */
    @ExcelProperty("调整后卡等级id")
    private Long cardTypeAfterId;
    /**
     * 调整后
     */
    @ExcelProperty("调整后")
    private String titleAfter;
    /**
     * 变更类型
     */
    @ExcelProperty(value = "变更方式",converter = GradeChangeTypeConverter.class)
    private Integer gradeChangeType;
    /**
     * 备注
     */
    @ExcelProperty("备注")
    private String remark;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getGradeType() {
        return gradeType;
    }

    public void setGradeType(Integer gradeType) {
        this.gradeType = gradeType;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public Long getCardTypeBeforeId() {
        return cardTypeBeforeId;
    }

    public void setCardTypeBeforeId(Long cardTypeBeforeId) {
        this.cardTypeBeforeId = cardTypeBeforeId;
    }

    public String getTitleBefore() {
        return titleBefore;
    }

    public void setTitleBefore(String titleBefore) {
        this.titleBefore = titleBefore;
    }

    public Long getCardTypeAfterId() {
        return cardTypeAfterId;
    }

    public void setCardTypeAfterId(Long cardTypeAfterId) {
        this.cardTypeAfterId = cardTypeAfterId;
    }

    public String getTitleAfter() {
        return titleAfter;
    }

    public void setTitleAfter(String titleAfter) {
        this.titleAfter = titleAfter;
    }

    public Integer getGradeChangeType() {
        return gradeChangeType;
    }

    public void setGradeChangeType(Integer gradeChangeType) {
        this.gradeChangeType = gradeChangeType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
