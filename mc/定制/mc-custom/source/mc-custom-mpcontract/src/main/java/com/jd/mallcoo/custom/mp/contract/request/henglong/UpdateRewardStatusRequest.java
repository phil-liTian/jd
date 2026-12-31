package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateRewardStatusRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 状态
     * -1：删除
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "状态")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @ApiModelProperty(value = "奖赏数量变动")
    private Integer numberChange;

    public Integer getNumberChange() {
        return numberChange;
    }

    public void setNumberChange(Integer numberChange) {
        this.numberChange = numberChange;
    }
}
