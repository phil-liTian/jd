package com.jd.mallcoo.custom.core.repository.mongo.ifc;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.response.ifc.VenueModelResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifc.IFCVenueManagement;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class IFCVenueManagementRepository extends BaseRepository<IFCVenueManagement> {

    public Pager<VenueModelResponse> qryVenueListPage(BasePageRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, VenueModelResponse.class, "Rank" , null);
    }

    public IFCVenueManagement getVenueDetailByID(IdRequest req) {
        IFCVenueManagement model = queryById(req.getId());
        return model;
    }


}
