package com.jd.mallcoo.mall.pojo;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author damon
 * @date 2020-08-14
 */
@Data
@Document(collection = "Shop")
public class Shop extends EntityBase {

    /**
     * 商场id
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商户名称对应的拼音
     */
    @Field("PinYin")
    private String pinyin;

    /**
     * 商户名称
     */
    @Field("Name")
    private String name;

    /**
     * 商户别名
     */
    @Field("SecondaryName")
    private String subName;

    /**
     * 地址
     */
    @Field("Address")
    private String address;

    /**
     * 商户类型
     */
    @Field("ShopType")
    private int shopType;

    /**
     * 一级业态id
     */
    @Field("CommercialTypeID")
    private int commercialTypeId;

    /**
     * 一级业态名称
     */
    @Field("CommercialTypeName")
    private String commercialTypeName;

    /**
     * 二级业态id
     */
    @Field("SubCommercialTypeID")
    private int subCommercialTypeId;

    /**
     * 二维业态名称
     */
    @Field("SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 商户logo
     */
    @Field("Logo")
    private String logo;

    /**
     * 商户图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 商户联系电话
     */
    @Field("Telphone")
    private String telephone;

    /**
     * 面积
     */
    @Field("Area")
    private double area;

    /**
     * 自定义编号
     */
    @Field("ShopCode")
    private String shopCode;
}
