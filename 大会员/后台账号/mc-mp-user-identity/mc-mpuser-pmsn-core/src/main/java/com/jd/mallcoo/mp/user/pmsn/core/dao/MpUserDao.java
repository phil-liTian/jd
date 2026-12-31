package com.jd.mallcoo.mp.user.pmsn.core.dao;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import org.apache.commons.lang3.StringUtils;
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
import java.util.regex.Pattern;

/**
 * 用户信息仓储
 *
 * @author xyy
 * @date 2020-09-02
 */
@Component
public class MpUserDao {

   @Autowired
   private MongoTemplate mongoTemplate;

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
   private static final String UPDATE_TIME = "UpdateTime";
   private static final String UPDATOR = "Updator";
   private static final String UPDATOR_ID = "UpdatorID";
   private static final String CREATE_TIME = "CreateTime";
   private static final String CREATOR = "Creator";
   private static final String CREATOR_ID = "CreatorID";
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
   public Pager<CMSUser> getUserPage(Long mallId, Long shopId, @Nullable Integer status, Integer identityType, String keyWord,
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
         query.with(Sort.by(Sort.Direction.ASC, CREATE_TIME));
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
   public List<CMSUser> getUserExport(String mallId, String shopId, String status, String userType, String keyWord,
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
      if (count > 65535) {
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
      Criteria criteria = Criteria.where(ID).is(uid);
      Update update = new Update().set(STATUS, status);
      update.set(UPDATOR_ID, currentUser().getId());
      update.set(UPDATOR, currentUser().getName());
      update.set(UPDATE_TIME, LocalDateTime.now());
      var updateResult = this.mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class);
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
      Criteria criteria = Criteria.where(ID).is(uid);
      Update update = new Update().set(STATUS, -1);
      update.set(UPDATOR_ID, currentUser().getId());
      update.set(UPDATOR, currentUser().getName());
      update.set(UPDATE_TIME, LocalDateTime.now());
      var updateResult = this.mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class);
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
      Criteria criteria = Criteria.where(ID).is(userId);
      Query query = new Query(criteria);
      Update update = new Update().set(ISACTIVATION, isActivation);
      return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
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
   public Boolean updatePassword(long uid, String defaultPwd, @Nullable Boolean reset) {
      Criteria criteria = Criteria.where(ID).is(uid);
      Query query = new Query(criteria);
      Update update = new Update();
      update.set(PASSWORD, defaultPwd);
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
      return this.mongoTemplate.insert(user);
   }
   //endregion

   //region  更新用户 【updateUser】

   /**
    * 更新用户
    *
    * @param user 要更新的用户
    */
   public boolean updateUser(@NotNull CMSUser user) {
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
//      update.set("Password", user.getPassword());
      update.set("RoleIDList", user.getRoleIdList());
      update.set("RoleName", user.getRoleName());
      update.set("MallIDList", user.getMallIdList());
      update.set("MallName", user.getMallName());
      update.set("GroupIDList", user.getGroupIdList());
      update.set("OrgIDList", user.getOrgIdList());
      update.set("OrgName", user.getOrgName());
      update.set("ShopIDList", user.getShopIdList());
      update.set("ShopName", user.getShopName());
      update.set("PayType", user.getPayType());
      update.set("UpdateTime", user.getUpdateTime());
      update.set("Updator", user.getUpdator());
      update.set("UpdatorID", user.getUpdatorId());

      if (StringUtils.isNotBlank(user.getPassword())) {
         update.set("Password", user.getPassword());
         update.set("ModifyPasswordTime", user.getModifyPasswordTime());
         update.set("PasswordHistory", user.getPasswordHistory());
      }
      var result = this.mongoTemplate.updateFirst(query, update, CMSUser.class);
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

   public Boolean unbindAuthKey(Long userId) {

      Criteria criteria = Criteria.where("id").is(userId);
      Query query = new Query(criteria);
      Update update = new Update();
      update.set("GoogleAuthSecretKey", "");
      return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
   }
}
