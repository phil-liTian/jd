package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 一级业态分类
 * 存储从 MallClient.GetMallCategoryList 拉取的一级业态信息及后台扩展字段
 * CategoryID=0 为"全部"汇总项
 */
@Document(collection = "XTDShopCategory")
public class ShopCategory extends BaseMallIdEntity {

    /**
     * 分类ID（对应 MallCategoryModel.Code，0 表示全部）
     */
    @Field(value = "CategoryID")
    private Integer categoryID;

    /**
     * 分类名称
     */
    @Field(value = "CategoryName")
    private String categoryName;

    /**
     * 商户数量（由 syncShopCategory 同步统计）
     */
    @Field(value = "ShopCount")
    private Long shopCount;

    /**
     * 增值服务清单（后台编辑维护）
     */
    @Field(value = "ValueServices")
    private List<String> valueServices;

    /**
     * 同步批次号（upsert 时打标；循环后未打标的即为上游已删除，软删除）
     */
    @Field(value = "SyncBatch")
    private Long syncBatch;

    public Integer getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(Integer categoryID) {
        this.categoryID = categoryID;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Long getShopCount() {
        return shopCount;
    }

    public void setShopCount(Long shopCount) {
        this.shopCount = shopCount;
    }

    public List<String> getValueServices() {
        return valueServices;
    }

    public void setValueServices(List<String> valueServices) {
        this.valueServices = valueServices;
    }

    public Long getSyncBatch() {
        return syncBatch;
    }

    public void setSyncBatch(Long syncBatch) {
        this.syncBatch = syncBatch;
    }
}