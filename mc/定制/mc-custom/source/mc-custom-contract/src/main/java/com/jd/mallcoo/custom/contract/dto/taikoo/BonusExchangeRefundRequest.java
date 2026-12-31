package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

/**
 * @Author penghaiqing3
 * @Date 2025/4/27 16:15
 * @Desc TODO
 */
public class BonusExchangeRefundRequest extends BaseMallIDRequest {
    /**
     * 兑换项目
     */
    private String mallCode;

    /**
     * 兑换业务ID
     */
    private String businessId;

    private String refundBusinessId;

    /**
     * 备注
     */
    private String remark;

    public String getRemark() {
        if(StringUtils.isNotBlank(remark))
            return remark;
        return "兑换太古集团积分退还";
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getRefundBusinessId() {
        return refundBusinessId;
    }

    public void setRefundBusinessId(String refundBusinessId) {
        this.refundBusinessId = refundBusinessId;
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
}
