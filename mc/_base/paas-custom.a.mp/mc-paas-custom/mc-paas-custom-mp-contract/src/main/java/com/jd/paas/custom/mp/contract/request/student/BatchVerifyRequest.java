package com.jd.paas.custom.mp.contract.request.student;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:01
 * @Desc 批量上传认证
 */
@Data
public class BatchVerifyRequest extends BaseMallIdRequest {
    /**
     * 上传文件（excel文件）
     */
    private String fileUrl;
}
