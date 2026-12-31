package com.jd.mallcoo.mp.host.mp.contract.request.sysfunction;

import com.jd.mallcoo.mp.common.client.mall.dto.response.SysfunctionResModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 系统功能请求
 * 对应 .NET: SysfunctionRequest
 */
@Data
@Schema(description = "系统功能请求")
public class SysfunctionRequest implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "系统功能枚举")
    private Integer mSysfunction;

    @Schema(description = "系统功能ID")
    private Long resID;

    @Schema(description = "系统功能ID集合")
    private List<Long> resIDList;

    @Schema(description = "要更新的集合")
    private List<SysfunctionResModel> updateList;

    @Schema(description = "资源对象")
    private SysfunctionResModel resObj;
}
