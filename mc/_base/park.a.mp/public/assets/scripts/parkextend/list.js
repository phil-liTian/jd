var ParkList = function () {

    //获取分页列表
    var getParkList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            status: $("#status").val(),
            keyword: $("#keyword").val(),
            jsFunc: "ParkList.getParkList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        parkList: res.d.ParkList || [],
                        hasEditPermission: window.checkPermission(['MallParkEdit']),
                        StatusCss: {
                            '0' : 'label-warning',
                            '1' : 'label-success',
                            '-1' : 'label-danger',
                        },
                        StatusDict: {
                            '0' : '冻结',
                            '1' : '正常',
                            '-1' : '删除',
                        }
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data,
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.d.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "ParkList.getParkList({0})"
                    });
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            mallID: $("#mallID").val(),
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/ChangeParkStatus"),
            success: function (res) {
                if (res) {
                    getParkList();
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    var handle = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getParkList();
            }
        });

        $("#btnSearch").click(function () {
            getParkList();
        });

        $("#divList").on("click", "#selectAll", function () {
            $("input[name='IdsCheckbox']").each(function () {
                $(this).prop("checked", true);
            });
        });

        $(".batchedit").click(function () {
            var ids = [];
            $("input[name='IdsCheckbox']:checked").each(function () {
                ids.push($(this).val());
            });
            if (ids.length < 1) {
                alert('请先选择车场');

                return false;
            }
            var param = window.location.search;
            window.location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/ParkFeeEdit" + param + "&ids=" + ids.join(','));
        });

        $("#btnIndexConfirm").click(function () {
            // 设置二维码相关信息
            setIndex()
        });


        $("#UseEnvironmentType").change(function () {
            var EnvironmentId = $("#UseEnvironmentType").val()
            if (EnvironmentId == 2) {
                $("#MiniIdWrap").show();
            } else {
                $("#MiniIdWrap").hide();
            }
        });

        $("#parkIndexLogo").click(function () {
            var $this = $(this)
            $("#qrcode").html("");
            $("#qrcode").attr("title", "");
            // 获取容器元素  
            var qrcode = new QRCode(document.getElementById("qrcode"), {
                // 设置二维码的内容 
            //    text: $this.attr("data-preUrl"),
                // 设置二维码的宽度和高度  
                width: 350,
                height: 350,
                // 设置二维码的颜色（深色部分）  
                colorDark: "#000000",
                // 设置二维码的背景色（浅色部分）  
                colorLight: "#ffffff",
                // 设置二维码的容错级别（可选，默认为 QRCode.CorrectLevel.L）  
                correctLevel: QRCode.CorrectLevel.H
            });

           
            qrcode.clear(); // 清除代码
            qrcode.makeCode($this.attr("data-preUrl")); // 生成另外一个二维码

            //var title = $("#mallID").val() + "_" + $this.attr("download")
            var title = $("#mallID").val() + "_" + $this.attr("data-dTit")
            setTimeout(function () {
                // 将 canvas 转换为图片 URL  
                var imgData = $("#qrcode img").attr("src");

                // 创建一个 a 标签用于下载  
                var a = document.createElement("a");
                a.href = imgData;
                a.download = title; // 设置下载文件的名称  
                a.click(); // 触发下载
                a.remove(); // 清除标签
            }, 1000);
           
        })

        $("#parkIndexLogoPeace").click(function () {
            var $this = $(this)
            $("#qrcodePeace").html("");
            $("#qrcodePeace").attr("title", "");
            // 获取容器元素  
            var qrcodePeace = new QRCode(document.getElementById("qrcodePeace"), {
                // 设置二维码的内容 
             //   text: $this.attr("data-preUrl"),
                // 设置二维码的宽度和高度  
                width: 350,
                height: 350,
                // 设置二维码的颜色（深色部分）  
                colorDark: "#000000",
                // 设置二维码的背景色（浅色部分）  
                colorLight: "#ffffff",
                // 设置二维码的容错级别（可选，默认为 QRCode.CorrectLevel.L）  
                correctLevel: QRCode.CorrectLevel.H
            });

            qrcodePeace.clear(); // 清除代码
            qrcodePeace.makeCode($this.attr("data-preUrl")); // 生成另外一个二维码

            //var title = $("#mallID").val() + "_" + $this.attr("download")
            var title = $("#mallID").val() + "_" + $this.attr("data-dTit")
            setTimeout(function () {
                // 将 canvas 转换为图片 URL  
                var imgData = $("#qrcodePeace img").attr("src");

                // 创建一个 a 标签用于下载  
                var a = document.createElement("a");
                a.href = imgData;
                a.download = title; // 设置下载文件的名称  
                a.click(); // 触发下载
                a.remove(); // 清除标签
            }, 1000);

        })

        $("#parkIndexLogoPeaceV").click(function () {
            var $this = $(this)
            $("#qrcodePeaceV").html("");
            $("#qrcodePeaceV").attr("title", "");
            // 获取容器元素  
            var qrcodePeaceV = new QRCode(document.getElementById("qrcodePeaceV"), {
                // 设置二维码的内容 
               // text: $this.attr("data-preUrl"),
                // 设置二维码的宽度和高度  
                width: 350,
                height: 350,
                // 设置二维码的颜色（深色部分）  
                colorDark: "#000000",
                // 设置二维码的背景色（浅色部分）  
                colorLight: "#ffffff",
                // 设置二维码的容错级别（可选，默认为 QRCode.CorrectLevel.L）  
                correctLevel: QRCode.CorrectLevel.H
            });

            qrcodePeaceV.clear(); // 清除代码
            qrcodePeaceV.makeCode($this.attr("data-preUrl")); // 生成另外一个二维码
            //var title = $("#mallID").val() + "_" + $this.attr("download")
            var title = $("#mallID").val() + "_" + $this.attr("data-dTit")
            setTimeout(function () {
                // 将 canvas 转换为图片 URL  
                var imgData = $("#qrcodePeaceV img").attr("src");

                // 创建一个 a 标签用于下载  
                var a = document.createElement("a");
                a.href = imgData;
                a.download = title; // 设置下载文件的名称  
                a.click(); // 触发下载
                a.remove(); // 清除标签
            }, 1000);

        })

        //$("#parkIndexLogo, #parkIndexLogoPeace, #parkIndexLogoPeaceV").click(function () {
        //    var $this = $(this)
        //    // 获取容器元素  
        //    var qrcode = new QRCode(document.getElementById("qrcode"), {
        //        // 设置二维码的内容 
        //        text: $this.attr("data-preUrl"),
        //        // 设置二维码的宽度和高度  
        //        width: 350,
        //        height: 350,
        //        // 设置二维码的颜色（深色部分）  
        //        colorDark: "#000000",
        //        // 设置二维码的背景色（浅色部分）  
        //        colorLight: "#ffffff",
        //        // 设置二维码的容错级别（可选，默认为 QRCode.CorrectLevel.L）  
        //        correctLevel: QRCode.CorrectLevel.H
        //    });

        //    //var title = $("#mallID").val() + "_" + $this.attr("download")
        //    var title = $("#mallID").val() + "_" + $this.attr("data-dTit")
        //    setTimeout(function () {
        //        // 将 canvas 转换为图片 URL  
        //        var imgData = $("#qrcode img").attr("src");

        //        // 创建一个 a 标签用于下载  
        //        var a = document.createElement("a");
        //        a.href = imgData;
        //        a.download = title; // 设置下载文件的名称  
        //        a.click(); // 触发下载
        //        a.remove(); // 清除标签
        //    }, 1000);

        //})
    }

    //设置二维码相关信息
    var setIndex = function () {

        var EnvironmentId = $("#UseEnvironmentType").val()
        if (EnvironmentId == 2) {
            var MiniId = $("#MiniId").val()
            if (MiniId == "") {
                alert('请先选择小程序');

                return false;
            }
        } 
        var pageIndexDesc = $('#indexDesc');
        App.blockUI(pageIndexDesc, false);

        var rqData = {
            mallID: $("#mallID").val(),
            MiniId: $("#MiniId").val(),
            EnvironmentId: $("#UseEnvironmentType").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/ParkExtend/SetIndex"),
            success: function (res) {
                console.log(res)
                if (res && res.m === 1) {
                    var data = JSON.parse(res.d || {})
                    //"{"linkOld":"https://m-t.mallcoo.cn/a/code/94/parking/10296","linkPeace":"https://m-t.mallcoo.cn/a/code/94/parking/10296?mode=peace","linkPeaceV":"https://m-t.mallcoo.cn/a/code/94/park/peaceCode/index?mid=10296"}"
                    $("#linkOld").html(data["linkOld"]);
                    $("#parkIndexLogo").attr("data-preUrl", data["linkOld"]).attr("href", data["linkOld"]);
                    $("#linkOld_a").show();
                    $("#linkPeace").html(data["linkPeace"]);
                    $("#parkIndexLogoPeace").attr("data-preUrl", data["linkPeace"]).attr("href", data["linkPeace"]);
                    $("#linkPeace_a").show();
                    $("#linkPeaceV").html(data["linkPeaceV"]);
                    $("#parkIndexLogoPeaceV").attr("data-preUrl", data["linkPeaceV"]).attr("href", data["linkPeaceV"]);
                    $("#linkPeaceV_a").show();
                    $("#indexDescTop").show();
                    $("#indexDesc").show();
                    $("#qrcode").html("");
                    $("#qrcode").attr("title", "");
                    $("#qrcodePeace").html("");
                    $("#qrcodePeace").attr("title", "");
                    $("#qrcodePeaceV").html("");
                    $("#qrcodePeaceV").attr("title", "");
                } else {
                    App.showTips('操作失败，请重试!' + res.e);
                }
                // if (res.success) {
                //     var data = JSON.parse(res.data)
                //     console.log(data)
                //     //"{"linkOld":"https://m-t.mallcoo.cn/a/code/94/parking/10296","linkPeace":"https://m-t.mallcoo.cn/a/code/94/parking/10296?mode=peace","linkPeaceV":"https://m-t.mallcoo.cn/a/code/94/park/peaceCode/index?mid=10296"}"
                //     $("#linkOld").html(data["linkOld"]);
                //     $("#parkIndexLogo").attr("data-preUrl", data["linkOld"]).attr("href", data["linkOld"]);
                //     $("#linkOld_a").show();
                //     $("#linkPeace").html(data["linkPeace"]);
                //     $("#parkIndexLogoPeace").attr("data-preUrl", data["linkPeace"]).attr("href", data["linkPeace"]);
                //     $("#linkPeace_a").show();
                //     $("#linkPeaceV").html(data["linkPeaceV"]);
                //     $("#parkIndexLogoPeaceV").attr("data-preUrl", data["linkPeaceV"]).attr("href", data["linkPeaceV"]);
                //     $("#linkPeaceV_a").show();
                //     $("#indexDescTop").show();
                //     $("#indexDesc").show();
                //     $("#qrcode").html("");
                //     $("#qrcode").attr("title", "");
                //     $("#qrcodePeace").html("");
                //     $("#qrcodePeace").attr("title", "");
                //     $("#qrcodePeaceV").html("");
                //     $("#qrcodePeaceV").attr("title", "");
                // } else {
                //     App.showTips('操作失败，请重试!' + res.err);
                // }
                App.unblockUI(pageIndexDesc);
            },
            error: function (res) {
                App.showTips('操作失败，请重试!');
                App.unblockUI(pageIndexDesc);
            }
        });

    }

    var openIndexModel = function () {
        // 检测url
        $("[data-name='urlGroup']").each(function () {
            debugger
            var $this = $(this);
            if ($this.attr("data-preUrl") != "") {
                // 设置url
                var nowUrl = $this.attr("data-preUrl")
                $this.attr("href", nowUrl)
            }
        })
        $('#divIndex').modal('show');
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getParkList();
            window.changeStatus = changeStatus;
            fixedTableColumn();
        },
        getParkList: getParkList,
        openIndexModel: openIndexModel
        //,showModal: showModal
    };

}();