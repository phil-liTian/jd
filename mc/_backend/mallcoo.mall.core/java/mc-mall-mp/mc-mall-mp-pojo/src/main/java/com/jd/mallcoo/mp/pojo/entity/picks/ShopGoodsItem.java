package com.jd.mallcoo.mp.pojo.entity.picks;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户商品项
 * 对应 .NET: ShopGoodsItem (Repository 存在但实体未定义，此处为兼容性创建)
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "ShopGoodsItem")
public class ShopGoodsItem extends BaseCommonEntity {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @Field("MallID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 商品名称
     */
    @Field("Name")
    @JsonProperty("Name")
    private String name;

    /**
     * 商品图片
     */
    @Field("Photo")
    @JsonProperty("Photo")
    private String photo;

    /**
     * 商品价格
     */
    @Field("Price")
    @JsonProperty("Price")
    private Double price;

    /**
     * 商品状态
     */
    @Field("Status")
    @JsonProperty("Status")
    private Integer status;
}
