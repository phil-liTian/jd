package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mp.user.passport.core.dao.LoginLogDao;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.LoginLog;
import lombok.extern.slf4j.Slf4j;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/9 11:19
 */
@Service
@Slf4j
public class LoginLogService {

    @Autowired
    private LoginLogDao loginLogDao;

    private static final Logger logger=LoggerFactory.getLogger(LoginLogService.class);

    /**
     * 记录登录日志
     * @param user
     * @param logType 1登录 2登出
     */
    public void writeLog(CMSUser user, int logType )
    {
        try {
            LoginLog log = new LoginLog();
            log.setUserId(user.getId());
            log.setName(user.getName());
            log.setRealName(user.getRealName());
            log.setNickName(user.getNickName());
            log.setMobile(user.getMobile());
            log.setEmail(user.getEmail());
            log.setRoleIdList(user.getRoleIdList());
            log.setRoleName(user.getRoleName());
            log.setMallIdList(user.getMallIdList());
            log.setMallName(user.getMallName());
            log.setUserType(user.getUserType());
            log.setLoginIp(user.getLastLoginIp());
            log.setLoginTime(LocalDateTime.now());
            log.setSiteType(user.getSiteType());
            log.setLogType(logType);
            loginLogDao.writeLog(log);
        }
        catch (Exception ex)
        {
            logger.error("writeLog err:",ex.getMessage());
        }
    }
}
