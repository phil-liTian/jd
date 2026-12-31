package com.jd.mallcoo.custom.contract.request.suning;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

/**
 * @author : penghaiqing3
 * @date : 2024/6/7 15:49
 * @desc : 文件描述
 */
public class VerifyCouponRequest extends BaseMallIDRequest {
    /**
     * 手机号
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 券码
     */
    private String vCode;

    /**
     * 开发者商户id
     */
    private String devShopId;

    /**
     * 开发者应用ID
     */
    private String appId;

    /**
     * 订单号
     */
    private String orderNo;

    /**
     * 订单金额(元)
     */
    private Double amount;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getDevShopId() {
        return devShopId;
    }

    public void setDevShopId(String devShopId) {
        this.devShopId = devShopId;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    @Override
    public String validate() {
        if(StringUtils.isBlank(mobile)&&StringUtils.isBlank(cardNo)){
            return "手机号与会员卡号不能都为空";
        }
        if(StringUtils.isBlank(orderNo)){
            return "pos单号不能为空";
        }
        if(StringUtils.isBlank(devShopId)){
            return "开发者商户编号不能为空";
        }
        if(StringUtils.isBlank(vCode)){
            return "券码不能为空";
        }
        return super.validate();
    }
}
