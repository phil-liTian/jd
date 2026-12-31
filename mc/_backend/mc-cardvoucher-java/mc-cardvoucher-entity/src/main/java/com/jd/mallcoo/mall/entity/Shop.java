package com.jd.mallcoo.mall.entity;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

@Data
@Document(
        collection = "Shop"
)
public class Shop {
    @Id
    @AutoIncKey
    private long id;
    @Field("Name")
    private String name;
    @Field("SecondaryName")
    private String secondaryName;
    @Field("SearchNum")
    private String searchNum;
    @Field("MallID")
    private long mallID;
    @Field("PinYin")
    private String pinYin;
    @Field("ShopCode")
    private String shopCode;
    @Field("CommercialTypeID")
    private Integer commercialTypeID;
    @Field("CommercialTypeName")
    private String commercialTypeName;
    @Field("SubCommercialTypeID")
    private Integer subCommercialTypeID;
    @Field("SubCommercialTypeName")
    private String subCommercialTypeName;
    @Field("ShopType")
    private Integer shopType = 1;
    @Field("ShopMode")
    private Integer shopMode = 1;
    @Field("ShopLeaseType")
    private Integer shopLeaseType;
    @Field("Logo")
    private String logo;
    @Field("Photo")
    private String photo;
    @Field("Photos")
    private List<String> photos;
    @Field("Status")
    private Integer status;
}
