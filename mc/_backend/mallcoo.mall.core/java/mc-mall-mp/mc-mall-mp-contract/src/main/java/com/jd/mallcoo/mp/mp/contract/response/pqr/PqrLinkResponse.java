package com.jd.mallcoo.mp.mp.contract.response.pqr;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * PQR链接响应
 * 对应C#的 Mc.Mall.ViewModel.PQR.PRQLinkResponse
 */
@Data
@Accessors(chain = true)
public class PqrLinkResponse {
    
    /** 状态码 */
    private Integer code;
    
    /** 消息 */
    private String message;
    
    /** 数据 */
    private PqrLinkModel data;
}
