package com.jd.mallcoo.mp.user.dao;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.pojo.LoginLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;
import java.util.regex.Pattern;

/**
 * 登录日志仓储
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/13 17:19
 */
@Component
public class LoginLogDao {

    @Autowired
    private MongoTemplate mongoTemplate;

    //region 分页查询

    /**
     * 查询登录日志
     *
     * @param mallId          商场名
     * @param userId          用户id
     * @param userName        用户名
     * @param mobile          用户手机号
     * @param identity        用户身份类型
     * @param logType         日志类型  1登录  2退出
     * @param startTime       开始时间
     * @param endTime         结束时间
     * @param pageIndex       页码
     * @param pageSize        每页数量
     * @param currentMallList
     * @return
     */
    public Pager<LoginLog> getPageList(long mallId, long userId,
                                       String userName, String mobile, @Nullable UserTypeEnum identity,
                                       Integer logType, Date startTime, Date endTime,
                                       int pageIndex, int pageSize, List<Long> currentMallList) throws Exception {
        Criteria criteria = new Criteria();

        UserTypeEnum[] mallUsers = new UserTypeEnum[]{UserTypeEnum.MALL_USER, UserTypeEnum.SHOP_USER};

        //region 组装查询条件
        //当前用户如果有商场限制只查商场级别的用户
        //TODO
//        if (currentMallList != null && currentMallList.size() > 0) {
//            criteria = criteria.and("MallIDList").
//                    filter = filter & Filter.Where(x = > x.MallIDList != null && x.MallIDList.Count == 1 && currentMallList.Contains(x.MallIDList[0]))
//            ;
//            criteria = criteria.and("IdentityType").in(mallUsers);
//        }
//        //选择了商场就只查商场级别的用户
//        if (mallId > 0) {
//            criteria = criteria.where("MallIDList").in("MallIDList")
//            filter = filter & Filter.Where(x = > x.MallIDList.Contains(mallId));
//            criteria = criteria.and("IdentityType").in(mallUsers);
//        }
        if (userId > 0) {
            criteria = criteria.and("UserId").is(userId);
        }
        if (userName != null && userName.length() != 0) {
            Pattern pattern = Pattern.compile("^.*" + userName + ".*$", Pattern.CASE_INSENSITIVE);
            Criteria regexOrgName = Criteria.where("Name").regex(pattern)
                    .orOperator(Criteria.where("NickName").regex(pattern))
                    .orOperator(Criteria.where("RealName").regex(pattern));
            criteria = criteria.andOperator(regexOrgName);
        }
        if (mobile != null && mobile.length() != 0) {
            criteria = criteria.and("Mobile").is(mobile);
        }
        if (identity != null) {
            criteria = criteria.and("IdentityType").is(identity);
        }
        if (logType != null) {
            criteria = criteria.and("LogType").is(logType);
        }
        if (startTime != null) {
            criteria = criteria.and("LoginTime").gte(startTime);
        }
        if (endTime != null) {
            criteria = criteria.and("LoginTime").lte(endTime);
        }
        //endregion
        Sort sort = Sort.by(Sort.Direction.DESC, "ID");

        Long totalCount = null;
        Pager<LoginLog> pager = getLoginLogs(pageIndex, pageSize, criteria, sort, LoginLog.class);

        return pager;
    }

    public Pager<LoginLog> getPageList(long mallId, long userId,
                                       String userName, String mobile, @Nullable UserTypeEnum identity,
                                       Integer logType, @Nullable Date startTime, @Nullable Date endTime) throws Exception {
        return getPageList(mallId, userId, userName, mobile, identity, logType, startTime, endTime, 1, 10, null);
    }

    /**
     * 查询个人日志
     *
     * @param userId    用户id
     * @param startTime 开始时间
     * @param endTime   结束时间
     * @param pageIndex 页码
     * @param pageSize  每页数量
     * @return
     */
    public Pager<LoginLog> getPageList(Long userId, Date startTime, Date endTime, int pageIndex, int pageSize) {
        Criteria criteria = new Criteria();
        if (userId != null) {
            criteria.and("UserId").is(userId);
        }
        if (startTime != null) {
            criteria.and("LoginTime").gte(startTime);
        }
        if (endTime != null) {
            criteria.and("LoginTime").lte(endTime);
        }
        Sort sort = Sort.by(Sort.Order.desc("id"));
        return getLoginLogs(pageIndex, pageSize, criteria, sort, LoginLog.class);
    }

    /**
     * @param pageIndex   页码
     * @param pageSize    每页数量
     * @param criteria
     * @param sort        排序
     * @param entityClass
     * @param <T>
     * @return
     */
    public <T> Pager<T> getLoginLogs(int pageIndex, int pageSize, Criteria criteria, Sort sort, Class<T> entityClass) {
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, entityClass);

        List<T> data = null;
        if (totalCount > 0) {
            query.with(sort);
            query.skip(pageIndex * pageSize);
            query.limit(pageSize);

            data = mongoTemplate.find(query, entityClass);
        }

        return new Pager<>(pageIndex, pageSize, totalCount, data);
    }
    //endregion

    //region 新增

    /**
     * 插入一笔日志
     *
     * @param log 日志实体
     */
    public void writeLog(LoginLog log) throws Exception {
        mongoTemplate.insert(log);
    }
    //endregion


    public Long getCountByMall(Long mallId, LocalDateTime startTime, LocalDateTime endTime, Integer userType, Integer logType) {

        Criteria criteria = Criteria.where("LoginTime").gte(startTime).lte(endTime)
                .and("IdentityType").is(userType)
                .and("LogType").is(logType)
                .and("MallIDList").is(mallId);

        return mongoTemplate.count(new Query(criteria), LoginLog.class);

    }
}
