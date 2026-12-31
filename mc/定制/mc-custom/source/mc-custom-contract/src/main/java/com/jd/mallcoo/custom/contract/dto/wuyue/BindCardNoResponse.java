package com.jd.mallcoo.custom.contract.dto.wuyue;

public class BindCardNoResponse {
    /**
     * 是否成功
     */
    private Boolean ok;
    /**
     * 绑定id
     */
    private  Long id;

    public Boolean getOk() {
        return ok;
    }

    public void setOk(Boolean ok) {
        this.ok = ok;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
