package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

public class DeleteShopOrProductRequest extends BaseMallIDRequest {

    //选择ID
    private Long selectID;

    //1:商户  2:商品
    private Integer type;

    private Integer status;

    public Long getSelectID() {
        return selectID;
    }

    public void setSelectID(Long selectID) {
        this.selectID = selectID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
