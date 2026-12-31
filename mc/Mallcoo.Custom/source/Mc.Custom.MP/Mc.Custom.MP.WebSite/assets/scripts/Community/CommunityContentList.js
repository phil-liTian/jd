
var List = function () {
    var _sortName;
    var _sortType;
    //获取分页列表
    var getContentList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            contentName: $.trim($("#ContentName").val()),
            mobile: $.trim($("#Mobile").val()),
            circleName: $.trim($("#CircleName").val()),
            topicName: $.trim($("#TopicName").val()),
            sortType: _sortType,
            sortName: _sortName,
            jsFunc: "List.getContentList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,
            auditStatus: $("#AuditStatus").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Community/CommunityContentListView?mallID=" + Menu.mallID,
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    var ChangeStatus = function (that) {
        var status = $(that).attr("data-type") == 0 ? 1 : 0;
        var showtext = $(that).attr("data-type") == 0 ? "显示" : "隐藏"
        var id = $(that).data("id");
        if (confirm("确定" + showtext + "吗?")) {
            $.ajax({
                url: "/Community/UpdateContent",
                type: "POST",
                data:
                {
                    mallID: Menu.mallID,
                    id: id,
                    status: status
                },
                success: function (res) {
                    if (res.success) {
                        App.showTips(showtext + '成功', 1500, function () {
                            getContentList();
                        });
                    }
                    else {
                        App.showTips(res.message || (showtext + '失败'));
                    }
                },
                error: function () {
                    App.showTips(showtext + '失败，请重试！');
                }
            });
        }
    }

    var sort = function (name,type) {
        //偶数倒序，奇数正序
        _sortName = name;
        _sortType = type;
        getContentList();
    }

    $(document).on("click", "#linkBtn", function (event) {
        const input = $(this).prev("input");
        input.removeAttr("disabled");
        input.select();
        if (document.execCommand('copy')) {
            App.showTips('复制成功', 1500, function () {

            });
        }
        input.attr("disabled", "disabled");
    });

    //修改展示序列号
    var updateCountRow;
    var UpdateRankCount = function (target) {
        updateCountRow = target;
        $("#UpdateRankCount").val("");
        $("#UpdateRankCount").closest('.form-group').removeClass('has-error');
        $("#UpdateRankCount").closest('div').find("span").remove();
        $("#divUpdateRank").modal("show");
    }
    var isClick = false;
    //保存修改
    var DoUpdateRankCount = function () {
        var count = parseInt($("#UpdateRankCount").val());
        if (count < 0 || count == "" || isNaN(count)) {
            $("#UpdateRankCount").closest('.form-group').addClass('has-error');
            $("#UpdateRankCount").closest('div').append('<span for="UpdateRankCount" class="help-block">请输入一个最小为 1 的整数</span>');
            return;
        } 

        var zf = $("input[name='updaterank']:checked").val();
        if (zf == 'False') {
            count = "-" + count;
        }
        var allCount = parseInt($(updateCountRow).find("span").text());
        if (allCount + parseInt(count) < 0) {
            $("#UpdateRankCount").closest('.form-group').addClass('has-error');
            $("#UpdateRankCount").closest('div').append('<span for="UpdateRankCount" class="help-block">展示序号不能小于0</span>');
            return;
        }
        $("#UpdateRankCount").find("span")
        newpuCount = allCount + parseInt(count);
        var id = $(updateCountRow).parents("tr").data("id");
        $.ajax({
            url: "/Community/UpdateRankCount",
            type: "POST",
            async: false,
            data:
            {
                mallID: Menu.mallID,
                id: id,
                rank: newpuCount
            },
            success: function (res) {
                if (res.success)
                {
                    App.showTips('操作成功', 1500, function () {
                        getContentList();
                        updateCountRow = null;
                        $("#divUpdateRank").modal("hide");
                        //关闭之后卸载掉模态页面,否则每点击一次会新增一次模态页面，导致第二次关闭不了
                        //$("#divUpdateRank").remove();
                        //$('.modal-backdrop').remove();
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        });


    }

    var DoDeleteContent = function (id) {
        if (confirm("确定删除吗?")) {
            $.ajax({
                url: "/Community/DeleteContent",
                type: "POST",
                data:
                {
                    mallID: Menu.mallID,
                    id: id
                },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getContentList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }

    }
    //展示图片
    var showPhoto = function (srcList) {
        if (srcList) {
            var srcJsonObj = JSON.parse(srcList)
            if (srcJsonObj.length > 0) {
                var imgDom = "";
                debugger
                for (var i = 0; i < srcJsonObj.length; i++) {
                    imgDom += `<div class="swiper-slide"><img src="${srcJsonObj[i]}" width="50%" alt="default"></div>`
                }
                $("#swiper-Pictures .swiper-wrapper").empty().html(imgDom)
                var mySwiper = new Swiper('#swiper-Pictures', {
                    // 如果需要分页器
                    pagination: '.swiper-pagination',
                    // 如果需要前进后退按钮
                    nextButton: '.swiper-button-next',
                    prevButton: '.swiper-button-prev',
                    // 如果需要滚动条
                    scrollbar: '.swiper-scrollbar',
                });
                $("#divShowPhoto").modal("show")
            }

        }
        //$("#divShowPhoto img").attr("src", src)

    }
    //导出
    var contentExport = function () {
        var param = {
            contentName: $.trim($("#ContentName").val()),
            mobile: $.trim($("#Mobile").val()),
            circleName: $.trim($("#CircleName").val()),
            topicName: $.trim($("#TopicName").val()),
            sortType: _sortType,
            sortName: _sortName,
            mallID: Menu.mallID,
            auditStatus: $("#AuditStatus").val()
        };
        var ulrParam = getParam(param);
        var url = '/Community/CommunityContentExport?' + ulrParam
        location.href = url;
    }
    /**
 * 把json对象拆成url参数格式的方法
 * @data 需要处理的json对象
 */
    //审核
    var changeAuditStatus = function (id) {
        $("#auditId").val(id)
        $("#divChangeAuditStatus").modal("show");
    }
    //确认审核
    var doChangeAuditStatus = function () {
        var auditId = $("#auditId").val();
        var auditStatus = $("#auditStatus").val();
        var auditRemarks = $("#auditRemarks").val();
        if (!auditId) {
            App.showTips('参数异常！');
        }
        if (auditStatus != -1 && auditStatus != 1) {
            App.showTips('请选择审核状态！');
        }
        if (auditStatus == -1 && !auditRemarks) {
            App.showTips('请填写审核备注！');
        }
        $.ajax({
            url: "/Community/auditContent",
            type: "POST",
            async: false,
            data:
            {
                mallId: Menu.mallID,
                id: auditId,
                status: auditStatus,
                remarks: auditRemarks
            },
            success: function (res) {
                if (res.IsSuccess) {
                    App.showTips('操作成功', 1500, function () {
                        getContentList();
                        $("#divChangeAuditStatus").modal("hide");
                    });
                }
                else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        });
    }
    function getParam(data) {
        let url = '';
        for (var k in data) {
            let value = data[k] !== undefined ? data[k] : '';
            url += `&${k}=${encodeURIComponent(value)}`
        }
        return url ? url.substring(1) : ''
    }
    return {
        init: function () {
            getContentList();
        },
        changeStatus: ChangeStatus,
        getContentList: getContentList,
        updateRankCount: UpdateRankCount,
        doUpdateRankCount: DoUpdateRankCount,
        deleteContent: DoDeleteContent,
        sort: sort,
        showPhoto: showPhoto,
        contentExport: contentExport,
        doChangeAuditStatus: doChangeAuditStatus,
        changeAuditStatus: changeAuditStatus,
    };

}();