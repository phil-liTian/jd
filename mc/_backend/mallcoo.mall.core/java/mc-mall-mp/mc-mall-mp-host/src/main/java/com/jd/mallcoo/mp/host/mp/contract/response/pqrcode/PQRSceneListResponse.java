package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import lombok.Data;
import java.util.List;

/**
 * 场景列表页面响应
 * 对应 .NET: PQRSceneList视图
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRSceneListResponse {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 业务类型标识
     */
    private String its;

    /**
     * 是否有小程序
     *
     */
    @JsonProperty("WebApp")
    private Boolean webApp;

    /**
     * 小程序列表
     */
    private List<WxMiniAppModel> weAppList;
}
