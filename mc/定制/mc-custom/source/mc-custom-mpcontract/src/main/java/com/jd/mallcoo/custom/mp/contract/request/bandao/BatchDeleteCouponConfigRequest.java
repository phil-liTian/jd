package com.jd.mallcoo.custom.mp.contract.request.bandao;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 批量删除券配置请求
 */
public class BatchDeleteCouponConfigRequest extends BaseMallIDRequest {
    
    @ApiModelProperty(value = "ID列表", required = true)
    private List<Long> ids;

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}