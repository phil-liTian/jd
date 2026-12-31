package com.jd.mallcoo.mp.mp.core.business.Basic;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.pojo.entity.basic.BasicData;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.List;

/**
 * 基础数据字典业务
 * 对应C# BasicDataDict
 */
@Component
public class BasicDataDict {

    @Autowired
    private BasicDataRepo basicDataRepo;

    /**
     * 返回区域下所有子项数
     *
     * @param code 区域代码
     * @return 基础数据列表
     */
    public List<BasicData> getBasicDataList(String code) {
        return basicDataRepo.getBasicDataList(code);
    }

    /**
     * 返回基础数据列表
     *
     * @param code 区域代码
     * @return 基础数据列表
     */
    public List<BasicData> getBasicDictOptions(String code) {
        return basicDataRepo.getBasicDataList(code);
    }

    /**
     * 返回区域html
     *
     * @param code       区域代码
     * @param isHead     是否要表
     * @param defaultTxt 默认表头【不填为请选择
     * @param selectVal  选中的数
     * @return HTML选项字符
     */
    public String getBasicDictOptions(String code, boolean isHead, String defaultTxt, String selectVal) {
        StringBuilder result = new StringBuilder();
        if (isHead) {
            String content = defaultTxt != null ? defaultTxt : "请选择";
            result.append(String.format("<option value =\"%s\"\u003e%s\u003c/option\u003e", "", content));
        }
        // 获取列表
        List<BasicData> list = basicDataRepo.getBasicDataList(code);
        for (BasicData it : list) {
            String isSelected = (selectVal != null && !selectVal.isEmpty()) && it.getCode().equals(selectVal) ? "selected" : "";
            result.append(String.format("<option %s value =\"%s\" \u003e%s\u003c/option\u003e", isSelected, it.getCode(), it.getName()));
        }

        return result.toString();
    }
}