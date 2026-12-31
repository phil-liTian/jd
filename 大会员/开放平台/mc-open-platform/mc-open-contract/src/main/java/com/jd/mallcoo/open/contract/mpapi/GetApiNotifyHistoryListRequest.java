package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class GetApiNotifyHistoryListRequest {

    @NotBlank
    private String code;

    @NotNull
    private Long id;

    public String getCode() {
        return this.code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
