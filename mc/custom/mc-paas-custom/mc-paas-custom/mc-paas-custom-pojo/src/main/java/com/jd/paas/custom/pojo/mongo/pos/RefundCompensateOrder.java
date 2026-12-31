package com.jd.paas.custom.pojo.mongo.pos;

import com.jd.paas.custom.pojo.mongo.base.BaseEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 16:45
 * @Desc 退款补偿订单
 */
@Document(collection = "RefundCompensateOrder")
@Data
public class RefundCompensateOrder extends BaseEntity {
    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 订单编号(自动生成)
     */
    private String orderNo;

    /**
     * 交易单ID
     */
    private String tradeId;

    /**
     * 订单流水号
     */
    private String tradeSerialNo;

    /**
     * 消费商户
     */
    private Long shopId;

    /**
     * 消费商户名称
     */
    private String shopName;

    /**
     * 消费金额
     */
    private double amount;

    /**
     * 消费时间
     */
    private LocalDateTime consumeTime;

    /**
     * 用户id
     */
    private long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 满赠补偿信息
     */
    private List<ImsRightsEntity> imsRightsList;

    /**
     * 补偿积分详情
     */
    private CompensateBonusEntity compensateBonus;

    /**
     * 订单状态
     */
    private Integer compensateStatus;

    /**
     * 参考金额
     */
    private double estimateAmount;

    /**
     * 实付金额
     */
    private double realAmount;

    /**
     * 0:None
     * 1:待支付
     * 2:支付中
     * 3:支付完成
     * 4:交易关闭
     */
    private int payStatus = 1;

    /**
     * 支付信息
     */
    private PayInfoEntity payInfo;

    /**
     * 补偿备注
     */
    private String compensateRemark;
}
