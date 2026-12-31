package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

@EqualsAndHashCode(callSuper = true)
@Data
@Document(collection = "GroupItem")
public class GroupItem extends IncBaseEntity {

    /**
     * 团购Id
     */
    @Field("TuanId")
    private Long tuanId;

    /**
     * 参团状态
     */
    @Field("OfferedStatus")
    private Integer offeredStatus;

    /**
     * 拼团状态
     */
    @Field("GroupStatus")
    private Integer groupStatus;

    /**
     * 订单号
     */
    @Field("OrderId")
    private String orderId;

    /**
     * 拼团ID
     */
    @Field("GroupId")
    private Long groupId;

    /**
     * 商场Id
     */
    @Field("MallId")
    private Long mallId;

    /**
     * 用户Id
     */
    @Field("UserId")
    private Long userId;

    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 用户身份(团长或者团员)
     */
    @Field("IdentityType")
    private Integer identityType;

    /**
     * 参团成功时间
     */
    @Field("OffertdSuccessTime")
    private LocalDateTime offertdSuccessTime;

    /**
     * 参团失败时间
     */
    @Field("OfferedFailedTime")
    private LocalDateTime offeredFailedTime;
}
