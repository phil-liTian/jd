package com.jd.mallcoo.mp.common.client.liteapp.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取小程序码请求
 * 对应 C#: GetWxMiniAppWxaCodePathRequest
 */
@Data
@Accessors(chain = true)
public class GetWxMiniAppWxaCodePathRequest {
    
    /** 商场ID */
    private Long mallID;

    //
    // 摘要:
    //     小程序码宽度
    private Double codeWidth;

    //
    // 摘要:
    //     是否自动配置线条颜色，如果颜色依然是黑色，则说明不建议配置主色调
    private Boolean autoColor;

    private String path;

    //
    // 摘要:
    //     线条RGB颜色，AutoColor为false时候才生效
    private RGB lineColor;

    //
    // 摘要:
    //     是否需要透明底色，为 true 时，生成透明底色的小程序码
    private Boolean isHyaline;

    private String miniAppId;


    @Data
    @Accessors(chain = true)
    public static class RGB {
        //
        // 摘要:
        //     R
        private String red;

        //
        // 摘要:
        //     G
        private String green;

        //
        // 摘要:
        //     B
        private String blue;
    }
}