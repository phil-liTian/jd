package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.contract.dto.UserChangeLogDTO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.amqp.rabbit.core.RabbitTemplate;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Component;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.UUID;
import java.util.regex.Pattern;

/**
 * 用户信息仓储
 *
 * @author xyy
 * @date 2020-09-02
 */
@Component
public class MpUserDao {

    private static final Logger logger = LoggerFactory.getLogger(MpUserDao.class);

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired(required = false)
    private RabbitTemplate rabbitTemplate;

    private static final String WEIXIN_OPENID = "WeiXinOpenID";

    private static final String WEIXIN_UNION_ID = "WeiXinUnionID";

    private static final String WEIXIN_LITE_OPENID = "WeiXinLiteOpenID";

    /**
     * 当前登录用户
     */
    private CMSUserDTO currentUser() {
        return AuthContextUtil.getCurrentUser();
    }

    //region 字段
    private static final String ID = "_id";
    private static final String NAME = "Name";
    private static final String STATUS = "Status";
    private static final String ISACTIVATION = "IsActivation";
    private static final String PASSWORD = "Password";
    private static final String PASSWORD_HISTORY = "PasswordHistory";
    private static final String MODIFYPASSWORDTIME = "ModifyPasswordTime";
    private static final String FLAG = "Flag";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UPDATOR = "Updator";
    private static final String UPDATOR_ID = "UpdatorID";
    private static final String CREATE_TIME = "CreateTime";
    private static final String CREATOR = "Creator";
    private static final String CREATOR_ID = "CreatorID";
    //endregion

    //region MQ 配置
    private static final String USER_EXCHANGE = "mpuser.service.change";
    private static final String USER_CHANGE_ROUTING_KEY = "mpuser.change";
    //endregion

    //region 分页查询用户列表【getUserPage】

    /**
     * 分页查询用户列表
     *
     * @param mallId             商场ID
     * @param shopId             商户ID
     * @param status             状态
     * @param identityType       用户类型
     * @param keyWord            关键字
     * @param availableUserTypes 当前用户可访问用户类型【为空则不限制】
     * @param availableMallIds   当前用户可访问商场【为空则不限制】
     * @param pageIndex          页码 从0开始
     * @param pageSize           页大小
     * @author xyy
     * @date 2020-09-01
     */
    public Pager<CMSUser> getUserPage(Long mallId, Long shopId, @Nullable Integer status, Integer flag, Integer identityType, String keyWord,
                                      List<Integer> availableUserTypes, List<Long> availableMallIds, List<Long> availableShopIds, int pageIndex, int pageSize) {
        Criteria criteria = Criteria.where("Status").ne(-1);
        if (mallId != null && mallId > 0) {
            if (availableMallIds == null || availableMallIds.isEmpty() || availableMallIds.contains(mallId)) {
                criteria.and("MallIDList").elemMatch(new Criteria().in(mallId));
            } else {
                return new Pager<>(pageIndex, pageSize, 0L, new ArrayList<>());
            }
        } else if (availableMallIds != null && !availableMallIds.isEmpty()) {
            criteria.and("MallIDList").elemMatch(new Criteria().in(availableMallIds));
        }
        if (shopId != null && shopId > 0) {
            if (availableShopIds == null || availableShopIds.isEmpty() || availableShopIds.contains(mallId)) {
                criteria.and("ShopIDList").elemMatch(new Criteria().in(shopId));
            } else {
                return new Pager<>(pageIndex, pageSize, 0L, new ArrayList<>());
            }
        } else if (availableShopIds != null && !availableShopIds.isEmpty()) {
            criteria.and("ShopIDList").elemMatch(new Criteria().in(availableShopIds));
        }
        if (status != null) {
            if (status.equals(-1)) {
                criteria.and("IsActivation").is(1);
            } else {
                criteria.andOperator(Criteria.where("Status").is(status), Criteria.where("IsActivation").ne(1));
            }
        }
        if (flag != null) {
            if (flag.equals(3)) {
                criteria.and("Flag").is(3);
            } else {
                criteria.and("Flag").ne(3);
            }
        }
        if (identityType != null) {
            if (availableUserTypes != null && !availableUserTypes.isEmpty() && availableUserTypes.contains(identityType)) {
                criteria.and("IdentityType").is(identityType);
            } else {
                return new Pager<>(pageIndex, pageSize, 0L, new ArrayList<>());
            }
        } else if (availableUserTypes != null && !availableUserTypes.isEmpty()) {
            criteria.and("IdentityType").in(availableUserTypes);
        }
        if (keyWord != null && !keyWord.isBlank()) {
            Pattern pattern = Pattern.compile("^.*" + keyWord + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where("Name").regex(pattern), Criteria.where("NickName").regex(pattern), Criteria.where("RealName").regex(pattern));
        }
        Query query = new Query(criteria);
        long count = this.mongoTemplate.count(query, CMSUser.class);
        List<CMSUser> users = new ArrayList<>();
        if (count > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
            query.with(Sort.by(Sort.Direction.ASC, ID));
            users = this.mongoTemplate.find(query, CMSUser.class);
        }
        return new Pager<>(pageIndex, pageSize, count, users);
    }
    //endregion

    //region 查询导出用户列表【getUserExport】

    /**
     * 查询导出用户列表
     *
     * @param mallId             商场ID
     * @param shopId             商户ID
     * @param status             状态
     * @param userType           用户类型
     * @param keyWord            关键字
     * @param availableUserTypes 当前用户可访问用户类型【为空则不限制】
     * @param availableMallIds   当前用户可访问商场【为空则不限制】
     * @author xyy
     * @date 2020-09-02
     */
    public List<CMSUser> getUserExport(String mallId, String shopId, String status, String flag, String userType, String keyWord,
                                       List<Integer> availableUserTypes, List<Long> availableMallIds, List<Long> availableShopIds) throws BizException {
        Criteria criteria = Criteria.where("Status").ne(-1);
        if (mallId != null && !mallId.isBlank()) {
            if (availableMallIds == null || availableMallIds.isEmpty() || availableMallIds.contains(Long.parseLong(mallId))) {
                criteria.and("MallIDList").elemMatch(new Criteria().in(Long.parseLong(mallId)));
            } else {
                return new ArrayList<>();
            }
        } else if (availableMallIds != null && !availableMallIds.isEmpty()) {
            criteria.and("MallIDList").elemMatch(new Criteria().in(availableMallIds));
        }
        if (shopId != null && !shopId.isBlank()) {
            if (availableShopIds == null || availableShopIds.isEmpty() || availableShopIds.contains(Long.parseLong(shopId))) {
                criteria.and("ShopIDList").elemMatch(new Criteria().in(Long.parseLong(shopId)));
            } else {
                return new ArrayList<>();
            }
        } else if (availableShopIds != null && !availableShopIds.isEmpty()) {
            criteria.and("ShopIDList").elemMatch(new Criteria().in(availableShopIds));
        }
        if (status != null && !status.isBlank()) {
            if ("-1".equals(status)) {
                criteria.and("IsActivation").is(1);
            } else {
                criteria.andOperator(Criteria.where("Status").is(Integer.parseInt(status)), Criteria.where("IsActivation").ne(1));
            }
        }
        if (StringUtils.isNotBlank(flag)) {
            if ("3".equals(flag)) {
                criteria.and("Flag").is(3);
            } else {
                criteria.and("Flag").ne(3);
            }
        }
        if (userType != null && !userType.isBlank()) {
            if (availableUserTypes != null && !availableUserTypes.isEmpty() && availableUserTypes.contains(Integer.parseInt(userType))) {
                criteria.and("IdentityType").is(Integer.parseInt(userType));
            } else {
                return new ArrayList<>();
            }
        } else if (availableUserTypes != null && !availableUserTypes.isEmpty()) {
            criteria.and("IdentityType").in(availableUserTypes);
        }
        if (keyWord != null && !keyWord.isBlank()) {
            Pattern pattern = Pattern.compile("^.*" + keyWord + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where("Name").regex(pattern), Criteria.where("NickName").regex(pattern), Criteria.where("RealName").regex(pattern));
        }
        Query query = new Query(criteria);
        long count = this.mongoTemplate.count(query, CMSUser.class);
        if (count <= 0) {
            throw new BizException(ExceptionEnum.EXPORT_DATA_ISNULL);
        }
        if (count > 1000) {
            throw new BizException(ExceptionEnum.EXPORT_DATA_IS_TOO_MANY);
        }
        query.with(Sort.by(Sort.Direction.ASC, "ID"));
        return this.mongoTemplate.find(query, CMSUser.class);
    }
    //endregion

    //region 根据用户ID查询有效用户实体 【getUserByID】

    /**
     * 根据用户ID查询有效用户实体
     *
     * @param uid 用户ID
     */
    public CMSUser getUserByID(long uid) {
        Criteria criteria = Criteria.where(ID).is(uid).and(STATUS).is(1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 根据用户ID查询有效用户实体
     *
     * @param uid 用户ID
     */
    public CMSUser getEditUserByID(long uid) {
        Criteria criteria = Criteria.where(ID).is(uid).and(STATUS).ne(-1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 根据用户ID查询用户实体 支持状态查询
     *
     * @param uid          用户ID
     * @param status       用户状态
     * @param isActivation 激活状态
     */
    public CMSUser getUserByID(long uid, @Nullable Integer status, @Nullable Integer isActivation) {
        Criteria criteria = Criteria.where(ID).is(uid);
        if (status != null) {
            criteria.and(STATUS).is(status);
        }
        if (isActivation != null) {
            criteria.and(ISACTIVATION).is(isActivation);
        }
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion

    //region 根据用户ID和密码查询用户 【getUserByIDAndPwd】

    /**
     * 根据用户ID和密码查询用户
     *
     * @param uid 用户ID
     * @param pwd 用户密码
     */
    public CMSUser getUserByIDAndPwd(long uid, String pwd) {
        Criteria criteria = Criteria.where(ID).is(uid).and(PASSWORD).is(pwd);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion

    //region 根据用户名和密码查询用户 【getUserByNameAndPwd】

    /**
     * 根据用户ID和密码查询用户
     *
     * @param name 用户名
     * @param pwd  用户密码
     */
    public CMSUser getUserByNameAndPwd(String name, String pwd) {
        Criteria criteria = Criteria.where(NAME).is(name).and(PASSWORD).is(pwd);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion

    //region 校验用户名是否存在 【nameExists】

    /**
     * 校验用户名是否存在
     *
     * @param name 要检验的用户名
     */
    public boolean nameExists(String name) {
        //校验时忽略删除的用户
        Criteria criteria = Criteria.where(NAME).is(name).and(STATUS).ne(-1);
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, CMSUser.class);
    }

    /**
     * 校验用户名是否存在
     *
     * @param name 要检验的用户名
     * @param uid  要排除的用户ID 【用于编辑时校验】
     */
    public boolean nameExists(String name, long uid) {
        //校验时忽略删除的用户
        Criteria criteria = Criteria.where(NAME).is(name).and(ID).ne(uid).and(STATUS).ne(-1);
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, CMSUser.class);
    }
    //endregion

    //region 冻结解冻用户 【updateStatus】

    /**
     * 冻结解冻用户
     *
     * @param uid    用户ID
     * @param status 状态
     */
    public Boolean updateStatus(long uid, int status) {
        // 获取变更前的用户数据
        CMSUser beforeUser = getEditUserByID(uid);
        // 获取变更后的用户数据（用于发送MQ）
        CMSUser afterUser = getEditUserByID(uid);

        Criteria criteria = Criteria.where(ID).is(uid);
        Update update = new Update().set(STATUS, status);
        update.set(UPDATOR_ID, currentUser().getId());
        update.set(UPDATOR, currentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());
        var updateResult = this.mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class);

        if (updateResult.wasAcknowledged()) {
            // 发送用户变更 MQ (冻结/解冻)
            afterUser.setStatus(status);
            sendUserChangeLog(afterUser, 3, beforeUser);
        }

        return updateResult.wasAcknowledged();
    }
    //endregion

    //region 删除用户  【deleteUser】

    /**
     * 删除用户
     *
     * @param uid 用户ID
     */
    public Boolean deleteUser(long uid) {
        // 获取变更前的用户数据
        CMSUser beforeUser = getEditUserByID(uid);
        // 获取变更后的用户数据（用于发送MQ）
        CMSUser afterUser = getEditUserByID(uid);

        Criteria criteria = Criteria.where(ID).is(uid);
        Update update = new Update().set(STATUS, -1);
        update.set(UPDATOR_ID, currentUser().getId());
        update.set(UPDATOR, currentUser().getName());
        update.set(UPDATE_TIME, LocalDateTime.now());
        var updateResult = this.mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class);

        if (updateResult.wasAcknowledged()) {
            // 发送用户变更 MQ (删除)
            afterUser.setStatus(-1);
            sendUserChangeLog(afterUser, 4, beforeUser);
        }

        return updateResult.wasAcknowledged();
    }
    //endregion

    //region 修改激活状态 【modifyIsActivation】

    /**
     * 修改激活状态
     *
     * @param userId       用户ID
     * @param isActivation 1：未激活，2：已激活
     */
    public Boolean updateIsActivation(long userId, int isActivation) {
        // 获取变更前的用户数据
        CMSUser beforeUser = getEditUserByID(userId);

        Criteria criteria = Criteria.where(ID).is(userId);
        Query query = new Query(criteria);
        Update update = new Update().set(ISACTIVATION, isActivation);
        var updateResult = mongoTemplate.updateFirst(query, update, CMSUser.class);

        if (updateResult.wasAcknowledged()) {
            // 获取变更后的用户数据（用于发送MQ）
            CMSUser afterUser = getEditUserByID(userId);
            // 发送用户变更 MQ (激活/取消激活)，复用 3-状态变更 事件类型
            sendUserChangeLog(afterUser, 3, beforeUser);
        }

        return updateResult.wasAcknowledged();
    }

    //endregion

    //region 修改密码 【updatePassword】

    /**
     * 修改密码
     *
     * @param uid    用户ID
     * @param newPwd 新密码
     */
    public Boolean updatePassword(long uid, String newPwd, List<String> PasswordHistory) {
        Criteria criteria = Criteria.where(ID).is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(PASSWORD, newPwd);
        update.set(PASSWORD_HISTORY, PasswordHistory);
        update.set(MODIFYPASSWORDTIME, LocalDateTime.now());
        update.set(FLAG, 1);
        update.set(UPDATE_TIME, LocalDateTime.now());
        update.set(UPDATOR, currentUser().getName());
        update.set(UPDATOR_ID, currentUser().getId());
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    /**
     * 重置密码
     * 重置密码将用户更新为未激活
     *
     * @param uid        用户ID
     * @param defaultPwd 默认密码
     * @param reset      是否为重置密码
     */
    public Boolean updatePassword(long uid, String defaultPwd, List<String> PasswordHistory, @Nullable Boolean reset) {
        Criteria criteria = Criteria.where(ID).is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(PASSWORD, defaultPwd);
        update.set(PASSWORD_HISTORY, PasswordHistory);
        update.set(FLAG, 1);
        update.set(UPDATE_TIME, LocalDateTime.now());
        update.set(UPDATOR, currentUser().getName());
        update.set(UPDATOR_ID, currentUser().getId());
        if (reset != null && reset) {
            update.set(ISACTIVATION, 1);
        }
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }
    //endregion

    //region 新增用户  【addUser】

    /**
     * 新增用户
     *
     * @param user 新增的用户
     */
    public CMSUser addUser(CMSUser user) {
        var result = this.mongoTemplate.insert(user);
        // 发送用户创建 MQ
        sendUserChangeLog(user, 1, null);
        return result;
    }
    //endregion

    //region  更新用户 【updateUser】

    /**
     * 更新用户
     *
     * @param user 要更新的用户
     */
    public boolean updateUser(@NotNull CMSUser user) {
        // 获取变更前的用户数据
        CMSUser beforeUser = getEditUserByID(user.getId());

        Criteria criteria = Criteria.where(ID).is(user.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("NickName", user.getNickName());
        update.set("RealName", user.getRealName());
        update.set("Email", user.getEmail());
        update.set("Mobile", user.getMobile());
        update.set("City", user.getCity());
        update.set("Company", user.getCompany());
        update.set("Avatar", user.getAvatar());
        update.set("IdentityType", user.getUserType());
        //update.set("Password", user.getPassword());
        update.set("RoleIDList", user.getRoleIdList());
        update.set("RoleName", user.getRoleName());
        update.set("MallIDList", user.getMallIdList());
        update.set("MallName", user.getMallName());
        update.set("GroupIDList", user.getGroupIdList());
        update.set("OrgIDList", user.getOrgIdList());
        update.set("OrgName", user.getOrgName());
        update.set("ShopIDList", user.getShopIDList());
        update.set("ShopName", user.getShopName());
        update.set("PayType", user.getPayType());
        update.set("UpdateTime", user.getUpdateTime());
        update.set("Updator", user.getUpdator());
        update.set("UpdatorID", user.getUpdatorId());
        if (StringUtils.isNotBlank(user.getPassword())) {
            update.set(PASSWORD, user.getPassword());
            update.set("ModifyPasswordTime", user.getModifyPasswordTime());
            update.set("PasswordHistory", user.getPasswordHistory());
            update.set("Flag", 1);
        }
        var result = this.mongoTemplate.updateFirst(query, update, CMSUser.class);

        if (result.wasAcknowledged()) {
            // 发送用户变更 MQ
            sendUserChangeLog(user, 2, beforeUser);
        }

        return result.wasAcknowledged();
    }
    //endregion


    public boolean updateUserOrgAndMall(CMSUser user) {
        Criteria criteria = Criteria.where("id").is(user.getId());
        Update update = new Update();
        update.set("OrgIDList", user.getOrgIdList());
        update.set("OrgName", user.getOrgName());
        update.set("MallIDList", user.getMallIdList());
        update.set("MallName", user.getMallName());
        var result = this.mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class);
        return result.wasAcknowledged();
    }

    public boolean getHasWeakAccount(Long mallId) {

        Criteria criteria = Criteria.where("MallIDList").is(mallId).and("Flag").is(3).and("Status").is(1);
        var result = this.mongoTemplate.exists(new Query(criteria), CMSUser.class);
        return result;
    }
    /**
     * 清除所有第三方关系
     *
     * @param userId
     * @return
     */
    public Boolean clearOpenId(long userId) {
        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set(WEIXIN_OPENID, "");
        update.set(WEIXIN_LITE_OPENID, "");
        update.set(WEIXIN_UNION_ID, "");
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    public Boolean unbindAuthKey(Long userId) {

        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("GoogleAuthSecretKey", "");
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    //region 发送用户变更 MQ 消息
    /**
     * 发送用户变更 MQ 消息
     *
     * @param user       用户信息
     * @param changeType 变更类型：1-创建 2-变更 3-冻结/解冻 4-删除
     * @param beforeUser 变更前的用户信息（变更时传入，创建时传null）
     */
    private void sendUserChangeLog(CMSUser user, int changeType, CMSUser beforeUser) {
        if (rabbitTemplate == null) {
            logger.warn("RabbitTemplate is not configured, skip sending MQ message");
            return;
        }
        try {
            var changeLog = new UserChangeLogDTO();
            // 事件类型映射：1-创建 2-变更 3-冻结/解冻 4-删除 → 1-创建 2-变更 3-状态变更
            changeLog.setEventType(changeType == 3 ? 3 : (changeType == 1 ? 1 : 2));
            changeLog.setUserId(String.valueOf(user.getId()));
            changeLog.setUserType(user.getUserType());
            changeLog.setAccount(user.getName());
            changeLog.setName(user.getRealName());
            changeLog.setNickName(user.getNickName());
            changeLog.setMobile(user.getMobile());
            changeLog.setEmail(user.getEmail());
            // 状态映射：CMSUser.Status（-1=删除 0=冻结 1=正常，待激活由 IsActivation=1 表达）
            // → MQ 状态（-1=删除 0=冻结 1=正常 2=待激活）
            changeLog.setStatus(toMqStatus(user));
            changeLog.setShopIds(user.getShopIDList());
            // 单商场场景取第一个
            if (user.getMallIdList() != null && !user.getMallIdList().isEmpty()) {
                changeLog.setMallId(user.getMallIdList().get(0));
            }
            changeLog.setMallIds(user.getMallIdList());
            // 集团ID取第一个
            if (user.getGroupIdList() != null && !user.getGroupIdList().isEmpty()) {
                changeLog.setGroupId(user.getGroupIdList().get(0));
            }

            var json = JsonUtil.serialize(changeLog);
            rabbitTemplate.convertAndSend(USER_EXCHANGE, USER_CHANGE_ROUTING_KEY, json);
            logger.info("用户变更MQ消息发送成功, userId:{}, changeType:{},Json串", user.getId(), changeType, json);
        } catch (Exception e) {
            logger.error("发送用户变更MQ消息失败, userId:{}, changeType:{}", user.getId(), changeType, e);
        }
    }

    /**
     * 将 CMSUser 状态映射为 MQ 消息状态
     * CMSUser：status=-1 删除 / 0 冻结 / 1 正常；IsActivation=1 待激活
     * MQ：-1 删除 / 0 冻结 / 1 正常 / 2 待激活
     */
    private int toMqStatus(CMSUser user) {
        if (user == null) {
            return 1;
        }
        // 待激活优先级最高：未删除/未冻结且 IsActivation=1
        if (user.getStatus() != -1 && user.getStatus() != 0 && user.getIsActivation() == 1) {
            return 2;
        }
        return user.getStatus();
    }
    //endregion
}
