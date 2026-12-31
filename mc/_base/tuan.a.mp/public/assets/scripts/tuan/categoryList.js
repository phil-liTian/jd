var List = function () {
    var getting = false;
    //获取分页列表
    var getCategoryList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            keyword: $("#keyword").val(),
            jsFunc: "List.getCategoryList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/tuan/Tuan/CategoryListView",
            success: function (res) {
                App.unblockUI(pageContent);
                getting = false;

                if (res != null && res != "") {
                    // 处理不同格式的响应数据
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.data) {
                        // JSON格式数据，使用渲染函数生成HTML
                        console.log('window.renderCategoryTable', window.renderCategoryTable);
                        
                        if (window.renderCategoryTable) {
                            window.renderCategoryTable(res.d);
                        } else {
                            // 如果渲染函数不可用，使用内联渲染
                            renderCategoryTableInline(res.d);
                        }
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    // 内联渲染函数（当外部渲染函数不可用时使用）
    var renderCategoryTableInline = function (data) {
        var html = [];
        
        html.push('<div class="tableinner fixed_table">');
        html.push('<table class="table table-striped table-bordered table-hover">');
        html.push('<thead>');
        html.push('<tr>');
        html.push('<th style="text-align: center" width="50px">ID</th>');
        html.push('<th style="text-align: center" width="400px">分类名称</th>');
        html.push('<th style="text-align: center">团购数量</th>');
        html.push('<th style="text-align: center">排序权重</th>');
        html.push('<th style="text-align: center" width="70px">状态</th>');
        html.push('<th style="text-align: center">操作</th>');
        html.push('</tr>');
        html.push('</thead>');
        html.push('<tbody>');

        if (data.data && data.data.length > 0) {
            for (var i = 0; i < data.data.length; i++) {
                var cg = data.data[i];
                console.log('cg', cg);
                
                var inListCss = getStatusCss(cg.InList ? 1 : -1);
                var statusCss = getStatusCss(cg.Status);
                
                html.push('<tr>');
                html.push('<td style="text-align: center">' + cg.ID + '</td>');
                html.push('<td style="text-align: center">' + cg.Name + '</td>');
                html.push('<td style="text-align: center">' + cg.TuanCount + '</td>');
                html.push('<td style="text-align: center">' + cg.Weight + '</td>');
                html.push('<td style="text-align: center">');
                
                // 权限检查
                if (window.checkPermission && window.checkPermission(['category_Edit'])) {
                    html.push('<div class="btn-group">');
                    html.push('<button type="button" class="btn btn-xs ' + statusCss + ' dropdown-toggle" data-toggle="dropdown" data-hover="dropdown" data-delay="1000" data-close-others="true">');
                    html.push(getStatusText(cg.Status));
                    html.push('<i class="icon-angle-down"></i>');
                    html.push('</button>');
                    html.push('<ul class="dropdown-menu pull-right" role="menu">');
                    html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',1)"><i class="icon-unlock"></i>' + getStatusText(1) + '</a></li>');
                    html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',0)"><i class="icon-lock"></i>' + getStatusText(0) + '</a></li>');
                    html.push('<li><a href="javascript:;" onclick="List.changeStatus(' + cg.ID + ',-1)"><i class="icon-remove"></i>' + getStatusText(-1) + '</a></li>');
                    html.push('</ul>');
                    html.push('</div>');
                } else {
                    html.push('<span class="label label-sm ' + statusCss + '">' + getStatusText(cg.Status) + '</span>');
                }
                
                html.push('</td>');
                html.push('<td style="text-align: center">');
                
                // 权限检查
                if (window.checkPermission && window.checkPermission(['category_Edit'])) {
                    html.push('<a data-href="/Tuan/CategoryEdit?id=' + cg.ID + '&mallID=' + $('#mallID').val() + '" class="btn default btn-xs purple"><i class="icon-edit"></i>编辑</a>');
                } else {
                    html.push('<span style="color: gray">无</span>');
                }
                
                html.push('</td>');
                html.push('</tr>');
            }
        } else {
            html.push('<tr>');
            html.push('<td colspan="6" style="text-align: center;">暂无数据</td>');
            html.push('</tr>');
        }
        
        html.push('</tbody>');
        html.push('</table>');
        html.push('</div>');
        
        // 分页信息
        if (data.totalCount > 0) {
            html.push('<div class="row"><div class="col-md-5 col-sm-12"><div class="dataTables_info" id="dataTables_info">共' + data.totalCount + '条数据，共' + Math.ceil(data.totalCount / data.pageSize) + '页</div></div>');
            html.push('<div class="col-md-7 col-sm-12"><div class="dataTables_paginate paging_bootstrap"><ul class="pagination" style="visibility: visible;">');
            
            // 分页逻辑
            var totalPages = Math.ceil(data.totalCount / data.pageSize);
            var currentPage = data.page;
            
            // 计算分页范围
            var iFirst = currentPage - 2;
            var iLast = currentPage + 2;
            if (iFirst < 1) { iFirst = 1; }
            if (currentPage < 3) { iLast = 5; }
            if (iLast > totalPages) { iLast = totalPages; }
            
            var isFirst = currentPage <= 1;
            var isLast = currentPage >= totalPages;
            
            // 首页和上一页
            html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(1)"') + ' title="转到首页">首页</a></li>');
            html.push('<li ' + (isFirst ? 'class="disabled"' : '') + '><a ' + (isFirst ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + (currentPage - 1) + ')"') + ' title="转到上一页">«</a></li>');
            
            // 页码显示
            for (var j = iFirst; j <= iLast; j++) {
                if (j === currentPage) {
                    html.push('<li class="active" title="第' + j + '页"><a href="####">' + j + '</a></li>');
                } else {
                    html.push('<li><a title="转到第' + j + '页" href="javascript:void(0);" onclick="List.getCategoryList(' + j + ')">' + j + '</a></li>');
                }
            }
            
            // 下一页和尾页
            html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + (currentPage + 1) + ')"') + ' title="转到下一页">»</a></li>');
            html.push('<li ' + (isLast ? 'class="disabled"' : '') + '><a ' + (isLast ? '' : 'href="javascript:void(0);" onclick="List.getCategoryList(' + totalPages + ')"') + ' title="转到尾页">尾页</a></li>');
            
            html.push('</ul></div></div></div>');
        }
        
        $('#divList').html(html.join(''));
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/tuan/Tuan/ValidateTuanOffers",
            success: function (res) {
                if (res != null && res != "") {
                    if (!res.m === 1) {
                        if (confirm("此分类下存在已展示团购，是否删除分类？（此操作会下架当前分类下所有团购）")) {
                            doChangeStatus(id, status);
                        }
                    }
                    else {
                        doChangeStatus(id, status);
                    }
                } 
            },
            error: function (res) {
                App.showTips('验证失败，请重试!');
            }
        });
    }

    var doChangeStatus = function (id, status)
    {
        var rqData = {
            id: id,
            status: status,
            mallID: Tools.GetParam("mallid")
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/tuan/Tuan/ChangeCategoryStatus",
            success: function (res) {
                getCategoryList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }
    //修改是否列表内显示
    var upInList = function (id, inList) {

        var rqData = {
            id: id,
            inList: inList
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/tuan/Tuan/UpdateInList",
            success: function (res) {
                getCategoryList();
            },
            error: function (res) {
                App.showTips('修改失败，请重试!');
            }
        });

        //$("#btnConfirm").unbind("click");
    }

    var handle = function () {

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getCategoryList();
            }
        });

        $("#btnSearch").click(function () {
            getCategoryList();
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getCategoryList();
            
        },
        changeStatus: changeStatus,
        upInList: upInList,
        getCategoryList: getCategoryList,
    };

}();