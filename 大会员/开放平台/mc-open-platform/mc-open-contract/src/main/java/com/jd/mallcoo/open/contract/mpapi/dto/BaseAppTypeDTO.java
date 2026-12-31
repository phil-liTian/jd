package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class BaseAppTypeDTO {

    /**
     * 主键，权限ID
     */
    private long id;

    /**
     * 应用类型名称
     */
    private String name;

    /**
     * 状态
     */
    private Integer state;

    /**
     * 关联角色id列表
     */
    private List<Long> roleIdList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getState() {
        return state;
    }

    public void setState(Integer state) {
        this.state = state;
    }

    public List<Long> getRoleIdList() {
        return roleIdList;
    }

    public void setRoleIdList(List<Long> roleIdList) {
        this.roleIdList = roleIdList;
    }
}
