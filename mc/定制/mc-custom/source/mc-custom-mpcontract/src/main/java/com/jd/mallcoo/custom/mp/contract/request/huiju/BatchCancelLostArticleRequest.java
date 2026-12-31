package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 批量取消
 * @author liuxiaoqing45
 * @date 2022-05-10
 */
public class BatchCancelLostArticleRequest extends BaseMallIDRequest {
    @ApiModelProperty(value = "Ids",name = "Ids")
    @JsonProperty("Ids")
    private List<Long> ids;

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}
