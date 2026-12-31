package com.jd.mallcoo.custom.contract.dto.rewardcenter;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.util.List;

public class RewardConfigListRequest extends BaseMallIDRequest {
    private List<Long> ids;

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}
