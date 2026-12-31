package com.jd.mallcoo.open.api.web.model.user.v2.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * [根据手机号+验证码获取积分明细接口]参数
 *
 * @author converted from C#
 */
@Data
public class GetScoreRecordParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 用户卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 用户在当前【开发者账号+项目(集团)】下的唯一标识(相当于用户ID)
     */
    @JsonProperty("OpenUserID")
    private String openUserID;

    /**
     * 页数
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex = 1;

    /**
     * 每页条数
     */
    @JsonProperty("PageSize")
    private Integer pageSize = 10;
}
