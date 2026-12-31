package com.jd.mallcoo.mp.mp.contract.response;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 批量获取系统功能URL响应
 */
@Data
@Schema(description = "批量获取系统功能URL响应")
public class GetSysfunctionUrlListResponse {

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
     * 数据列表
     */
    @Schema(description = "数据列表")
    private List<SysfunctionModel> data;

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

    public List<SysfunctionModel> getData() {
        return data;
    }

    public void setData(List<SysfunctionModel> data) {
        this.data = data;
    }
}
