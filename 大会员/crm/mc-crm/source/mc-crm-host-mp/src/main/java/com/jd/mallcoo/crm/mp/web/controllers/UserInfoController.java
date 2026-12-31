package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeHistoryRequest;
import com.jd.mallcoo.crm.contract.request.GetUserInfoChangeItemRequest;
import com.jd.mallcoo.crm.contract.response.dto.Page;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeHistoryDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.mp.contract.request.FieldSettingBatchUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.request.UserInfoUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserInfoDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserInfoFieldSettingDTO;
import com.jd.mallcoo.crm.mp.domain.UserInfoUpdateParam;
import com.jd.mallcoo.crm.mp.objmapping.UserInfoFieldSettingMapping;
import com.jd.mallcoo.crm.mp.objmapping.UserInfoMapping;
import com.jd.mallcoo.crm.mp.service.UserInfoFieldSettingService;
import com.jd.mallcoo.crm.mp.service.UserInfoService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.crm.pojo.UserInfoFieldSetting;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiImplicitParams;
import io.swagger.annotations.ApiOperation;
import org.apache.logging.log4j.core.config.plugins.validation.constraints.Required;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * 用户资料
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@RestController
@Api(tags = "用户资料")
@CheckMaint("XTCRM3.0")
public class UserInfoController {

    @Autowired
    private UserInfoService userInfoService;
    @Autowired
    private UserInfoFieldSettingService userInfoFieldSettingService;

    /**
     * 通过用户id查询用户资料
     *
     * @param userId 用户id
     * @return
     */
    @GetMapping("/userinfo/byuserid")
    @CheckPermission
    @ApiOperation("通过用户id查询用户资料")
    @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = true)
    @Desensitized
    public BizResult<UserInfoDTO> getUserInfo(@RequestParam @Min(1) Long userId) {
        UserInfo userInfo = userInfoService.getUserInfoByUserId(userId);
        UserInfoDTO dto = UserInfoMapping.INSTANCE.toDTO(userInfo);

        return new BizResult<>(dto);
    }

    /**
     * 通过用户id查询用户资料<br/>
     * 会员编辑时调用该接口查询，不做数据脱敏。
     *
     * @param userId 用户id
     * @return
     */
    @GetMapping("/userinfo/byuserid2")
    @CheckPermission({PermissionList.MEMBER_EDIT,PermissionList.MSD_OP})
    @ApiOperation("通过用户id查询用户资料")
    @ApiImplicitParam(dataType = "query", name = "userId", value = "用户id", required = true)
    public BizResult<UserInfoDTO> getUserInfo2(@RequestParam @Min(1) Long userId) {
        UserInfo userInfo = userInfoService.getUserInfoByUserId(userId);
        UserInfoDTO dto = UserInfoMapping.INSTANCE.toDTO(userInfo);

        return new BizResult<>(dto);
    }

    /**
     * 通过集团id和手机号查询用户资料
     *
     * @param groupId 集团id
     * @param mobile  手机号
     * @return
     */
    @GetMapping("/userinfo/bymobile")
    @CheckPermission
    @ApiOperation("通过集团id和手机号查询用户资料")
    @ApiImplicitParams({
            @ApiImplicitParam(dataType = "query", name = "groupId", value = "集团id", required = true),
            @ApiImplicitParam(dataType = "query", name = "mobile", value = "手机号", required = true)
    })
    @Desensitized
    public BizResult<UserInfoDTO> getUserInfoByMobile(@RequestParam Long groupId, @RequestParam String mobile) {
        UserInfo userInfo = userInfoService.getUserInfoByMobile(groupId, mobile);
        UserInfoDTO dto = UserInfoMapping.INSTANCE.toDTO(userInfo);

        return new BizResult<>(dto);
    }

    /**
     * 更新会员资料
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/userinfo/update")
    @CheckPermission
    @ApiOperation("更新会员资料")
    public BizResult updateUserInfo(@RequestBody @Validated UserInfoUpdateRequest request) {
        UserInfoUpdateParam param = UserInfoMapping.INSTANCE.toParam(request);
        boolean success = userInfoService.update(param);
        return new BizResult(success);
    }

    @GetMapping("/userinfo/fieldsetting/list")
    //@CheckPermission(PermissionList.USER_INFO_FIELD_SETTING_LIST)
    @ApiOperation("查询用户资料字段配置列表")
    public BizResult<List<UserInfoFieldSettingDTO>> getFieldSettingList(@RequestParam @Required Long groupId) {
        List<UserInfoFieldSetting> list = userInfoFieldSettingService.getList(groupId);
        return new BizResult<>(UserInfoFieldSettingMapping.INSTANCE.toDTOList(list));
    }

    @PostMapping("/userinfo/fieldsetting/batchupdate")
    @CheckPermission(PermissionList.USER_INFO_FIELD_SETTING)
    @ApiOperation("批量更新用户资料字段配置")
    public BizResult batchUpdateFieldSetting(@RequestBody @Validated @NotEmpty List<FieldSettingBatchUpdateRequest> request) {
        userInfoFieldSettingService.batchUpdate(request);
        return new BizResult();
    }

    @PostMapping("/userinfo/fieldsetting/delete/{id}")
    @CheckPermission(PermissionList.USER_INFO_FIELD_SETTING)
    @ApiOperation("删除用户资料字段配置")
    public BizResult deleteFieldSetting(@PathVariable("id") Long id) {
        userInfoFieldSettingService.delete(id);
        return new BizResult();
    }

    /**
     * 查询用户资料修改记录
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/userinfo/getChangeHistory")
    @CheckPermission({PermissionList.MEMBER_EDIT,PermissionList.MSD_SHOW})
    @ApiOperation("查询用户资料修改记录")
    public BizResult<Page<UserInfoChangeHistoryDTO>> getUserInfoChangeHistory(@RequestBody @Validated GetUserInfoChangeHistoryRequest request) {
       return userInfoService.getUserInfoChangeHistory(request);
    }

    /**
     * 查询用户资料修改记录明细
     *
     * @param request 查询参数
     * @return
     */
    @PostMapping("/userinfo/getChangeItems")
    @CheckPermission(PermissionList.MEMBER_EDIT)
    @ApiOperation("查询用户资料修改记录明细")
    public BizResult<Page<UserInfoChangeItemDTO>> getUserInfoChangeItems(@RequestBody @Validated GetUserInfoChangeItemRequest request) {
        return userInfoService.getUserInfoChangeItems(request);
    }
}
