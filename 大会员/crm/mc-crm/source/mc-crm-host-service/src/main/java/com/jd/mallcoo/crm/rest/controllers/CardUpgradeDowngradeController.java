package com.jd.mallcoo.crm.rest.controllers;

import com.jd.mallcoo.crm.contract.request.GetCardUpConditionRequest;
import com.jd.mallcoo.crm.contract.request.GetGradeChangeRuleRequest;
import com.jd.mallcoo.crm.contract.request.GetGradeCommentConfigRequest;
import com.jd.mallcoo.crm.contract.request.InsertMemberUpdeTaskRequest;
import com.jd.mallcoo.crm.contract.response.dto.GradeChangeRuleDTO;
import com.jd.mallcoo.crm.contract.response.dto.GradeCommentConfigDTO;
import com.jd.mallcoo.crm.contract.response.dto.GradeMarginConditionDTO;
import com.jd.mallcoo.crm.service.MallCardUpService;
import com.jd.mallcoo.crm.service.MemberUpgradeDowngradeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.micrometer.core.annotation.Timed;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping
@Api(tags = "会员卡升降级api")
public class CardUpgradeDowngradeController {
    @Autowired
    private MemberUpgradeDowngradeService cardUpgradeDowngradeService;
    @Autowired
    private MallCardUpService mallCardUpService;

    @ApiOperation("插入升级计算任务表")
    @PostMapping("/insertMemberUpdeTask")
    public BizResult insertMemberUpdeTask(@RequestBody @Validated InsertMemberUpdeTaskRequest request) {
        return mallCardUpService.insertMemberUpdeTask(request);
    }

    @Timed(value = "getGradeCommentConfig", longTask = true)
    @ApiOperation("获取升降级备注配置")
    @PostMapping("/getGradeCommentConfig")
    public BizResult<GradeCommentConfigDTO> getGradeCommentConfig(@RequestBody GetGradeCommentConfigRequest request) {
        return cardUpgradeDowngradeService.getGradeCommentConfig(request);
    }

}
