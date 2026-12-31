package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.mp.contract.request.shjl.QryBaseConfigReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryBaseConfigRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLBaseConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class BaseConfigRepository extends BaseRepository<SHJLBaseConfig> {

    public List<QryBaseConfigRes> qryBaseConfig(QryBaseConfigReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        return query(criteria, QryBaseConfigRes.class);
    }
}
