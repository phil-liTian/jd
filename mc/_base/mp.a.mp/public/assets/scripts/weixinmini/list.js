var List = function () {
    var _mallID = $("#MallID").val();

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#MallID").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "GET",
            data: postData,
            url: "/api/mp/WeixinMini/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 判断返回数据格式，支持JSON和HTML两种格式
                    if (typeof res === 'object' && res.m === 1 && res.d && res.d.List) {
                        // JSON格式数据，使用Nunjucks模板渲染
                        var template = $('#WeixinMiniListTemplate').html();
                        var strHtml = nunjucks.renderString(template, res.d);
                        
                        $('#divList').html(strHtml);

                        // 初始化分页控件
                        $("#pageContainer").mcPager({
                            pageIndex: res.d.pageIndex || 1,
                            pageSize: res.d.pageSize || 10,
                            className: "pagination",
                            totalPageCount: res.d.totalCount,
                            ajaxProviderFormat: "List.getList({0})"
                        });
                    } else if (typeof res === 'string') {
                        // HTML格式数据，直接显示（兼容旧格式）
                        $('#divList').html(res);
                    }
                } else {
                    $('#divList').html('<div class="tableinner fixed_table"><table class="table table-bordered table-hover"><tbody><tr><td style="text-align: center">暂无数据....</td></tr></tbody></table></div>');
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    function showMiniDiv(domain) {
        $("#spanType").text("微信");
        $("#spanType2").text("小程序");
        $("#spanDomain").text(domain);
        $("#btnAdd1").hide();
        $("#btnAdd2").hide();

        PreAddWx(function () {
            $("#btnAdd1").show();
            $('#divShow').modal('show');
        }, 1);
    }

    function PreAddWx(callback) {
        //$('#divShow').modal('hide');
        $.ajax({
            type: "GET",
            data: "mallID=" + $("#MallID").val(),
            url: "/api/mp/WeixinMini/GetPreauthUrl",
            success: function (res) {
                if (res) {
                    if (res.success) {
                        $("#btnAdd1").attr("href", res.url);
                        if (callback) {
                            callback();
                        }
                        //openUrl(res.url);
                        //var popup = window.open('_blank');
                        //popup.location = res.url;
                        //loopCheckPopup(popup);
                    } else {
                        App.showTips(res.err);
                    }
                } else {
                    App.showTips('获取预授权码失败!');
                }
            },
            error: function (res) {
            }
        });
    }

    function showServerDomainDiv(appID, requestdomain, wsrequestDomain, uploadDomain, downloadDomain) {
        $("#CurRequestDomain").text(requestdomain);
        $("#CurWsrequestDomain").text(wsrequestDomain);
        $("#CurUploadDomain").text(uploadDomain);
        $("#CurDownloadDomain").text(downloadDomain);

        $('#RequestDomain').val("");
        $('#WsrequestDomain').val("");
        $('#UploadDomain').val("");
        $('#DownloadDomain').val("");
        $('#divServerDomain').modal('show');

        $("#btnServerDomain").one("click", function () {
            doAddServerDomain(appID);
        });
    }

    function showWebviewDomainDiv(appID, domain) {
        if (domain != "" && domain!=null) {
            var reg = new RegExp(",", "g");
            domain = domain.replace(reg, ", ");
        }
        $('#CurWebviewDomain').text(domain);
        $('#WebviewDomain').val("");
        $('#divWebviewDomain').modal('show');

        $("#btnWebviewDomain").one("click", function () {
            doAddWebviewDomain(appID);
        });
    }

    var doAddServerDomain = function (appID) {
        var rqData = {
            mallID: _mallID,
            appID: appID,
            requestDomain: ($("#RequestDomain").val() || "").trim(),
            wsrequestDomain: ($("#WsrequestDomain").val() || "").trim(),
            uploadDomain: ($("#UploadDomain").val() || "").trim(),
            downloadDomain: ($("#DownloadDomain").val() || "").trim(),
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/WeixinMini/doAddServerDomain",
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, res.success ? 1500 : 3000, function () {
                    if (res.success) {
                        getList();
                    }
                });
            },
            error: function (res) {
                App.showTips('提交失败，请重试!');
            }
        });

        $("#btnServerDomain").unbind("click");
    }

    var doAddWebviewDomain = function (appID) {

        var rqData = {
            mallID: _mallID,
            appID: appID,
            domain: $("#WebviewDomain").val().trim()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/mp/WeixinMini/doAddWebviewDomain",
            success: function (res) {
                App.showTips(res.success ? "保存成功！" : res.err, res.success ? 1500 : 3000, function () {
                    if (res.success) {
                        getList();
                    }
                });
            },
            error: function (res) {
                App.showTips('提交失败，请重试!');
            }
        });

        $("#btnWebviewDomain").unbind("click");
    }

    var handleList = function () {

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnAdd1").live("click", function () {
            $('#divShow').modal('hide');
        });
    }

    return {
        init: function () {
            handleList();
            getList();
        },

        getList: getList,
        showMiniDiv: showMiniDiv,
        showServerDomainDiv: showServerDomainDiv,
        showWebviewDomainDiv: showWebviewDomainDiv,
    };

}();