package com.jd.mallcoo.custom.contract.base;

import java.util.Map;

public class UpdateMemberParam extends MemberInfoParam {
    /**
     * 更新会员指令
     */
    private Integer UpdateAction ;

    /**
     * 修改的信息
     */
    private Map<String, String> Dic ;

    public Integer getUpdateAction() {
        return UpdateAction;
    }

    public void setUpdateAction(Integer updateAction) {
        UpdateAction = updateAction;
    }

    public Map<String, String> getDic() {
        return Dic;
    }

    public void setDic(Map<String, String> dic) {
        Dic = dic;
    }
}
