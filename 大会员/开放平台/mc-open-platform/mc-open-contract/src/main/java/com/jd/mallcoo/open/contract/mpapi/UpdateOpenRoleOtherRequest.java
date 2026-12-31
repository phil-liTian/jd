package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class UpdateOpenRoleOtherRequest {

    /**
     * 主键，角色ID
     */
    @NotNull
    @Min(1)
    private Long id;

    /**
     * 排序字段、权重
     */
    private int rank;

    /**
     * 角色状态 1-启用 0-冻结
     */
    private int state;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }
}
