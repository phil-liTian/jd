package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiEnumMapper;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.ApiParamMapper;
import com.jd.mallcoo.open.repository.open.ApiParamRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiEnum;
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

    @Autowired
    private ApiEnumService apiEnumService;

    /**
     * 根据配置关联id查询请求/返回入参
     * 一次性查询数据库后做组装
     */
    public Map<String, List<Param>> getApiParamSimList(Long refConfigId) {

        var map = new HashMap<String, List<Param>>(4);
        var apiParamList = apiParamRepository.findListByRefConfigId(refConfigId, null);

        if (CollectionUtils.isEmpty(apiParamList)) {
            return map;
        }

        // 查询枚举
        var apiEnumList = apiEnumService.getApiEnumByRefConfigID(refConfigId);

        var apiReqParamSimList = new ArrayList<Param>(apiParamList.size());
        var apiRespParamSimList = new ArrayList<Param>(apiParamList.size());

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
            var parentNode = ApiParamMapper.INSTANCE.toParam(apiParam);
            // 添加枚举
            if (!CollectionUtils.isEmpty(apiEnumList)) {
                List<ApiEnum> enumData = new ArrayList<>();
                for (ApiEnum apiEnum : apiEnumList) {
                    if (apiEnum.getRefParamID().equals(parentNode.getId())) {
                        enumData.add(apiEnum);
                    }
                }
                parentNode.setEnumData(ApiEnumMapper.INSTANCE.toEnumList(enumData));
            }
            getParamRecursive(parentNode, apiParamList, apiEnumList);
            apiReqParamSimList.add(parentNode);
        });

        if (!CollectionUtils.isEmpty(apiReqParamSimList)) {
            map.put("Req", apiReqParamSimList);
        }

        // 组装返回参数的children
        rootRespApiParamList.forEach(apiParam -> {
            var parentNode = ApiParamMapper.INSTANCE.toParam(apiParam);

            // 添加枚举
            if (!CollectionUtils.isEmpty(apiEnumList)) {
                List<ApiEnum> enumData = new ArrayList<>();
                for (ApiEnum apiEnum : apiEnumList) {
                    if (apiEnum.getRefParamID().equals(parentNode.getId())) {
                        enumData.add(apiEnum);
                    }
                }
                parentNode.setEnumData(ApiEnumMapper.INSTANCE.toEnumList(enumData));
            }

            getParamRecursive(parentNode, apiParamList, apiEnumList);
            apiRespParamSimList.add(parentNode);
        });

        if (!CollectionUtils.isEmpty(apiRespParamSimList)) {
            map.put("Resp", apiRespParamSimList);
        }

        return map;
    }

    /**
     * 递归组装children
     */
    private Param getParamRecursive(Param parentNode, List<ApiParam> apiParams, List<ApiEnum> apiEnumList) {

        var childrenList = new ArrayList<Param>();
        apiParams.forEach(apiParam -> {
            if (parentNode.getId().equals(apiParam.getParentID()) && parentNode.getType().equals(apiParam.getType())) {
                var param = ApiParamMapper.INSTANCE.toParam(apiParam);

                // 添加枚举
                if (!CollectionUtils.isEmpty(apiEnumList)) {
                    List<ApiEnum> enumData = new ArrayList<>();
                    for (ApiEnum apiEnum : apiEnumList) {
                        if (apiEnum.getRefParamID().equals(param.getId())) {
                            enumData.add(apiEnum);
                        }
                    }
                    param.setEnumData(ApiEnumMapper.INSTANCE.toEnumList(enumData));
                }

                childrenList.add(param);
                getParamRecursive(param, apiParams, apiEnumList);
            }
            parentNode.setChildren(childrenList);
        });

        return parentNode;
    }

}
