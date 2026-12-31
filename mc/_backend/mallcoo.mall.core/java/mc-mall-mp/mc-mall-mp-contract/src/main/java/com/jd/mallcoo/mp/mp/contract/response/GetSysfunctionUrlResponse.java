package com.jd.mallcoo.mp.mp.contract.response;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取系统功能URL响应
 */
@Data
@Schema(description = "获取系统功能URL响应")
public class GetSysfunctionUrlResponse {

    /**
     * 响应码
     */
    @Schema(description = "响应码")
    private Integer code;

    /**
     * 响应消息
     */
    @Schema(description = "响应消息")
    private String message;

    /**
     * 数据
     */
    @Schema(description = "数据")
    private SysfunctionModel data;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public SysfunctionModel getData() {
        return data;
    }

    public void setData(SysfunctionModel data) {
        this.data = data;
    }
}
