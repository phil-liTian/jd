package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
//import com.jd.mallcoo.cardvoucher.ts.service.taskr.RuleEditJoinPartService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 券模板 Controller
 * 对应C#中的 RuleController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "券模板")
@RequestMapping("Rule/v1/")
public class RuleController {

//    @Autowired
//    private RuleEditJoinPartService ruleEditJoinPartService;
    /**
     * 券模板变更适用商场任务
     *
     * @return 任务响应
     */
//    @PostMapping("SendCoupon/FollowUp")
//    @Operation(summary = "券模板变更适用商场任务")
//    public JobResponse<String> ruleEditJoinPart() {
//        return ruleEditJoinPartService.start();
//    }
}
