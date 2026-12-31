package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 优惠用户领取任务记录
 */
@Data
@Document(collection = "PromotionUserReceiveOrder")
public class PromotionUserReceiveOrder implements IAutoIncr<Long> {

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
     * 优惠ID
     */
    @Field("PromotionID")
    private Long promotionID;

    /**
     * 事务ID
     */
    @Field("BussinessID")
    private String bussinessID;

    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;

    /**
     * 用户名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 卡号
     */
    @Field("CardNo")
    private String cardNo;

    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 投放ID集合
     */
    @Field("PICMIDList")
    private List<Long> picmidList;

    /**
     * 用户ID
     */
    @Field("UserID")
    private Long userID;

    /**
     * 执行状态
     * <p>枚举类型: PromotionExecuteStatus</p>
     */
    @Field("ExecuteStatus")
    private Integer executeStatus;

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
     * 是否已写入hangFire 【0:未写入；1、已写入】
     */
    @Field("IsWriteToHangFire")
    private Integer isWriteToHangFire;

    /**
     * 领取时间
     */
    @Field("ReceiveTime")
    private LocalDateTime receiveTime;

    /**
     * 任务执行时间
     */
    @Field("ExecuteTime")
    private LocalDateTime executeTime;

    /**
     * 写入hangfire错误信息
     */
    @Field("WriteHangFireErr")
    private String writeHangFireErr;

    /**
     * 优惠核销核销成功返回--用于回滚优惠核心
     */
    @Field("CommPageRightsID")
    private String commPageRightsID;

    /**
     * 参数
     */
    @Field("BusinessTaskID")
    private String businessTaskID;

    /**
     * 分享人ID
     */
    @Field("BusinessShareID")
    private Long businessShareID;

    /**
     * 礼包ID
     */
    @Field("GiftPackageID")
    private Long giftPackageID;

    public PromotionUserReceiveOrder() {
        this.receiveTime = LocalDateTime.now();
        this.executeTime = LocalDateTime.now();
        this.tryCount = 3;
        this.retryOverCount = 3;
        this.isWriteToHangFire = 0;
    }
}
