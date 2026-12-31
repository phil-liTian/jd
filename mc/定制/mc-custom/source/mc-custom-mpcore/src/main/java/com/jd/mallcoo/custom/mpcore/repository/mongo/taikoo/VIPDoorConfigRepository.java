package com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.DoorConfigListReq;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.GetVIPDoorConfigRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooLiVIPOpenDoorConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class VIPDoorConfigRepository extends BaseRepository<TaikooLiVIPOpenDoorConfig> {


    @Autowired
    protected MongoTemplate mongoTemplate;

    public Pager<GetVIPDoorConfigRes> qryDoorConfigPage(DoorConfigListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getDoorID())){
            criteria.and("DoorID").is(req.getDoorID());
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetVIPDoorConfigRes.class);
    }


}
