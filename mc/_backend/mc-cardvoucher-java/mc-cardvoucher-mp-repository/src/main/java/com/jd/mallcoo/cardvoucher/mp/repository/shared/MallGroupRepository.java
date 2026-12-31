package com.jd.mallcoo.cardvoucher.mp.repository.shared;

import com.jd.mallcoo.cardvoucher.repository.mongo.MallBaseRepository;
import com.jd.mallcoo.spmall.pojo.group.MallGroup;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * 集团仓储
 * 对应 C#: MallGroupRepositoryAsync
 */
@Repository
public class MallGroupRepository extends MallBaseRepository<MallGroup, Long> {

    /**
     * 获取对应集团基础信息
     *
     * @param id 集团ID
     * @return 集团信息
     */
    public MallGroup getByID(long id) {
        Criteria criteria = Criteria.where("_id").is(id);
        Query query = Query.query(criteria);
        query.fields().include("_id").include("Name");
        return get(query);
    }
}
