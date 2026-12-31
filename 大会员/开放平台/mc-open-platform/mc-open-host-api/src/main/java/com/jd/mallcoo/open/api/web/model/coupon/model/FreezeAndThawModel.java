package com.jd.mallcoo.open.api.web.model.coupon.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.FreezeAndThawOut;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 券冻结/解冻返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class FreezeAndThawModel {

    /**
     * 是否成功
     * 注：
     * 1. 若不用知道每张券的操作状态，则直接用此列判断操作结果即可
     * 2. 冻结/解冻操作成功，或已经处于正准备操作到的状态，都属于成功
     */
    private Boolean isSuccess;

    /**
     * 每张券的操作结果
     */
    private List<FreezeAndThawOut> freezeAndThawList = new ArrayList<>();
}
