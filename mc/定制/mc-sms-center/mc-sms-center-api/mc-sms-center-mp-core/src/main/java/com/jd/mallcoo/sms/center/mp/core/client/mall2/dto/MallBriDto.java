package com.jd.mallcoo.sms.center.mp.core.client.mall2.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-06-18
 */
public class MallBriDto {
    @ApiModelProperty("商场ID")
    private long id;
    @ApiModelProperty("商场名称")
    private String name;
    @ApiModelProperty("数据状态 删除|-1,冻结|0,正常|1")
    private int status;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
