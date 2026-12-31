package com.jd.mallcoo.custom.mp.contract.request.message;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 16:16
 * @desc : 文件描述
 */
public class delNotifyRecipientRequest extends IdRequest {
    /**
     * id
     */
    @ApiModelProperty(value = "通知对象数据ID")
    private String nrId;

    public String getNrId() {
        return nrId;
    }

    public void setNrId(String nrId) {
        this.nrId = nrId;
    }
}
