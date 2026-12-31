package com.jd.mallcoo.custom.core.repository.mongo.henglong;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yidigang.SelectShopResponse;
import com.jd.mallcoo.custom.contract.request.henglong.GetShopListRequest;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.response.henglong.GetShopListResponse;
import com.jd.mallcoo.custom.contract.response.jinguanghua.GetStoredCardOrderResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class ShopInfoRepository extends BaseRepository<HLShopInfo> {

    public HLShopInfo getShopInfo(long mallID, long shopID) {
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallID).and("ShopID").is(shopID).and("Status").is(1).and("HiddenStatus").ne(1);
        return queryOne(criteria);
    }

    public List<HLShopInfo> qryShopList(long mallID, List<Long> idList){

        return null;
    }


    public Pager<GetShopListResponse> qryShopListPage(GetShopListRequest req, List<Long> tagIDs, boolean isCommercialTypeID) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1).and("HiddenStatus").ne(1);
        if (StringUtils.isNotEmpty(req.getKey())) {
            if(!CollectionUtils.isEmpty(tagIDs)){
                criteria = criteria.orOperator(Criteria.where("ShopName").regex(".*" + req.getKey() + ".*", "i"), Criteria.where("ShopPinYin").regex(".*" + req.getKey() + ".*", "i"), Criteria.where("CategoryTagList").elemMatch(new Criteria().in(tagIDs)));
            }else{
                criteria = criteria.orOperator(Criteria.where("ShopName").regex(".*" + req.getKey() + ".*", "i"), Criteria.where("ShopPinYin").regex(".*" + req.getKey() + ".*", "i"));
            }
        }

        if(req.getFloorID()!= null){
//            criteria.and("ShopFloorList").elemMatch(Criteria.where("FloorID").is(req.getFloorID()));
            criteria.and("FloorID").is(req.getFloorID());
        }

        if(req.getCategoryID() != null && req.getCategoryID() > 0){
            if(isCommercialTypeID){
                criteria.and("CommercialTypeID").is(req.getCategoryID());
            }else{
                criteria.and("SubCommercialTypeID").is(req.getCategoryID());
            }
        }

        if(req.getCategoryThemeID()!= null && req.getCategoryThemeID() > 0){
            criteria.and("ThemeCommercialTypeID").is(req.getCategoryThemeID());
        }

        if(req.getThemeNameID()!= null && req.getThemeNameID() > 0){
            criteria.and("ShopThemeID").is(req.getThemeNameID());
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "Initial")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        if(req.getSortType() != null){
            if(req.getSortType() == 2){
                sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Initial")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetShopListResponse.class, sortFunction, null);

    }

}
