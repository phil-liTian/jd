package com.jd.mallcoo.custom.mpcore.repository.mongo.common;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.comm.ConfigResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.common.ConfigTable;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ConfigTableRepository extends BaseRepository<ConfigTable> {

    /**
     * 根据MallID和Key查询配置信息
     * @param mallId 商场ID
     * @param key 配置Key
     * @return 配置信息
     */
    public ConfigTable queryByMallIdAndKey(Long mallId, String key) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("Key").is(key);
        return queryOne(criteria);
    }

    public Pager<ConfigResponse> qryListPage(BasePageRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        return getPage(request.getPageIndex(), request.getPageSize(), criteria, ConfigResponse.class);
    }
}