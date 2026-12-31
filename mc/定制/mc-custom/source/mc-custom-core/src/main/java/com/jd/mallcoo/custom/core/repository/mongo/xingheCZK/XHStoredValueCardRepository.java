package com.jd.mallcoo.custom.core.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.xingheCZK.GetStoredCardListRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetShoppingCardModel;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationOperation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.aggregation.ConvertOperators;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;


@Repository
public class XHStoredValueCardRepository extends BaseRepository<XHStoredValueCard> {


    public Pager<GetShoppingCardModel> qryShoppingCardList(BasePageRequest req, Integer cardType){
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);

        if(cardType != null && cardType > 0){
            criteria.and("CardType").is(cardType);
        }
        LocalDateTime nowDate = LocalDateTime.now();

        criteria.orOperator(
                Criteria.where("ShowStartTime").is(null),
                Criteria.where("ShowEndTime").is(null),
                new Criteria().andOperator(
                        Criteria.where("ShowStartTime").ne(null).lte(nowDate),
                        Criteria.where("ShowEndTime").ne(null).gte(nowDate)
                )
        );

        ISortFunction sortFunction = q -> q.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetShoppingCardModel.class, sortFunction, null);
    }

    public List<GetShoppingCardModel> qryShoppingCardListV2(GetStoredCardListRequest req){
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);

        if(req.getCardType() != null && req.getCardType() > 0){
            criteria.and("CardType").is(req.getCardType());
        }
        LocalDateTime nowDate = LocalDateTime.now();
        criteria.orOperator(
                Criteria.where("ShowStartTime").is(null),
                Criteria.where("ShowEndTime").is(null),
                new Criteria().andOperator(
                        Criteria.where("ShowStartTime").ne(null).lte(nowDate),
                        Criteria.where("ShowEndTime").ne(null).gte(nowDate)
                )
        );
        List<AggregationOperation> operations = new ArrayList<>();
        operations.add(Aggregation.match(criteria));

        if (req.getAmountSort()!= null && req.getAmountSort().intValue() > 0 && req.getRankSort()!= null && req.getRankSort().intValue() > 0) {
            operations.add(Aggregation.addFields().addField("DisplayAmountAsDouble")
                    .withValue(ConvertOperators.ToDouble.toDouble("$DisplayAmount")).build());
            Sort.Direction rankDirection = Sort.Direction.ASC;
            if(req.getRankSort() == 2 ){
                rankDirection = Sort.Direction.DESC;
            }
            Sort.Direction amountDirection = Sort.Direction.ASC;
            if(req.getAmountSort() == 2 ){
                amountDirection = Sort.Direction.DESC;
            }
            operations.add(Aggregation.sort(Sort.by(amountDirection, "DisplayAmountAsDouble"))
                    .and(Sort.by(rankDirection, "Rank"))
                    .and(Sort.by(Sort.Direction.DESC, DBConsts.ID)));

        }else {
            if (req.getRankSort()!= null && req.getRankSort().intValue() > 0) {
                Sort.Direction rankDirection = Sort.Direction.ASC;
                if(req.getRankSort() == 2 ){
                    rankDirection = Sort.Direction.DESC;
                }
                operations.add(Aggregation.sort(Sort.by(rankDirection, "Rank")).and(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
            }

            if (req.getAmountSort()!= null && req.getAmountSort().intValue() > 0) {
                operations.add(Aggregation.addFields().addField("DisplayAmountAsDouble")
                        .withValue(ConvertOperators.ToDouble.toDouble("$DisplayAmount")).build());

                Sort.Direction amountDirection = Sort.Direction.ASC;
                if(req.getAmountSort() == 2 ){
                    amountDirection = Sort.Direction.DESC;
                }
                operations.add(Aggregation.sort(Sort.by(amountDirection, "DisplayAmountAsDouble")).and(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
            }
        }
        operations.add(Aggregation.skip((long)(req.getPageIndex() - 1) * req.getPageSize()));
        operations.add(Aggregation.limit(req.getPageSize()));
        Aggregation aggregation = Aggregation.newAggregation(operations);
        AggregationResults<XHStoredValueCard> results = mongoTemplate.aggregate(aggregation, "XHStoredValueCard", XHStoredValueCard.class);

        return ModelConverterUtil.toVos(results.getMappedResults(), GetShoppingCardModel.class);
    }


    public XHStoredValueCard changeSalesCount(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("SalesCount").gte(-count);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("SalesCount",count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredValueCard.class);
    }

}
