package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 大礼包
 */
@Data
@Document(collection = "GiftPackage")
public class GiftPackage {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所在商城ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 优惠关联ID
     */
    @Field("PID")
    private Long pid;

    /**
     * 是否开启礼包
     */
    @Field("IsOpenPackage")
    private Boolean isOpenPackage;

    /**
     * 有效期开始时间
     */
    @Field("StartDate")
    private LocalDateTime startDate;

    /**
     * 有效期结束时间
     */
    @Field("EndDate")
    private LocalDateTime endDate;

    /**
     * 礼包领取条件
     * <p>枚举类型: GetCondition</p>
     */
    @Field("GetCondition")
    private Integer getCondition;

    /**
     * 状态
     * <p>枚举类型: Status</p>
     */
    @Field("Status")
    private Integer status;

    /**
     * 礼包类型
     * <p>枚举类型: GiftPackageType</p>
     */
    @Field("GiftPackageType")
    private Integer giftPackageType;

    /**
     * 可显示领取天数（领取有效期）
     */
    @Field("GetDays")
    private Integer getDays;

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

    public GiftPackage() {
        this.createTime = LocalDateTime.now();
        this.updateTime = LocalDateTime.now();
        this.status = 1; // Status.Normal
    }
}
