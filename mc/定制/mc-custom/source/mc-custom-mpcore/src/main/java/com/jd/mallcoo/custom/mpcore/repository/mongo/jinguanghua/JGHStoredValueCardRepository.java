package com.jd.mallcoo.custom.mpcore.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardListRequest;
import com.jd.mallcoo.custom.mp.contract.response.jinguanghua.StoredCardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.List;

@Repository
public class JGHStoredValueCardRepository  extends BaseRepository<JGHStoredValueCard> {


    public List<JGHStoredValueCard> qryStoredCardList(GetStoredCardListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }
        if (req.getCardType() != null) {
            if(req.getCardType() == 0){
                criteria.and("CardType").ne(1);
            }else{
                criteria.and("CardType").is(req.getCardType());
            }
        }
        if (StringUtils.isNotEmpty(req.getCardName())) {
            criteria.and("CardName").regex(".*" + req.getCardName() + ".*");
        }
        if(!CollectionUtils.isEmpty(req.getShops())){
            criteria.and("CardType").is(1);//积分购买才有商户
            criteria.and("ShopInfoList").elemMatch(Criteria.where("Id").in(req.getShops()));
        }

//        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
//            criteria.andOperator( new Criteria().orOperator(Criteria.where("StartTime").gte(req.getTimeStart()),Criteria.where("EndTime").lte(req.getTimeEnd())));
//        }else if(req.getTimeStart() != null){
//            criteria.andOperator(Criteria.where("StartTime").gte(req.getTimeStart()));
//        }else if(req.getTimeEnd() != null){
//            criteria.andOperator(Criteria.where("EndTime").lte(req.getTimeEnd()));
//        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            Criteria endTime = Criteria.where("EndTime").gte(req.getTimeStart()); //展示结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("StartTime").lte(req.getTimeEnd()); //展示开始时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }


        return query(criteria);
    }

    public Pager<StoredCardResponse> qryStoredCardListPage(GetStoredCardListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }
        if (req.getCardType() != null) {
            if(req.getCardType() == 0){
                criteria.and("CardType").ne(1);
            }else{
                criteria.and("CardType").is(req.getCardType());
            }
        }
        if (StringUtils.isNotEmpty(req.getCardName())) {
            criteria.and("CardName").regex(".*" + req.getCardName() + ".*");
        }
        if(!CollectionUtils.isEmpty(req.getShops())){
            criteria.and("CardType").is(1);//积分购买才有商户
            criteria.and("ShopInfoList").elemMatch(Criteria.where("Id").in(req.getShops()));
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            criteria.andOperator( new Criteria().orOperator(Criteria.where("StartTime").gte(req.getTimeStart()),Criteria.where("EndTime").lte(req.getTimeEnd())));
        }else if(req.getTimeStart() != null){
            criteria.andOperator(Criteria.where("StartTime").gte(req.getTimeStart()));
        }else if(req.getTimeEnd() != null){
            criteria.andOperator(Criteria.where("EndTime").lte(req.getTimeEnd()));
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, StoredCardResponse.class, sortFunction, null);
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
