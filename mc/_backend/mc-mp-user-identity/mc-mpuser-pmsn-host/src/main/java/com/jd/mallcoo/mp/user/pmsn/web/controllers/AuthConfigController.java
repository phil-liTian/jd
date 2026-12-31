package com.jd.mallcoo.mp.user.pmsn.web.controllers;

import com.jd.mallcoo.mall.domain.AuthConfigInsert;
import com.jd.mallcoo.mall.domain.AuthConfigPageQuery;
import com.jd.mallcoo.mall.domain.AuthConfigUpdate;
import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mall.service.MallGroupService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DateUtils;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.AuthConfigQueryRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.InsertAuthConfigRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.UpdateAuthConfigRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.AuthConfigDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.AuthConfigSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallGroupSimpleDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.MallSimpleDTO;
import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pmsn.core.domain.PermissionList;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * 登录设置
 *
 * @author damon
 * @date 2020-08-16
 */
@RestController
@CrossOrigin
@RequestMapping("authConfig")
public class AuthConfigController {

    @Autowired
    private AuthConfigService authConfigService;

    @Autowired
    private MallService mallService;

    @Autowired
    private MallGroupService mallGroupService;

    /**
     * 查询登录设置信息
     *
     * @param authConfigId 登录设置主键
     * @return
     */
    @GetMapping("/authConfig/{authConfigId}")
    @CheckPermission(value = {PermissionList.AuthConfigEdit})
    public AuthConfigDTO getAuthConfig(@PathVariable long authConfigId) {
        AuthConfig authConfig = authConfigService.getAuthConfig(authConfigId);
        checkUserPermission(authConfig.getMallId(), AuthContextUtil.getCurrentUser());
        return ModelConverter.toVo(authConfig, AuthConfigDTO.class);
    }

    /**
     * 当前用户集团集合
     *
     * @return
     */
    @PostMapping("/getGroupList")
    public List<MallGroupSimpleDTO> getGroupList() {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        List<Long> groupIds = user.getGroupIdList();
        return mallGroupService.getGroupListByIds(groupIds);
    }

    /**
     * 当前用户商场集合
     *
     * @return
     */
    @PostMapping("/getMallList")
    public List<MallSimpleDTO> getMallList() {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        List<Long> mallIds = user.getMallIdList();
        return mallService.getMallSimpleListByIds(mallIds);
    }

    /**
     * 分页查询登录设置集合
     *
     * @param request 登录设置列表查询参数
     * @return
     */
    @PostMapping("/authconfigs")
    @CheckPermission(value = {PermissionList.AuthConfigList})
    public Pager<AuthConfigSimpleDTO> listAuthConfigs(@RequestBody @Validated AuthConfigQueryRequest request) {
        AuthOrgEnum authOrgType = Optional.ofNullable(request.getAuthOrganizationType()).map(AuthOrgEnum::getEnum).orElse(null);
        AuthTypeEnum authType = Optional.ofNullable(request.getAuthType()).map(AuthTypeEnum::getEnum).orElse(null);

        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        checkUserPermission(0L, user);
        List<Long> groupIds = new ArrayList<>();
        List<Long> mallIds = user.getMallIdList();

        if (user.getUserType() == UserTypeEnum.INNER_USER.getCode()) {
            mallIds = null;
            groupIds = null;
        }
        if (user.getUserType() == UserTypeEnum.OPERATION_USER.getCode()
                || user.getUserType() == UserTypeEnum.MALL_GROUP_USER.getCode()) {
            groupIds = user.getGroupIdList();
        }
        AuthConfigPageQuery query = new AuthConfigPageQuery(authOrgType, request.getOrganizationId(),
                request.getOrganizationName(), request.getAutoLogout(),
                request.getAuth(), authType, groupIds,
                mallIds, request.getPageIndex(), request.getPageSize());

        Pager<AuthConfig> authConfigs = authConfigService.listAuthConfigs(query);

        List<AuthConfigSimpleDTO> data = getAuthConfigSimpleDTOS(authConfigs);

        return new Pager<>(authConfigs.getPageIndex(), authConfigs.getPageSize(), authConfigs.getTotalCount(), data);
    }

    private List<AuthConfigSimpleDTO> getAuthConfigSimpleDTOS(Pager<AuthConfig> authConfigs) {
        List<AuthConfig> authConfigsData = authConfigs.getData();
        if (authConfigsData != null && authConfigsData.size() > 0) {
            List<AuthConfigSimpleDTO> data = ModelConverter.toVos(authConfigsData, AuthConfigSimpleDTO.class);
            data.forEach(it -> {

                AuthConfig config = authConfigsData.stream().filter(c -> it.getId() == c.getId())
                        .findFirst().get();
                it.setUserType(config.getAuthOrgType());
                it.setUpdateTime(DateUtils.asDate(config.getUpdateTime()));
                it.setCreateTime(DateUtils.asDate(config.getCreateTime()));
                long mallId = config.getMallId();
                long groupId = config.getGroupId();
                if (mallId > 0) {
                    it.setOrganizationId(mallId);
                    it.setOrganizationName(authConfigsData.stream().filter(c -> it.getId() == c.getId())
                            .findFirst().get().getMallName());
                }
                if (groupId > 0) {
                    it.setOrganizationId(groupId);
                    it.setOrganizationName(authConfigsData.stream().filter(c -> it.getId() == c.getId())
                            .findFirst().get().getGroupName());
                }
            });
            return data;
        }
        return new ArrayList<>();
    }

    /**
     * 新增登录设置
     *
     * @param request 新增登录设置请求参数
     */
    @CheckPermission(PermissionList.AuthConfigEdit)
    @PostMapping("/insertAuthConfig")
    public boolean insertAuthConfig(@RequestBody @Validated InsertAuthConfigRequest request) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        checkUserPermission(request.getOrganizationId(), user);
        AuthOrgEnum authOrgType = Optional.of(request.getAuthOrganizationType()).map(AuthOrgEnum::getEnum).orElse(null);
        AuthTypeEnum authType = Optional.ofNullable(request.getAuthType()).map(AuthTypeEnum::getEnum).orElse(null);
        authConfigService.checkAuthConfigInsert(request.getOrganizationId(), authOrgType, 0L);

        AuthConfigInsert insert = new AuthConfigInsert(authOrgType, request.getOrganizationId(), request.getOrganizationName(), request.isAutoLogout(),
                request.getAutoLogoutMinute(), request.isAuth(), authType, request.isForceModifyPassword(), request.getModifyValidDays());

        if (request.getHasAppointUser()!=null) {
            insert.setHasAppointUser(request.getHasAppointUser());
            if (request.getHasAppointUser() == 1){
                insert.setAppointUserName(request.getAppointUserName());
            }
        }
        authConfigService.insertAuthConfig(insert, user);
        return true;
    }

    private void checkUserPermission(long orgId, CMSUserDTO user) {
        Integer userType = user.getUserType();
        List<Long> mallIds = user.getMallIdList();
        List<Long> groupIds = user.getGroupIdList();
        if (userType.equals(UserTypeEnum.SHOP_USER.getCode())) {
            throw new BizException(ExceptionEnum.NO_PERMISSION);
        }
        if (orgId > 0 && userType.equals(UserTypeEnum.MALL_USER.getCode())) {
            if (mallIds == null || !mallIds.contains(orgId)) {
                throw new BizException(ExceptionEnum.NO_PERMISSION);
            }
        }
    }

    /**
     * 更新登录设置
     *
     * @param authConfigId 登录设置id
     * @param request      更新登录设置请求参数
     */
    @CheckPermission(PermissionList.AuthConfigEdit)
    @PostMapping("/updateAuthConfig/{authConfigId}")
    public void updateAuthConfig(@PathVariable("authConfigId") long authConfigId, @RequestBody @Validated UpdateAuthConfigRequest request) {
        AuthTypeEnum authType = Optional.ofNullable(request.getAuthType()).map(AuthTypeEnum::getEnum).orElse(null);

        AuthConfigUpdate update = new AuthConfigUpdate(authConfigId, request.isAutoLogout(), request.getAutoLogoutMinute(), request.isAuth(),
                authType, request.isForceModifyPassword(), request.getModifyValidDays());

        if (request.getHasAppointUser()!=null) {
            update.setHasAppointUser(request.getHasAppointUser());
            if (request.getHasAppointUser() == 1){
                update.setAppointUserName(request.getAppointUserName());
            }
        }
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        authConfigService.updateAuthConfig(update, user);
    }
}
