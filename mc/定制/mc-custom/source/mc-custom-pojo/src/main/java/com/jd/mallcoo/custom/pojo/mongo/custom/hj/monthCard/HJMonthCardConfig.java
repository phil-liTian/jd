package com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 荟聚 月租车
 */
@Document(collection = "HJMonthCardConfig")
public class HJMonthCardConfig extends BaseMallIdEntity {

    /**
     * 单次购买时长（天）
     */
    @Field(value = "Day")
    private Integer day;

    /**
     * 头图
     */
    @Field(value = "Image")
    private String image;

    /**
     * 打开 链接
     */
    @Field(value = "Url")
    private String url;

    /**
     * 打开 链接
     */
    @Field(value = "SysID")
    private String sysID;

    /**
     * 协议管理
     */
    @Field(value = "Description")
    private String description;

    /**
     * 购买数量上限（库存上限），为空或0时不限制
     */
    @Field(value = "StockLimit")
    private Integer stockLimit;

    //region 套餐管理
    /**
     * 套餐列表
     */
    @Field(value = "MenuList")
    private List<MenuInfo> menuList;
    //endregion


    public Integer getDay() {
        return day;
    }

    public void setDay(Integer day) {
        this.day = day;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public List<MenuInfo> getMenuList() {
        return menuList;
    }

    public void setMenuList(List<MenuInfo> menuList) {
        this.menuList = menuList;
    }

    public Integer getStockLimit() {
        return stockLimit;
    }

    public void setStockLimit(Integer stockLimit) {
        this.stockLimit = stockLimit;
    }

    public static class MenuInfo{

        /**
         * 套餐名称
         */
        @Field(value = "Title")
        private String title;

        /**
         * 套餐金额
         */
        @Field(value = "Amount")
        private String amount;

        /**
         * 第三方规则ID
         */
        @Field(value = "RuleID")
        private String ruleID;

        /**
         * 套餐须知
         */
        @Field(value = "Des")
        private String des;

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public String getAmount() {
            return amount;
        }

        public void setAmount(String amount) {
            this.amount = amount;
        }

        public String getRuleID() {
            return ruleID;
        }

        public void setRuleID(String ruleID) {
            this.ruleID = ruleID;
        }

        public String getDes() {
            return des;
        }

        public void setDes(String des) {
            this.des = des;
        }
    }


}
