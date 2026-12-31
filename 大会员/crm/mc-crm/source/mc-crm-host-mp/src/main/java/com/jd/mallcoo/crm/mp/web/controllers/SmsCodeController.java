package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.mp.contract.request.SmsCodePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.SmsCodeSendRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.SmsCodeDTO;
import com.jd.mallcoo.crm.mp.domain.SmsCodeWrapper;
import com.jd.mallcoo.crm.mp.objmapping.SmsCodeMapping;
import com.jd.mallcoo.crm.mp.service.SmsCodeService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

import javax.annotation.Resource;

/**
 * 短信验证码
 *
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
@RestController
@Api(tags = "短信验证码")
@CheckMaint("XTCRM3.0")
public class SmsCodeController {

    @Resource
    private SmsCodeService smsCodeService;

    /**
     * 发送验证码
     *
     * @param request 发送验证码参数
     * @return
     */
    @PostMapping("/smscode/send")
    @CheckPermission({PermissionList.CHANGE_MOBILE,PermissionList.MSD_OP})
    @ApiOperation("发送验证码")
    private BizResult sendSmsCode(@RequestBody @Validated SmsCodeSendRequest request) {
        return smsCodeService.sendSmsCode(request.getGroupId(), request.getProjectId(), request.getMobile(), request.getSmsType());
    }

    @PostMapping("/smscode/list")
    @CheckPermission(PermissionList.SMS_CODE_LIST)
    @ApiOperation("分页查询短信码列表")
    public BizResult<Page<SmsCodeDTO>> getPageList(@RequestBody @Validated SmsCodePageQueryRequest request) {
        Page<SmsCodeWrapper> pageData = smsCodeService.getPageList(request);
        return new BizResult<>(SmsCodeMapping.INSTANCE.toPageResponse(pageData));
    }
}
