package com.jd.mallcoo.custom.contract.request.hjLease;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询物品租借列表请求
 * 通过 Client 调用 .NET 项目的 LeaseItemsByUID 接口，UID 由入参传入
 */
public class HJQueryLeaseItemsRequest extends BaseMallIDRequest {

    private long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}