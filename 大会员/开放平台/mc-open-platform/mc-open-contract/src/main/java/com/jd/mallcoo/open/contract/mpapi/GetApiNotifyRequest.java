package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetApiNotifyRequest extends BasePageRequest {

    @NotNull(message = "id不能为空")
    @Min(value = 1,message = "参数错误")
    private Long id;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
