package com.jd.mallcoo.mp.host.mp.contract.response.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场站点保存响应DTO
 * 对应 .NET MallSiteController.MallSiteDoEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点保存响应")
public class MallSiteDoEditResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "商场站点字典数据")
    private Object mallSiteDict;

    public static MallSiteDoEditResponse success(Object mallSiteDict) {
        MallSiteDoEditResponse response = new MallSiteDoEditResponse();
        response.setSuccess(true);
        response.setMallSiteDict(mallSiteDict);
        return response;
    }

    public static MallSiteDoEditResponse success() {
        MallSiteDoEditResponse response = new MallSiteDoEditResponse();
        response.setSuccess(true);
        return response;
    }

    public static MallSiteDoEditResponse fail() {
        MallSiteDoEditResponse response = new MallSiteDoEditResponse();
        response.setSuccess(false);
        return response;
    }

    public static MallSiteDoEditResponse fail(String message) {
        MallSiteDoEditResponse response = new MallSiteDoEditResponse();
        response.setSuccess(false);
        // 可以添加 message 字段来存储错误信息
        return response;
    }
}
