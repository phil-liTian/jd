package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("通过发券ID查询券模板信息 传入参数")
public class GetCardVoucherRuleBySCIIDParam {

    @ApiModelProperty(value = "发券ID", required = true)
    private String SCIID;

    @ApiModelProperty(value = "发券渠道 1：猫管家 2：小票二维码", required = true)
    private int Type;

    public String getSCIID() {
        return SCIID;
    }

    public void setSCIID(String sCIID) {
        SCIID = sCIID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int type) {
        Type = type;
    }
}
