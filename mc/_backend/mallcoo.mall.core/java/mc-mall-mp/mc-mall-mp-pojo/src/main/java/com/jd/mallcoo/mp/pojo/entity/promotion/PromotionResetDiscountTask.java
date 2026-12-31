package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 资格核心回滚任务表
 */
@Data
@Document(collection = "PromotionResetDiscountTask")
public class PromotionResetDiscountTask implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 所在商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 类型
     */
    @Field("BusiType")
    private Integer busiType;

    /**
     * 场景ID
     */
    @Field("SceneID")
    private Integer sceneID;

    /**
     * 业务ID
     */
    @Field("BusinessID")
    private String businessID;

    /**
     * 唯一标识
     */
    @Field("SerialNo")
    private String serialNo;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 核销ID
     */
    @Field("RightsID")
    private String rightsID;

    /**
     * 任务状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 重试次数（默认3次）
     */
    @Field("TryCount")
    private Integer tryCount;

    /**
     * 重试次数剩余次数
     */
    @Field("RetryOverCount")
    private Integer retryOverCount;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 任务创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 重试时间
     */
    @Field("ResetTime")
    private LocalDateTime resetTime;
}