package com.jd.mallcoo.mp.common.client.opservice.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取微信二维码列表请求
 * 对应 C#: WxQrRequest
 */
@Data
@Accessors(chain = true)
public class GetWxQrListRequest {
    
    /** 商场ID */
    private Long mallId;
    
    /** 是否临时二维码 */
    private Boolean isTemp;
    
    /** 数量 */
    private Integer num;
    
    /** 二维码业务类型 */
    private Integer qbt;
}
