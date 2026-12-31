package com.jd.mallcoo.custom.mp.contract.request.hjactivity;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 修改场次库存请求
 */
@ApiModel("修改场次库存请求")
public class UpdateSessionQuotaRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "场次ID", required = true)
    private Long id;

    @ApiModelProperty(value = "变更库存", required = true)
    private Integer updateQuota;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getUpdateQuota() {
        return updateQuota;
    }

    public void setUpdateQuota(Integer updateQuota) {
        this.updateQuota = updateQuota;
    }
}