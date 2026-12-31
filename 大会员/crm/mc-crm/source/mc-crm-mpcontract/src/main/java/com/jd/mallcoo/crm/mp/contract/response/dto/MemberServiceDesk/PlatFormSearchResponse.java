package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 平台ID查询会员 DTO
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "平台ID查询会员 DTO")
public class PlatFormSearchResponse {
    /**
     * 会员客服台配置
     */
    @ApiModelProperty("会员客服台配置")
    private MemberServiceDeskConfigDto config;


}
