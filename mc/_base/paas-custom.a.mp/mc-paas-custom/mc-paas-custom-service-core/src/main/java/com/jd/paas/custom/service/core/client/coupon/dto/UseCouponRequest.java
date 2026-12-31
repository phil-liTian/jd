package com.jd.paas.custom.service.core.client.coupon.dto;

import java.util.List;


public class UseCouponRequest {

    //
    // 摘要:
    //     项目ID【必传】
    public Long MallID;
    //
    // 摘要:
    //     项目名称【必传】
    public String MallName;
    //
    // 摘要:
    //     核销商户ID【商户核销时必填】
    public Long UseShopID;
    //
    // 摘要:
    //     核销商户名称【商户核销时必填】
    public String UseShopName;
    //
    // 摘要:
    //     是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
    public Boolean IsAllSuccess;
    //
    // 摘要:
    //     核销来源【必传】
    public Integer ChangeChannel;
    //
    // 摘要:
    //     变更平台【必传】
    public Integer ChangePlatform;
    //
    // 摘要:
    //     核销详情集合【必传】
    public List<UseCouponInputModel> UseInfoList;
    //
    // 摘要:
    //     核销人ID【必传】
    public Long OperatorID;
    //
    // 摘要:
    //     核销人名称【必传】
    public String OperatorName;
    //
    // 摘要:
    //     POS机编号【选填】
    public String POSID;
    //
    // 摘要:
    //     流水号【选填】
    public String TradeSerialNo;
    //
    // 摘要:
    //     订单编号【选填】
    public String OrderNo;
    //
    // 摘要:
    //     第三方核销人【选填】
    public String ThirdOperator;

    /**
     * 核销金额
     */
    public Double orderAmount;
}
