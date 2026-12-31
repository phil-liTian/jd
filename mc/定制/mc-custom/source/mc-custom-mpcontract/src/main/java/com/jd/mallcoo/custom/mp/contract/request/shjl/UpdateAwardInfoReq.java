package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Autor： ygm
 * @date： 2022/3/7
 * @description：
 */
public class UpdateAwardInfoReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "更新类型 1：结算")
    private Integer updateType;

    @ApiModelProperty(value = "ID")
    private Long id;

    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        if (this.updateType == null) {
            throw new BizException(-1, "更新类型不能为空");
        }
        if (this.id == null) {
            throw new BizException(-1, "id不能为空");
        }
        return null;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
