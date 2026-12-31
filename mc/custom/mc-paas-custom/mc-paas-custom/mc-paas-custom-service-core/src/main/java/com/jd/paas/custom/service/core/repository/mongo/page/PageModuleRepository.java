package com.jd.paas.custom.service.core.repository.mongo.page;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.AdviceConvert;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.page.PageModule;
import com.jd.paas.custom.service.contract.response.ModuleResponse;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class PageModuleRepository extends GrandJoyBaseRepository<PageModule, Long> {
    public List<ModuleResponse> queryListByConfigId(long configId, Long mallid) {
        Query query = new Query(Criteria.where("ConfigId").is(configId)
                .and(DBConst.IS_DEL).is(false)
                .and("MallID").is(mallid));
        query.with(Sort.by(Sort.Direction.ASC, "Index"));
        List<PageModule> list = this.getList(query);
        return ModelConverterUtil.toVos(list, ModuleResponse.class, new AdviceConvert<PageModule,ModuleResponse>() {
            @Override
            public void adviceConvert(PageModule o1, ModuleResponse o2) {
                o2.setIsShow(o1.getIsShow());
            }
        });
    }
}
