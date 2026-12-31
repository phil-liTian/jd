package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import java.util.Map;

/**
 * 批量用户查询响应（NodeID 形态），对应 user-service 的 UserBatchDicCModel。
 * 以查询项的 RefID 为 key，返回对应用户信息的字典。
 */
public class NodeUserBatchDicCModel {
    /** 用户信息字典，key 为查询项 RefID，value 为对应用户信息 */
    private Map<String, NodeUserBatchCModel> UserBatchDic;

    public NodeUserBatchDicCModel() {
    }

    public Map<String, NodeUserBatchCModel> getUserBatchDic() {
        return UserBatchDic;
    }

    public void setUserBatchDic(Map<String, NodeUserBatchCModel> UserBatchDic) {
        this.UserBatchDic = UserBatchDic;
    }
}