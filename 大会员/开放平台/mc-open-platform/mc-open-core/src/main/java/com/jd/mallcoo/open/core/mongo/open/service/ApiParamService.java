package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.core.mongo.open.mapper.ApiParamMapper;
import com.jd.mallcoo.open.repository.open.ApiParamRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class ApiParamService {

    @Autowired
    private ApiParamRepository apiParamRepository;

    /**
     * 根据配置关联id查询请求/返回入参
     * 一次性查询数据库后做组装
     */
    public Map<String, List<ApiParamSim>> getApiParamSimList(Long refConfigId) {

        var map = new HashMap<String, List<ApiParamSim>>(4);
        var apiParamList = apiParamRepository.findListByRefConfigIdAndType(refConfigId, null);

        if(CollectionUtils.isEmpty(apiParamList)){
            return map;
        }

        var apiReqParamSimList = new ArrayList<ApiParamSim>(apiParamList.size());
        var apiRespParamSimList = new ArrayList<ApiParamSim>(apiParamList.size());

        // 找出请求参数的根节点，即parentId为空的，且type等于1的
        var rootReqApiParamList = new ArrayList<ApiParam>(apiParamList.size());
        // 找出返回参数的根节点，即parentId为空的，且type等于2的
        var rootRespApiParamList = new ArrayList<ApiParam>(apiParamList.size());

        var iterator = apiParamList.iterator();
        while (iterator.hasNext()) {
            var apiParam = iterator.next();
            if (apiParam.getParentID() == null && apiParam.getType() == 1) {
                rootReqApiParamList.add(apiParam);
                iterator.remove();
            } else if (apiParam.getParentID() == null && apiParam.getType() == 2) {
                rootRespApiParamList.add(apiParam);
                iterator.remove();
            }
        }

        // 组装请求参数的children
        rootReqApiParamList.forEach(apiParam -> {
            var parentParam = ApiParamMapper.INSTANCE.toApiParamSim(apiParam);
            getParamRecursive(parentParam, apiParamList);
            apiReqParamSimList.add(parentParam);
        });

        if (!CollectionUtils.isEmpty(apiReqParamSimList)) {
            map.put("Req", apiReqParamSimList);
        }

        // 组装返回参数的children
        rootRespApiParamList.forEach(apiParam -> {
            var parentParam = ApiParamMapper.INSTANCE.toApiParamSim(apiParam);
            getParamRecursive(parentParam, apiParamList);
            apiRespParamSimList.add(parentParam);
        });

        if (!CollectionUtils.isEmpty(apiRespParamSimList)) {
            map.put("Resp", apiRespParamSimList);
        }

        return map;
    }

    /**
     * 递归组装children
     */
    private ApiParamSim getParamRecursive(ApiParamSim parentParam, List<ApiParam> apiParams) {

        var childrenList = new ArrayList<ApiParamSim>();
        apiParams.forEach(apiParam -> {
            if (parentParam.getId().equals(apiParam.getParentID()) && parentParam.getType().equals(apiParam.getType())) {
                var apiParamSim = ApiParamMapper.INSTANCE.toApiParamSim(apiParam);
                childrenList.add(apiParamSim);
                getParamRecursive(apiParamSim, apiParams);
            }
            parentParam.setChildren(childrenList);
        });

        return parentParam;
    }

}
