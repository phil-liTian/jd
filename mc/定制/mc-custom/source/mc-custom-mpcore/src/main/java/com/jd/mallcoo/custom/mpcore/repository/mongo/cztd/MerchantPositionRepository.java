package com.jd.mallcoo.custom.mpcore.repository.mongo.cztd;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cztd.GetMerchantPositionRequest;
import com.jd.mallcoo.custom.mp.contract.response.cztd.GetMerchantPositionResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant.MerchantPositionConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * 商户落位配置Repository
 */
@Repository
public class MerchantPositionRepository extends BaseRepository<MerchantPositionConfig> {


    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<GetMerchantPositionResponse> qryMerchantPositionPage(GetMerchantPositionRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //类型  展示时间  标题名称
        if (StringUtils.isNotEmpty(req.getShopShortName())) {
            criteria.and("ShopShortName").regex(".*" + req.getShopShortName() + ".*");
        }
        if (req.getStatus() != null){
            if(req.getStatus() == 1){
                criteria.and("Status").is(req.getStatus());
            }else {
                criteria.and("Status").ne(1);
            }
        }

        if (req.getShopID() != null) {
            criteria.and("ShopID").is(req.getShopID());
        }
        if(req.getVersionType() != null){
            criteria.and("VersionType").is(req.getVersionType());
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetMerchantPositionResponse.class);
    }

}