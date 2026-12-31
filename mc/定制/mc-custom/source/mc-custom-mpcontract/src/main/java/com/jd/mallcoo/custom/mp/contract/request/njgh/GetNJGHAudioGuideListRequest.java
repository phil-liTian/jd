package com.jd.mallcoo.custom.mp.contract.request.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - 语音讲解点位列表分页请求（后台管理）
 *
 * @author liuxiaoqing45
 */
@ApiModel
public class GetNJGHAudioGuideListRequest extends BasePageRequest {

    /**
     * 语音讲解名称（模糊搜索，可空）
     */
    @ApiModelProperty(value = "语音讲解名称（模糊搜索，可空）")
    private String name;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}