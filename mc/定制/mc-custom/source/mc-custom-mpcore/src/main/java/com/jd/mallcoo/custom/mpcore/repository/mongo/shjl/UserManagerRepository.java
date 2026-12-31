package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.common.enums.SHJLEnum;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryUserMangerPageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryUserManagerRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLUserManager;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class UserManagerRepository extends BaseRepository<SHJLUserManager> {

    public Pager<QryUserManagerRes> qryUserManagerPage(QryUserMangerPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (StringUtils.isNotBlank(req.getUserName())) {
            criteria.and("UserName").regex(".*" + req.getUserName() + ".*");
        }
        if (StringUtils.isNotBlank(req.getStoreName())) {
            criteria.and("StoreName").regex(".*" + req.getStoreName() + ".*");
        }
        if (req.getRoleType() != null) {
            criteria.and("RoleType").is(req.getRoleType());
        }
        criteria.and("UserStatus").ne(SHJLEnum.SHJLUserStatusEnum.NOINFO.getType());
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryUserManagerRes.class);
    }
}
