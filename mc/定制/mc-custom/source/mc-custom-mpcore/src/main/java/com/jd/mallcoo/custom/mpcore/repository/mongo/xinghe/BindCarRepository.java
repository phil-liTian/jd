package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.BindCar;
import com.mongodb.ReadPreference;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-21
 */
@Repository
public class BindCarRepository extends BaseIDRepository<BindCar> {

    /**
     *获取该用户在当前集团下绑定的所有车牌
     * @return
     */
    public List<BindCar> getPlateNoByGroupId(long groupId, long userId, String  plateNo){
        var where = Criteria.where("GroupId").is(groupId).and("UserId").is(userId)
                .and("IsBind").is(true).and("PlateNo").is(plateNo).and(DBConsts.IS_DEL).is(false);
        return  mongoTemplate.find(new Query(where), BindCar.class);
    }
    /**
     * 批量解绑解绑车牌
     * @param plateNo
     * @return
     */
    public void BatchUnBind(List<Long> idList, BindCar plateNo){
        var where = Criteria.where(DBConsts.ID).in(idList).and("IsBind").is(true);
        Update update = new Update();
        update.set("UnBindTime",plateNo.getUnBindTime());
        update.set("UnBindMallId",plateNo.getUnBindMallId());
        update.set("UnBindType",plateNo.getUnBindType());
        update.set("IsBind",plateNo.isHasBind());
        update.set("UnBindOperatorId",plateNo.getUnBindOperatorId());
        update.set("UnBindOperator",plateNo.getUnBindOperator());
        update.set("UnBindRemarks",plateNo.getUnBindRemarks());
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        mongoTemplate.updateMulti(new Query(where),update, BindCar.class);
    }

    /**
     * 判断商场，用户，车牌是否存在
     * @return
     */
    public List<BindCar> getPlateNoByPlateNo(long groupId,int  carInputType, String plateNo){
        try {
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            var where = Criteria.where("GroupId").is(groupId).and("PlateNo").is(plateNo).and(DBConsts.IS_DEL).is(false)
                    .and("IsBind").is(true).and("CarInputType").is(carInputType);
            Query query=new Query(where);
            query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
            return  mongoTemplate.find(query, BindCar.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "获取记录失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     *获取该用户在当前集团下绑定的所有车牌
     * @return
     */
    public List<BindCar> getPlateNoByGroupId(long groupId, long userId){
        var where = Criteria.where("GroupId").is(groupId).and("UserId").is(userId).and("IsBind").is(true).and(DBConsts.IS_DEL).is(false);
        return  mongoTemplate.find(new Query(where), BindCar.class);
    }

    /**
     * 删除记录
     * @param id
     * @return
     */
    public BindCar updateBindStatus(long id, boolean isDel)
    {
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set(DBConsts.IS_DEL,isDel);
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, BindCar.class);
    }

    /**
     * 更新日志
     * @return
     */
    public BindCar updateLog(long id,String bindLog,String unBindLog){
        var where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        if(!StringUtils.isEmpty(bindLog)){
            update.set("BindLog",bindLog);
        }
        if(!StringUtils.isEmpty(unBindLog)){
            update.set("UnBindLog",unBindLog);
        }
        var options=new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, BindCar.class);
    }
}
