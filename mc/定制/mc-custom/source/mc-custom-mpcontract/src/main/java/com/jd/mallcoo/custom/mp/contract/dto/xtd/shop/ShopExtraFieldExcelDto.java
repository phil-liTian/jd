package com.jd.mallcoo.custom.mp.contract.dto.xtd.shop;

import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 商户额外字段 Excel 行 DTO（用于批量导入 ShopExtraField）
 * <p>
 * 列结构：
 * - 商户ID
 * - 开业时间（字符串，yyyy-MM-dd HH:mm:ss）
 * - 是否含包厢预定（是/否，仅餐饮商户 ShopType=2 生效）
 * - 品牌简介（不超过 200 字，仅非餐饮商户 ShopType!=2 生效）
 * - 备注（导入结果/失败原因回填）
 */
public class ShopExtraFieldExcelDto {

    /**
     * 商户ID
     */
    @ExcelProperty("商户ID")
    @JsonProperty("ShopID")
    private String shopId;

    /**
     * 开业时间（yyyy-MM-dd HH:mm:ss）
     */
    @ExcelProperty("开业时间")
    @JsonProperty("OpeningTime")
    private String openingTime;

    /**
     * 是否含包厢预定（是/否，仅餐饮商户 ShopType=2 生效）
     */
    @ExcelProperty("是否含包厢预定")
    @JsonProperty("HasPrivateRoom")
    private String hasPrivateRoom;

    /**
     * 品牌简介（不超过 200 字，仅非餐饮商户 ShopType!=2 生效）
     */
    @ExcelProperty("品牌简介")
    @JsonProperty("BrandIntroduction")
    private String brandIntroduction;

    /**
     * 备注（导入结果/失败原因等）
     */
    @ExcelProperty("备注")
    @JsonProperty("Remarks")
    private String remarks;

    public String getShopId() {
        return shopId;
    }

    public void setShopId(String shopId) {
        this.shopId = shopId;
    }

    public String getOpeningTime() {
        return openingTime;
    }

    public void setOpeningTime(String openingTime) {
        this.openingTime = openingTime;
    }

    public String getHasPrivateRoom() {
        return hasPrivateRoom;
    }

    public void setHasPrivateRoom(String hasPrivateRoom) {
        this.hasPrivateRoom = hasPrivateRoom;
    }

    public String getBrandIntroduction() {
        return brandIntroduction;
    }

    public void setBrandIntroduction(String brandIntroduction) {
        this.brandIntroduction = brandIntroduction;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}