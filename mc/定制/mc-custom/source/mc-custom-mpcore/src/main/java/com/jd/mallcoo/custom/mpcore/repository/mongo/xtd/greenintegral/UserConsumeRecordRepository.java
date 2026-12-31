package com.jd.mallcoo.custom.mpcore.repository.mongo.xtd.greenintegral;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.DonationRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral.UserConsumeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.DonationRecordListRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral.UserConsumeRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.DonationRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.UserConsumeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.regex.Pattern;

@Repository
public class UserConsumeRecordRepository extends BaseIDRepository<UserConsumeRecord> {
    /**
     * 分页获取记录
     * @param request
     * @return
     */
    public Pager<UserConsumeRecordDto> getRecordList(UserConsumeRecordRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        Criteria cri=null;
        if(StringUtils.isNotEmpty(request.getMobile())){
            criteria.and("Mobile").is(request.getMobile());
        }
        if(StringUtils.isNotEmpty(request.getCardNo())){
            criteria.and("CardNo").is(request.getCardNo());
        }
        if(StringUtils.isNotEmpty(request.getShopName())){
            Pattern pattern = Pattern.compile("^.*" + request.getShopName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria=criteria.and("ShopName").regex(pattern);
        }
        if(StringUtils.isNotEmpty(request.getTradeSerialNo())){
            criteria.and("TradeSerialNo").is(request.getTradeSerialNo());
        }
        if(request.getStatus()!=null){
            criteria.and("Status").is(request.getStatus());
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
        long totalCount = mongoTemplate.count(query, UserConsumeRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<UserConsumeRecord> list = mongoTemplate.find(query, UserConsumeRecord.class);
        var dto = ModelConverterUtil.toVos(list, UserConsumeRecordDto.class);
        return new Pager<UserConsumeRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }
}
