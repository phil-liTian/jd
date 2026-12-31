package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.GiftCouponInfoListRequest;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveServiceConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveServiceItemInfoRequest;
import com.jd.mallcoo.custom.mp.contract.response.dlsdgc.GiftCouponInfoResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ReceiveServiceItemResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveItemInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ServiceReceiveItemInfoRepository extends BaseRepository<HJServiceReceiveItemInfo> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public HJServiceReceiveItemInfo getReceiveItemInfoByID(long id) {
        /**
         * 根据id查询信息
         */
        HJServiceReceiveItemInfo entity = HJServiceReceiveItemInfo.CreateEntity(HJServiceReceiveItemInfo.class);
        entity.setId(id);
        return queryById(entity);
    }

    public Pager<ReceiveServiceItemResponse> qryReceiveItemInfoListPage(GetReceiveServiceItemInfoRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getType() != null && req.getType() > 0) {
//            criteria.and("ActivityID").is(Long.parseLong(req.getId()));
            criteria.and("Type").is(req.getType());
        }
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Name").regex(".*" + req.getTitle() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ReceiveServiceItemResponse.class);
    }

}
