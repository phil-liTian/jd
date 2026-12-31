package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-09-26
 */
public class AuditArticleRequest extends UpdateStatusRequest {
    /**
     * 提交并返回：1，
     * 提交并继续：2，
     * 不填默认是1
     */
    @JsonProperty(value = "Type")
   private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
