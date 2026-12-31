package com.jd.mallcoo.custom.mp.contract.response.zhgjt;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 身份展示配置列表响应
 *
 * 返回所有可用身份类型及其展示配置（含未配置的）
 */
public class IdentityDisplayConfigListResponse {

    @ApiModelProperty(value = "配置列表（包含所有可用身份类型）")
    private List<IdentityDisplayConfigItemDto> list;

    public List<IdentityDisplayConfigItemDto> getList() { return list; }
    public void setList(List<IdentityDisplayConfigItemDto> list) { this.list = list; }
}
