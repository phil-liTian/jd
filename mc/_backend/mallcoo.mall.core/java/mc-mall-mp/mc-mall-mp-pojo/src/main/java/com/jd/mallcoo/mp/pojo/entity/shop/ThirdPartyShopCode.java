package com.jd.mallcoo.mp.pojo.entity.shop;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 第三方开发者商户编号
 */
@Data
@Document(collection = "ThirdPartyShopCode")
public class ThirdPartyShopCode implements IAutoIncr<Long> {

    /**
     * 主键ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 是否为内联
     */
    @Field("IsInline")
    private Boolean isInline;

    /**
     * 开发者ID
     */
    @Field("DevID")
    private Long devID;

    /**
     * 第三方系统类型ID
     */
    @Field("TPSTID")
    private String tpstid;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 第三方商户代码
     */
    @Field("ThirdPartyCode")
    private String thirdPartyCode;

    /**
     * 是否删除
     */
    @Field("IsDel")
    private Boolean isDel;

    /**
     * 创建人ID
     */
    @Field("CreateID")
    private Long createID;

    /**
     * 创建人名称
     */
    @Field("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @Field("UpdateID")
    private Long updateID;

    /**
     * 最后修改人名称
     */
    @Field("UpdateName")
    private String updateName;

    /**
     * 最后修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}