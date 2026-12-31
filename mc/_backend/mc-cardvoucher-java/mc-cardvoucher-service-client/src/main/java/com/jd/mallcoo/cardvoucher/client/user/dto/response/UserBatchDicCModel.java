package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import java.util.Map;

public class UserBatchDicCModel {
    private Map<String, UserBatchCModel> UserBatchDic;

    public UserBatchDicCModel() {
    }

    public Map<String, UserBatchCModel> getUserBatchDic() {
        return UserBatchDic;
    }

    public void setUserBatchDic(Map<String, UserBatchCModel> UserBatchDic) {
        this.UserBatchDic = UserBatchDic;
    }
}
