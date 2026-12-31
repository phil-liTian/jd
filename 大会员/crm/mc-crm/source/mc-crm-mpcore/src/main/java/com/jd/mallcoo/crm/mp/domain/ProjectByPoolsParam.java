package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author gelian
 * @date 2020/11/3 21:50
 */
public class ProjectByPoolsParam {
    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 积分池ID集合
     */
    private List<Long> poolIds;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public List<Long> getPoolIds() {
        return poolIds;
    }

    public void setPoolIds(List<Long> poolIds) {
        this.poolIds = poolIds;
    }
}
