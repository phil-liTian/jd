package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yubei.WYBestTradingListRequest;
import com.jd.mallcoo.custom.mp.contract.response.yubei.WYBestTradingResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYBestTrading;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class WYBestTradingRepository extends BaseRepository<WYBestTrading> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public WYBestTrading getBestTradingByID(long id) {
        /**
         * 根据id查询配置信息
         */
        WYBestTrading entity = WYBestTrading.CreateEntity(WYBestTrading.class);
        entity.setId(id);
        return queryById(entity);
    }



    public Pager<WYBestTradingResponse> qryBestTradingPage(WYBestTradingListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getAddress())) {
            criteria.and("Address").regex(".*" + req.getAddress() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, WYBestTradingResponse.class, "Rank");
    }

}
