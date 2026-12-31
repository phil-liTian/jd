package com.jd.mallcoo.custom.core.repository.mongo.wuyue;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYComponentConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYLoginUserSync;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class WYLoginUserSyncRepository extends BaseIDRepository<WYLoginUserSync> {

}
