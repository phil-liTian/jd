package com.jd.mallcoo.mall.dao;

import com.jd.mallcoo.mall.domain.AuthConfigPageQuery;
import com.jd.mallcoo.mall.domain.AuthConfigUpdate;
import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.lang.NonNull;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 登录认证配置仓储
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 15:04
 */
@Component
public class AuthConfigDao {

    private static final String ID = "_id";
    private static final String AUTO_LOGOUT = "IsAutoLogOut";
    private static final String AUTO_LOGOUT_MINUTE = "AutoLogOutMinute";
    private static final String HASAPPOINTUSER = "HasAppointUser";
    private static final String APPOINTUSERNAME = "AppointUserName";
    private static final String AUTH = "IsAuth";
    private static final String AUTH_TYPE = "AuthType";
    private static final String FORCE_MODIFY_PASSWORD = "IsForceModifyPassword";
    private static final String MODIFY_VALID_DAYS = "ModifyValidDays";
    private static final String UPDATOR = "Updator";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String UPDATE_TIME = "UpdateTime";


    @Resource(name = "mallMongoTemplate")
    private MongoTemplate mongoTemplate;

    /**
     * 查询登录设置信息
     *
     * @param authConfigId 登录设置主键
     * @return
     */
    public AuthConfig getAuthConfig(long authConfigId) {
        Query query = new Query(Criteria.where(ID).is(authConfigId));
        return mongoTemplate.findOne(query, AuthConfig.class);
    }

    /**
     * 分页查询登录配置列表
     *
     * @param pageQuery 分页查询参数
     * @return
     */
    public Pager<AuthConfig> listAuthConfigs(@NonNull AuthConfigPageQuery pageQuery) {
        Criteria criteria = Criteria.where("Status").is(StatusEnum.NORMAL.getCode());

        //region 查询参数
        if (pageQuery.getAuthOrgType() != null) {
            criteria.and("AuthOrgType").is(pageQuery.getAuthOrgType().getCode());
        }
        if (pageQuery.getOrganizationId() != null && pageQuery.getOrganizationId() > 0 && StringUtils.isNotBlank(pageQuery.getOrganizationName())) {
            Pattern pattern = Pattern.compile("^.*" + pageQuery.getOrganizationName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where("MallID").is(pageQuery.getOrganizationId()), Criteria.where("GroupID").is(pageQuery.getOrganizationId()),
                    Criteria.where("MallName").regex(pattern), Criteria.where("GroupName").regex(pattern));
        } else if (pageQuery.getOrganizationId() != null && pageQuery.getOrganizationId() > 0) {
            criteria.orOperator(Criteria.where("MallID").is(pageQuery.getOrganizationId()), Criteria.where("GroupID").is(pageQuery.getOrganizationId()));
        } else if (StringUtils.isNotBlank(pageQuery.getOrganizationName())) {
            Pattern pattern = Pattern.compile("^.*" + pageQuery.getOrganizationName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where("MallName").regex(pattern), Criteria.where("GroupName").regex(pattern));
        }

        if (pageQuery.getAutoLogout() != null) {
            criteria.and("IsAutoLogOut").is(pageQuery.getAutoLogout());
        }
        if (pageQuery.getAuth() != null) {
            criteria.and("IsAuth").is(pageQuery.getAuth());
        }
        if (pageQuery.getAuthType() != null) {
            criteria.and("AuthType").is(pageQuery.getAuthType().getCode());
        }
        //endregion

        //region 数据权限参数
        boolean hasGroupIds = pageQuery.getGroupIds() != null && pageQuery.getGroupIds().size() > 0;
        boolean hasMallIds = pageQuery.getMallIds() != null && pageQuery.getMallIds().size() > 0;
        if (hasGroupIds && hasMallIds) {
            criteria = criteria.orOperator(Criteria.where("GroupID").in(pageQuery.getGroupIds()),
                    Criteria.where("MallID").in(pageQuery.getMallIds()));
        } else if (hasGroupIds) {
            criteria = criteria.and("GroupID").in(pageQuery.getGroupIds());
        } else if (hasMallIds) {
            criteria = criteria.and("MallID").in(pageQuery.getMallIds());
        }
        //endregion

        Query query = new Query(criteria);
        Long totalCount = mongoTemplate.count(query, AuthConfig.class);
        if (totalCount == 0) {
            return new Pager<>(pageQuery.getPageIndex(), pageQuery.getPageSize(), 0, new ArrayList<>());
        }

        query.with(Sort.by(Sort.Direction.DESC, "Createtime"))
                .skip((pageQuery.getPageIndex() - 1) * pageQuery.getPageSize())
                .limit(pageQuery.getPageSize());
        List<AuthConfig> authConfigs = mongoTemplate.find(query, AuthConfig.class);

        return new Pager<>(pageQuery.getPageIndex(), pageQuery.getPageSize(), totalCount, authConfigs);
    }

    /**
     * 新增登录设置
     *
     * @param authConfig 登录设置信息
     */
    public void insertAuthConfig(@NonNull AuthConfig authConfig) {
        mongoTemplate.insert(authConfig);
    }

    /**
     * 更新登录设置
     *
     * @param authConfigUpdate 要更新的内容
     */
    public void updateAuthConfig(@NonNull AuthConfigUpdate authConfigUpdate, CMSUserDTO user) {
        Query query = new Query(Criteria.where(ID).is(authConfigUpdate.getId()));
        Update update = new Update()
                .set(AUTO_LOGOUT, authConfigUpdate.isAutoLogout())
                .set(AUTO_LOGOUT_MINUTE, authConfigUpdate.getAutoLogoutMinute())
                .set(HASAPPOINTUSER, authConfigUpdate.getHasAppointUser())
                .set(APPOINTUSERNAME, authConfigUpdate.getAppointUserName())
                .set(AUTH, authConfigUpdate.isAuth())
                .set(AUTH_TYPE, authConfigUpdate.getAuthType() == null ? AuthTypeEnum.NONE.getCode() : authConfigUpdate.getAuthType().getCode())
                .set(FORCE_MODIFY_PASSWORD, authConfigUpdate.isForceModifyPassword())
                .set(MODIFY_VALID_DAYS, authConfigUpdate.getModifyValidDays())
                .set(UPDATOR, user.getName())
                .set(UPDATOR_ID, user.getId())
                .set(UPDATE_TIME, LocalDateTime.now());

        mongoTemplate.findAndModify(query, update, AuthConfig.class);
    }

    /**
     * 通过商场或集团查询单个
     *
     * @param configId  配置id
     * @param mallId    商场id
     * @param groupId   集团id
     * @param authOrg   组织类型
     * @param excludeId 排除的配置id
     * @return
     */
    public AuthConfig getByMallGroup(Long configId, Long mallId, Long groupId, AuthOrgEnum authOrg, Long excludeId) {
        Criteria criteria = Criteria.where("Status").ne(StatusEnum.DELETED.getCode());
        if (configId != null && configId > 0) {
            criteria = criteria.and("id").is(configId);
        }
        if (mallId != null && mallId > 0) {
            criteria = criteria.and("MallID").is(mallId);
        }
        if (groupId != null && groupId > 0) {
            criteria = criteria.and("GroupID").is(groupId);
        }
        if (authOrg != null) {
            criteria = criteria.and("AuthOrgType").is(authOrg.getCode());
        }
        if (excludeId > 0) {
            criteria = criteria.and("id").ne(excludeId);
        }
        return mongoTemplate.findOne(new Query(criteria), AuthConfig.class);
    }
}
