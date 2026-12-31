package com.jd.mallcoo.open.api.web.service.shopping;

import com.jd.mallcoo.open.api.web.client.shopping.ShoppingApiClient;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetChildrenCategoryRequest;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetParentCategoryRequest;
import com.jd.mallcoo.open.api.web.client.shopping.response.CategoryDTO;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shopping.ChildrenCategoryModel;
import com.jd.mallcoo.open.api.web.model.shopping.ParentCategoryModel;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 电商分类服务
 * Shopping Category Service
 */
@Slf4j
@Service
public class ShoppingCategoryService {

    @Autowired
    private ShoppingApiClient shoppingApiClient;

    /**
     * 获取第一级分类
     * 一年访问量: 3次
     *
     * @param mallId 商场ID
     * @return 父级分类列表
     */
    public APIResponse<List<ParentCategoryModel>> getParentCategoryList(Long mallId) {
        try {
            log.info("获取第一级分类开始 - MallID: {}", mallId);

            GetParentCategoryRequest request = new GetParentCategoryRequest();
            request.setMallId(mallId);

            List<CategoryDTO> response = shoppingApiClient.getParentCategoryList(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "服务调用失败");
            }

            List<ParentCategoryModel> result = new ArrayList<>();
            result = response.stream().map(x -> {
                ParentCategoryModel model = new ParentCategoryModel();
                model.setId(x.getId());
                model.setName(x.getName());
                model.setPicture(x.getPicture());
                model.setIsSupportJumpOtherUrl(x.getIsSupportJumpOtherUrl());
                model.setSysfunctionResUrl(x.getSysfunctionResUrl());
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取第一级分类异常 - MallID: " + mallId, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取第二级分类
     * 一年访问量: 1次
     *
     * @param mallId 商场ID
     * @param parentId 父级分类ID
     * @return 子级分类列表
     */
    public APIResponse<List<ChildrenCategoryModel>> getChildrenCategoryList(Long mallId, Long parentId) {
        try {
            log.info("获取第二级分类开始 - MallID: {}, ParentID: {}", mallId, parentId);

            GetChildrenCategoryRequest request = new GetChildrenCategoryRequest();
            request.setMallId(mallId);
            request.setParentId(parentId);

            List<CategoryDTO> response = shoppingApiClient.getChildrenCategoryList(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "服务调用失败");
            }

            List<ChildrenCategoryModel> result = new ArrayList<>();
            result = response.stream().map(x -> {
                ChildrenCategoryModel model = new ChildrenCategoryModel();
                model.setId(x.getId());
                model.setName(x.getName());
                model.setPicture(x.getPicture());
                model.setParentID(x.getParentID());
                model.setIsChosen(x.getIsChosen());
                model.setIsSupportJumpOtherUrl(x.getIsSupportJumpOtherUrl());
                model.setSysfunctionResUrl(x.getSysfunctionResUrl());
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取第二级分类异常 - MallID: {}, ParentID: {}", mallId, parentId, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }
}