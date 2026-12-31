package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.DonationRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.DonationRecordListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Repository
public class DonationRecordRepository extends BaseIDRepository<DonationRecord> {
    /**
     * 分页获取记录
     * @param request
     * @return
     */
     public Pager<DonationRecordDto> getRecordList(DonationRecordListRequest request){
         Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1);
         Criteria cri=null;
         if(StringUtils.isNotEmpty(request.getMobile())){
             criteria.and("Mobile").is(request.getMobile());
         }
         if(StringUtils.isNotEmpty(request.getCardNo())){
             criteria.and("CardNo").is(request.getCardNo());
         }
         if(request.getProjectId()!=null){
             criteria.and("ProjectId").is(request.getProjectId());
         }
         if(StringUtils.isNotEmpty(request.getProjectName())){
             Pattern pattern = Pattern.compile("^.*" + request.getProjectName() + ".*$", Pattern.CASE_INSENSITIVE);
             criteria=criteria.and("ProjectName").regex(pattern);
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
         Query query = new Query(criteria);
         long totalCount = mongoTemplate.count(query, DonationRecord.class);
         query.skip((request.getPageIndex() - 1) * request.getPageSize());
         query.limit(request.getPageSize());
         query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

         List<DonationRecord> list = mongoTemplate.find(query, DonationRecord.class);
         var dto = ModelConverterUtil.toVos(list, DonationRecordDto.class);
         return new Pager<DonationRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
     }
}
