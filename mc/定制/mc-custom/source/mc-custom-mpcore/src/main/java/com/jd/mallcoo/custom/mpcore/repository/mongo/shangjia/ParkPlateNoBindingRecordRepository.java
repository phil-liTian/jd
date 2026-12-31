package com.jd.mallcoo.custom.mpcore.repository.mongo.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPlateNoListReq;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPointDeductionRuleListReq;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPlateNoRecordModelRes;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPointDeductionRuleModelRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class ParkPlateNoBindingRecordRepository extends BaseIDRepository<PlateNoBindingRecord> {

    public Pager<ParkPlateNoRecordModelRes> qryParkPlateNoPage(ParkPlateNoListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getRecordNo())){
            criteria.and("RecordNo").is(req.getRecordNo());
        }

        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if(StringUtils.isNotEmpty(req.getCardNo())){
            criteria.and("CardNo").is(req.getCardNo());
        }
        if(req.getCardLevel() != null){
            criteria.and("CardLevel").is(req.getCardLevel());
        }

        if(req.getBindingStatus() != null){
            criteria.and("BindingStatus").is(req.getBindingStatus());
        }
        if(StringUtils.isNotEmpty(req.getPlateNo())){
            criteria.and("PlateNo").is(req.getPlateNo());
        }
        if(req.getType() != null){
            criteria.and("Type").is(req.getType());
        }

        // 添加绑定时间查询
        if (req.getBindTimeStart() != null && req.getBindTimeEnd() != null) {
            criteria.and("BindingTime").gte(req.getBindTimeStart()).lte(req.getBindTimeEnd());
        }

        // 添加解绑时间查询
        if (req.getUnbindTimeStart() != null && req.getUnbindTimeEnd() != null) {
            criteria.and("UnbindingTime").gte(req.getUnbindTimeStart()).lte(req.getUnbindTimeEnd());
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ParkPlateNoRecordModelRes.class);
    }

}

