package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.crm.mp.export.converters.BizStatusConverter;
import com.jd.mallcoo.crm.mp.export.converters.DataSourceConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.OriginSystemConverter;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class MemberProjectExport extends BaseUserExport{
    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    @ExcelIgnore
    private Long userId;
    /**
     * 会员卡id
     */
    @ExcelProperty("会员卡id")
    private Long id;
    /**
     * 卡号
     */
    @ExcelProperty("卡号")
    private String cardNo;
    /**
     * 手机
     */
    @ExcelProperty("手机")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;
    /**
     * 会员等级
     */
    @ExcelProperty("会员等级")
    private String title;
    /**
     * 开卡时间
     */
    @ExcelProperty(value = "开卡时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;
    /**
     * 开卡项目名称
     */
    @ExcelProperty("开卡项目名称")
    private String projectName;
    /**
     * 当前积分
     */
    @ExcelProperty("当前积分")
    private BigDecimal bonus;
    /**
     * 来源系统
     */
    @ExcelProperty(value = "来源系统", converter = OriginSystemConverter.class)
    private Integer originSystem;
    /**
     * 来源平台
     */
    @ExcelProperty(value = "来源平台", converter = DataSourceConverter.class)
    private Integer dataSource;
    /**
     * 最后修改人
     */
    @ExcelProperty("最后修改人")
    private String updater;
    /**
     * 状态
     */
    @ExcelProperty(value = "状态", converter = BizStatusConverter.class)
    private Integer bizStatus;
    /**
     * 来源业务
     */
    @ExcelProperty("来源业务")
    private String businessSourceId;
    /**
     * 业务自定义参数
     */
    @ExcelProperty("业务自定义参数")
    private String businessSourceData;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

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

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getOriginSystem() {
        return originSystem;
    }

    public void setOriginSystem(Integer originSystem) {
        this.originSystem = originSystem;
    }

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }
}
