package com.jd.paas.custom.mp.contract.request.rental;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

@Data
public class ShopRentalApplyRequest extends BasePageRequest {

    @ApiModelProperty(value = "品牌名称")
    private String companyName;

    @ApiModelProperty(value = "关注类型")
    private Integer followType;

    @ApiModelProperty(value = "申请提交时间 开始")
    private String createTimeStart;

    @ApiModelProperty(value = "申请提交时间 结束")
    private String createTimeEnd;
}
