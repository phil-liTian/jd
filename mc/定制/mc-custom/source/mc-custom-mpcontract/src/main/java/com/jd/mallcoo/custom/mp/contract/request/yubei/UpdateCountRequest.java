package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
public class UpdateCountRequest extends IdRequest {
    /**
     * 变更数量
     */
    @ApiModelProperty(value = "变更数量（加正数，减负数）",name ="createTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private int updateCount;

    public int getUpdateCount() {
        return updateCount;
    }

    public void setUpdateCount(int updateCount) {
        this.updateCount = updateCount;
    }
}
