package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.mall.dao.AuthConfigDao;
import com.jd.mallcoo.mall.domain.AuthConfigInsert;
import com.jd.mallcoo.mall.domain.AuthConfigPageQuery;
import com.jd.mallcoo.mall.domain.AuthConfigUpdate;
import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;

/**
 * 登录设置服务
 *
 * @author damon
 * @date 2020-08-18
 */
@Service
public class AuthConfigService {

    @Autowired
    private AuthConfigDao authConfigDao;

    /**
     * 查询用户登陆设置
     *
     * @param user
     * @return
     */
    public AuthConfig getAuthConfig(CMSUserDTO user) {
        if (user.getUserType() == UserTypeEnum.SHOP_USER.getCode()
                && user.getMallIdList() != null && user.getMallIdList().size() > 0) {
            return getByMallGroup(user.getMallIdList().get(0), null, AuthOrgEnum.SHOP);
        }
        if (user.getUserType() == UserTypeEnum.MALL_USER.getCode()
                && user.getMallIdList() != null && user.getMallIdList().size() > 0) {
            return getByMallGroup(user.getMallIdList().get(0), null, AuthOrgEnum.MALL);
        }
        if (user.getUserType() == UserTypeEnum.MALL_GROUP_USER.getCode()
                && user.getMallIdList() != null && user.getGroupIdList().size() > 0) {
            return getByMallGroup(null, user.getGroupIdList().get(0), AuthOrgEnum.GROUP);
        }
        return null;
    }

    /**
     * 查询商场或集团的登录配置
     *
     * @param mallId  商场id
     * @param authOrg 组织类型
     * @return 登录配置
     */
    public AuthConfig getByMallGroup(Long mallId, Long groupId, AuthOrgEnum authOrg) {
        return authConfigDao.getByMallGroup(null, mallId, groupId, authOrg, 0L);
    }

    /**
     * 查询登录设置信息
     *
     * @param authConfigId 登录设置主键
     * @return
     */
    public AuthConfig getAuthConfig(long authConfigId) {
        return authConfigDao.getAuthConfig(authConfigId);
    }

    /**
     * 分页查询登录设置集合
     *
     * @param pageQuery 分页查询参数类
     * @return
     */
    public Pager<AuthConfig> listAuthConfigs(@NonNull AuthConfigPageQuery pageQuery) {
        return authConfigDao.listAuthConfigs(pageQuery);
    }

    /**
     * 新增登录设置
     *
     * @param insert 新增登录设置信息
     */
    public void insertAuthConfig(@NonNull AuthConfigInsert insert, CMSUserDTO user) {
        AuthConfig authConfig = buildAuthConfig(insert, user);
        authConfigDao.insertAuthConfig(authConfig);
    }

    /**
     * 更新登录设置
     *
     * @param authConfigUpdate 要更新的内容
     */
    public void updateAuthConfig(@NonNull AuthConfigUpdate authConfigUpdate, CMSUserDTO user) {
        authConfigDao.updateAuthConfig(authConfigUpdate, user);
    }

    /**
     * 构建登录设置实体
     *
     * @param insert 新增登录设置信息
     * @return
     */
    private AuthConfig buildAuthConfig(@NonNull AuthConfigInsert insert, CMSUserDTO user) {
        AuthConfig authConfig = new AuthConfig();
        authConfig.setAuthOrgType(insert.getAuthOrganizationType().getCode());
        if (AuthOrgEnum.GROUP.equals(insert.getAuthOrganizationType())) {
            authConfig.setGroupId(insert.getOrganizationId());
            authConfig.setGroupName(insert.getOrganizationName());
        } else {
            authConfig.setMallId(insert.getOrganizationId());
            authConfig.setMallName(insert.getOrganizationName());
        }

        if (insert.getAuthType() != null) {
            authConfig.setAuthType(insert.getAuthType().getCode());
        } else {
            authConfig.setAuthType(AuthTypeEnum.NONE.getCode());
        }
        authConfig.setAuth(insert.isAuth());
        authConfig.setAutoLogout(insert.isAutoLogout());
        authConfig.setAutoLogoutMinute(insert.getAutoLogoutMinute());
        authConfig.setForceModifyPassword(insert.isForceModifyPassword());
        authConfig.setModifyValidDays(insert.getModifyValidDays());

        authConfig.setCreateTime(LocalDateTime.now());
        authConfig.setUpdateTime(LocalDateTime.now());

        authConfig.setCreatorId(user.getId());
        authConfig.setCreator(user.getName());
        authConfig.setUpdatorId(user.getId());
        authConfig.setUpdator(user.getName());
        authConfig.setStatus(StatusEnum.NORMAL.getCode());
        authConfig.setHasAppointUser(insert.getHasAppointUser());
        authConfig.setAppointUserName(insert.getAppointUserName());
        return authConfig;
    }

    /**
     * 通过商场或集团查询单个
     *
     * @param orgId   商场/集團id
     * @param authOrg 组织类型
     * @return
     */
    public void checkAuthConfigInsert(Long orgId, AuthOrgEnum authOrg, Long id) {
        long mallId = authOrg == AuthOrgEnum.GROUP ? 0 : orgId;
        long groupId = authOrg == AuthOrgEnum.GROUP ? orgId : 0;
        AuthConfig config = authConfigDao.getByMallGroup(0L, mallId, groupId, authOrg, id);
        if (config != null) {
            throw new BizException(ExceptionEnum.AUTH_CONFIG_ALREADY_EXISTS);
        }
    }


    /**
     * 判断登录配置是否对当前用户生效（含指定用户范围）
     */
    public boolean isAuthConfigApplicableToUser(AuthConfig authConfig, String userName) {
        if (authConfig == null) {
            return false;
        }
        if (authConfig.getHasAppointUser() == null || authConfig.getHasAppointUser() != 1) {
            return true;
        }
        return isUserInAppointList(authConfig.getAppointUserName(), userName);
    }

    /**
     * 判断用户是否通过强制修改密码判断
     *
     * @param updateDays  密码已修改天数
     * @param mallId      商场ID
     * @param groupId     集团ID
     * @param authOrgType 用户类型
     * @param userName    登录用户名
     * @return true=密码仍在有效期内或配置对该用户不生效
     */
    public boolean checkPassForceModifyPassword(Integer updateDays, Long mallId, Long groupId, Integer authOrgType, String userName) throws BizException {
        AuthConfig authConfig = authConfigDao.getByMallGroup(0L, mallId, groupId, AuthOrgEnum.getEnum(authOrgType), 0L);
        //如果找不到记录或者 强制修改密码未开启 直接返回通过
        if (authConfig == null || !authConfig.isForceModifyPassword()) {
            return true;
        }
        if (!isAuthConfigApplicableToUser(authConfig, userName)) {
            return true;
        }
        if (updateDays < 0 || authConfig.getModifyValidDays() <= updateDays) {
            return false;
        } else {
            return true;
        }

    }

    private boolean isUserInAppointList(String appointUserName, String userName) {
        if (!StringUtils.hasText(appointUserName) || !StringUtils.hasText(userName)) {
            return false;
        }
        for (String name : appointUserName.split(";")) {
            if (userName.equals(name.trim())) {
                return true;
            }
        }
        return false;
    }
}
