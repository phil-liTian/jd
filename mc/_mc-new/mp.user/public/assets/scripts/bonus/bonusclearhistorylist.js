var List = function () {

    var form = $('#formInfo');

    //积分历史列表
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var params = {
            mallId: $('#MallID').val(),
            batchID: $('#BatchID').val(),
            bonusStartTime: $('#BonusStartTime input').val(),
            bonusEndTime: $('#BonusEndTime input').val(),
            pageIndex: pageIndex,
            pageSize: 20
        };

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.Bonus.getClearHistoryList(params)
            .then(function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1 && res.Data) {
                    renderList(res.Data);
                } else {
                    $('#divList').html(NoDataTemplate.div());
                    App.showTips(res.Message || '查询失败');
                }
            })
            .catch(function (error) {
                App.unblockUI(pageContent);
                $('#divList').html(NoDataTemplate.div());
                App.showTips('操作失败，请重试!');
            });

        return false;
    }

    // 渲染列表
    function renderList(data) {
        if (!data || !data.Items || data.Items.length === 0) {
            $('#divList').html(NoDataTemplate.div());
            return;
        }

        // 处理数据
        var dataList = [];
        var mallID = $('#MallID').val();
        
        for (var i = 0; i < data.Items.length; i++) {
            var item = data.Items[i];
            var totalBonus = item.TotalBonus != null ? Number(item.TotalBonus).toFixed(2) : '0.00';
            
            dataList.push({
                BatchID: item.BatchID || '-',
                ClearTime: formatDateTime(item.ClearTime),
                TotalBonus: totalBonus,
                MallID: item.MallID || mallID
            });
        }

        // 获取模板并渲染
        var template = document.getElementById('b-template');
        if (!template) {
            console.error('Template not found: b-template');
            $('#divList').html('<div style="text-align: center;padding-top:5px;">模板加载失败</div>');
            return;
        }
        
        var templateStr = template.innerHTML;
        var html = nunjucks.renderString(templateStr, {
            dataList: dataList,
            mallID: mallID
        });

        // 分页
        if (data.Total > data.PageSize) {
            html += '<div class="dataTables_paginate paging_bootstrap">';
            html += '<div id="pager" class="pager"></div>';
            html += '</div>';
        }

        $('#divList').html(html);

        // 渲染分页组件
        if (data.Total > data.PageSize) {
            $('#pager').mcPager({
                pageIndex: data.PageIndex,
                pageSize: data.PageSize,
                total: data.Total,
                onPageChange: function(pageIndex) {
                    searchData(pageIndex);
                }
            });
        }
    }

    // 格式化日期时间
    function formatDateTime(dateTime) {
        if (!dateTime) return '-';
        var date = new Date(dateTime);
        var year = date.getFullYear();
        var month = ('0' + (date.getMonth() + 1)).slice(-2);
        var day = ('0' + date.getDate()).slice(-2);
        var hours = ('0' + date.getHours()).slice(-2);
        var minutes = ('0' + date.getMinutes()).slice(-2);
        var seconds = ('0' + date.getSeconds()).slice(-2);
        return year + '-' + month + '-' + day + ' ' + hours + ':' + minutes + ':' + seconds;
    }

    // 跳转到查看明细页面
    function goToDetail(mallID, batchID) {
        var groupID = window.groupID || '';
        var url = Menu.siteUrl + 'Bonus/UserHistoryList?mallID=' + mallID + '&batchID=' + batchID + '&groupID=' + groupID;
        window.location.href = url;
    }

    //Excel导出
    var listExport = function () {
        var params = {
            mallId: $('#MallID').val(),
            batchID: $('#BatchID').val(),
            bonusStartTime: $('#BonusStartTime input').val(),
            bonusEndTime: $('#BonusEndTime input').val()
        };
        
        MpService.Bonus.exportClearHistory(params)
            .catch(function(error) {
                App.showTips('导出失败，请重试!');
            });
    }

    var handleEdit = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $('#btnExport').click(function () {
            listExport();
        });
        
        $('#btnSearch').click(function () {
            searchData();
        });

        $('#btnRefresh').click(function () {
            $('#BatchID').val('');
            $('#BonusStartTime input').val('');
            $('#BonusEndTime input').val('');
            searchData();
        });
    }

    return {
        init: function () {
            // 从 URL 获取 groupID
            window.groupID = App.getQueryStringByName('groupID') || '';
            
            handleEdit();
            searchData();
            window.searchData = searchData;
            window.goToDetail = goToDetail;
        },
    };

}();