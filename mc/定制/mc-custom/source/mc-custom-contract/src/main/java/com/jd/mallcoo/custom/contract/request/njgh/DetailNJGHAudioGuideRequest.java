package com.jd.mallcoo.custom.contract.request.njgh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 南京光环来宾楼 - C端 语音讲解点位详情请求
 *
 * @author liuxiaoqing45
 */
public class DetailNJGHAudioGuideRequest extends BaseMallIDRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "讲解点位ID", required = true)
    private Long id;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
}