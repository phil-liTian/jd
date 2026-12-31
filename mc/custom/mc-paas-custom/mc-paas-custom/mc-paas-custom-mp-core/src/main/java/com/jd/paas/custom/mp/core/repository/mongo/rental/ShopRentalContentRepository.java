package com.jd.paas.custom.mp.core.repository.mongo.rental;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.mp.contract.request.rental.ShopRentalContentRequest;
import com.jd.paas.custom.mp.contract.response.rental.ShopRentalContentResponse;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalContent;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 13:55
 * @Desc TODO
 */
@Repository
public class ShopRentalContentRepository extends GrandJoyBaseRepository<ShopRentalContent, Long> {

    public Pager<ShopRentalContentResponse> qryShopRentalContentPage(ShopRentalContentRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallId());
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
        return getPageList(criteria,req, DBConst.ID, Sort.Direction.DESC, ShopRentalContentResponse.class,null);
    }
}
