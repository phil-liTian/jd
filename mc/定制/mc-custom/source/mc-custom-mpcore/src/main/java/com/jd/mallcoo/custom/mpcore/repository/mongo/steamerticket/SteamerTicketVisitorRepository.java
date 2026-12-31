package com.jd.mallcoo.custom.mpcore.repository.mongo.steamerticket;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardListRequest;
import com.jd.mallcoo.custom.mp.contract.request.steamerticket.GetVisitorListRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardResponse;
import com.jd.mallcoo.custom.mp.contract.response.steamerticket.SteamerTicketVisitorResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.steamerticket.SteamerTicketVisitor;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class SteamerTicketVisitorRepository extends BaseIDRepository<SteamerTicketVisitor> {

    public List<SteamerTicketVisitorResponse> qryVisitorListPage(GetVisitorListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getCardType() != null && req.getCardType() > 0) {
            criteria.and("CardType").is(req.getCardType());
        }
        if (req.getStIeFlag() != null && req.getStIeFlag() > 0) {
            criteria.and("StIeFlag").is(req.getStIeFlag());
        }
        if (StringUtils.isNotEmpty(req.getStShipCode())) {
            criteria.and("StShipCode").is(req.getStShipCode());
        }
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }

        if (StringUtils.isNotEmpty(req.getStDate())) {
            LocalDateTime stDate = DateTimeUtil.getLocalDateTimeFromStr(req.getStDate(),DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            if(stDate != null){
                criteria.andOperator(Criteria.where("StDate").is(stDate));
            }
        }

        return mongoTemplate.find(new Query(criteria), SteamerTicketVisitorResponse.class);
    }


    public JGHStoredValueCard changeSalesCount(long id,int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("SalesCount",count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,JGHStoredValueCard.class);
    }


}
