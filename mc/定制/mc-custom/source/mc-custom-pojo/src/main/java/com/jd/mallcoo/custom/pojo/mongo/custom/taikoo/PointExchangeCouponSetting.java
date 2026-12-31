package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.Billboard;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 11:33
 * @Desc 积分兑券-兑换配置表
 */
@Document(collection = "PointExchangeCouponSetting")
public class PointExchangeCouponSetting extends BaseMallIdEntity {

    /**
     * 兑换配置编号
     */
    private String settingNo;

    /**
     * 积分兑券规则名称
     */
    private String settingName;

    /**
     * 一级分类id
     */
    private Long categoryId;

    /**
     * 一级分类名称
     */
    private String categoryName;

    /**
     * 二级分类Id
     */
    private Long subCategoryId;

    /**
     * 二级分类名称
     */
    private String subCategoryName;

    /**
     * 前端是否展示
     */
    @Field("isShow")
    private boolean isShow = true;

    /**
     * 初始库存
     */
    private int initCount;

    /**
     * 库存数量
     */
    private int stockCount;

    /**
     * 兑换数量限制
     */
    private int exLimit;

    /**
     * 前端展示开始时间
     */
    private LocalDateTime showStartTime;

    /**
     * 前端展示结束时间
     */
    private LocalDateTime showEndTime;

    /**
     * 兑换开始时间
     */
    private LocalDateTime exchangeStartTime;

    /**
     * 兑换展示结束时间
     */
    private LocalDateTime exchangeEndTime;

    /**
     * 支持退款
     */
    private boolean refundable = true;

    /**
     * 列表图
     */
    private String listPic;

    /**
     * 详情图
     */
    private List<String> detailPics;

    /**
     * 积分兑券规则
     */
    private String exchangeRule;

    /**
     * 权重
     */
    private int weight;

    /**
     * 投放券信息
     */
    private List<TglCouponInfoModel> coupons;

    /**
     * 兑换限制
     */
    private List<ExchangeLimit> exchangeLimit;

    //region 2025年2月18日新增需求
    /**
     * 样式标签
     */
    private  List<String> styleTags;

    /**
     * 是否支持邮寄
     */
    @Field("postage")
    private Boolean isPostage;

    /**
     * 是否支持折扣价
     */
    @Field("discount")
    private Boolean isDiscount;

    /**
     * 折扣价开始时间
     */
    private LocalDateTime discountStartTime;

    /**
     * 折扣价结束时间
     */
    private LocalDateTime discountEndTime;

    /**
     * 分组编码
     */
    private String groupCode;

    /**
     * 使用券类型 0：猫酷券 1:第三方券
     */
    private int useCouponType = 0;
    //endregion

    //region 2025年3月12日
    /**
     * 邮箱(支持邮寄需要录入)
     */
    private String email;

    /**
     * 分组备注
     */
    private String groupRemark;
    //endregion


    public static class  ExchangeLimit{
        /**
         * 商户ID
         */
        private Long shopId;

        /**
         * 商场code
         */
        private String mallCode;

        /**
         * 商场code
         */
        private String mallName;

        /**
         * 卡级别
         */
        private String cardLevelId;

        /**
         * 卡级别
         */
        private TglCardLevelEntity cardType;

        /**
         * 实际积分
         */
        private int realBonus;

        /**
         * 划线积分
         */
        private int lineBonus;


        public Long getShopId() {
            return shopId;
        }

        public void setShopId(Long shopId) {
            this.shopId = shopId;
        }

        public String getMallCode() {
            return mallCode;
        }

        public void setMallCode(String mallCode) {
            this.mallCode = mallCode;
        }

        public String getMallName() {
            return mallName;
        }

        public void setMallName(String mallName) {
            this.mallName = mallName;
        }

        public String getCardLevelId() {
            return cardLevelId;
        }

        public void setCardLevelId(String cardLevelId) {
            this.cardLevelId = cardLevelId;
        }

        public TglCardLevelEntity getCardType() {
            return cardType;
        }

        public void setCardType(TglCardLevelEntity cardType) {
            this.cardType = cardType;
        }

        public int getRealBonus() {
            return realBonus;
        }

        public void setRealBonus(int realBonus) {
            this.realBonus = realBonus;
        }

        public int getLineBonus() {
            return lineBonus;
        }

        public void setLineBonus(int lineBonus) {
            this.lineBonus = lineBonus;
        }
    }

    public String getSettingNo() {
        return settingNo;
    }

    public void setSettingNo(String settingNo) {
        this.settingNo = settingNo;
    }

    public String getSettingName() {
        return settingName;
    }

    public void setSettingName(String settingName) {
        this.settingName = settingName;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
    }

    public boolean isShow() {
        return isShow;
    }

    public void setShow(boolean show) {
        isShow = show;
    }

    public int getStockCount() {
        return stockCount;
    }

    public void setStockCount(int stockCount) {
        this.stockCount = stockCount;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
    }

    public LocalDateTime getExchangeStartTime() {
        return exchangeStartTime;
    }

    public void setExchangeStartTime(LocalDateTime exchangeStartTime) {
        this.exchangeStartTime = exchangeStartTime;
    }

    public LocalDateTime getExchangeEndTime() {
        return exchangeEndTime;
    }

    public void setExchangeEndTime(LocalDateTime exchangeEndTime) {
        this.exchangeEndTime = exchangeEndTime;
    }

    public boolean isRefundable() {
        return refundable;
    }

    public void setRefundable(boolean refundable) {
        this.refundable = refundable;
    }

    public String getListPic() {
        return listPic;
    }

    public void setListPic(String listPic) {
        this.listPic = listPic;
    }

    public List<String> getDetailPics() {
        return detailPics;
    }

    public void setDetailPics(List<String> detailPics) {
        this.detailPics = detailPics;
    }

    public String getExchangeRule() {
        return exchangeRule;
    }

    public void setExchangeRule(String exchangeRule) {
        this.exchangeRule = exchangeRule;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public List<TglCouponInfoModel> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<TglCouponInfoModel> coupons) {
        this.coupons = coupons;
    }

    public int getExLimit() {
        return exLimit;
    }

    public void setExLimit(int exLimit) {
        this.exLimit = exLimit;
    }

    public List<ExchangeLimit> getExchangeLimit() {
        return exchangeLimit;
    }

    public void setExchangeLimit(List<ExchangeLimit> exchangeLimit) {
        this.exchangeLimit = exchangeLimit;
    }

    public List<String> getStyleTags() {
        return styleTags;
    }

    public void setStyleTags(List<String> styleTags) {
        this.styleTags = styleTags;
    }

    public Boolean getPostage() {
        return isPostage;
    }

    public void setPostage(Boolean postage) {
        isPostage = postage;
    }

    public Boolean getDiscount() {
        return isDiscount;
    }

    public void setDiscount(Boolean discount) {
        isDiscount = discount;
    }

    public LocalDateTime getDiscountStartTime() {
        return discountStartTime;
    }

    public void setDiscountStartTime(LocalDateTime discountStartTime) {
        this.discountStartTime = discountStartTime;
    }

    public LocalDateTime getDiscountEndTime() {
        return discountEndTime;
    }

    public void setDiscountEndTime(LocalDateTime discountEndTime) {
        this.discountEndTime = discountEndTime;
    }

    public String getGroupCode() {
        return groupCode;
    }

    public void setGroupCode(String groupCode) {
        this.groupCode = groupCode;
    }

    public int getUseCouponType() {
        return useCouponType;
    }

    public void setUseCouponType(int useCouponType) {
        this.useCouponType = useCouponType;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getGroupRemark() {
        return groupRemark;
    }

    public void setGroupRemark(String groupRemark) {
        this.groupRemark = groupRemark;
    }

    public int getInitCount() {
        return initCount;
    }

    public void setInitCount(int initCount) {
        this.initCount = initCount;
    }
}
