package com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.ShopRentalApplyRequest;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.ShopRentalContentRequest;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalApplyResponse;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalContentResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalContent;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ShopRentalContentRepository extends BaseRepository<ShopRentalContent> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<ShopRentalContentResponse> qryShopRentalContentPage(ShopRentalContentRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //类型  展示时间  标题名称
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }

        if (req.getConfigID() != null) {
            criteria.and("ConfigID").is(req.getConfigID());
        }

        Criteria endTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeStart())) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("EndTime").gte(DateTimeUtil.parse(req.getTimeStart()));
        }
        Criteria startTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getTimeEnd())) { //展示开始时间 小于【等于】 搜索结束时间
//            startTime = Criteria.where("StartTime").lte(DateTimeUtil.parse(req.getTimeEnd()));//注释掉
            startTime = Criteria.where("StartTime").lt(DateTimeUtil.parse(req.getTimeEnd()));
        }
        criteria.andOperator(endTime, startTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ShopRentalContentResponse.class);
    }

}
