package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

public class AddBasicDataRequest {

    /**
     * code
     */
    @NotNull(message = "code不能为空")
    private String code;

    /**
     * 名称
     */
    @NotNull(message = "名称不能为空")
    private String name;

    /**
     * 描述
     */
    @NotNull(message = "描述不能为空")
    private String desc;

    /**
     * 父节点ID
     */
    @NotNull(message = "parentId不能为空")
    private Long parentId;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }
}
