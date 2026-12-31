package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthTempTicket;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.time.LocalDateTime;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 临时票据表管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class OAuthTempTicketRepository extends OpenExtBaseMongoRepository<OAuthTempTicket, String> {

    private static final String TICKET = "Ticket";
    private static final String TYPE = "Type";

    /**
    * 新增临时票据表
    *
    * @param oAuthTempTicket
    * @return
    */
    public OAuthTempTicket addOAuthTempTicket(OAuthTempTicket oAuthTempTicket) {

        var now = LocalDateTime.now();
        oAuthTempTicket.setCreateTime(now);
        oAuthTempTicket.setUpdateTime(now);
        return insertAndReturn(oAuthTempTicket);
    }

    /**
    * 通过Ticket查询
    */
    public OAuthTempTicket getByTicket(String ticket) {

        Criteria criteria = Criteria.where(TICKET).is(ticket).and(TYPE).is(UserType.SP_Lapp);
        Query query = new Query(criteria);
        return get(query);
    }

}
