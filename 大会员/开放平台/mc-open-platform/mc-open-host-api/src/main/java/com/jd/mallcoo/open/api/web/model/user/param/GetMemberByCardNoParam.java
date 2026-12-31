package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过会员卡号获取会员信息参数
 */
@Data
public class GetMemberByCardNoParam {
    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;
}
