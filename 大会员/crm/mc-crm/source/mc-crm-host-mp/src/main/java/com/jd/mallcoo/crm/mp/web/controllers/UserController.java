package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.ChangeMobileHistoryDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserWrapper2DTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.ChangeMobileHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.UserWrapper;
import com.jd.mallcoo.crm.mp.domain.UserWrapper2;
import com.jd.mallcoo.crm.mp.domain.UserWrapperPageParam;
import com.jd.mallcoo.crm.mp.objmapping.ChangeMobileHistoryMapping;
import com.jd.mallcoo.crm.mp.objmapping.UserMapping;
import com.jd.mallcoo.crm.mp.service.ChangeMobileHistoryService;
import com.jd.mallcoo.crm.mp.service.UserService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.ChangeMobileHistory;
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
 * 用户控制器
 *
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
@RestController
@Api(tags = "用户")
@CheckMaint("XTCRM3.0")
public class UserController {

    @Resource
    private UserService userService;

    @Resource
    private ChangeMobileHistoryService changeMobileHistoryService;

    /**
     * 分页查询用户列表
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/users/page")
    @CheckPermission(PermissionList.USER_LIST)
    @ApiOperation("分页查询用户列表")
    @Desensitized
    public BizResult<Page<UserWrapperDTO>> listWrapperUsers(@RequestBody @Validated UserPageQueryRequest request) {
        UserWrapperPageParam param = UserMapping.INSTANCE.toPageParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        Page<UserWrapper> data = userService.listWrapperUsers(param);

        Page<UserWrapperDTO> response = UserMapping.INSTANCE.toPageResponse(data);

        return new BizResult<>(response);
    }

    /**
     * 查询用户
     *
     * @param id 用户id
     * @return
     */
    @GetMapping("/user")
    @CheckPermission
    @ApiOperation("查询用户")
    @ApiImplicitParam(dataType = "query", name = "id", value = "用户id", required = true)
    @Desensitized
    public BizResult<UserWrapper2DTO> getUser(@RequestParam @Min(1) Long id) {
        UserWrapper2 user = userService.getUser(id);
        UserWrapper2DTO dto = UserMapping.INSTANCE.toWrapper2DTO(user);

        return new BizResult<>(dto);
    }

    /**
     * 修改用户手机号
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/user/changemobile")
    @CheckPermission({PermissionList.CHANGE_MOBILE,PermissionList.MSD_OP})
    @ApiOperation("修改用户手机号")
    public BizResult changeMobile(@RequestBody @Validated UserChangeMobileRequest request) {
        return userService.changeMobile(request.getUserId(), request.getMobile(), request.getSmsCode());
    }

    /**
     * 解冻用户
     *
     * @param request 解冻参数
     * @return
     */
    @PostMapping("/user/enable")
    @CheckPermission({PermissionList.USER_ENABLE_DISABLE,PermissionList.MSD_OP})
    @ApiOperation("解冻用户")
    public BizResult enable(@RequestBody @Validated UserEnableRequest request) {
        boolean success = userService.enable(request.getUserId(), request.getRemark());
        return new BizResult(success);
    }

    /**
     * 冻结用户
     *
     * @param request 冻结参数
     * @return
     */
    @PostMapping("/user/disable")
    @CheckPermission({PermissionList.USER_ENABLE_DISABLE,PermissionList.MSD_OP})
    @ApiOperation("冻结用户")
    public BizResult disable(@RequestBody @Validated UserDisableRequest request) {
        boolean success = userService.disable(request.getUserId(), request.getRemark());
        return new BizResult(success);
    }

    /**
     * 分页查询用户手机号变更记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/user/changemobilehistory/page")
    @CheckPermission({PermissionList.USER_LIST,PermissionList.MSD_SHOW})
    @ApiOperation("用户手机号变更记录")
    @Desensitized
    public BizResult<Page<ChangeMobileHistoryDTO>> getUserChangeMobileHistories(@RequestBody @Validated UserChangeMobileHistoryPageQueryRequest request) {
        ChangeMobileHistoryPageQueryParam param = ChangeMobileHistoryMapping.INSTANCE.toParam(request);
        Page<ChangeMobileHistory> data = changeMobileHistoryService.getUserMobileChangeHistories(param);

        Page<ChangeMobileHistoryDTO> dto = ChangeMobileHistoryMapping.INSTANCE.toPageDTO(data);
        return new BizResult<>(dto);
    }
    /**
     * 导出用户列表
     *
     * @param request 导出用户列表参数
     * @return
     */
    @PostMapping("/users/export")
    @CheckPermission(PermissionList.USER_LIST_EXPORT)
    @ApiOperation("导出用户列表")
    public BizResult ExportUserList(@RequestBody @Validated UserPageQueryRequest request) {
        UserWrapperPageParam param = UserMapping.INSTANCE.toPageParam(request);
        if (param.getCreateTimeEnd() != null) {
            param.setCreateTimeEnd(param.getCreateTimeEnd().plusSeconds(1));
        }
        if (param.getUpdateTimeEnd() != null) {
            param.setUpdateTimeEnd(param.getUpdateTimeEnd().plusSeconds(1));
        }
        var success = userService.ExportUserList(param);
        return new BizResult(success);
    }
}
