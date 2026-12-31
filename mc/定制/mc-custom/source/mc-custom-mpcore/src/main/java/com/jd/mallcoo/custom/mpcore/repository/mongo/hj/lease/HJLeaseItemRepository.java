package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.lease;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.hjlease.GetLeaseItemListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjlease.GetLeaseItemResponse;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.ShoppingCardResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseItem;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

@Repository
public class HJLeaseItemRepository extends BaseRepository<HJLeaseItem> {

    public Pager<GetLeaseItemResponse> qryLeaseItemListPage(GetLeaseItemListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getStatus() != null && req.getStatus() > 0) {
            if(req.getStatus() == 3){
                criteria.and("Status").ne(2);// 非下架==上架和未上架
            }else if(req.getStatus() == 4){
                criteria.and("Status").ne(1);// 非上架==下架和未上架
            }else{
                criteria.and("Status").is(req.getStatus());
            }
        }

        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetLeaseItemResponse.class, sortFunction, null);
    }




}
