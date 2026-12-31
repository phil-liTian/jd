package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AddBaseAppTypeRequest {

    @NotNull
    private String name;

    @NotNull
    @NotEmpty
    private List<Long> roleIdList;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<Long> getRoleIdList() {
        return roleIdList;
    }

    public void setRoleIdList(List<Long> roleIdList) {
        this.roleIdList = roleIdList;
    }
}
