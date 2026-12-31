package com.jd.mallcoo.custom.mpcore.repository.mongo.ifc;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.ifc.GetVenueListRequest;
import com.jd.mallcoo.custom.mp.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueManagement;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class IFCVenueManagementRepository extends BaseRepository<IFCVenueManagement> {

    public Pager<VenueModelResponse> qryVenueListPage(GetVenueListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, VenueModelResponse.class, "Rank");
    }

    public IFCVenueManagement getVenueDetailByID(IdRequest req) {
        IFCVenueManagement model = queryById(req.getId());
        return model;
    }


}
