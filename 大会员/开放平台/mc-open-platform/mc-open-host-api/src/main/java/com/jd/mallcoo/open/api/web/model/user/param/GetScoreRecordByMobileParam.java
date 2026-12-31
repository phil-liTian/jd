package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 获取积分明细参数
 */
@Data
public class GetScoreRecordByMobileParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 验证码
     */
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 是否验证验证码
     */
    @JsonProperty("CheckVCode")
    private Boolean checkVCode = false;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页数量
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;
}
