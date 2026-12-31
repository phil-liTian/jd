package com.jd.mallcoo.open.contract.service;

import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class GetOpenUserByOpenUidsRequest {

    /**
     * 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     */
    @NotEmpty
    private List<String> openUserIdList;

    public List<String> getOpenUserIdList() {
        return openUserIdList;
    }

    public void setOpenUserIdList(List<String> openUserIdList) {
        this.openUserIdList = openUserIdList;
    }
}
