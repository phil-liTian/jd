package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 积分记录
 */
@Data
public class BonusRecord {

    /**
     * 扣除的积分
     */
    @Field("Bonus")
    private BigDecimal bonus;

    /**
     * 是否返成功回了积分当排号取消
     */
    @Field("IsRevertWhenCancel")
    private Boolean isRevertWhenCancel;

    /**
     * 是否返成功回了积分当排号失败
     */
    @Field("IsRevertWhenFailed")
    private Boolean isRevertWhenFailed;

    /**
     * 扣减积分备注
     */
    @Field("ReduceRemark")
    private String reduceRemark;

    /**
     * 积分返还备注
     */
    @Field("RevertRemark")
    private String revertRemark;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;
}
