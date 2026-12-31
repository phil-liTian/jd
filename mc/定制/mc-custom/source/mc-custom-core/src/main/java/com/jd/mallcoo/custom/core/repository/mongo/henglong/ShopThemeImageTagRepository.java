package com.jd.mallcoo.custom.core.repository.mongo.henglong;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLShopThemeImageTag;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class ShopThemeImageTagRepository extends BaseRepository<HLShopThemeImageTag> {

    public List<HLShopThemeImageTag> getSearchConfig(long mallId){
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1);
        criteria.and("Type").in(new ArrayList<>() {{
            add(1);
            add(2);
            add(3);
            add(4);
            add(5);
        }});

        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        return mongoTemplate.find(query,HLShopThemeImageTag.class);

    }

    public List<HLShopThemeImageTag> qryLegendImageTag(long mallId){
        var criteria= Criteria.where(DBConsts.MAll_ID).is(mallId).and("IsDel").ne(true).and("Status").is(1);
        criteria.and("Type").in(new ArrayList<>() {{
            add(2);
            add(3);
        }});

        return mongoTemplate.find(new Query(criteria),HLShopThemeImageTag.class);

    }


}
