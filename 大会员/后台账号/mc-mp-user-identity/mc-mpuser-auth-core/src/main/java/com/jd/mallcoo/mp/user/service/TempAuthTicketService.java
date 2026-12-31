package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.dao.AuthTokenDao;
import com.jd.mallcoo.mp.user.dao.TempAuthTicketDao;
import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import org.modelmapper.internal.bytebuddy.implementation.bind.annotation.Default;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.ByteArrayOutputStream;
import java.io.DataOutputStream;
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
        ticket.setTicket(buildToken());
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

    /**
     * 生成 token
     *
     * @return
     * @throws IOException
     */
    private String buildToken() {
        String token1 = buildTempToken();
        String token2 = buildTempToken();

        String token = (token1 + token2).substring(0, 32);
        return token;
    }

    /**
     * 生成 token
     *
     * @return
     */
    private String buildTempToken() {
        UUID uuid = UUID.randomUUID();
        uuid.toString().getBytes();
        String s = Base64.getEncoder().encodeToString(uuid.toString().getBytes());
        String token = trimEnd(s, '=')
                .replace('/', '_')
                .replace('+', '-');
        return token;
    }

    /**
     * 从字符串末尾移除指定字符，直到遇到其他字符停止移除操作
     *
     * @param s        要处理的字符串
     * @param trimChar 要从末尾移除的字符
     * @return
     */
    private String trimEnd(String s, char trimChar) {
        char[] chars = s.toCharArray();

        int start = 0;
        int end = chars.length - 1;
        for (; end >= start; --end) {
            char ch = chars[end];
            if (trimChar != ch) {
                break;
            }
        }

        return s.substring(start, end);
    }

}
