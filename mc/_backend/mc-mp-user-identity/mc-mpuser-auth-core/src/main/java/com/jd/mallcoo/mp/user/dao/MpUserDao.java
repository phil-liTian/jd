package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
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

import javax.annotation.Nonnull;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;

/**
 * 用户信息仓储
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/14 9:49
 */
@Component
public class MpUserDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    private static final String WEIXIN_OPENID = "WeiXinOpenID";

    private static final String WEIXIN_UNION_ID = "WeiXinUnionID";

    private static final String WEIXIN_LITE_OPENID = "WeiXinLiteOpenID";

    private static final String LAST_LOGIN_IP = "LastLoginIP";


    //region 查询

    /**
     * 查询
     *
     * @param mallID          商场ID
     * @param shopID          商户ID
     * @param company         公司
     * @param city            城市
     * @param status          状态
     * @param keyWord         关键字
     * @param typeList        用户类型集合（登录用户能查询的用户类型集合）
     * @param pageIndex       第几页
     * @param pageSize        每页多少行
     * @param isPadding       是否分页
     * @param cType           用户类型（当前登录用户的类型）
     * @param msId            商场ID集合火商家ID集合
     * @param selIdentityType 查询的用户类型
     * @return
     */
    public Pager<CMSUser> getMPUserList(@Nullable Long mallID, @Nullable Long shopID,
                                        String company, String city, @Nullable StatusEnum status, String keyWord,
                                        List<UserTypeEnum> typeList, int pageIndex, int pageSize, Boolean isPadding,
                                        UserTypeEnum cType, List<Long> msId, UserTypeEnum selIdentityType) {
        //查询不等于删除的数据
        Criteria criteria = getMPUserListCriteria(mallID, shopID, company, city, status, keyWord, typeList, cType, msId, selIdentityType);

        boolean isOpUser = cType == UserTypeEnum.OPERATION_USER && (mallID == null || (mallID == 0))
                && (shopID == null || shopID == 0);
        if (isOpUser) {
            Criteria criteria1 = new Criteria();
            if (status != null) {
                criteria1 = Criteria.where("Status").is(status);
            }
            if (keyWord != null && keyWord.length() > 0) {
                Pattern pattern = Pattern.compile("^.*" + keyWord + ".*$", Pattern.CASE_INSENSITIVE);
                criteria1 = criteria1.andOperator(new Criteria().orOperator(Criteria.where("Name").regex(pattern)
                        , Criteria.where("NickName").regex(pattern), Criteria.where("RealName").regex(pattern)));
            }
            criteria1 = criteria1.and("IdentityType").is(UserTypeEnum.SUPPLIER_USER);
            criteria = criteria1.orOperator(criteria1);
        }
        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, CMSUser.class);

        if (isPadding) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
            query.with(Sort.by(Sort.Direction.ASC, "ID"));
        }
        List<CMSUser> users = mongoTemplate.find(query, CMSUser.class);
        return new Pager<>(pageIndex, pageSize, count, users);
    }

    private Criteria getMPUserListCriteria(@Nullable Long mallID, @Nullable Long shopID, String company, String city, @Nullable StatusEnum status, String keyWord, List<UserTypeEnum> typeList, UserTypeEnum cType, List<Long> msId, UserTypeEnum selIdentityType) {
        Criteria criteria = Criteria.where("Status").ne(-1);

        if (mallID > 0) {
            criteria = criteria.and("MallIDList").is(mallID);
        }
        if (shopID > 0) {
            criteria = criteria.and("ShopIDList").is(shopID);
        }
        if (company != null && company.length() > 0) {
            Pattern pattern = Pattern.compile("^.*" + company + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Company").regex(pattern);
        }
        if (city != null && city.length() > 0) {
            criteria = criteria.and("City").is(city);
        }
        if (status != null) {
            if (status.getCode() > -1) {
                criteria = criteria.and("Status").is(status).and("IsActivation").ne(1);
            } else {
                criteria = criteria.and("Status").is(1).and("IsActivation").is(1);
            }

        }
        if (keyWord != null && keyWord.length() > 0) {
            Pattern pattern = Pattern.compile("^.*" + keyWord + ".*$", Pattern.CASE_INSENSITIVE);
            Criteria or = new Criteria().orOperator(Criteria.where("Name").regex(pattern)
                    , Criteria.where("NickName").regex(pattern), Criteria.where("RealName").regex(pattern));
            criteria = criteria.andOperator(or);
        }
        criteria = criteria.and("IdentityType").in(typeList);


        if (selIdentityType.ordinal() > 0) {
            criteria = criteria.and("IdentityType").is(selIdentityType);
        }

        if (cType == UserTypeEnum.MALL_USER || cType == UserTypeEnum.SHOP_USER || cType == UserTypeEnum.GROUP_MALL_USER
                || cType == UserTypeEnum.GROUP_SHOP_USER || cType == UserTypeEnum.OPERATION_USER) {
            if (cType == UserTypeEnum.MALL_USER || cType == UserTypeEnum.GROUP_MALL_USER || cType == UserTypeEnum.OPERATION_USER) {
                criteria = criteria.and("MallIDList").in(msId);
                //TODO filter = filter & Filter.AnyIn(x = > x.MallIDList, msid);

            } else {
                criteria = criteria.and("ShopIDList").in(msId);
                //TODO filter = filter & Filter.AnyIn(x = > x.ShopIDList, msid);
            }
        }
        return criteria;
    }

    public Pager<CMSUser> getMPUserList(@Nullable Long mallID, @Nullable Long shopID, String company,
                                        String city, @Nullable StatusEnum status, String keword, List<UserTypeEnum> typeList) {
        return getMPUserList(mallID, shopID, company, city, status, keword, typeList, 1, 10, true, UserTypeEnum.INNER_USER, null, null);
    }


    //region 后台用户分页查询用户信息【getMPUserPage】

    /**
     * 后台用户分页查询用户信息
     *
     * @param mallID             商场
     * @param shopID             商家
     * @param status             状态
     * @param identityType       用户类型
     * @param keyWord            关键字
     * @param availableUserTypes 当前用户可以查询的用户类型 【为空则不限制】
     * @param availableMallIDs   当前用户可以查询商场ID集合【为空则不限制】
     * @param availableShopIds   当前用户可以查询商户ID集合【为空则不限制】
     * @param pageIndex          当前页码，从0开始
     * @param pageSize           页大小
     * @return 当前分页查询结果
     * @author xyy
     * @date 2020-09-01
     */
    public Pager<CMSUser> getMPUserPage(@Nullable Long mallID, @Nullable Long shopID, @Nullable Integer status, @Nonnull Integer identityType, String keyWord,
                                        List<UserTypeEnum> availableUserTypes, List<Long> availableMallIDs, List<Long> availableShopIds, int pageIndex, int pageSize) {
        //查询不等于删除的数据
        Criteria criteria = Criteria.where("Status").ne(-1);
        //region 查询条件
        if (mallID != null && mallID > 0) {
            criteria.andOperator(Criteria.where("MallIDList").is(mallID));
        }
        if (shopID != null && shopID > 0) {
            criteria.andOperator(Criteria.where("ShopIDList").is(shopID));
        }
        if (status != null) {
            if (status.equals(-1)) {
                //未激活查询
                criteria.andOperator(Criteria.where("IsActivation").is(1));
            } else {
                //已激活账号=查询正常或冻结
                criteria.andOperator(Criteria.where("Status").ne(status), Criteria.where("IsActivation").ne(1));
            }
        }
        if (identityType != null) {
            criteria.andOperator(Criteria.where("IdentityType").is(identityType));
        }
        if (keyWord != null && !keyWord.isBlank()) {
            //key 模糊匹配用户名，昵称，真实姓名
            Pattern pattern = Pattern.compile("^.*" + keyWord + ".*$", Pattern.CASE_INSENSITIVE);
            criteria.orOperator(Criteria.where("Name").regex(pattern)
                    , Criteria.where("NickName").regex(pattern),
                    Criteria.where("RealName").regex(pattern));
        }
        //region 权限限制
        //用户类型权限限制
        if (availableUserTypes != null && !availableUserTypes.isEmpty()) {
            criteria.andOperator(Criteria.where("IdentityType").in(availableUserTypes));
        }
        //商场权限限制
        if (availableMallIDs != null && !availableMallIDs.isEmpty()) {
            criteria.andOperator(Criteria.where("MallIDList").in(availableMallIDs));
        }
        //商户权限
        if (availableShopIds != null && !availableShopIds.isEmpty()) {
            criteria.andOperator(Criteria.where("ShopIDList").in(availableShopIds));
        }
        //endregion
        //endregion
        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, CMSUser.class);
        List<CMSUser> users = new ArrayList<>();
        if (count > 0) {
            query.skip((pageIndex - 1) * pageSize);
            query.limit(pageSize);
            query.with(Sort.by(Sort.Direction.ASC, "ID"));
            users = mongoTemplate.find(query, CMSUser.class);
        }
        Pager<CMSUser> pager = new Pager<>(pageIndex, pageSize, count, users);
        return pager;
    }
    //endregion

    public Pager<CMSUser> getMPUserList(@Nullable Long mallID, @Nullable Long shopID, @Nullable Integer status, List<Integer> identityType,
                                        int pageIndex, int pageSize) {
        Criteria criteria = new Criteria();

        if (mallID != null && mallID > 0) {
            criteria = criteria.and("MallIDList").is(mallID);
        }
        if (shopID != null && shopID > 0) {
            criteria = criteria.and("ShopIDList").is(shopID);
        }
        if (identityType != null && identityType.size() > 0) {
            criteria = criteria.and("IdentityType").in(identityType);
        } else {
            criteria = criteria.and("IdentityType").is(shopID != null && shopID > 0 ? UserTypeEnum.SHOP_USER.getCode() : UserTypeEnum.MALL_USER.getCode());
        }
        if (status != null) {
            criteria = criteria.and("Status").is(status);
        } else {
            criteria = criteria.and("Status").in(0, 1);
        }

        //endregion
        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, CMSUser.class);
        query.skip((long) (pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Direction.ASC, "_id"));

        List<CMSUser> users = mongoTemplate.find(query, CMSUser.class);
        Pager<CMSUser> pager = new Pager<>(pageIndex, pageSize, count, users);

        return pager;
    }

    /**
     * 获取用户信息
     *
     * @param uid          用户ID
     * @param identityType 身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户
     * @return
     */
    public CMSUser getUserByUIDAndIdentityType(long uid, UserTypeEnum identityType) {
        Criteria criteria = Criteria.where("id").is(uid).and("IdentityType").is(identityType).and("Status").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 通过用户第三方绑定关系查询
     *
     * @param param
     * @return
     */
    public CMSUser getUserByOpenId(Map<String, Object> param) {
        if (param == null || param.size() == 0) {
            return null;
        }
        Criteria criteria = null;
        if (param.containsKey(WEIXIN_OPENID)) {
            criteria = Criteria.where(WEIXIN_OPENID).is(param.get(WEIXIN_OPENID));
        }
        if (param.containsKey(WEIXIN_UNION_ID)) {
            criteria = Criteria.where(WEIXIN_UNION_ID).is(param.get(WEIXIN_UNION_ID));
        }
        if (param.containsKey(WEIXIN_LITE_OPENID)) {
            criteria = Criteria.where(WEIXIN_LITE_OPENID).is(param.get(WEIXIN_LITE_OPENID));
        }
        if (criteria != null) {
            Query query = new Query(criteria);
            return mongoTemplate.findOne(query, CMSUser.class);
        }
        return null;
    }

    /**
     * 通过用户名密码查询实体
     *
     * @param name 用户名
     * @param pwd  密码
     * @return 用户实体
     */
    public CMSUser getMPUserByNameAPWord(String name, String pwd) {
        Criteria criteria = Criteria.where("Name").is(name).and("Password").is(pwd).and("Status").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 根据手机号与用户名查找
     *
     * @param name   用户登录名称
     * @param mobile 手机号
     * @return
     */
    public CMSUser getUserByMobile(String name, String mobile) {
        Criteria criteria = Criteria.where("Name").is(name).and("Mobile").is(mobile);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }


    /**
     * 根据ID修改密码
     *
     * @param id       主键ID
     * @param password 用户密码
     * @return
     */
    public Boolean modifyPassWordById(long id, String password) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Password", password);
        update.set("ModifyPasswordTime", LocalDateTime.now());
        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }


    /**
     * 查找商场下面所有单商场用户
     *
     * @param mid
     * @return
     */
    public List<CMSUser> getMallUserByMID(long mid) {
        Criteria criteria = Criteria.where("MallIDList").is(mid)
                .and("Status").is(1).and("IdentityType").is(UserTypeEnum.MALL_USER.getCode());
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CMSUser.class);
    }

    /**
     * 判断用户名是否存在
     *
     * @param name
     * @param isEdit
     * @return
     */
    public Boolean userIsExists(String name, Boolean isEdit) {
        Criteria criteria = Criteria.where("Name").is(name);
        if (!isEdit) {
            criteria = criteria.and("Status").ne(-1);
        }
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, CMSUser.class);
    }

    /**
     * 修改时判断用户是否存在
     *
     * @param userId 用户ID
     * @param name   用户名
     * @return
     */
    public Boolean modifyUserIsExists(long userId, String name) {
        Criteria criteria = Criteria.where("Name").is(name).and("Status").ne(-1).and("ID").ne(userId);
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, CMSUser.class);

    }

    /**
     * 修改用户密码
     *
     * @param uid        用户ID
     * @param oldPwd     原来的用户密码
     * @param newPwd     新的密码
     * @param modifyDate 时间
     * @param uName
     * @return
     */
    public Boolean modifyPassWord(long uid, String oldPwd, String newPwd, @Nullable LocalDateTime modifyDate, String uName) {
        Criteria criteria = Criteria.where("id").is(uid).and("Password").is(oldPwd);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Password", newPwd);
        update.set("ModifyPasswordTime", LocalDateTime.now());
        if (modifyDate != null) {
            update.set("UpdateTime", modifyDate);
            update.set("Updator", uName);
        }
        update.set("Password", newPwd);
        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }

    /**
     * 重置用户密码
     *
     * @param uid
     * @param pwd
     */
    public void resetPassWord(long uid, String pwd) {
        Criteria criteria = Criteria.where("id").is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Password", pwd);
        mongoTemplate.updateFirst(query, update, CMSUser.class);
    }

    /**
     * 修改用户状态
     *
     * @param uid
     * @param status
     * @param updatorId 修改人ID
     * @param updator   操作人名称
     * @return
     */
    public Boolean mdifyUserStatus(long uid, int status, long updatorId, String updator) {
        Criteria criteria = Criteria.where("id").is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Status", status);
        update.set("UpdatorID", updatorId);
        update.set("Updator", updator);
        update.set("UpdateTime", LocalDateTime.now());
        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }

    //region 修改用户图片、昵称

    /**
     * 修改用户图片、昵称
     *
     * @param userId
     * @param nickName
     * @param avatar
     * @return
     */
    public Boolean modifyNickName(long userId, String nickName, String avatar) {
        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("NickName", nickName);
        update.set("Avatar", avatar);
        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }
    //endregion


    /**
     * 修改用户信息
     *
     * @param entity 用户实体
     * @return
     */
    public Boolean modifyMpUser(CMSUser entity) {
        Criteria criteria = Criteria.where("id").is(entity.getId());
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("NickName", entity.getNickName());
        update.set("LastLoginTime", entity.getLastLoginTime());
        update.set(LAST_LOGIN_IP, entity.getLastLoginIp());
        update.set("Mobile", entity.getMobile());
        update.set("City", entity.getCity());
        update.set("Company", entity.getCompany());
        update.set("Avatar", entity.getAvatar());
        update.set("IdentityType", entity.getUserType());
        update.set("Password", entity.getPassword());
        update.set("RoleIDList", entity.getRoleIdList());
        update.set("MallIDList", entity.getMallIdList());
        update.set("MallName", entity.getMallName());
        update.set("GroupIDList", entity.getGroupIdList());
        update.set("SubGroupIDList", entity.getSubGroupIdList());
        update.set("ShopIDList", entity.getShopIDList());
        update.set("ShopName", entity.getShopName());
        update.set("Email", entity.getEmail());
        update.set("PayType", entity.getPayType());
        update.set("UpdateTime", entity.getUpdateTime());
        update.set("Updator", entity.getUpdator());
        update.set("UpdatorID", entity.getUpdatorId());
        update.set("ModifyPasswordTime", entity.getModifyPasswordTime());

        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }

    /**
     * 修改用户的令牌码
     *
     * @param userID
     * @param secretKey
     * @param updatorID
     * @param updatorName
     * @return
     */
    public Boolean updateSecretKey(long userID, String secretKey, long updatorID, String updatorName) {
        Criteria criteria = Criteria.where("id").is(userID);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("GoogleAuthSecretKey", secretKey);
        update.set("UpdateTime", LocalDateTime.now());
        if (updatorID > 0) {
            update.set("Updator", updatorName);
            update.set("UpdatorID", updatorID);
        }
        return mongoTemplate.updateFirst(query, update, CMSUser.class) != null;
    }
    //endregion

    //region 根据用户ID查询有效用户实体

    /**
     * 根据用户ID查询有效用户实体
     *
     * @param uid 用户ID
     * @return
     */
    public CMSUser getUserByID(long uid) {
        Criteria criteria = Criteria.where("id").is(uid).and("Status").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion

    //region 根据Name查询用户

    /**
     * 根据Name查询有效用户
     *
     * @param userName
     * @param isAll    查询所有
     * @return
     */
    public CMSUser getUserByName(String userName, Boolean isAll) {
        Criteria criteria = Criteria.where("Name").is(userName);
        if (!isAll) {
            criteria = criteria.and("Status").is(1);
        }
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 修改供应商类型状态(注销)
     *
     * @param sid          供应商ID
     * @param opId         操作人ID
     * @param opUser       操作人
     * @param delOrRecover 注销还是恢复,默认删除
     * @return
     */
    public Boolean delSupplier(long sid, long opId, String opUser, Boolean delOrRecover) {
        Criteria criteria = Criteria.where("id").is(sid).and("IdentityType").is(UserTypeEnum.SUPPLIER_USER);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("UpdatorID", opId);
        update.set("Updator", opUser);
        update.set("UpdateTime", LocalDateTime.now());
        if (delOrRecover) {
            update.set("Status", -1);
        } else {
            update.set("Status", 1);
        }
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    /**
     * 根据Name查询所有用户
     *
     * @param userName
     * @return
     */
    public List<CMSUser> getAllUserByName(String userName) {
        Criteria criteria = Criteria.where("Name").is(userName);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CMSUser.class);
    }

    //endregion

    //region 根据Mobile查询

    /**
     * 根据Mobile查询
     *
     * @param mobile
     * @return
     */
    public Boolean isUserMobileExists(String mobile) {
        Criteria criteria = Criteria.where("Mobile").is(mobile).and("Status").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.exists(query, CMSUser.class);
    }

    /**
     * 根据手机查询所有相关用户
     *
     * @param mobile
     * @return
     */
    public List<CMSUser> getAllUserByMobile(String mobile) {
        Criteria criteria = Criteria.where("Mobile").is(mobile.toLowerCase());
        //TODO Criteria.where(builder.equal(builder.upper(firstName), filter.getFirstName())).is(mobile.toLowerCase());
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CMSUser.class);
    }


    //endregion

    /**
     * @param uid
     * @param weiXinOpenID
     * @param lastLoginIP
     */
    public void modifyWeiXinOpenID(long uid, String weiXinOpenID, String lastLoginIP) {
        Criteria criteria = Criteria.where("id").is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("UpdateTime", LocalDateTime.now());
        update.set(WEIXIN_OPENID, weiXinOpenID);
        if (lastLoginIP != null && lastLoginIP.length() > 0) {
            update.set(LAST_LOGIN_IP, lastLoginIP);
            update.set("LastLoginTime", LocalDateTime.now());
            update.inc("LoginCount", 1);
        }
        mongoTemplate.updateFirst(query, update, CMSUser.class);
    }


    /**
     * 修改快捷方式
     *
     * @param uid
     * @param urlList
     * @param shortcutsList
     */
    public void modifyShortcuts(long uid, List<String> urlList, List<String> shortcutsList) {
        Criteria criteria = Criteria.where("id").is(uid);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Shortcuts", shortcutsList);
        update.set("ShortcutsUrl", urlList);
        mongoTemplate.updateFirst(query, update, CMSUser.class);
    }

    //region 修改图像

    /**
     * 修改图像
     *
     * @param userId
     * @param avatar
     * @return
     */
    public Boolean modifyAvatar(long userId, String avatar) {
        return modifyAvatarARNameAPhone(userId, avatar, null, null);
    }
    //endregion

    //region 修改真实姓名

    /**
     * 修改真实姓名
     *
     * @param userId
     * @param realName
     * @return
     */
    public Boolean modifyRealName(long userId, String realName) {
        return modifyAvatarARNameAPhone(userId, null, realName, null);
    }
    //endregion

    //region 修改手机号

    /**
     * 修改手机号
     *
     * @param userId
     * @param mobile
     * @return
     */
    public Boolean modifyMobile(long userId, String mobile) {
        return modifyAvatarARNameAPhone(userId, null, null, mobile);
    }
    //endregion

    //region  根据用户ID修改用户头像、真实姓名

    /**
     * 根据用户ID修改用户头像、真实姓名、手机号
     *
     * @param userId   用户ID
     * @param avatar   头像
     * @param realName 手机号
     * @param mobile   真实姓名
     * @return
     */
    public Boolean modifyAvatarARNameAPhone(long userId, String avatar, String realName, String mobile) {
        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("UpdateTime", LocalDateTime.now());
        if (avatar != null && avatar.length() > 0) {
            update.set("Avatar", avatar);
        }
        if (realName != null && realName.length() > 0) {
            update.set("RealName", realName);
        }
        if (mobile != null && mobile.length() > 0) {
            update.set("Mobile", mobile);
        }
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    //endregion

    //region  根据用户ID修改真实姓名、手机号

    /**
     * 根据用户ID修改真实姓名、手机号
     *
     * @param userId   用户ID
     * @param mobile   手机号
     * @param realName 真实姓名
     * @return
     */
    public Boolean modifyRealNameAPhone(long userId, String mobile, String realName) {
        return modifyAvatarARNameAPhone(userId, null, realName, mobile);
    }
    //endregion

    public void insert(CMSUser user) {
        mongoTemplate.insert(user);
    }


    public void updateUserOrgAndMall(CMSUser user) {
        Criteria criteria = Criteria.where("id").is(user.getId());
        Update update = new Update();
        update.set("OrgIDList", user.getOrgIdList());
        update.set("OrgName", user.getOrgName());
        update.set("MallIDList", user.getMallIdList());
        update.set("MallName", user.getMallName());
        mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class).wasAcknowledged();
    }

    public List<CMSUser> getUserListByCompany(String company, List<Integer> identityType) {

        if (StringUtils.isBlank(company)) {
            return new ArrayList<>();
        }
        Criteria criteria = Criteria.where("Status").is(1).and("Company").is(company);
        if (identityType != null && identityType.size() > 0) {
            if (identityType.size() == 1) {
                criteria.and("IdentityType").is(identityType.get(0));
            } else {
                criteria.and("IdentityType").in(identityType);
            }
        }
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CMSUser.class);
    }

    public CMSUser addUser(CMSUser user) {
        return this.mongoTemplate.insert(user);
    }

    public List<CMSUser> getByMallId(Long mallId) {
        Criteria criteria = new Criteria();
        criteria.and("Status").is(StatusEnum.NORMAL.getCode());

        if (mallId != null && mallId > 0) {
            criteria = criteria.and("MallIDList").is(mallId);
        }
        return mongoTemplate.find(Query.query(criteria), CMSUser.class);
    }
}
