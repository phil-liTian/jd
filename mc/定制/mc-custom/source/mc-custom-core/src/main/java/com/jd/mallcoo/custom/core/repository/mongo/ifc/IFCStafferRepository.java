package com.jd.mallcoo.custom.core.repository.mongo.ifc;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCStaffer;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-05-22
 */
@Repository
public class IFCStafferRepository extends BaseIDRepository<IFCStaffer> {

    /**
     * 获取存库的数据
     * @param mallId
     * @param stafferNo
     * @return
     */
    public  IFCStaffer getStafferByStafferNo(long mallId,String  stafferNo) {
        Criteria criteria=Criteria.where("IsDel").is(false).and(DBConsts.MAll_ID).is(mallId).and("StafferNo").is(stafferNo);
        return mongoTemplate.findOne(new Query(criteria),IFCStaffer.class);
    }


    /**
     * 获取存库的数据
     * @param mallId
     * @return
     */
    public  IFCStaffer getStafferByUserId(long mallId,long  userId) {
        Criteria criteria=Criteria.where("IsDel").is(false)
                .and(DBConsts.MAll_ID).is(mallId).
                and("UserId").is(userId).and("AuthStatus").is(1).and("DutyStatus").is(1);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.findOne(query,IFCStaffer.class);
    }
    /**
     * 获取存库的数据
     * @param staffer
     * @return
     */
    public  IFCStaffer updateIFCStaffer(IFCStaffer staffer) {
        Criteria criteria=Criteria.where(DBConsts.ID).is(staffer.getId())
                .and(DBConsts.IS_DEL).is(false);
        Update update=new Update();
        //update.set("UserId",staffer.getUserId());
        update.set("StafferCardNo",staffer.getStafferCardNo());
        update.set("StafferName",staffer.getStafferName());
        update.set("CompanyName",staffer.getCompanyName());
        update.set("Department",staffer.getDepartment());
        update.set("Gender",staffer.getGender());
        update.set("Position",staffer.getPosition());
        update.set("IDCard",staffer.getiDCard());
        update.set("Mobile",staffer.getMobile());
        update.set("Birthday",staffer.getBirthday());
        update.set("Address",staffer.getAddress());
        return mongoTemplate.findAndModify(new Query(criteria),update,IFCStaffer.class);
    }

    /**
     * 获取存库的数据
     * @param mallId
     * @param stafferNo
     * @return
     */
    public List<IFCStaffer> getStafferListByStafferNo(long mallId, String  stafferNo) {
        Criteria criteria=Criteria.where("IsDel").is(false).and(DBConsts.MAll_ID).is(mallId).and("StafferNo").is(stafferNo)
                .and("AuthStatus").is(1).and("DutyStatus").is(1);
        return mongoTemplate.find(new Query(criteria),IFCStaffer.class);
    }


    /**
     * 获取存库的数据
     * @param id
     * @return
     */
    public  IFCStaffer stafferResign(long id) {
        Criteria criteria=Criteria.where(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).is(false);
        Update update=new Update();
        update.set("DutyStatus",0);
        update.set("ResignTime", LocalDateTime.now());
        update.set("UpdateTime", LocalDateTime.now());
        return mongoTemplate.findAndModify(new Query(criteria),update,IFCStaffer.class);
    }


    /**
     * 获取存库的数据
     * @return
     */
    public  List<IFCStaffer> getList() {
        Criteria criteria=Criteria.where(DBConsts.IS_DEL).is(false);
        return mongoTemplate.find(new Query(criteria),IFCStaffer.class);
    }
}
