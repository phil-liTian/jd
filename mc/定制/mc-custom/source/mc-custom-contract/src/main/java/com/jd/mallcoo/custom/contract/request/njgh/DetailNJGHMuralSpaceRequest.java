package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - C端 壁画空间展区详情请求
 *
 * @author liuxiaoqing45
 */
public class DetailNJGHMuralSpaceRequest extends BaseMallIDRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "壁画空间展区ID", required = true)
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}