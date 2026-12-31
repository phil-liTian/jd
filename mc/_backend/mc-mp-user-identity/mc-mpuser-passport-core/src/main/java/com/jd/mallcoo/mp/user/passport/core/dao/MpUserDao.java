package com.jd.mallcoo.mp.user.passport.core.dao;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import org.apache.commons.lang3.StringUtils;
import org.apache.logging.log4j.core.appender.rolling.action.IfAll;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Component;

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
            Pattern pattern = Pattern.compile("^.*" + mallID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("MallIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x -> x.MallIDList.Contains(mallID.Value));
        }
        if (shopID > 0) {
            Pattern pattern = Pattern.compile("^.*" + shopID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("ShopIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.ShopIDList.Contains(shopID.Value));
        }
        if (company != null && company.length() > 0) {
            Pattern pattern = Pattern.compile("^.*" + company + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Company").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.Company.ToLower().Contains(company.ToLower()));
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


    /**
     * 查询用户信息
     *
     * @param mallID          商场
     * @param shopID          商家
     * @param status          状态
     * @param keyWord         关键字
     * @param typeList        当前用户可以查询的用户类型
     * @param selIdentityType 查询的用户类型
     * @param msId            商场ID集合或商家ID集合
     * @param cType           当前用户类型
     * @param pageIndex       第几页
     * @param pageSize        每页数据
     * @return
     */
    public Pager<CMSUser> getMPUserList(@Nullable Long mallID, @Nullable Long shopID,
                                        @Nullable StatusEnum status, String keyWord, List<UserTypeEnum> typeList,
                                        @Nullable UserTypeEnum selIdentityType, List<Long> msId,
                                        UserTypeEnum cType, int pageIndex, int pageSize) {
        //查询不等于删除的数据
        Criteria criteria = Criteria.where("Status").ne(-1);
        //region 查询条件
        criteria = criteria.and("IdentityType").in(typeList);

        if (mallID > 0) {
            Pattern pattern = Pattern.compile("^.*" + mallID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("MallIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.MallIDList.Contains(mallID.Value));
        }
        if (shopID > 0) {
            Pattern pattern = Pattern.compile("^.*" + shopID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("ShopIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.ShopIDList.Contains(shopID.Value));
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
        //endregion
        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, CMSUser.class);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Direction.ASC, "ID"));

        List<CMSUser> users = mongoTemplate.find(query, CMSUser.class);
        Pager<CMSUser> pager = new Pager<>(pageIndex, pageSize, count, users);

        return pager;
    }

    public Pager<CMSUser> getMPUserList(@Nullable Long mallID, @Nullable Long shopID,
                                        @Nullable Integer status, int pageIndex, int pageSize) {
        //查询不等于删除的数据
        Criteria criteria = Criteria.where("Status").ne(-1);

        if (mallID > 0) {
            Pattern pattern = Pattern.compile("^.*" + mallID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("MallIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.MallIDList.Contains(mallID.Value));
        }
        if (shopID > 0) {
            Pattern pattern = Pattern.compile("^.*" + shopID + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("ShopIDList").regex(pattern);
            //TODO filter = filter & Filter.Where(x = > x.ShopIDList.Contains(shopID.Value));
        }
        if (status != null) {
            if (status > -1) {
                criteria = criteria.and("Status").is(status).and("IsActivation").ne(1);
            } else {
                criteria = criteria.and("Status").is(1).and("IsActivation").is(1);
            }
        }

        //endregion
        Query query = new Query(criteria);
        long count = mongoTemplate.count(query, CMSUser.class);
        query.skip((pageIndex - 1) * pageSize);
        query.limit(pageSize);
        query.with(Sort.by(Sort.Direction.ASC, "ID"));

        List<CMSUser> users = mongoTemplate.find(query, CMSUser.class);
        Pager<CMSUser> pager = new Pager<>(pageIndex, pageSize, count, users);

        return pager;
    }

    /**
     * 获取用户信息
     *
     * @param uid          用户ID
     * @param identityType 身份类别，1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户
     */
    public CMSUser getUserByUIDAndIdentityType(long uid, UserTypeEnum identityType) {
        Criteria criteria = Criteria.where("id").is(uid).and("IdentityType").is(identityType).and("Status").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 通过用户第三方绑定关系查询
     *
     * @param params 第三方绑定ID
     * @return 用户信息
     */
    public CMSUser getUserByOpenId(Map<String, Object> params) {
        if (params == null || params.size() == 0) {
            return null;
        }
        CMSUser user = null;
        if (params.containsKey(WEIXIN_OPENID) && params.get(WEIXIN_OPENID) != null && StringUtils.isNotBlank(params.get(WEIXIN_OPENID).toString())) {
            user = getUserByOpenId(WEIXIN_OPENID, params.get(WEIXIN_OPENID).toString());
        }
        if (user == null && params.containsKey(WEIXIN_UNION_ID) && params.get(WEIXIN_UNION_ID) != null && StringUtils.isNotBlank(params.get(WEIXIN_UNION_ID).toString())) {
            user = getUserByOpenId(WEIXIN_UNION_ID, params.get(WEIXIN_UNION_ID).toString());
        }
        if (user == null && params.containsKey(WEIXIN_LITE_OPENID) && params.get(WEIXIN_LITE_OPENID) != null && StringUtils.isNotBlank(params.get(WEIXIN_LITE_OPENID).toString())) {
            user = getUserByOpenId(WEIXIN_LITE_OPENID, params.get(WEIXIN_LITE_OPENID).toString());
        }
        return user;
    }

    private CMSUser getUserByOpenId(String field, String value) {
        Query query = new Query(Criteria.where(field).is(value));
        query.with(Sort.by(Sort.Direction.DESC, "Status"));
        var findUser = mongoTemplate.find(query, CMSUser.class);
        if (findUser.size() > 0) {
            return findUser.get(0);
        } else {
            return null;
        }
    }


    /**
     * 通过用户名密码查询实体
     *
     * @param name 用户名
     * @param pwd  密码
     * @return 用户实体
     */
    public CMSUser getMPUserByNameAPWord(String name, String pwd) {
        Criteria criteria = Criteria.where("Name").is(name).and("Password").is(pwd.toUpperCase());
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
        Pattern pattern = Pattern.compile("^.*" + mid + ".*$", Pattern.CASE_INSENSITIVE);
        Criteria criteria = Criteria.where("MallIDList").regex(pattern)
                .and("Status").is(1).and("IdentityType").is(UserTypeEnum.MALL_USER);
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
        Criteria criteria = Criteria.where("id").is(uid).and("Password").is(oldPwd.toUpperCase());
        Query query = new Query(criteria);
        var user = mongoTemplate.findOne(query, CMSUser.class);
        if (user == null) {
            return false;
        }
        var pwdHistory = user.getPasswordHistory();
        if (pwdHistory == null) pwdHistory = new ArrayList<>();
        else if (pwdHistory.size() >= 5) {
            pwdHistory.remove(0);
        }
        pwdHistory.add(newPwd);
        Update update = new Update();
        update.set("Password", newPwd.toUpperCase());
        update.set("PasswordHistory", pwdHistory);
        update.set("Flag", 1);
        update.set("ModifyPasswordTime", LocalDateTime.now());
        if (modifyDate != null) {
            update.set("UpdateTime", modifyDate);
            update.set("Updator", uName);
        }
        return mongoTemplate.updateFirst(query, update, CMSUser.class).getModifiedCount() > 0;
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
        update.set("LastLoginTime", entity.getLastLoginTime());
        update.set(LAST_LOGIN_IP, entity.getLastLoginIp());
        update.inc("LoginCount", 1);

        mongoTemplate.updateFirst(query, update, CMSUser.class);
        return true;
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
        return modifyUserInfo(userId, avatar, null, null);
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
        return modifyUserInfo(userId, null, realName, null);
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
        return modifyUserInfo(userId, null, null, mobile);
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
    public Boolean modifyUserInfo(long userId, String avatar, String realName, String mobile) {
        Criteria criteria = Criteria.where("_id").is(userId);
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
        return modifyUserInfo(userId, null, realName, mobile);
    }
    //endregion

    //region 根据用户ID修改用户激活状态

    /**
     * 修改激活状态
     *
     * @param userId       用户ID
     * @param isActivation 1：未激活，2：已激活 default:2
     * @return
     */
    public Boolean modifyIsActivation(long userId, int isActivation) {
        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IsActivation", isActivation);
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    //endregion

    //region 修改用户第三方关系

    /**
     * 修改用户第三方绑定id
     *
     * @param userId 用户ID
     * @param param  第三方绑定ID
     */
    public void modifyOpenId(long userId, Map<String, Object> param) {

        Criteria criteria = Criteria.where("id").is(userId);
        Update update = new Update();

        var doupdate = false;

        if (param.containsKey(WEIXIN_OPENID) && param.get(WEIXIN_OPENID) != null) {
            update.set(WEIXIN_OPENID, param.get(WEIXIN_OPENID));
            doupdate = true;

            mongoTemplate.updateMulti(new Query(Criteria.where(WEIXIN_OPENID).is(param.get(WEIXIN_OPENID))),
                    Update.update(WEIXIN_OPENID, StringUtils.EMPTY),
                    CMSUser.class).wasAcknowledged();
        }
        if (param.containsKey(WEIXIN_LITE_OPENID) && param.get(WEIXIN_LITE_OPENID) != null) {
            update.set(WEIXIN_LITE_OPENID, param.get(WEIXIN_LITE_OPENID));
            doupdate = true;

            mongoTemplate.updateMulti(new Query(Criteria.where(WEIXIN_LITE_OPENID).is(param.get(WEIXIN_LITE_OPENID))),
                    Update.update(WEIXIN_LITE_OPENID, StringUtils.EMPTY),
                    CMSUser.class).wasAcknowledged();
        }
        if (param.containsKey(WEIXIN_UNION_ID) && param.get(WEIXIN_UNION_ID) != null) {
            update.set(WEIXIN_UNION_ID, param.get(WEIXIN_UNION_ID));
            doupdate = true;

            mongoTemplate.updateMulti(new Query(Criteria.where(WEIXIN_UNION_ID).is(param.get(WEIXIN_UNION_ID))),
                    Update.update(WEIXIN_UNION_ID, StringUtils.EMPTY),
                    CMSUser.class).wasAcknowledged();
        }
        if (doupdate) {
            mongoTemplate.updateFirst(new Query(criteria), update, CMSUser.class).wasAcknowledged();
        }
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


    //endregion

    //region 刷数据仓储方法

    //region 查询除了超级管理员之外拥有超级管理员角色的用户

    /**
     * 查询所有拥有超级管理员权限用户
     *
     * @return
     */
    public List<CMSUser> getUserListByRole() {
        Criteria criteria = Criteria.where("RoleIDList").is(1);
        Query query = new Query(criteria);
        return mongoTemplate.find(query, CMSUser.class);
    }
    //endregion

    //region 通过用户ID修改用户角色

    /**
     * 通过用户ID修改用户角色
     *
     * @param id
     * @param roleIdList
     * @return
     */
    public Boolean modifyUserRoleById(long id, List<Long> roleIdList) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("RoleIDList", roleIdList);
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    /**
     * 修改用户类型与管理商场
     *
     * @param id
     * @param identityType
     * @param mallIdList
     */
    public void modifyUserRoleAndIdentity(long id, UserTypeEnum identityType, List<Long> mallIdList) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("IdentityType", identityType);
        update.set("MallIDList", mallIdList);
        mongoTemplate.updateFirst(query, update, CMSUser.class);
    }
    //endregion

    //region 删除除admin之外所有内部用户与运营类型账号

    /**
     * 删除除开admin的内部用户与运营用户
     */
    public void clearUser() {
        //删除不等于1的内部用户与运营用户账号
        Query query = getClearUserQuery();
        Update update = new Update();
        update.set("Status", -1);
        mongoTemplate.updateMulti(query, update, CMSUser.class);
    }

    private Query getClearUserQuery() {
        Criteria criteria = Criteria.where("id").ne(1).and("ID").ne(7144);
        Criteria orCriteria = new Criteria().orOperator(Criteria.where("IdentityType").is(UserTypeEnum.INNER_USER),
                Criteria.where("IdentityType").is(UserTypeEnum.OPERATION_USER));
        return new Query(criteria.andOperator(orCriteria));
    }

    public long getClearUser() {
        //删除不等于1的内部用户与运营用户账号
        Query query = getClearUserQuery();
        return mongoTemplate.count(query, CMSUser.class);
    }

    //endregion

    //region 批量插入数据

    public void insert(CMSUser user) {
        mongoTemplate.insert(user);
    }

    /**
     * 批量插入
     *
     * @param list
     */
    public void insertBatch(List<CMSUser> list) {
        mongoTemplate.insert(list, CMSUser.class);
    }

    //endregion

    //region 根据ID修改商场数据

    /**
     * 根据ID修改商场数据
     *
     * @param userId     商场ID
     * @param mallIdList 商场ID集合
     */
    public void modifyMallIDListByUserID(long userId, List<Long> mallIdList) {
        Criteria criteria = Criteria.where("id").is(userId);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("MallIDList", mallIdList);
        mongoTemplate.updateFirst(query, update, CMSUser.class);
    }

    //endregion


    //region 更改除admin之外的所有内部账号与运营账号密码

    public CMSUser getOpXyc() {
        Criteria criteria = Criteria.where("id").is(54473);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }

    /**
     * 更改除admin之外的所有内部账号与运营账号密码
     *
     * @return
     */
    public List<CMSUser> getResetUserPwd() {
        Criteria criteria = Criteria.where("Status").is(StatusEnum.NORMAL);
        Criteria exceptCriteria = Criteria.where("id").ne(1);
        Criteria selCriteria = new Criteria().orOperator(Criteria.where("IdentityType").is(UserTypeEnum.INNER_USER),
                Criteria.where("IdentityType").is(UserTypeEnum.OPERATION_USER));
        Query query = new Query(criteria.andOperator(exceptCriteria).andOperator(selCriteria));
        query.fields().include("ID").include("Name").include("Email").include("NickName");
        return mongoTemplate.find(query, CMSUser.class);
    }
    //endregion

    //region 修改账号密码

    /**
     * 修改密码
     *
     * @param id  ID
     * @param pwd 密码
     * @return
     */
    public Boolean modifyResetPwd(long id, String pwd) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Password", pwd);
        update.set("UpdatorID", 7144);
        update.set("Updator", "resepwd");
        update.set("UpdateTime", LocalDateTime.now());
        update.set("IsActivation", 1);
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }
    //endregion

    //endregion

    //region 通过用户名查询信息

    /**
     * 通过用户名查询信息
     *
     * @param name
     * @return
     */
    public CMSUser getUserByName(String name) {
        //查询不等于删除的数据
        Criteria criteria = Criteria.where("Status").ne(-1).and("Name").is(name);
        Query query = new Query(criteria);
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion

    //region 更新所属集团子集团商场数据

    /**
     * 更新所属集团子集团商场数据
     *
     * @param id
     * @param currentId
     * @param currentName
     * @param groupIds
     * @param subGroupIds
     * @param mallIDList
     * @return
     */
    public Boolean modifyMallAndGroup(long id, long currentId, String currentName, List<Long> groupIds,
                                      List<Long> subGroupIds, List<Long> mallIDList) {
        Criteria criteria = Criteria.where("id").is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("GroupIDList", groupIds);
        update.set("SubGroupIDList", subGroupIds);
        update.set("MallIDList", mallIDList);
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", currentName);
        update.set("UpdatorID", currentId);
        return mongoTemplate.updateFirst(query, update, CMSUser.class).wasAcknowledged();
    }

    /**
     * 获取所有需要更新集团子集团数据的用户（商场不为空的运营用户，多商场用户）
     *
     * @param userType 用户类型
     * @return
     */
    public List<CMSUser> getMPUserListByUserType(UserTypeEnum userType) {
        Criteria criteria = Criteria.where("MallIDList").ne(null).and("IdentityType").is(userType)
                .and("Status").is(StatusEnum.NORMAL.ordinal());
        Query query = new Query(criteria);
        query.fields().include("ID").include("Name").include("MallIDList");
        return mongoTemplate.find(query, CMSUser.class);
    }
    //endregion

    //region 查询用户信息 仅查询用户id与修改密码时间

    /**
     * 查询用户信息 仅查询用户id与修改密码时间
     *
     * @param userId 用户ID
     * @return
     */
    public CMSUser getCmsUserByIDReturnLitterInclude(long userId) {
        Criteria criteria = Criteria.where("id").is(userId).and("Status").is(1);
        Query query = new Query(criteria);
        query.fields().include("ID").include("ModifyPasswordTime");
        return mongoTemplate.findOne(query, CMSUser.class);
    }
    //endregion


}
