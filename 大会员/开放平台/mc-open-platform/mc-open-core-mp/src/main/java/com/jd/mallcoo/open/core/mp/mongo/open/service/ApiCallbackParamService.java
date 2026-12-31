package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.pojo.CallbackParam;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.CallbackMapper;
import com.jd.mallcoo.open.repository.open.ApiCallbackParamRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCallbackParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

/**
 * 回调参数管理
 *
 * @author zhangzhiheng19
 */
@Service
public class ApiCallbackParamService {

    @Autowired
    private ApiCallbackParamRepository callbackParamRepository;

    /**
     * 根据配置id查询回调参数列表
     *
     * @return
     */
    public List<CallbackParam> getCallbackParamList(Long refConfigId) {

        var apiCallbackParamList = callbackParamRepository.findListByRefConfigId(refConfigId);
        return buildParamList(apiCallbackParamList);
    }

    /**
     * 组装参数列表
     *
     * @param apiCallbackParamList
     * @return
     */
    private List<CallbackParam> buildParamList(List<ApiCallbackParam> apiCallbackParamList) {

        if (CollectionUtils.isEmpty(apiCallbackParamList)) {
            return Collections.emptyList();
        }

        // 找出请求参数的根节点，即parentId为空的
        var rootParamList = new ArrayList<ApiCallbackParam>(apiCallbackParamList.size());
        var result = new ArrayList<CallbackParam>();

        var iterator = apiCallbackParamList.iterator();
        while (iterator.hasNext()) {
            var apiParam = iterator.next();
            if (apiParam.getParentId() == null) {
                rootParamList.add(apiParam);
                iterator.remove();
            }
        }

        // 递归组装子参数children
        rootParamList.forEach(rootParam -> {
            var param = CallbackMapper.INSTANCE.toCallbackParam(rootParam);
            getParamRecursive(param, apiCallbackParamList);
            result.add(param);
        });

        return result;
    }

    /**
     * 递归组装子参数children
     */
    private CallbackParam getParamRecursive(CallbackParam parentNode, List<ApiCallbackParam> apiParams) {

        var childrenList = new ArrayList<CallbackParam>();

        apiParams.forEach(apiParam -> {
            if (parentNode.getId().equals(apiParam.getParentId())) {
                var param = CallbackMapper.INSTANCE.toCallbackParam(apiParam);
                childrenList.add(param);
                getParamRecursive(param, apiParams);
            }
            if (!CollectionUtils.isEmpty(childrenList)) {
                parentNode.setChildren(childrenList);
            }
        });

        return parentNode;
    }

    /**
     * 新增参数
     *
     * @param refConfigId
     * @param callbackParamList
     */
    public void addApiCallbackParams(Long refConfigId, List<CallbackParam> callbackParamList) {

        // 先删后加
        callbackParamRepository.deleteByRefConfigId(refConfigId);
        recursiveAddParams(callbackParamList, refConfigId, null);
    }

    /**
     * 新增通知参数
     *
     * @param refConfigId 关联配置表id
     * @param parentId    父级id
     */
    private void recursiveAddParams(List<CallbackParam> paramList, Long refConfigId, Long parentId) {

        paramList.forEach(param -> {

            var apiParam = CallbackMapper.INSTANCE.toApiCallbackParam(param);
            apiParam.setParentId(parentId);
            apiParam.setRefConfigId(refConfigId);

            var addedApiParam = callbackParamRepository.addApiCallbackParam(apiParam);

            if (!CollectionUtils.isEmpty(param.getChildren())) {
                recursiveAddParams(param.getChildren(), refConfigId, addedApiParam.getId());
            }
        });
    }

    /**
     * 取消热更新限制
     */
    public void cancelHotEditLimit(Long refConfigId) {

        callbackParamRepository.updateHotEditFlag(refConfigId);
    }

    /**
     * 删除回调参数
     */
    public void deleteByRefConfigId(Long refConfigId) {

        callbackParamRepository.deleteByRefConfigId(refConfigId);
    }
}
