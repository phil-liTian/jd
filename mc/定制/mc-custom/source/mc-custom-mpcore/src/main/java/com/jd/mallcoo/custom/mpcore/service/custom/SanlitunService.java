package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.MedalConfigListResponse;
import com.jd.mallcoo.custom.mp.contract.dto.sanlitun.SavemedalConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.sanlitun.MedalConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.sanlitun.MedalConfig;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
public class SanlitunService extends ServiceBase {

    private static final Logger log = LoggerFactory.getLogger(SanlitunService.class);
    @Autowired
    private MedalConfigRepository medalConfigRepository;

    public Pager<MedalConfigListResponse> medalConfigList(MedalConfigListRequest request) {
        var where = createMallIdCriteria(request);
        if(request.getMedalId()!=null&&request.getMedalId()>0){
            where.and("MedalId").is(request.getMedalId());
        }
        if(!StrUtil.isEmpty(request.getName_en())) {
            where.and("Name_en").regex(".*" + request.getName_en() + ".*");
        }
        return medalConfigRepository.getPage(request.getPageIndex(), request.getPageSize(), where, MedalConfigListResponse.class);
    }

    public Boolean savemedalConfig(SavemedalConfigRequest request) {
        MedalConfig entity = null;
        if (request.getId() > 0) {
            entity = medalConfigRepository.queryById(request.getId());
            if (entity != null) {
                entity = entity.CreateEntity();
            } else {
                throw new BizException(0, "未找到需要更新的数据");
            }
        }
        entity=ModelConverterUtil.toVo(request,MedalConfig.class);
        entity=entity.CreateEntity(true);
        defaualVal(entity, request);
        medalConfigRepository.saveEntity(entity);
        return true;
    }

    public Boolean delmedalConfig(IdRequest request) {
        var entity = medalConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到需要删除的数据");
        } else {

            entity=entity.CreateEntity();
            defaualVal(entity);
            log.info(JsonUtil.obj2String(entity));
            return medalConfigRepository.delById(entity);
        }

    }

    public MedalConfigListResponse medalConfigDetail(IdRequest request){
        var entity = medalConfigRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "未找到需要删除的数据");
        } else {
            MedalConfigListResponse result=new MedalConfigListResponse();
            BeanUtils.copyProperties(entity,result);
            return result;
        }


    }

    public List<Long> allMedalIds(BaseMallIDRequest request) {
        var list = medalConfigRepository.query(Criteria.where("MallID").is(request.getMallID()));
        return list.stream().map(MedalConfig::getMedalId).collect(Collectors.toList());
    }
}
