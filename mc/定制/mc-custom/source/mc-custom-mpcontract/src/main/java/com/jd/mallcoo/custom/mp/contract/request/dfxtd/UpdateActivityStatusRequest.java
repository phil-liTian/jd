package com.jd.mallcoo.custom.mp.contract.request.dfxtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateActivityStatusRequest extends BaseMallIDRequest {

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
     * 卡状态
     * -1: 删除
     *  1：上架
     *  2：下架
     */
    @ApiModelProperty(value = "卡状态 * -1: 删除*  1：上架*  2：下架")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

}
