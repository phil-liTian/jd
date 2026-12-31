package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.mp.user.common.TokenHelper;
import com.jd.mallcoo.mp.user.passport.core.dao.AuthTokenDao;
import com.jd.mallcoo.mp.user.passport.core.dao.TempAuthTicketDao;
import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.util.Base64;
import java.util.UUID;

/**
 * 身份凭证服务
 *
 * @author damon
 * @date 2020-08-14
 */
@Service
public class TempAuthTicketService {

    @Autowired
    private TempAuthTicketDao tempAuthTicketDao;

    @Autowired
    private AuthTokenDao authTokenDao;

    /**
     * 新增或更新身份标识
     *
     * @param userId  用户id
     * @param siteId  站点id 1
     * @param timeout 过期时间，单位：秒 600
     * @return
     */
    public TempAuthTicket saveByUserIdAndSiteId(long userId, int siteId, int timeout) {
        TempAuthTicket ticket = new TempAuthTicket();
        ticket.setUserId(userId);
        ticket.setSiteId(siteId);
        ticket.setTicket(TokenHelper.buildToken());
        ticket.setTimeout(timeout);

        tempAuthTicketDao.saveTempAuthTicket(ticket);
        return ticket;
    }

    /**
     * 查询身份标识
     *
     * @param userId 用户id
     * @param siteId 站点id
     * @return
     */
    public TempAuthTicket getTempAuthTicket(long userId, int siteId) {
        return tempAuthTicketDao.getTempAuthTicket(userId, siteId);
    }

    /**
     * 查询身份标识
     *
     * @param ticket 凭证
     * @param siteId 站点id
     * @return
     */
    public TempAuthTicket getTempAuthTicket(String ticket, int siteId) {
        return tempAuthTicketDao.getTempAuthTicket(ticket, siteId);
    }

    /**
     * 删除身份标识
     *
     * @param userId 用户id
     * @param siteId 站点id
     */
    public void deleteAuthTicket(long userId, int siteId) {
        authTokenDao.clearAuthToken(userId, siteId);
    }



}
