package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.dao.LoginLogDao;
import com.jd.mallcoo.mp.user.pojo.LoginLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Date;

/**
 * @author damon
 * @date 2020-08-14
 */
@Service
public class LoginLogService {
    @Autowired
    private LoginLogDao loginLogDao;

    /**
     * 分页查询登录日志
     *
     * @param userId    用户id
     * @param startTime 日志记录开始时间
     * @param endTime   日志记录截止时间
     * @param pageIndex 页索引
     * @param pageSize  页大小
     * @return
     */
    public Pager<LoginLog> listLoginLogs(Long userId, Date startTime, Date endTime, int pageIndex, int pageSize) {
        return loginLogDao.getPageList(userId, startTime, endTime, pageIndex, pageSize);
    }
}
