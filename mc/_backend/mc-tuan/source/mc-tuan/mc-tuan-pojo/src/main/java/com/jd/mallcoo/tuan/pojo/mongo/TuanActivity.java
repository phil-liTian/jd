package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.common.enums.GoodsLimitType;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.Map;

/**
 * 营销活动
 */
@Document(collection = "TuanActivity")
public class TuanActivity extends IncBaseEntity {

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     *
     */
    @Field("MallId")
    private long mallId;

    /**
     * 活动分类
     */
    @Field("Type")
    private Integer type;

    /**
     * 标签名称
     */
    @Field("TagName")
    private String tagName;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 参加活动商品数量
     */
    @Field("GoodsNumber")
    private int goodsNumber;

    /**
     * 商品参与活动类型
     */
    @Field("GoodsJoinType")
    private Integer goodsJoinType;

    /**
     * 团购商品限购种类
     */
    @Field("KindLimit")
    private int kindLimit;

    /**
     * 商品限购类型
     */
    @Field("GoodsLimitType")
    private Integer goodsLimitType;

    /**
     * 团购商品限购机会
     */
    @Field("ChanceLimit")
    private int chanceLimit;

    /**
     * 额外机会说明
     */
    @Field("ExtraChanceDesc")
    private String extraChanceDesc;

    /**
     * 版本号
     */
    @Field("Version")
    private int version;

    @Field("Extended")
    private Map<String, Object> extended;

    public Map<String, Object> getExtended() {
        return extended;
    }

    public void setExtended(Map<String, Object> extended) {
        this.extended = extended;
    }


    /**
     * 获取规则说明的方法
     */
    public String getDescription() {
        String desc = "";
        if (goodsLimitType == GoodsLimitType.BuyChance.getCode()) {
            desc = String.format("【%s】活动商品，您可以任意选购%d件", tagName, chanceLimit);
        } else {
            desc = String.format("【%s】活动商品，您可以任意选购%d种", tagName, kindLimit);
        }
        return desc;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getGoodsNumber() {
        return goodsNumber;
    }

    public void setGoodsNumber(int goodsNumber) {
        this.goodsNumber = goodsNumber;
    }

    public Integer getGoodsJoinType() {
        return goodsJoinType;
    }

    public void setGoodsJoinType(Integer goodsJoinType) {
        this.goodsJoinType = goodsJoinType;
    }

    public int getKindLimit() {
        return kindLimit;
    }

    public void setKindLimit(int kindLimit) {
        this.kindLimit = kindLimit;
    }

    public Integer getGoodsLimitType() {
        return goodsLimitType;
    }

    public void setGoodsLimitType(Integer goodsLimitType) {
        this.goodsLimitType = goodsLimitType;
    }

    public int getChanceLimit() {
        return chanceLimit;
    }

    public void setChanceLimit(int chanceLimit) {
        this.chanceLimit = chanceLimit;
    }

    public String getExtraChanceDesc() {
        return extraChanceDesc;
    }

    public void setExtraChanceDesc(String extraChanceDesc) {
        this.extraChanceDesc = extraChanceDesc;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}