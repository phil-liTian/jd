package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.GreenIntegralChangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.GreenIntegralChangeRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.GreenIntegralChangeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GreenIntegralChangeRecordRepository extends BaseIDRepository<GreenIntegralChangeRecord> {
    /**
     * 分页获取记录
     * @param request
     * @return
     */
    public Pager<GreenIntegralChangeRecordDto> getRecordPageList(GreenIntegralChangeRecordRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }
        if (request.getCreateTimeStart() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if(cri==null){
                cri= Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            }else{
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if(request.getType()!=null){
            criteria.and("Type").is(request.getType());
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, GreenIntegralChangeRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<GreenIntegralChangeRecord> list = mongoTemplate.find(query, GreenIntegralChangeRecord.class);
        var dto = ModelConverterUtil.toVos(list, GreenIntegralChangeRecordDto.class);
        return new Pager<GreenIntegralChangeRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     *
     * @return
     */
    public List<GreenIntegralChangeRecord> getRecordList(GreenIntegralChangeRecordRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }
        if (request.getCreateTimeStart() != null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getCreateTimeStart());
        }
        if (request.getCreateTimeEnd() != null) {
            if(cri==null){
                cri= Criteria.where(DBConsts.CREATE_TIME).lt(request.getCreateTimeEnd());
            }else{
                cri.lt(request.getCreateTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
        }
        if(request.getType()!=null){
            criteria.and("Type").is(request.getType());
        }
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        List<GreenIntegralChangeRecord> list = mongoTemplate.find(query, GreenIntegralChangeRecord.class);
        return list;
    }
}
