package com.jd.paas.custom.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.api.contract.request.longPicture.GetLongPictureRequest;
import com.jd.paas.custom.api.contract.response.longpicture.LongPictureDto;
import com.jd.paas.custom.api.core.repository.mongo.LongPictureRepository;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-03-27
 */
@Service
public class LongPictureService {

    @Autowired
    private LongPictureRepository longPictureRepository;

    /**
     * 获取瀑布流
     * @param request
     * @return
     */
    public BizResult<List<LongPictureDto>> GetLongPictureList(GetLongPictureRequest request)
    {
        Query query=new Query(Criteria.where("MallID").is(request.getMallId()).and("IsDel").is(false));
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConst.ID));
        var list=longPictureRepository.query(query);
        var result= ModelConverterUtil.toVos(list,LongPictureDto.class);
        return new BizResult<>(result);
    }
}
