package com.jd.paas.custom.service.core.client.promotion.dto;

import java.math.BigDecimal;
import java.util.List;

public class GetOrderByOrderNoResponse {

    //
    // 摘要:
    //     ID
    public long ID;

    //
    // 摘要:
    //     项目ID
    public long MallID;

    //
    // 摘要:
    //     订单号
    public String OrderNo;

    //
    // 摘要:
    //     报名表ID
    public long SignID;

    //
    // 摘要:
    //     支付中心订单ID
    public String PayCenterOrderID;

    //
    // 摘要:
    //     活动ID
    public long PromotionID;

    //
    // 摘要:
    //     活动名称
    public String PromotionName;

    //
    // 摘要:
    //     场次ID
    public long SessionID;

    //
    // 摘要:
    //     用户ID
    public long UserID;

    //
    // 摘要:
    //     用户名
    public String UserName;

    //
    // 摘要:
    //     用户手机号
    public String Mobile;

    //
    // 摘要:
    //     订单积分
    public double Bonus;

    //
    // 摘要:
    //     优惠积分
    public double BenefitBouns;

    //
    // 摘要:
    //     订单金额
    public BigDecimal Amount;

    //
    // 摘要:
    //     优惠金额
    public BigDecimal BenefitAmout;

    //
    // 摘要:
    //     支付类型
    public Integer PayType;

    //
    // 摘要:
    //     支付渠道
    public Integer PayChannel;

    //
    // 摘要:
    //     订单状态
    public Integer OrderStatus;

    //
    // 摘要:
    //     支付状态
    public Integer PayStatus;

    //
    // 摘要:
    //     积分状态
    public Integer BonusStatus;

    //
    // 摘要:
    //     发券状态
    public Integer CouponStatus;

    //
    // 摘要:
    //     报名状态
    public Integer SignStatus;

    //
    // 摘要:
    //     数据来源[]
    public int DataSource;

    //
    // 摘要:
    //     运行状态[0:初始；1:处理中；]
    public int RunStatus;

    //
    // 摘要:
    //     未支付手动取消
    public boolean IsNotPayToCancel;

    //
    // 摘要:
    //     待审核手动取消
    public boolean IsUnAuditedToCancel;

    //
    // 摘要:
    //     创建时间
    public String CreateTime;

    //
    // 摘要:
    //     支付时间
    public String PayTime;

    //
    // 摘要:
    //     过期时间（支付时才有过期时间，15分钟+10秒）
    public String ExpireTime;

    //
    // 摘要:
    //     退款时间
    public String RefundTime;

    //
    // 摘要:
    //     修改时间
    public String UpdateTime;

    //
    // 摘要:
    //     修改人ID
    public long UpdatorID;

    //
    // 摘要:
    //     描述
    public String Desc;

    //
    // 摘要:
    //     是否付费会员订单
    public boolean IsSvip;
    //
    public List<SignSessionItem> SignSessionItems;

    public List<SignItem> SignItems;

}
