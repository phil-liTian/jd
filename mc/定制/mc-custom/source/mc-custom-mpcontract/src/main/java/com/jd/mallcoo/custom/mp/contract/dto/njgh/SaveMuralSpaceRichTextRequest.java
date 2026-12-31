package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 南京光环来宾楼 - 保存壁画空间富文本内容请求
 *
 * @author liuxiaoqing45
 */
public class SaveMuralSpaceRichTextRequest extends BaseMallIDRequest {

    /**
     * 富文本内容（不可为空）
     */
    private String richTextContent;

    public String getRichTextContent() { return richTextContent; }
    public void setRichTextContent(String richTextContent) { this.richTextContent = richTextContent; }
}