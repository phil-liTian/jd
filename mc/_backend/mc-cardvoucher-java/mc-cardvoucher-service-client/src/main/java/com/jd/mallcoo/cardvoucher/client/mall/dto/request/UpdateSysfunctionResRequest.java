package com.jd.mallcoo.cardvoucher.client.mall.dto.request;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 更新系统功能资源请求
 */
@Data
@Accessors(chain = true)
public class UpdateSysfunctionResRequest {
    private List<SysfunctionResModel> UpdateList;
}