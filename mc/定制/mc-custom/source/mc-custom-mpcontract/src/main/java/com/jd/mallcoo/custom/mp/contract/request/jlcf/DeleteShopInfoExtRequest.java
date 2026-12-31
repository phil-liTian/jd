package com.jd.mallcoo.custom.mp.contract.request.jlcf;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
public class DeleteShopInfoExtRequest extends BaseMallIDRequest {

    @JsonProperty("Ids")
    private List<String> ids;

    public List<String> getIds() {
        return ids;
    }

    public void setIds(List<String> ids) {
        this.ids = ids;
    }
}
