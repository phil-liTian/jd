package com.jd.mallcoo.custom.core.repository.mongo.steamerticket;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.MyStrUtil;
import com.jd.mallcoo.custom.contract.request.steamerticket.GetVisitorListRequest;
import com.jd.mallcoo.custom.contract.response.steamerticket.SteamerTicketVisitorResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.steamerticket.SteamerTicketVisitor;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.ZoneId;
import java.time.ZonedDateTime;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class SteamerTicketVisitorRepository extends BaseIDRepository<SteamerTicketVisitor> {

    public List<SteamerTicketVisitor> qryVisitorListPage(GetVisitorListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("IsDel").ne(true);

        if (req.getCardType() != null && req.getCardType() > 0) {
            criteria.and("CardType").is(String.valueOf(req.getCardType()));
        }
        if (req.getStIeFlag() != null && req.getStIeFlag() > 0) {
            criteria.and("StIeFlag").is(String.valueOf(req.getStIeFlag()));
        }
        if (StringUtils.isNotEmpty(req.getStShipCode())) {
            criteria.and("StShipCode").is(req.getStShipCode());
        }
        if (StringUtils.isNotEmpty(req.getVoyage())) {
            criteria.and("Voyage").is(req.getVoyage());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            //脱敏后查询
            String mobile = MyStrUtil.maskMobile(req.getMobile());
            criteria.and("Mobile").is(mobile);
        }
        if (StringUtils.isNotEmpty(req.getCardNo())) {
            //脱敏后查询
            String cardNo = MyStrUtil.maskCardNo(req.getCardNo());
            criteria.and("CardNo").is(cardNo);
        }
        if (StringUtils.isNotEmpty(req.getUserName())) {
            //脱敏后查询
            String name = MyStrUtil.maskUserName(req.getUserName());
            criteria.and("NameCh").is(name);
        }

        if (StringUtils.isNotEmpty(req.getStDate())) {
            LocalDate stDate = DateTimeUtil.getLocalDateFromYYYYMMDDStr(req.getStDate());
            if(stDate != null){
                criteria.andOperator(Criteria.where("StDate").is(stDate));
            }
        }
        return mongoTemplate.find(new Query(criteria), SteamerTicketVisitor.class);
    }


    public List<String> qryShipCodeList(List<LocalDate> dateList)
    {
        Criteria criteria = Criteria.where("IsDel").ne(true).andOperator(Criteria.where("StDate").in(dateList));
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.query(SteamerTicketVisitor.class)
                .distinct("StShipCode")
                .matching(query)
                .as(String.class)
                .all();
    }
    public List<String> qryVoyageList(List<LocalDate> dateList)
    {
        Criteria criteria = Criteria.where("IsDel").ne(true).andOperator(Criteria.where("StDate").in(dateList));
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.query(SteamerTicketVisitor.class)
                .distinct("Voyage")
                .matching(query)
                .as(String.class)
                .all();
    }

    public List<LocalDate> qryStDateList()
    {
        //直接取出来，少八小时
//        return mongoTemplate.query(SteamerTicketVisitor.class)
//                .distinct("StDate")
//                .as(LocalDate.class)
//                .all();
        
        // 计算当前时间前七天到后七天的日期范围
        LocalDate today = LocalDate.now();
        LocalDate startDate = today.minusDays(7);
        LocalDate endDate = today.plusDays(7);
        
        Query query = new Query();
        query.addCriteria(Criteria.where("IsDel").is(false)
                .andOperator(Criteria.where("StDate").gte(startDate).lte(endDate)));
        
        return mongoTemplate.query(SteamerTicketVisitor.class)
                .distinct("StDate")
                .matching(query)
                .as(Date.class)
                .all()
                .stream()
                .map(date -> ZonedDateTime.ofInstant(date.toInstant(), ZoneId.systemDefault()).toLocalDate())
                .collect(Collectors.toList());
    }

}
