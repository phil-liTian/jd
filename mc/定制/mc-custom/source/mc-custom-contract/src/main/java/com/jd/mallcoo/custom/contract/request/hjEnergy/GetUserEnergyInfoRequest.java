package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;


public class GetUserEnergyInfoRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "无账户是否激活")
    private boolean createNew;

    public boolean isCreateNew() {
        return createNew;
    }

    public void setCreateNew(boolean createNew) {
        this.createNew = createNew;
    }
}
