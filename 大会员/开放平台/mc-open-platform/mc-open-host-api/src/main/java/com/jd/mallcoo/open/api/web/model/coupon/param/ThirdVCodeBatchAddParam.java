package com.jd.mallcoo.open.api.web.model.coupon.param;

import com.jd.mallcoo.open.api.web.model.coupon.entity.VCode;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 上传第三方券码参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ThirdVCodeBatchAddParam {

    /**
     * 需要导入第三方券码的券规则编号【必填】
     */
    @JsonProperty("CardVoucherRuleNo")
    private String cardVoucherRuleNo;

    /**
     * 需要导入的第三方券码集合【必填】
     */
    @JsonProperty("VCodeList")
    private List<VCode> vCodeList;
}
