package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 商品页面组件
 * 对应C#: ShopGoodsPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ShopGoodsPageItem")
public class ShopGoodsPageItem extends BasePageItem {

    public ShopGoodsPageItem() {
        setPageAsse(PageAsse.Shop_Goods.getCode());
    }

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 上边距等css元素
     */
    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;

    /**
     * 是否显示标题
     */
    @Field("IsShowTitle")
    @JsonProperty("IsShowTitle")
    private Boolean isShowTitle = true;

    /**
     * 标题样式【0、无；1、一个标题；2、多个标题切换】
     */
    @Field("TitleStyle")
    @JsonProperty("TitleStyle")
    private Integer titleStyle = 1;

    /**
     * 是否打开更多
     */
    @Field("IsOpenMore")
    @JsonProperty("IsOpenMore")
    private Boolean isOpenMore = true;

    /**
     * 样式选中【一行几个】
     */
    @Field("StyleChoise")
    @JsonProperty("StyleChoise")
    private Integer styleChoise = 2;

    /**
     * 展示效果【1、平铺；2、向左滑动】
     */
    @Field("ShowEffect")
    @JsonProperty("ShowEffect")
    private Integer showEffect = 1;

    /**
     * 展示行数
     */
    @Field("ShowLineCount")
    @JsonProperty("ShowLineCount")
    private Integer showLineCount = 2;

    /**
     * 展示商品个数
     */
    @Field("ShowGoodsCount")
    @JsonProperty("ShowGoodsCount")
    private Integer showGoodsCount = 12;

    /**
     * 数据来源【1、团购；2、电商】
     */
    @Field("ProductDataSource")
    @JsonProperty("ProductDataSource")
    private Integer productDataSource = 2;

    /**
     * 是否展示商品名称
     */
    @Field("IsShowGoodsName")
    @JsonProperty("IsShowGoodsName")
    private Boolean isShowGoodsName = true;

    /**
     * 是否展示商品价格
     */
    @Field("IsShowGoodsPrice")
    @JsonProperty("IsShowGoodsPrice")
    private Boolean isShowGoodsPrice = true;

    /**
     * 商品售价颜色
     */
    @Field("GoodsPriceColor")
    @JsonProperty("GoodsPriceColor")
    private String goodsPriceColor = "rgba(239,17,17,1)";

    /**
     * 是否展示商品划线价
     */
    @Field("IsShowScribingPrice")
    @JsonProperty("IsShowScribingPrice")
    private Boolean isShowScribingPrice = true;

    /**
     * 是否展示优惠标签【电商】
     */
    @Field("IsShowDiscountTab")
    @JsonProperty("IsShowDiscountTab")
    private Boolean isShowDiscountTab = true;

    /**
     * 是否展示倒计时【团购】
     */
    @Field("IsShowCountDown")
    @JsonProperty("IsShowCountDown")
    private Boolean isShowCountDown = false;

    /**
     * 是否展示按钮【电商】
     */
    @Field("IsShowButton")
    @JsonProperty("IsShowButton")
    private Boolean isShowButton = true;

    /**
     * 按钮图片【电商】
     */
    @Field("ButtonImg")
    @JsonProperty("ButtonImg")
    private String buttonImg;

    /**
     * 商品分类集合
     */
    @Field("GoodsCategoryItems")
    @JsonProperty("GoodsCategoryItems")
    private List<GoodsCategory> goodsCategoryItems;




}
