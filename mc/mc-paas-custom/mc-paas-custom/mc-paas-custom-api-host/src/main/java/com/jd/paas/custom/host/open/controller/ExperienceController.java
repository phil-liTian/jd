package com.jd.paas.custom.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.experience.ExperienceActivityDetailRequest;
import com.jd.paas.custom.api.contract.request.experience.ExperienceCardClaimRequest;
import com.jd.paas.custom.api.contract.response.experience.ExperienceActivityDetailDTO;
import com.jd.paas.custom.api.contract.response.experience.ExperienceCardClaimDTO;
import com.jd.paas.custom.api.contract.response.experience.MemberTagDTO;
import com.jd.paas.custom.api.core.service.ExperienceService;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.Valid;

@RestController
@RequestMapping("/experience")
@Api(tags = "体验卡领取api接口")
public class ExperienceController extends BaseController {

    @Autowired
    private ExperienceService experienceService;

    @ApiOperation("兑换体验卡")
    @PostMapping(value = "/claimExperienceCard")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<ExperienceCardClaimDTO> claimExperienceCard(@Valid @RequestBody ExperienceCardClaimRequest request) {
        return experienceService.adviceClaimExperienceCard(request);
    }


    @ApiOperation("根据活动ID获取活动详细信息")
    @PostMapping(value = "/getActivityDetail")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<ExperienceActivityDetailDTO> getActivityDetail(@Valid @RequestBody ExperienceActivityDetailRequest request) {
        return experienceService.getActivityDetail(request);
    }

    /**
     * 查询会员标签
     */
    @ApiOperation("查询会员标签")
    @PostMapping(value = "/getMemberTags")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<MemberTagDTO> getMemberTags(@RequestBody BaseMallIdRequest request) {
        return experienceService.getMemberTags(request);
    }
}
