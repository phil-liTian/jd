package com.jd.mallcoo.mp.common.client.lottery.dto.response;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2026/3/24 15:43
 * @Desc TODO
 */
@Data
public class BasicInfoLotteryResponse<T1,T2> {
    private T1 item1;

    private T2 item2;
}
