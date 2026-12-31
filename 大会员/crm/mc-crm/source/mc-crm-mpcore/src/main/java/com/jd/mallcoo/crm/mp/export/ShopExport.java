package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;
import com.baomidou.mybatisplus.annotation.TableField;
import com.jd.mallcoo.crm.mp.export.converters.BizStatusConverter;
import com.jd.mallcoo.crm.mp.export.converters.LocalDateTimeConverter;
import com.jd.mallcoo.crm.mp.export.converters.ShopTypeConverter;
import com.jd.mallcoo.crm.pojo.json.TelPhone;
import com.jd.mallcoo.crm.pojo.typehandles.TelphoneTypeHandler;

import java.time.LocalDateTime;
import java.util.List;

public class ShopExport {
    /**
     * 商户id
     */
    @ExcelProperty("商户id")
    private Long id;

    /**
     * 商户名称
     */
    @ExcelProperty("商户名称")
    private String name;
    /**
     * 商户类型
     */
    @ExcelProperty(value = "商户类型",converter = ShopTypeConverter.class)
    private Integer shopType;
    /**
     * 商户别名
     */
    @ExcelProperty("商户别名")
    private String secondaryName;
    /**
     * 拼音
     */
    @ExcelProperty("pinyin")
    private String pinyin;
    /**
     * 第三方商户ID
     */
    @ExcelProperty("第三方商户ID")
    private String thirdShopId;
    /**
     * 商户一级业态ID
     */
    @ExcelProperty("商户一级业态ID")
    private Integer commercialTypeId;

    /**
     * 商户一级业态名称
     */
    @ExcelProperty("商户一级业态名称")
    private String commercialTypeName;

    /**
     * 商户二级业态ID
     */
    @ExcelProperty("商户二级业态ID")
    private Integer subCommercialTypeId;

    /**
     * 商户二级业态名称
     */
    @ExcelProperty("商户二级业态名称")
    private String subCommercialTypeName;
    /**
     * 商户联系电话
     */
    @ExcelProperty(value = "商户联系电话")
    private String telPhoneList;
    /**
     * 简介
     */
    @ExcelProperty("简介")
    private String bizDesc;
    /**
     * 地址
     */
    @ExcelProperty("地址")
    private String address;
    /**
     * 快速查询号
     */
    @ExcelProperty("快速查询号")
    private String searchNum;
    /**
     * 创建人
     */
    @ExcelProperty("创建人")
    private String creater;

    /**
     * 创建时间
     */
    @ExcelProperty(value = "创建时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime createTime;

    /**
     * 更新人
     */
    @ExcelProperty("更新人")
    private String updater;

    /**
     * 更新时间
     */
    @ExcelProperty(value = "更新时间", converter = LocalDateTimeConverter.class)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @ExcelProperty(value = "状态", converter = BizStatusConverter.class)
    private Integer bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public String getSecondaryName() {
        return secondaryName;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public String getPinyin() {
        return pinyin;
    }

    public void setPinyin(String pinyin) {
        this.pinyin = pinyin;
    }

    public String getThirdShopId() {
        return thirdShopId;
    }

    public void setThirdShopId(String thirdShopId) {
        this.thirdShopId = thirdShopId;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Integer getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Integer subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public String getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(String telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getBizDesc() {
        return bizDesc;
    }

    public void setBizDesc(String bizDesc) {
        this.bizDesc = bizDesc;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
