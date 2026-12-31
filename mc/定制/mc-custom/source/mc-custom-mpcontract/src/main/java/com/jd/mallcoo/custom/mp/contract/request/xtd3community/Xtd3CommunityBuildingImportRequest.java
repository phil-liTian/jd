package com.jd.mallcoo.custom.mp.contract.request.xtd3community;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 新天地V3 MP 社区认证楼宇 导入请求
 * 前端解析 Excel 后传入楼宇名称列表，后端计算拼音首字母并覆盖写入
 */
public class Xtd3CommunityBuildingImportRequest extends BaseMallIDRequest {

    /** 楼宇名称列表 */
    private List<String> names;

    public List<String> getNames() { return names; }
    public void setNames(List<String> names) { this.names = names; }
}
