package com.jd.mallcoo.mp.mp.contract.response.pqr;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * PQR链接模型
 * 对应C#的 Mc.Mall.ViewModel.PQR.PQRLinkModel
 */
@Data
@Accessors(chain = true)
public class PqrLinkModel {
    
    /** URL */
    private String url;
}
