package com.jd.mallcoo.mp.pojo.entity.promotion;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员领取限制
 */
@Data
public class MemberLimit {

    /**
     * 是否有领取限制
     */
    @Field("IsGetLimit")
    private Boolean isGetLimit;

    /**
     * 领取限制类型：1|限定会员等级，2|指定会员专享
     */
    @Field("LimitType")
    private Integer limitType;

    /**
     * 会员卡类型IDList
     */
    @Field("MallCardTypeIDList")
    private List<Long> mallCardTypeIDList;

    /**
     * 会员卡类型名称,逗号分隔
     */
    @Field("MallCardTypeName")
    private String mallCardTypeName;

    /**
     * 注册开卡开始时间
     */
    @Field("RegisterTimeStart")
    private LocalDateTime registerTimeStart;

    /**
     * 注册开卡结束时间
     */
    @Field("RegisterTimeEnd")
    private LocalDateTime registerTimeEnd;
}
