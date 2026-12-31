package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.OpenConfigInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpenConfigPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.OpenConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpenConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.OpenConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OpenConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.OpenConfigWrapper;
import com.jd.mallcoo.crm.mp.objmapping.OpenConfigMapping;
import com.jd.mallcoo.crm.mp.service.OpenConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.annotation.Resource;
import javax.validation.constraints.Min;
import java.util.List;

/**
 * 开放平台配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@RestController
@Api(tags = "开放平台配置")
@CheckMaint("XTCRM3.0")
public class OpenConfigController {

    @Resource
    private OpenConfigService openConfigService;

    /**
     * 新增开放平台配置
     *
     * @param request 新增开放平台配置参数
     * @return
     */
    @PostMapping("/openconfig/insert")
    @CheckPermission(PermissionList.OPEN_CONFIG_EDIT)
    @ApiOperation("新增开放平台配置")
    public BizResult<Long> insert(@RequestBody @Validated OpenConfigInsertRequest request) {
        Long insertId = openConfigService.insert(request.getGroupId(), request.getProjectId(), request.getPlatformType(), request.getAppId(), request.getPublicKey(), request.getPrivateKey(), request.getApiUrl(), request.getDesc());
        return new BizResult(insertId);
    }

    /**
     * 更新开放平台配置
     *
     * @param request 更新开放平台配置参数
     * @return
     */
    @PostMapping("/openconfig/update")
    @CheckPermission(PermissionList.OPEN_CONFIG_EDIT)
    @ApiOperation("更新开放平台配置")
    public BizResult<Integer> update(@RequestBody @Validated OpenConfigUpdateRequest request) {
        boolean success = openConfigService.update(request.getId(), request.getAppId(), request.getPublicKey(), request.getPrivateKey(), request.getApiUrl(), request.getDesc());
        return new BizResult(success);
    }

    /**
     * 查询开放平台配置
     *
     * @param id 开放平台配置id
     * @return
     */
    @GetMapping("/openconfig")
    @CheckPermission(PermissionList.OPEN_CONFIG_LIST)
    @ApiOperation("查询开放平台配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "开放平台配置id", required = true)
    public BizResult<OpenConfigDTO> getById(@RequestParam @Min(1) Long id) {
        OpenConfig config = openConfigService.getById(id);
        OpenConfigDTO dto = OpenConfigMapping.INSTANCE.toDTO(config);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询开放平台配置
     *
     * @param request 分页查询开放平台配置参数
     * @return
     */
    @PostMapping("/openconfig/page")
    @CheckPermission(PermissionList.OPEN_CONFIG_LIST)
    @ApiOperation("分页查询开放平台配置")
    public BizResult<Page<OpenConfigWrapperDTO>> listSyncConfigs(@RequestBody @Validated OpenConfigPageQueryRequest request) {
        OpenConfigPageQueryParam param = OpenConfigMapping.INSTANCE.toParam(request);
        Page<OpenConfigWrapper> data = openConfigService.page(param);

        List<OpenConfigWrapperDTO> list = OpenConfigMapping.INSTANCE.toWrapperDTO(data.getList());
        Page<OpenConfigWrapperDTO> dto = new Page<>(data.getPageIndex(), data.getPageSize(), data.getTotalCount(), list);

        return new BizResult<>(dto);
    }

    /**
     * 启用开放平台配置
     *
     * @param id 开放平台配置id
     * @return
     */
    @GetMapping("/openconfig/enable")
    @CheckPermission(PermissionList.OPEN_CONFIG_EDIT)
    @ApiOperation("启用开放平台配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "开放平台配置id", required = true)
    public BizResult enable(@RequestParam @Min(1) Long id) {
        boolean success = openConfigService.updateBizStatus(id, BizStatusEnum.NORMAL.getCode());
        return new BizResult(success);
    }

    /**
     * 禁用开放平台配置
     *
     * @param id 开放平台配置id
     * @return
     */
    @GetMapping("/openconfig/disable")
    @CheckPermission(PermissionList.OPEN_CONFIG_EDIT)
    @ApiOperation("禁用开放平台配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "开放平台配置id", required = true)
    public BizResult disable(@RequestParam @Min(1) Long id) {
        boolean success = openConfigService.updateBizStatus(id, BizStatusEnum.FREEZED.getCode());
        return new BizResult(success);
    }

    /**
     * 删除开放平台配置
     *
     * @param id 开放平台配置id
     * @return
     */
    @GetMapping("/openconfig/delete")
    @CheckPermission(PermissionList.OPEN_CONFIG_EDIT)
    @ApiOperation("删除开放平台配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "开放平台配置id", required = true)
    public BizResult delete(@RequestParam @Min(1) Long id) {
        boolean success = openConfigService.updateBizStatus(id, BizStatusEnum.DELETED.getCode());
        return new BizResult(success);
    }
}
