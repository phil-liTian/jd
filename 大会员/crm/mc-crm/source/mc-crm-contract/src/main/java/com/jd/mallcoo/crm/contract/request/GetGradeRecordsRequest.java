package com.jd.mallcoo.crm.contract.request;

import javax.validation.constraints.Min;

/**
 * @author zzc
 * 获取升降级记录请求
 */
public class GetGradeRecordsRequest {
    /**
     * 项目Id
     */
    @Min(1)
    public long projectId;
    /**
     * 用户ID
     */
    public long userId;
    /**
     * 用户外部编号
     */
    public String userRefId;
}
