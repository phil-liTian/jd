package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.SelectShopDto;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.GetSelectShopListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGSelectShop;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class YDGSelectShopRepository extends BaseRepository<YDGSelectShop> {

    public Pager<SelectShopDto> qrySelectShopPage(GetSelectShopListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getShopName())) {
            criteria.and("ShopName").regex(".*" + req.getShopName() + ".*");
        }
        if(req.getShopID() != null){
            criteria.and("ShopID").is(req.getShopID());
        }
        if(req.getStatus() != null){
            if(req.getStatus() == 1){
                criteria.and("Status").is(req.getStatus());
            }else{
                criteria.and("Status").ne(1);
            }
        }
        if(req.getType()!= null){

            switch (req.getType()) {
                case 1:
                    criteria.and("SelectedShopTag").is(true);
                    break;
                case 2:
                    criteria.and("NewShopTag").is(true);
                    break;
                case 3:
                    criteria.and("RecommendedShopTag").is(true);
                    break;
            }
        }

        if(req.getSortType()!= null) {
            Sort listSort = null;
            switch (req.getSortType()) {
                case 1:
                    listSort = Sort.by(Sort.Direction.DESC, "Rank");
                    break;
                case 2:
                    listSort = Sort.by(Sort.Direction.ASC, "Rank");
                    break;
                case 3:
                    listSort = Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME);
                    break;
                case 4:
                    listSort = Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME);
                    break;
                case 5:
                    listSort = Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME);
                    break;
                case 6:
                    listSort = Sort.by(Sort.Direction.ASC, DBConsts.UPDATE_TIME);
                    break;
                default:
                    listSort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
                    break;
            }
            Sort finalListSort = listSort;
            ISortFunction sortFunction = x -> x.with(finalListSort);
            return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopDto.class, sortFunction, null);
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectShopDto.class, sortFunction, null);

    }


}
