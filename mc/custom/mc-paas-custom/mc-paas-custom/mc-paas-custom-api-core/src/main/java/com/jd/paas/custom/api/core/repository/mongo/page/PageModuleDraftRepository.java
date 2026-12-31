package com.jd.paas.custom.api.core.repository.mongo.page;

import com.jd.paas.custom.api.contract.response.page.ModuleResponse;
import com.jd.paas.custom.api.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.AdviceConvert;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModuleDraft;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class PageModuleDraftRepository extends GrandJoyBaseRepository<PageModuleDraft, Long> {
    public List<ModuleResponse> queryListByConfigId(long configId, Long mallid) {
        Query query = new Query(Criteria.where("ConfigId").is(configId)
                .and(DBConst.IS_DEL).is(false)
                .and("MallID").is(mallid));
        query.with(Sort.by(Sort.Direction.ASC, "Index"));
        List<PageModuleDraft> list = this.getList(query);
        return ModelConverterUtil.toVos(list, ModuleResponse.class, new AdviceConvert<PageModuleDraft,ModuleResponse>() {
            @Override
            public void adviceConvert(PageModuleDraft o1, ModuleResponse o2) {
                o2.setIsShow(o1.getIsShow());
            }
        });
    }
}
