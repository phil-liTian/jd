package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.dao.AuthTokenDao;
import com.jd.mallcoo.mp.user.dao.MpUserDao;
import com.jd.mallcoo.mp.user.dao.TempAuthTicketDao;
import com.jd.mallcoo.mp.user.pojo.AuthToken;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 9:52
 */
@Service
public class AuthTokenService {

    @Autowired
    private AuthTokenDao authTokenDao;

    @Autowired
    private TempAuthTicketDao tempAuthTicketDao;

    @Autowired
    private MpUserDao mpUserDao;

    /**
     * 添加或新增身份标识，根据Uid和SiteId
     *
     * @param uid    用户ID
     * @param siteId 站点ID
     * @return
     */
    public AuthToken getOrUpdateByUidAndSiteId(long uid, int siteId) {
        return authTokenDao.getOrUpdateByUidAndSiteId(uid, siteId);
    }


    /**
     * 清除Token
     *
     * @param token
     * @param uid    0
     * @param siteId 1
     * @return
     */
    public Boolean clearAuthToken(String token, long uid, int siteId) {
        if (StringUtils.isEmpty(token) && uid <= 0) {
            return false;
        } else {
            if (uid > 0) {
                authTokenDao.clearAuthToken(uid, siteId);
                return true;
            } else {
                AuthToken autoToken = authTokenDao.getByToken(token, siteId);
                if (autoToken != null && autoToken.getUId() > 0) {
                    authTokenDao.clearAuthToken(autoToken.getUId(), siteId);
                    return true;
                }
            }
            return false;
        }
    }


    /**
     * 根据token查询用户ID
     *
     * @param token
     * @return
     */
    public long getUserIdByToken(String token) {
        if (StringUtils.isEmpty(token)) {
            return 0;
        } else {
            AuthToken authToken = authTokenDao.getAuthTokenByToken(token);
            if (authToken == null || authToken.getUpdateTime() == null ||
                    authToken.getUpdateTime().plusSeconds(authToken.getTimeout()).isBefore(LocalDateTime.now())) {
                return 0;
            } else {
                return authToken.getUId();
            }
        }
    }

    /**
     * 根据token查询用户
     *
     * @param token
     * @return
     */
    public CMSUser getUserByToken(String token) {
        long uId=getUserIdByToken(token);
        if(uId==0) {
            return null;
        }
       return mpUserDao.getUserByID(uId);
    }


    /**
     * 根据Uid和SiteId获取身份标识
     * @param ticket
     * @param siteId
     * @return
     */
    public AuthToken getByTicket(String ticket, int siteId)
    {
        AuthToken authToken = null;
        TempAuthTicket identity = tempAuthTicketDao.getTempAuthTicket(ticket, siteId);
        if (identity != null && identity.getUpdateTime().plusSeconds(identity.getTimeout()).isAfter(LocalDateTime.now()))
        {
            tempAuthTicketDao.deleteTempAuthTicket(ticket,siteId);
            long uid = identity.getUserId();
            authToken = authTokenDao.getOrUpdateByUidAndSiteId(uid,siteId);
        }

        return authToken;
    }

    public  AuthToken getUserEffectiveToken(long uid)
    {
        return authTokenDao.getTokenByUID(uid);
    }
}
