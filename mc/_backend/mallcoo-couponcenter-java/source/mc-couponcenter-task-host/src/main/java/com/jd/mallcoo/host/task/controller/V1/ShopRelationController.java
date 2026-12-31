package com.jd.mallcoo.host.task.controller.V1;

import com.jd.mallcoo.common.apidto.hangfire.response.hangfire.JobResponse;
import com.jd.mallcoo.task.core.service.ShopRelationService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 商户关联业务相关任务controller
 */
@Api(tags = "商户关联业务相关任务接口")
@RestController
@RequestMapping("ShopRelation/V1")
public class ShopRelationController {

    /**
     * 商户关联service
     */
    @Autowired
    private ShopRelationService shopRelationService;

    /**
     * 商户关联关系通知业务
     *
     * @return 任务响应
     */
    @ApiOperation("商户关联关系通知业务")
    @PostMapping("Inform")
    public JobResponse<String> inform() {
        return shopRelationService.inform();
    }
}