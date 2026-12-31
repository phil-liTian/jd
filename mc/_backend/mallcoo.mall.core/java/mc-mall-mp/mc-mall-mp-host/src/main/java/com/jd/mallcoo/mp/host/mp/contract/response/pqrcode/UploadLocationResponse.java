package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import lombok.Data;
import java.util.List;

/**
 * 上传投放点响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class UploadLocationResponse {

    /**
     * 是否成功
     */
    private Boolean success;

    /**
     * 错误信息
     */
    private String error;

    /**
     * 投放点数据
     */
    private List<Object> data;
}
