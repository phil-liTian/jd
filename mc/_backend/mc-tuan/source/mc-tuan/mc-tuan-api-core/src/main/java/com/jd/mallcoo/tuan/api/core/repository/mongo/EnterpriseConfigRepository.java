package com.jd.mallcoo.tuan.api.core.repository.mongo;

import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.common.enums.GoodsJoinType;
import com.jd.mallcoo.tuan.common.enums.PeriodType;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class EnterpriseConfigRepository extends TuanBaseRepository<EnterpriseConfig, Long> {

    public EnterpriseConfig getConfig(long mallId, long configId, Integer type) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("Status").is(BizStatusEnum.NORMAL.getCode());

        if (configId > 0) {
            criteria = criteria.and(ID).is(configId);
        }

        if (type != GoodsJoinType.None.getCode()) {
            criteria = criteria.and("Type").is(type);
        }

        Query query = new Query(criteria);
        return get(query);
    }

    /**
     * 获取有效的全部团购企微配置
     *
     * @param mallId           商场编号
     * @param pageLocationType 页面位置类型
     * @return 企业配置
     */
    public EnterpriseConfig getAllTuanConfig(long mallId, Integer pageLocationType) {
        LocalDateTime now = LocalDateTime.now();
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("Status").is(BizStatusEnum.NORMAL.getCode())
                .and("Type").is(GoodsJoinType.AllJoined)
                .and("AllowShowPages").in(pageLocationType)
                .orOperator(
                        Criteria.where("ShowBeginTime").lte(now).and("ShowEndTime").gte(now),
                        Criteria.where("PeriodType").is(PeriodType.LongTerm)
                );
        Query query = new Query(criteria);
        return get(query);
    }
}
