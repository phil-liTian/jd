package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.SmsConfigInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.SmsSenderConfigPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.SmsConfigUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsSenderConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsSenderConfigWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.SmsSenderConfigWrapper;
import com.jd.mallcoo.crm.mp.objmapping.SmsSenderConfigMapping;
import com.jd.mallcoo.crm.mp.service.SmsSenderConfigService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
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

/**
 * 短信配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@RestController
@Api(tags = "短信配置")
@CheckMaint("XTCRM3.0")
public class SmsSenderConfigController {

    @Resource
    private SmsSenderConfigService smsSenderConfigService;

    /**
     * 新增短信配置
     *
     * @param request 新增短信配置参数
     * @return
     */
    @PostMapping("/smssenderconfig/insert")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_EDIT)
    @ApiOperation("新增短信配置")
    public BizResult insert(@RequestBody @Validated SmsConfigInsertRequest request) {
        Long insertId = smsSenderConfigService.insert(request.getGroupId(), request.getProjectId(), request.getAppId(), request.getPublicKey(), request.getPrivateKey(), request.getApiUrl(), request.getDesc());
        return new BizResult(insertId);
    }

    /**
     * 更新短信配置
     *
     * @param request 更新短信配置参数
     * @return
     */
    @PostMapping("/smssenderconfig/update")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_EDIT)
    @ApiOperation("更新短信配置")
    public BizResult update(@RequestBody @Validated SmsConfigUpdateRequest request) {
        boolean success = smsSenderConfigService.update(request.getId(), request.getAppId(), request.getPublicKey(), request.getPrivateKey(), request.getApiUrl(), request.getDesc());
        return new BizResult(success);
    }

    /**
     * 查询短信配置
     *
     * @param id 短信配置id
     * @return
     */
    @GetMapping("/smssenderconfig")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_LIST)
    @ApiOperation("查询短信配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "短信配置id", required = true)
    public BizResult<SmsSenderConfigDTO> getById(@RequestParam @Min(1) Long id) {
        SmsSenderConfig config = smsSenderConfigService.getById(id);
        SmsSenderConfigDTO dto = SmsSenderConfigMapping.INSTANCE.toDTO(config);
        return new BizResult<>(dto);
    }

    /**
     * 分页查询短信配置
     *
     * @param request 分页查询短信配置参数
     * @return
     */
    @PostMapping("/smssenderconfig/page")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_LIST)
    @ApiOperation("分页查询短信配置")
    public BizResult<Page<SmsSenderConfigWrapperDTO>> listSmsConfigs(@RequestBody @Validated SmsSenderConfigPageQueryRequest request) {
        SmsSenderConfigPageQueryParam param = SmsSenderConfigMapping.INSTANCE.toParam(request);
        Page<SmsSenderConfigWrapper> configs = smsSenderConfigService.page(param);
        Page<SmsSenderConfigWrapperDTO> dto = SmsSenderConfigMapping.INSTANCE.toWrapperPageDTO(configs);
        return new BizResult<>(dto);
    }

    /**
     * 启用短信配置
     *
     * @param id 短信配置id
     * @return
     */
    @GetMapping("/smssenderconfig/enable")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_EDIT)
    @ApiOperation("启用短信配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "短信配置id", required = true)
    public BizResult<Boolean> enable(@RequestParam @Min(1) Long id) {
        boolean success = smsSenderConfigService.updateBizStatus(id, BizStatusEnum.NORMAL.getCode());
        return new BizResult(success);
    }

    /**
     * 禁用短信配置
     *
     * @param id 短信配置id
     * @return
     */
    @GetMapping("/smssenderconfig/disable")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_EDIT)
    @ApiOperation("禁用短信配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "短信配置id", required = true)
    public BizResult disable(@RequestParam @Min(1) Long id) {
        boolean success = smsSenderConfigService.updateBizStatus(id, BizStatusEnum.FREEZED.getCode());
        return new BizResult(success);
    }

    /**
     * 删除短信配置
     *
     * @param id 短信配置id
     * @return
     */
    @GetMapping("/smssenderconfig/delete")
    @CheckPermission(PermissionList.SMS_SENDER_CONFIG_EDIT)
    @ApiOperation("删除短信配置")
    @ApiImplicitParam(dataType = "query", name = "id", value = "短信配置id", required = true)
    public BizResult delete(@RequestParam @Min(1) Long id) {
        boolean success = smsSenderConfigService.updateBizStatus(id, BizStatusEnum.DELETED.getCode());
        return new BizResult(success);
    }
}
