package com.jd.mallcoo.custom.mpcore.repository.mongo.henglong;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.GetShopThemeTagListRequest;
import com.jd.mallcoo.custom.mp.contract.request.henglong.GetShopThemeTagRequest;
import com.jd.mallcoo.custom.mp.contract.response.henglong.GetShopThemeTagRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopThemeImageTag;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class ShopThemeImageTagRepository extends BaseRepository<HLShopThemeImageTag> {

    public Pager<GetShopThemeTagRes> qryShopThemeTagPage(GetShopThemeTagRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getStatus() != null){
            if(req.getStatus() == 1){
                criteria.and("Status").is(1);
            }else{
                criteria.and("Status").ne(1);
            }
        }
        if(req.getType() != null){
            criteria.and("Type").is(req.getType());
            if(req.getType() == 4) {
                if(req.getCategoryID() != null){
                    criteria.and("SubCommercialTypeID").is(req.getCategoryID()); // 二级业态
                }
                if(StringUtils.isNotEmpty(req.getCategoryThemeName())){
                    criteria.and("Name").regex(".*" + req.getCategoryThemeName() + ".*"); // 业态商户主题（三级业态）
                }
            }else{
                if(req.getType() == 3){
                    //图例
                    if (StringUtils.isNotEmpty(req.getName())) {
                        criteria.and("Name").regex(".*" + req.getName() + ".*");
                    }
                }
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetShopThemeTagRes.class, "Rank");
    }

    public HLShopThemeImageTag qryShopThemeTagByCategoryID(long mallId, long cId){
        Criteria criteria = Criteria.where("MallID").is(mallId).and("SubCommercialTypeID").is(cId).and("Status").is(1);
        return queryOne(criteria);
    }


    public List<GetShopThemeTagRes> qryShopThemeTagList(GetShopThemeTagListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getType() != null){
            if(req.getType() == 6) {
                criteria.and("Type").in(new ArrayList<>() {{
                    add(1);
                    add(2);
                    add(3);
                    add(5);
                }});
                criteria.and("Status").is(1);
            }else if(req.getType() == 7){
                criteria.and("Type").in(new ArrayList<>() {{
                    add(4);
                    add(5);
                }});
                criteria.and("Status").is(1);
            }else{
                criteria.and("Type").is(req.getType());
            }
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return query(criteria, GetShopThemeTagRes.class, null, sortFunction);
    }

}
