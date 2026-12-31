package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.MemberPoolConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.MemberPoolConfigUpdateParam;
import com.jd.mallcoo.crm.mp.domain.MemberPoolConfigWrapper;
import com.jd.mallcoo.crm.mp.objmapping.MemberPoolConfigMapping;
import com.jd.mallcoo.crm.mp.service.MemberPoolConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.mysql.cj.util.StringUtils;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;

/**
 * 会员池设置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@RestController
@Api(tags = "会员池设置")
@CheckMaint("XTCRM3.0")
public class MemberPoolConfigController {

    @Resource
    private MemberPoolConfigService memberPoolConfigService;

    /**
     * 通过会员池id查询会员池设置
     *
     * @param memberPoolId 会员池id
     * @return
     */
    @GetMapping("/memberpoolconfig/getwrapper")
    @ApiOperation("通过会员池id查询会员池设置")
    @CheckPermission
    @ApiImplicitParam(dataType = "query", name = "memberPoolId", value = "会员池id", required = true)
    public BizResult<MemberPoolConfigWrapperDTO> getWrapperByMemberPoolId(@RequestParam @Min(1) Long memberPoolId) {
        MemberPoolConfigWrapper wrapper = memberPoolConfigService.getWrapperByMemberPoolId(memberPoolId);

        MemberPoolConfigWrapperDTO dto = MemberPoolConfigMapping.INSTANCE.toDTO(wrapper);

        return new BizResult<>(dto);
    }

    @GetMapping("/memberpoolconfig/get")
    @ApiOperation("通过会员池id查询会员池设置")
    @CheckPermission
    @ApiImplicitParam(dataType = "query", name = "memberPoolId", value = "会员池id", required = true)
    public BizResult<MemberPoolConfigDTO> getByMemberPoolId(@RequestParam @Min(1) Long memberPoolId) {
        MemberPoolConfigDTO dto = memberPoolConfigService.getByMemberPoolId(memberPoolId);
        return new BizResult<>(dto);
    }

    /**
     * 更新会员池设置
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("memberpoolconfig/update")
    @ApiOperation("更新会员池设置")
    @CheckPermission(PermissionList.MEMBER_POOL_CONFIG_EDIT)
    public BizResult update(@RequestBody @Validated MemberPoolConfigUpdateRequest request) {
        Integer i = 1;
        if (i.equals(request.getIsCustomizedUpgrade())) {
            if (StringUtils.isNullOrEmpty(request.getCustomizedUrl())) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
            }
        }
        MemberPoolConfigUpdateParam param = MemberPoolConfigMapping.INSTANCE.toUpdateParam(request);
        memberPoolConfigService.update(request.getGroupId(), request.getProjectId(), param);
        return new BizResult();
    }
}
