package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;


/**
 * @Autor： ygm
 * @date： 2022/1/19
 * @description：
 */
public class UpdateWYCarOwnerInfoReq implements ICustomValidate {

    @ApiModelProperty(value = "id")
    private Long id;

    @ApiModelProperty(value = "更新类型：1代表解绑")
    private Integer updateType;

    @Override
    public String validate() {
        if (this.id == null) {
            throw new BizException(-1, "请传入ID信息");
        }
        if (this.updateType == null) {
            throw new BizException(-1, "更新类型不能为空");
        }
        return null;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }
}
