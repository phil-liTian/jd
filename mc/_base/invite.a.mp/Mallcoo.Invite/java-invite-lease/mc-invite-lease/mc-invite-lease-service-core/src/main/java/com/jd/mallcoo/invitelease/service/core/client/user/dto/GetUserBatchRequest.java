package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GetUserBatchRequest {
    public List<GetUserBatchModel> GetList;

    public static  class  GetUserBatchModel{

        //
        // 摘要:
        //     参数类型 1：用户ID，2：手机号，3：会员卡号，4：会员ID，5：ApliUID，6：WXOpenID
        public int ParaType;

        //
        // 摘要:
        //     参数值
        public String ParaValue ;

        //
        // 摘要:
        //     参数唯一识别码
        public String RefID ;

        //
        // 摘要:
        //     商场ID
        public long MallID ;
    }
}
