package com.jd.mallcoo.custom.core.repository.mongo.yidigang;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yidigang.GetShopListRequest;
import com.jd.mallcoo.custom.contract.dto.yidigang.SelectShopResponse;
import com.jd.mallcoo.custom.contract.response.ifc.VenueOrderModelResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGSelectShop;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.List;

@Repository
public class YDGSelectShopRepository extends BaseRepository<YDGSelectShop> {

    /**
     * 外层商户列表 具体标签查询
     * @param req
     * @return
     */
    public Pager<SelectShopResponse> qrySelectShopList(GetShopListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("ShopName").regex(".*" + req.getName() + ".*", "i");
        }
        if (StringUtils.isNotEmpty(req.getInitial())) {
            criteria.and("Initial").is(req.getInitial());
        }
        if(req.getCommercialTypeID()!= null){
            criteria.and("CommercialTypeId").is(req.getCommercialTypeID());
        }
        if(req.getSubCommercialTypeID()!= null){
            criteria.and("SubCommercialTypeId").is(req.getSubCommercialTypeID());

        }
        if(req.getFloorID()!= null){
            criteria.and("Floors").elemMatch(Criteria.where("FloorID").is(req.getFloorID()));
        }
        Sort rankSort = Sort.by(Sort.Direction.DESC, "Rank");
        if(req.getType()!= null) {
            switch (req.getType()) {
                case 1:
                    criteria.and("SelectedShopTag").is(true);
                    Sort initialSort = Sort.by(Sort.Direction.ASC, "Initial");
                    rankSort = rankSort.and(initialSort);
                    break;
                case 2:
                    criteria.and("NewShopTag").is(true);
                    break;
                case 3:
                    criteria.and("RecommendedShopTag").is(true);
                    Sort createSort = Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME);
                    rankSort = rankSort.and(createSort);
                    break;
            }
        }
        Sort finalRankSort = rankSort;
        ISortFunction sortFunction = x -> x.with(finalRankSort);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, sortFunction, null);
    }


    public Pager<SelectShopResponse> qrySelectShopPage(GetShopListRequest req, List<Long> shopIDs) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("ShopName").regex(".*" + req.getName() + ".*", "i");
        }

        if (StringUtils.isNotEmpty(req.getInitial())) {
            criteria.and("Initial").is(req.getInitial());
        }
        if(req.getCommercialTypeID()!= null){
            criteria.and("CommercialTypeId").is(req.getCommercialTypeID());
        }
        if(req.getSubCommercialTypeID()!= null){
            criteria.and("SubCommercialTypeId").is(req.getSubCommercialTypeID());

        }
        if(req.getFloorID()!= null){
            criteria.and("Floors").elemMatch(Criteria.where("FloorID").is(req.getFloorID()));
        }
        if(!CollectionUtils.isEmpty(shopIDs)){
            criteria.and("ShopID").nin(shopIDs);
        }
        if(req.getType()!= null) {
            if(req.getType() == 1){
                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "Initial"));
                return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, sortFunction, null);
            }
            if(req.getType() == 3){
                criteria.and("NewShopTag").is(true);
                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
                return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, sortFunction, null);
            }

        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, "", null);
    }

    public Pager<SelectShopResponse> qrySelectShopPageV2(GetShopListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("ShopName").regex(".*" + req.getName() + ".*", "i");
        }

        if (StringUtils.isNotEmpty(req.getInitial())) {
            criteria.and("Initial").is(req.getInitial());
        }
        if(req.getCommercialTypeID()!= null){
            criteria.and("CommercialTypeId").is(req.getCommercialTypeID());
        }
        if(req.getSubCommercialTypeID()!= null){
            criteria.and("SubCommercialTypeId").is(req.getSubCommercialTypeID());

        }
        if(req.getFloorID()!= null){
            criteria.and("Floors").elemMatch(Criteria.where("FloorID").is(req.getFloorID()));
        }
        if(req.getType()!= null) {
            if(req.getType() == 1){
                criteria.and("SelectedShopTag").ne(true);
                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "Initial"));
                return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, sortFunction, null);
            }
            if(req.getType() == 3){
                criteria.and("NewShopTag").is(true);
                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
                return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, sortFunction, null);
            }

        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopResponse.class, "", null);
    }

}
