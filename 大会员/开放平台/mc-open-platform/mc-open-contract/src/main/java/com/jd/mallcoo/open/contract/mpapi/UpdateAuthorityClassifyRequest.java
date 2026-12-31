package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class UpdateAuthorityClassifyRequest {

    /**
     * 主键，权限分类ID
     */
    @NotNull
    private Long id;

    /**
     * 等级ID(一级这里存0，如果是二级这里就存放一级的ID)
     */
    private int level;

    /**
     * 权限分类名称
     */
    @NotNull
    private String name;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
