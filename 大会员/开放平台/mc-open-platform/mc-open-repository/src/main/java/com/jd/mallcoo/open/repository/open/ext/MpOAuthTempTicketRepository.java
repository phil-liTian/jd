package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOAuthTempTicket;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import java.time.LocalDateTime;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * 临时票据表管理
 *
 * @author zhangzhiheng19
 */
@Repository
public class MpOAuthTempTicketRepository extends OpenExtBaseMongoRepository<MpOAuthTempTicket, String> {

    private static final String USER_ID = "UserID";
    private static final String TYPE = "Type";
    private static final String PROJECT_ID = "ProjectID";
    private static final String DEV_ID = "DevID";
    private static final String TICKET = "Ticket";
    private static final String CREATE_TIME = "CreateTime";
    private static final String UPDATE_TIME = "UpdateTime";

    /**
    * 新增临时票据表
    *
    * @param mpOAuthTempTicket
    * @return
    */
    public MpOAuthTempTicket addMpOAuthTempTicket(MpOAuthTempTicket mpOAuthTempTicket) {

        var now = LocalDateTime.now();
        mpOAuthTempTicket.setCreateTime(now);
        mpOAuthTempTicket.setUpdateTime(now);
        return insertAndReturn(mpOAuthTempTicket);
    }

    /**
    * 设置过期
    *
    * @return
    */
    public void updateTicketExpired(Long userId, Long devId, Long projectId, Integer type) {

        Criteria criteria = Criteria.where(DEV_ID).is(devId)
        .and(USER_ID).is(userId)
        .and(TYPE).is(type)
        .and(PROJECT_ID).is(projectId);

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, CREATE_TIME));

        Update update = new Update();
        update.set(UPDATE_TIME, LocalDateTime.now().minusMinutes(5));
        getMongoTemplate().updateFirst(query, update, getEntityClass());
    }

    /**
    * 通过Ticket查询
    */
    public MpOAuthTempTicket getByTicket(String ticket) {

        Criteria criteria = Criteria.where(TICKET).is(ticket).and(TYPE).is(UserType.SP_MP);
        Query query = new Query(criteria);
        return get(query);
    }

}
