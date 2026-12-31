package com.jd.paas.custom.mp.contract.request.point;

import com.jd.paas.custom.mp.contract.request.xadyc.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;

import java.util.List;

/**
 * 更新状态
 * @author liuxiaoqing45
 * @date 2022-05-31
 * @description 更新状态
 */
@ApiModel("更新状态")
public class UpdateStatusRequest extends BaseMallIDRequest {
    private Long id;
    /**
     * 状态
     */
    private int status;
    /**
     * 备注
     */
    private  String remarks;

    /**
     * 备注1
     */
    private  String remarks1;

    public String getRemarks1() {
        return remarks1;
    }

    public void setRemarks1(String remarks1) {
        this.remarks1 = remarks1;
    }

    private List<Long> ids;

    public void setId(Long id) {
        this.id = id;
    }

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
