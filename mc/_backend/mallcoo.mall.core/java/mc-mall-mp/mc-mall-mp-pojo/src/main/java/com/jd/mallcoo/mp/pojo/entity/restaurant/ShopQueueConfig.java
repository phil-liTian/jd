package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商户排队配置
 */
@Data
@Document(collection = "ShopQueueConfig")
public class ShopQueueConfig {

    /**
     * 自增主键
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
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 商户名称
     */
    @Field("ShopName")
    private String shopName;

    /**
     * 第三方商户ID
     */
    @Field("ThirdPartyShopID")
    private String thirdPartyShopID;

    /**
     * 营业时间段1
     */
    @Field("OperationTime1")
    private String operationTime1;

    /**
     * 营业时间段2
     */
    @Field("OperationTime2")
    private String operationTime2;

    /**
     * 营业时间类型
     * <p>枚举类型: OperatingType</p>
     */
    @Field("OperatingType")
    private Integer operatingType;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 记录创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 记录创建人ID
     */
    @Field("CreatorID")
    private Long creatorID;

    /**
     * 创建人
     */
    @Field("Creator")
    private String creator;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;
}
