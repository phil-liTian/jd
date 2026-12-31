package com.jd.mallcoo.mp.host.mp.contract.response.sysfunction;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 测试通用系统功能响应
 * 对应 .NET SysfunctionController.TestCommonSysfunction 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "测试通用系统功能响应")
public class TestCommonSysfunctionResponse {

    @Schema(description = "视图名称")
    private String viewName;

    public static TestCommonSysfunctionResponse success() {
        TestCommonSysfunctionResponse response = new TestCommonSysfunctionResponse();
        response.setViewName("TestCommonSysfunction");
        return response;
    }
}
