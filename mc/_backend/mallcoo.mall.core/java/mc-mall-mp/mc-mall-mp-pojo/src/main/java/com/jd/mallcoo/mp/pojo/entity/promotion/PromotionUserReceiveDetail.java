package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 优惠领取详细
 */
@Data
@Document(collection = "PromotionUserReceiveDetail")
public class PromotionUserReceiveDetail implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 优惠领取任务表ID
     */
    @Field("OrderID")
    private Long orderID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 优惠ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 优惠名称
     */
    @Field("PromotionName")
    private String promotionName;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 用户名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 手机号
     */
    @Field("UserMobile")
    private String userMobile;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmid;

    /**
     * 优惠图片
     */
    @Field("Photo")
    private String photo;

    /**
     * 券名称
     */
    @Field("CVRName")
    private String cvrName;

    /**
     * 领取状态
     * <p>枚举类型: PromotionExecuteStatus</p>
     */
    @Field("ReceiveStatus")
    private Integer receiveStatus;

    /**
     * 优惠领取时间
     */
    @Field("ReceiveTime")
    private LocalDateTime receiveTime;

    /**
     * 优惠发放时间
     */
    @Field("SendTime")
    private LocalDateTime sendTime;

    /**
     * 失败原因
     */
    @Field("ErrMess")
    private String errMess;

    public PromotionUserReceiveDetail() {
        this.receiveTime = LocalDateTime.now();
    }
}
