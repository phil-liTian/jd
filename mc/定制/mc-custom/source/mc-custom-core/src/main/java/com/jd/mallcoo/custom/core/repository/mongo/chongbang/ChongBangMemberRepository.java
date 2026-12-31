package com.jd.mallcoo.custom.core.repository.mongo.chongbang;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.chongbang.ChongBangMember;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-06-06
 */
@Repository
public class ChongBangMemberRepository extends BaseIDRepository<ChongBangMember> {

    /**
     * 获取崇邦会员
     * @param member
     * @return
     */
    public  ChongBangMember getChongBangMember(ChongBangMember member) {
       try {
           Criteria where = Criteria.where("MallID").is(member.getMallid())
                   .and("UserId").is(member.getUserId())
                   .and(DBConsts.IS_DEL).is(false);
           mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
           return mongoTemplate.findOne(new Query(where), ChongBangMember.class);
       }catch (Exception ex){
           throw new BizException(0, "未获取到会员信息");
       }finally {
           mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
       }
    }

    /**
     * 更新注销相关时间
     * @return
     */
    public ChongBangMember updateLogout(long id, String hasLogout, String logoutTime, String logoutMessage,Integer logoutType) {
        Criteria where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(!StringUtils.isEmpty(hasLogout)){
            update.set("IsLogout", hasLogout);
        }
        if(!StringUtils.isEmpty(logoutTime)){
            update.set("LogoutTime", logoutTime);
        }
        if(!StringUtils.isEmpty(logoutMessage)){
            update.set("LogoutMessage", logoutMessage);
        }
        if(logoutType!=null){
            update.set("LogoutType", logoutType);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update,options, ChongBangMember.class);
    }

    /**
     * 更新注销相关时间
     * @return
     */
    public ChongBangMember updatePush(long id,Boolean hasPush,String pushMessage) {
        Criteria where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(hasPush!=null){
            update.set("IsPush", hasPush);
        }
        if(!StringUtils.isEmpty(pushMessage)){
            update.set("PushMessage", pushMessage);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, options,ChongBangMember.class);
    }
}
