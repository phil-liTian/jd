package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.MallConfig;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

import static org.springframework.data.mongodb.core.query.Criteria.where;

/**
 * 商场配置表-异步仓储
 * 对应 C#: MallConfigRepositoryReaderAsync / MallConfigRepository
 */
@Repository
public class MallConfigRepository extends MallBaseRepository<MallConfig, Long> {
    public MallConfig getByMallID(long mallID) {
        Query query = Query.query(where("MallID").is(mallID));
        return get(query);
    }

    public List<MallConfig> getListByMallIDs(List<Long> mallIDs) {
        Query query = Query.query(where("MallID").in(mallIDs));
        return getList(query);
    }
}
