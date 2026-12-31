package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

/**
 * @Author penghaiqing3
 * @Date 2025/4/27 16:15
 * @Desc TODO
 */
public class BonusExchangeRequest extends BaseMallIDRequest {
    /**
     * 兑换项目
     */
    private String mallCode;

    /**
     * 兑换业务ID
     */
    private String businessId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 支付积分
     */
    private double paidBonus;

    /**
     * 备注
     */
    private String remark;

    public String getRemark() {
        if(StringUtils.isNotBlank(remark))
            return remark;
        return "兑换太古集团积分";
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getMallCode() {
        return mallCode;
    }

    public void setMallCode(String mallCode) {
        this.mallCode = mallCode;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public double getPaidBonus() {
        return paidBonus;
    }

    public void setPaidBonus(double paidBonus) {
        this.paidBonus = paidBonus;
    }
}
