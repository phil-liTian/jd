package com.jd.mallcoo.tuan.api.core.repository.mongo;

import com.jd.mallcoo.tuan.api.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.common.enums.BizStatusEnum;
import com.jd.mallcoo.tuan.pojo.mongo.GoodsInfo;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GoodsInfoRepository extends TuanBaseRepository<GoodsInfo, Long> {

    public List<GoodsInfo> getListByTuanId(long tuanId) {
        return super.getList(new Query(Criteria.where(BizStatus).is(BizStatusEnum.NORMAL.getCode())
                .and("TuanId").is(tuanId)));
    }

    /**
     * 查询商品列表
     * 2021年12月31日13:59:48 商品展示按照添加事件来
     */
    public List<GoodsInfo> getGoodsInfos(long tuanId) {
        Query query = new Query();
        query.addCriteria(Criteria.where("TuanId").is(tuanId));
        query.with(Sort.by(Sort.Direction.ASC, ID));
        return getList(query);
    }
}
