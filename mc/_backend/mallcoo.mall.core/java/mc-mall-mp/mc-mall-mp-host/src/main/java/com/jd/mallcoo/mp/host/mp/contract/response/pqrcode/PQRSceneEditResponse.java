package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import lombok.Data;
import java.util.List;

/**
 * 场景编辑页面响应
 * 对应 .NET: PQRSceneEdit视图
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRSceneEditResponse {

    /**
     * 场景信息
     */
    private PQRSceneDTO scene;

    /**
     * 业务类型
     */
    private Integer businessType;

    /**
     * 投放点列表
     */
    private List<PQRLocationDto> locations;

    /**
     * 小程序列表
     */
    private List<WxMiniAppModel> weAppData;

    /**
     * 当前小程序ID
     */
    private String weAppID;
}