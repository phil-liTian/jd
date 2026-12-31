package com.jd.mallcoo.mp.user.passport.core.dao;

import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Component;

/**
 * AuthTicket仓储
 *
 * @author damon
 * @date 2020-08-13
 */
@Component
public class TempAuthTicketDao {
    private static final String TIMEOUT = "Timeout";
    private static final String UPDATE_TIME = "UpdateTime";
    private static final String UID = "UID";
    private static final String SITE_ID = "SiteID";
    private static final String TICKET = "Ticket";

    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 保存，数据不存在时插入，存在时更新
     *
     * @param tempAuthTicket 要插入的实体
     */
    public void saveTempAuthTicket(@NonNull TempAuthTicket tempAuthTicket) {
        Query query = Query.query(Criteria.where(TICKET).is(tempAuthTicket.getTicket()).and(SITE_ID).is(tempAuthTicket.getSiteId()));
        Update update = new Update();
        update.set(TIMEOUT, tempAuthTicket.getTimeout());
        update.set(UPDATE_TIME, tempAuthTicket.getUpdateTime());

        TempAuthTicket ticket = mongoTemplate.findAndModify(query, update, TempAuthTicket.class);
        if (ticket == null) {
            mongoTemplate.insert(tempAuthTicket);
        }
    }

    /**
     * 通过用户id和站点id查询身份标识
     *
     * @param uId    用户id
     * @param siteId 站点id
     * @return
     */
    public TempAuthTicket getTempAuthTicket(long uId, long siteId) {
        Query query = Query.query(Criteria.where(UID).is(uId).and(SITE_ID).is(siteId));
        TempAuthTicket tempAuthTicket = mongoTemplate.findOne(query, TempAuthTicket.class);

        return tempAuthTicket;
    }

    /**
     * 通过凭证和站点id查询身份标识
     *
     * @param ticket 凭证
     * @param siteId 站点id
     * @return
     */
    public TempAuthTicket getTempAuthTicket(String ticket, Integer siteId) {
        Query query = Query.query(Criteria.where(TICKET).is(ticket).and(SITE_ID).is(siteId));
        TempAuthTicket tempAuthTicket = mongoTemplate.findOne(query, TempAuthTicket.class);

        return tempAuthTicket;
    }

    /**
     * 通过凭证和站点id删除身份标识
     *
     * @param ticket 凭证
     * @param siteId 站点id
     */
    public void deleteTempAuthTicket(String ticket, Integer siteId) {
        Query query = Query.query(Criteria.where(TICKET).is(ticket).and(SITE_ID).is(siteId));
        mongoTemplate.remove(query, TempAuthTicket.class);
    }
}
