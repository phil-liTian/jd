package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.ArrayList;
import java.util.List;

/**
 * 瀑布流控件
 * 对应C#: FlowPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "FlowPageItem")
public class FlowPageItem extends BasePageItem {

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /**
     * 标题图片地址
     */
    @Field("TitlePhoto")
    @JsonProperty("TitlePhoto")
    private String titlePhoto;

    /**
     * 按钮图片地址
     */
    @Field("BtnPhoto")
    @JsonProperty("BtnPhoto")
    private String btnPhoto;

    /**
     * 分类父级ID
     */
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryID;

    /**
     * 分类子集ID
     */
    @Field("SubCategoryID")
    @JsonProperty("SubCategoryID")
    private Long subCategoryID;

    /**
     * 展示数量
     */
    @Field("ExhibitNum")
    @JsonProperty("ExhibitNum")
    private Long exhibitNum;

    /**
     * CSS属性集，目前有图片圆角与描边
     */
    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;

    /**
     * 商品展示样式【默认展示两个,兼容之前的数据，如果等于0或者等于DBNull都算是一行展示两个，其他的按数字表示】
     */
    @Field("ProductDisplayStyle")
    @JsonProperty("ProductDisplayStyle")
    private Integer productDisplayStyle;

    /**
     * 数据来源【1、团购；2、电商】
     */
    @Field("ProductDataSource")
    @JsonProperty("ProductDataSource")
    private Integer productDataSource;

    /**
     * 商品展示类型【默认等于2展示二级分类的所有精选分类；等于1时展示一级分类;等于3时展示精选商品聚合分类】
     */
    @Field("ProductShowType")
    @JsonProperty("ProductShowType")
    private Integer productShowType;

    /**
     * 精选商品聚合分类ID
     */
    @Field("ShoppingChoiseClassify")
    @JsonProperty("ShoppingChoiseClassify")
    private String shoppingChoiseClassify;

    /**
     * 是否打开支付即积分
     */
    @Field("IsOpenDefray")
    @JsonProperty("IsOpenDefray")
    private Boolean isOpenDefray;

    /**
     * 支持的应用集合
     */
    @Field("SupportApplyList")
    @JsonProperty("SupportApplyList")
    private List<Integer> supportApplyList;

    /**
     * 支付宝MallID
     */
    @Field("AlipayMallID")
    @JsonProperty("AlipayMallID")
    private String alipayMallID;

    public FlowPageItem() {
        this.productDisplayStyle = 2;
        this.productDataSource = 2;
        this.productShowType = 2;
        this.attributes = new ArrayList<>();
        this.supportApplyList = new ArrayList<>();
    }

    public FlowPageItem(Integer pageAsseCode) {
        this.productDisplayStyle = 2;
        this.productDataSource = 2;
        this.productShowType = 2;
        this.attributes = new ArrayList<>();
        this.supportApplyList = new ArrayList<>();
        if (pageAsseCode != null) {
            setPageAsse(pageAsseCode);
        }
    }
}
