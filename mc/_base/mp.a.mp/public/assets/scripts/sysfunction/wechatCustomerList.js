/**
 * 微信客服列表视图渲染
 * 从 WechatCustomerList.cshtml 转换而来
 */

/**
 * 场景字典 - 场景名称映射
 */
var sceneDict = {
    0: "全部",
    1: "项目小程序客服",
    2: "电商客服"
};

/**
 * 客服类型字典
 */
var kfTypeDict = {
    0: "全部",
    1: "项目客服",
    2: "商户客服"
};

/**
 * 客服属性字典
 */
var kfAttributeDict = {
    0: "全部",
    1: "猫酷企微客服",
    2: "项目企微客服",
    3: "第三方企微客服"
};

/**
 * 获取场景名称
 * @param {Array} scenes - 场景数组
 * @returns {String} - 返回场景名称拼接字符串
 */
function getWechatSceneName(scenes) {
    if (!scenes || !scenes.length) return '';
    
    var sceneName = '';
    for (var i = 0; i < scenes.length; i++) {
        var sceneValue = scenes[i];
        if (sceneDict[sceneValue]) {
            sceneName += ',' + sceneDict[sceneValue];
        }
    }
    
    if (sceneName.startsWith(',')) {
        sceneName = sceneName.substring(1);
    }
    
    return sceneName;
}

/**
 * 渲染微信客服列表视图
 * @param {Array} wechatList - 微信客服列表
 * @returns {String} - 返回渲染后的HTML字符串
 */
function renderWechatCustomerListView(wechatList) {
    var html = '<div class="tableinner">\n';
    html += '    <table class="table table-striped table-bordered table-hover fixed_table">\n';
    html += '        <thead>\n';
    html += '            <tr>\n';
    html += '                <th>客服ID</th>\n';
    html += '                <th>客服名称</th>\n';
    html += '                <th>应用场景</th>\n';
    html += '                <th>客服属性</th>\n';
    html += '                <th>客服类型</th>\n';
    html += '                <th>所属商户</th>\n';
    html += '                <th>备注</th>\n';
    html += '                <th>操作</th>\n';
    html += '            </tr>\n';
    html += '        </thead>\n';
    html += '\n';
    html += '        <tbody>\n';
    
    if (wechatList && wechatList.length > 0) {
        for (var i = 0; i < wechatList.length; i++) {
            var wechatEn = wechatList[i];
            var title = encodeURIComponent(wechatEn.name);
            var sceneName = getWechatSceneName(wechatEn.scene);
            var kfAttributeName = kfAttributeDict[wechatEn.kfAttribute] || '';
            var kfTypeName = kfTypeDict[wechatEn.kfType] || '';
            
            html += '                <tr>\n';
            html += '                    <td>' + wechatEn.id + '</td>\n';
            html += '                    <td>' + (wechatEn.name || '') + '</td>\n';
            html += '                    <td>' + sceneName + '</td>\n';
            html += '                    <td>' + kfAttributeName + '</td>\n';
            html += '                    <td>' + kfTypeName + '</td>\n';
            html += '                    <td>' + (wechatEn.shopName || '') + '</td>\n';
            html += '                    <td>' + (wechatEn.remark || '') + '</td>\n';
            html += '                    <td>\n';
            html += '                        <a href="javascript:void(0);" class="btn default btn-xs " onclick="choose(' + wechatEn.id + ', \'' + title + '\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\',\'\');"><i class="icon-edit"></i>选择</a>\n';
            html += '                    </td>\n';
            html += '                </tr>\n';
        }
    } else {
        html += '                <tr>\n';
        html += '                    <td colspan="8" style="text-align: center;">暂无数据</td>\n';
        html += '                </tr>\n';
    }
    
    html += '        </tbody>\n';
    html += '    </table>\n';
    html += '</div>\n';
    html += '<div id="pageContainer"></div>';
    
    return html;
}