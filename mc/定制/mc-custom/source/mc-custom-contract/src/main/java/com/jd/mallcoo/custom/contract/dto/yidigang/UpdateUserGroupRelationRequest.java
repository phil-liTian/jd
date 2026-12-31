package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.custom.common.utils.JsonUtil;

import java.util.List;

public class UpdateUserGroupRelationRequest {
    private String userinfoId;
    private String usergroupIds;
    private String operatorId;
    private String operatorLogin;
    @JsonIgnore
    private List<String> groupIds;

    public void setGroupIds(List<String> groupIds) {
        this.groupIds = groupIds;
    }

    public String getUserinfoId() {
        return userinfoId;
    }

    public void setUserinfoId(String userinfoId) {
        this.userinfoId = userinfoId;
    }

    public String getUsergroupIds() {
        return JsonUtil.obj2String(groupIds);
    }


    public String getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(String operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorLogin() {
        return operatorLogin;
    }

    public void setOperatorLogin(String operatorLogin) {
        this.operatorLogin = operatorLogin;
    }
}
