package com.jd.mallcoo.crm.web.controllers;

import com.jd.mallcoo.crm.contract.request.*;
import com.jd.mallcoo.crm.contract.response.dto.*;
import com.jd.mallcoo.crm.service.MemberPoolSettingService;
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

/**
 * @author zzc
 * 升降级Controller
 */
@RestController
@RequestMapping
@Api(tags = "会员卡升降级")
public class CardUpgradeDowngradeController {
    @Autowired
    private MemberUpgradeDowngradeService cardUpgradeDowngradeService;
    @Autowired
    private MemberPoolSettingService memberPoolSettingService;

    @ApiOperation("获取升降级规则列表")
    @PostMapping("/getGradeChangeRule")
    public BizResult<List<GradeChangeRuleDTO>> getGradeChangeRule(@RequestBody @Validated GetGradeChangeRuleRequest request) {
        return cardUpgradeDowngradeService.getGradeChangeRule(request.getProjectId());
    }

    @ApiOperation("获取升降级规则列表V2")
    @PostMapping("/getGradeChangeRuleV2")
    public BizResult<List<GradeChangeRuleDTO>> getGradeChangeRuleV2(@RequestBody @Validated GetGradeChangeRuleRequest request) {
        return cardUpgradeDowngradeService.getGradeChangeRuleV2(request.getProjectId());
    }

    @Timed(value = "getCardUpCondition", longTask = true)
    @ApiOperation("获取升级到目标卡条件")
    @PostMapping("/getCardUpCondition")
    public BizResult<GradeMarginConditionDTO> getCardUpCondition(@RequestBody GetCardUpConditionRequest request) {
        GradeMarginConditionDTO dto = cardUpgradeDowngradeService.getCardUpCondition(request);
        BizResult<GradeMarginConditionDTO> result = new BizResult<>(dto);
        return result;
    }
    @Timed(value = "getCardUpConditionV2", longTask = true)
    @ApiOperation("获取升级到目标卡条件V2")
    @PostMapping("/getCardUpConditionV2")
    public BizResult<List<GradeMarginConditionDTOV2>> getCardUpConditionV2(@RequestBody GetCardUpConditionRequest request) {
        List<GradeMarginConditionDTOV2> dto = cardUpgradeDowngradeService.getCardUpConditionV2(request);
        BizResult<List<GradeMarginConditionDTOV2>> result = new BizResult<>(dto);
        return result;
    }

    @Timed(value = "getMemberPreDeCondition", longTask = true)
    @ApiOperation("获取会员预降级记录")
    @PostMapping("/getMemberPreDeCondition")
    public BizResult<GetMemberPreDeConditionDTO> getMemberPreDeCondition(@RequestBody GetCardUpConditionRequest request) {
        GetMemberPreDeConditionDTO dto = cardUpgradeDowngradeService.getMemberPreDeCondition(request);
        BizResult<GetMemberPreDeConditionDTO> result = new BizResult<>(dto);
        return result;
    }

    @Timed(value = "getMemberPreDeConditionV2", longTask = true)
    @ApiOperation("获取会员预降级记录V2")
    @PostMapping("/getMemberPreDeConditionV2")
    public BizResult<GetMemberPreDeConditionDTO> getMemberPreDeConditionV2(@RequestBody GetCardUpConditionRequest request) {
        GetMemberPreDeConditionDTO dto = cardUpgradeDowngradeService.getMemberPreDeConditionV2(request);
        BizResult<GetMemberPreDeConditionDTO> result = new BizResult<>(dto);
        return result;
    }

    @Timed(value = "addProtectionRecord", longTask = true)
    @ApiOperation("添加保级记录")
    @PostMapping("/addProtectionRecord")
    public BizResult addProtectionRecord(@RequestBody GetCardUpConditionRequest request) {
        BizResult dto = cardUpgradeDowngradeService.addProtectionRecord(request);
        return dto;
    }

    @PostMapping("getMemberPoolConfig")
    @ApiOperation("获取项目升降级配置")
    public BizResult<MemberPoolConfigDTO> getMemberPoolConfig(@RequestBody @Validated GetMemberPoolConfigRequest request){
        return memberPoolSettingService.getByProjectId(request.getProjectId());
    }

    @Timed(value = "getGradeCommentConfig", longTask = true)
    @ApiOperation("获取升降级备注配置")
    @PostMapping("/getGradeCommentConfig")
    public BizResult<GradeCommentConfigDTO> getGradeCommentConfig(@RequestBody GetGradeCommentConfigRequest request) {
        return cardUpgradeDowngradeService.getGradeCommentConfig(request);
    }

}
