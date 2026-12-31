package com.jd.paas.custom.mp.contract.request.page;

public class TemplateListRequest extends BasePageRequestV2 {
    private String name;
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
