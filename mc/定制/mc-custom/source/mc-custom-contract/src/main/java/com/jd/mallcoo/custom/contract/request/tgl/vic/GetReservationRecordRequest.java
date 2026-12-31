package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/10/17 16:39
 * @Desc TODO
 */
public class GetReservationRecordRequest extends BasePageRequest {

    /**
     * 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）
     */
    @ApiModelProperty("预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期）")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
