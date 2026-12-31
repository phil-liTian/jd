package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 初始化商场卡设置请求
 * 对应 C#: MallCardSettingInitRequest
 */
@Data
@Accessors(chain = true)
public class InitMallCardSettingRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** CRM类型 */
    private Integer crmType;
}