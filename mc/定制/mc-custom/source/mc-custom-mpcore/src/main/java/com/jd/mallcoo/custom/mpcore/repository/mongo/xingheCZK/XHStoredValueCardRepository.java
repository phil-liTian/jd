package com.jd.mallcoo.custom.mpcore.repository.mongo.xingheCZK;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.GetShoppingCardListRequest;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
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
public class XHStoredValueCardRepository extends BaseRepository<XHStoredValueCard> {


    public Pager<ShoppingCardResponse> qryStoredCardListPage(GetShoppingCardListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getStatus() != null && req.getStatus() > 0) {
//            criteria.and("Status").is(req.getStatus());

            if(req.getStatus() == 3){
                criteria.and("Status").ne(2);// 非下架==上架和未上架
            }else if(req.getStatus() == 4){
                criteria.and("Status").ne(1);// 非上架==下架和未上架
            }else{
                criteria.and("Status").is(req.getStatus());
            }

        }
        if (req.getCardType() != null) {
            criteria.and("CardType").is(req.getCardType());
        }else{
            criteria.and("CardType").in(1, 2);
        }
        if (StringUtils.isNotEmpty(req.getCardName())) {
            criteria.and("CardName").regex(".*" + req.getCardName() + ".*");
        }
        if(!CollectionUtils.isEmpty(req.getShops())){
            criteria.and("ShopInfoList").elemMatch(Criteria.where("Id").in(req.getShops()));
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            Criteria endTime = Criteria.where("EndTime").gte(req.getTimeStart()); //展示结束时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("StartTime").lte(req.getTimeEnd()); //展示开始时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ShoppingCardResponse.class, sortFunction, null);
    }


    public XHStoredValueCard changeSalesCount(long id, int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("SalesCount",count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,XHStoredValueCard.class);
    }


    /**
     * 批量管理员操作
     * @return
     */
    public boolean BatchUpdateStatus(List<Long> ids, long mallId, int status){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids).and(DBConsts.MAll_ID).is(mallId);
        Update update = new Update();
        update.set("Status",status);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        update.set(DBConsts.UPDATOR_ID, currentUser.getId());
        update.set(DBConsts.UPDATOR, currentUser.getName());
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.updateMulti(query, update, XHStoredValueCard.class);
        return updateResult.getModifiedCount() > 0;
    }


    public boolean updateUsageRulesById(long id, String status){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("UsageRules",status);
        Query query = new Query(criteria);
        var updateResult =mongoTemplate.findAndModify(query, update, XHStoredValueCard.class);
        return updateResult != null;
    }

}
