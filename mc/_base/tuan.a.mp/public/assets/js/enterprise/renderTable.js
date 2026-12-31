function renderEnterpriseTable(response, mallID) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        // 如果是HTML字符串，直接返回
        $('#divList').html(response);
        return;
    }
    
    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response && response.success && response.d && response.d.data) {
        var template = $('#EnterpriseListTemplate').html();
        console.log('template', template);
        
        var strHtml = nunjucks.renderString(template, response.d);
        $('#tbEnterpriseList').html(strHtml);
        
        // 初始化分页控件
        $("#pageContainer").mcPager({
            pageIndex: response.d.page,
            pageSize: response.d.pageSize,
            className: "pagination",
            totalPageCount: response.d.totalCount,
            ajaxProviderFormat: "List.getList({0})"
        });
        return;
    }
    
    // 默认情况
    $('#divList').html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
}

// 将函数挂载到全局window对象上
window.renderEnterpriseTable = renderEnterpriseTable;