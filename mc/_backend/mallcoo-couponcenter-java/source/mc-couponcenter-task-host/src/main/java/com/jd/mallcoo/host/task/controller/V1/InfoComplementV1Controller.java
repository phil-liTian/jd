package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.baseinfocomplement.BaseComplementService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 信息补全
 */
@Api(tags = "信息补全接口")
@RestController
@RequestMapping("InfoComplement/V1")
public class InfoComplementV1Controller {

    /**
     * 基础数据补全service
     */
    @Autowired
    private BaseComplementService baseComplementService;

    /**
     * 基础数据补全任务
     *
     * @return 任务响应
     */
    @ApiOperation("基础数据补全任务")
    @PostMapping("Complement")
    public JobResponse<String> complement() {
        baseComplementService.complement();
        return new JobResponse<>().ok("触发完成");
    }
}