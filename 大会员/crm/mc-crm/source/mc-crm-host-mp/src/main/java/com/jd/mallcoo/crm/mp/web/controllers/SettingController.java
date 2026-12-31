package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.crm.mp.contract.request.MaintCheckRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeProjectSettingDTO;
import com.jd.mallcoo.crm.mp.domain.OrganizeProjectSetting;
import com.jd.mallcoo.crm.mp.objmapping.SettingMapping;
import com.jd.mallcoo.crm.mp.service.MaintPageConfigService;
import com.jd.mallcoo.crm.mp.service.SettingService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;

/**
 * 基础设置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@RestController
@Api(tags = "基础设置")
//@CheckMaint("XTCRM3.0")
public class SettingController {

    @Resource
    private SettingService settingService;

    @Resource
    private MaintPageConfigService maintPageConfigService;

    /**
     * 查询集团项目基础信息
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @GetMapping("/setting/organizeproject")
    @CheckPermission
    @ApiOperation("查询集团项目基础信息")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id"),
            @ApiImplicitParam(dataType = "query", name = "projectId", value = "项目id")
    })
    public BizResult<OrganizeProjectSettingDTO> getOrganizeProjectSetting(@RequestParam(required = false) Long groupId, Long projectId) {
        OrganizeProjectSetting setting = settingService.getOrganizeProjectSetting(groupId, projectId);
        OrganizeProjectSettingDTO dto = SettingMapping.INSTANCE.toDTO(setting);
        return new BizResult<>(dto);
    }

    @PostMapping("/maint/check")
    @IgnoreResponseBodyAdvice
    @ApiOperation("销控检查")
    public ResultVO<?> checkMaint(@RequestBody @Validated MaintCheckRequest request) {
        return maintPageConfigService.checkMaint(request);
    }
}
