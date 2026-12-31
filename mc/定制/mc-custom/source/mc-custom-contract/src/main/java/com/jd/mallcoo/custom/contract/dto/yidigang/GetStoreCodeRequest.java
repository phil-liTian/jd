package com.jd.mallcoo.custom.contract.dto.yidigang;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class GetStoreCodeRequest extends BaseMallIDRequest {
    private Integer shopId;

    public Integer getShopId() {
        return shopId;
    }

    public void setShopId(Integer shopId) {
        this.shopId = shopId;
    }

    @Override
    public String validate() {
        if(shopId==null||shopId<=0){
            return "商户id不能为空";
        }
        return null;
    }
}
