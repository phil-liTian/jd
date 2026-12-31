var list = function () {
    var selectNode=""
    //初始化
    var init = function () {
        $("#upload_xls").change(function () {
            list.uploadExcelFile();
        })
        $('.form-select').select2();
        //切换组织层次
        $('input[type=radio][name=editOrgLevel]').change(function () {
            $("#editMallid").val("")
            $("#editMallid").data("selectmall",[])
        })
        loadTree()
    }
    //导出
    var exportList = function () {
        var postData = $("#formSearch").serializeObject()
        postData.superiorHid = selectNode
        postData.groupid= groupid
        var postStr = parseParam(postData);
        var rqData = `${postStr}&${Math.random()}`;
        var a = document.createElement("a");
        a.href = "/XCWY/ExportOrgData?" + rqData; //下载路径指向这个文件对象
        document.body.appendChild(a);
        a.click();    //指定页面自动下载文件
    }
    var parseParam = function (param, key) {
        var paramStr = "";
        if (param instanceof String || param instanceof Number || param instanceof Boolean) {
            paramStr += "&" + key + "=" + encodeURIComponent(param);
        } else {
            $.each(param, function (i) {
                var k = key == null ? i : key + (param instanceof Array ? "[" + i + "]" : "." + i);
                paramStr += '&' + parseParam(this, k);
            });
        }
        return paramStr.substr(1);
    };

    //确认导入
    var confirmImport = function () {
        $("#errorBody").hide()
        $("#tipsBody").show()
        $("#divconfirmImport").modal("show")
    }
    //导入文件
    var importList = function () {
        document.getElementById("upload_xls").click();
    }
    //按钮loading
    var btnLoading = function () {
        $('#btnimport').attr('disabled', 'disabled');
        $('#btnimport').button('loading');
    }
    var btnReset= function(id) {
        $('#btnimport').removeAttr('disabled');
        $('#btnimport').button('reset');
    }
    //上传导入文件
    var uploadExcelFile = function () {
        if ($('#upload_xls').prop('files')[0] === undefined) {
            App.showTips("请选择excel");
            return;
        }
        var data = new FormData();
        data.append('groupid', groupid);
        data.append('file', $('#upload_xls').prop('files')[0]);
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        btnLoading()
        $.ajax({
            type: 'POST',
            url: "/xcwy/ImportOrg",
            data: data,
            cache: false,
            processData: false,
            contentType: false,
            success: function (res) {
                if (res.success) {
                    App.showTips("导入完成");
                } else if (res.message) {
                    App.showTips(res.message);
                } else if (res.errData && res.errData.length > 0) {
                    var htmlStr = ``
                    res.errData.forEach(function (item) {
                        htmlStr += `<tr><td style="white-space: pre-wrap !important;
        word-break: break-all !important;">${item.LineNum}</td><td>${item.OrgID}</td><td style="white-space: pre-wrap !important;
        word-break: break-all !important;">${item.ErrMsg}</td></tr>`
                    });
                    $("#errorBody #table-erroeMsg tbody").empty().html(htmlStr)
                    $("#errorBody h4").html(`Excel数据共${res.sumCount}条，导入失败${res.failCount}条，导入成功${res.successCount}条`)
                    $("#errorBody").show()
                    $("#tipsBody").hide()
                    getList();
                    return
                } else {
                    App.showTips("未知的错误");
                }
                $("#errorBody").hide()
                $("#tipsBody").show()
                getList();
            },
            error: function (res) {
                App.showTips("导入出错");
            },
            complete: function () {
                $("#upload_xls").val("")
                btnReset()
                App.unblockUI(pageContent);
            }
        });
    }
    //获取列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#formSearch").serializeObject()
        postData.pageIndex = pageIndex || 1;
        postData.pageSize = 10;
        postData.groupid = groupid
        postData.jsFunc = "list.getList";
        postData.superiorHid= selectNode
        $.ajax({
            type: "POST",
            data: postData,
            url: "/XCWY/OrgListView",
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
                App.unblockUI(pageContent);
            }
        });
    }
    //编辑
    function edit(id) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: {id:id},
            url: "/XCWY/OrgEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    var data = res.data;
                    formatEdit(data);
                } else {
                    App.showTips("编辑失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("编辑失败");
            }
        });
        //$("#divEditOrg").modal("show")
    }
    ///初始化编辑框
    function formatEdit(data)
    {
        $("#editID").val(data.ID)
        $("#editOrgID").html(data.OrgID);
        $("#editOrgName").html(data.OrgName);
        //选中集团
        $(`input[name='editOrgLevel'][value=${data.OrgLevel || 1}]`).attr("checked", true).closest("span").addClass("checked")
        $(`input[name='editOrgLevel'][value=${data.OrgLevel || 1}]`).closest(".radio-inline").siblings(".radio-inline").find("span").removeClass("checked").children("input").removeAttr("checked"); 
        //选中是否同步
        $(`input[name='isSync'][value=0]`).attr("checked", true).closest("span").addClass("checked")
        $(`input[name='isSync'][value=1]`).closest(".radio-inline").find("span").removeClass("checked").children("input").removeAttr("checked"); 
        //绑定选择商场事件
        $("#editMallid").val(GetSelectMallNameStr(data.MallList || []));
        $("#editMallid").data("selectmall", data.MallList||[])
        $("#editMallid").unbind('click').click(function () {
            selectMall();
        });
        $("#divEditOrg").modal("show");
    }
    //提交编辑数据
    function doEdit()
    {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#formEdit").serializeObject();
        if (!postData.editMallid) {
            App.showTips("请选择所属组织");
            return
        }
        var data = {
            ID: postData.editID,
            OrgID: postData.editOrgID,
            OrgName: postData.editOrgName,
            OrgLevel: postData.editOrgLevel,
            IsSync: postData.isSync,
            MallList: $("#editMallid").data("selectmall")||[]
        }
        if (data.OrgLevel+"" == "2") {
            data.MallID = groupid
        } else if(data.OrgLevel+"" == "1" && data.MallList.length > 0)
        {
            data.MallID = data.MallList[0].ID
        }
        $.ajax({
            type: "POST",
            data: { postData: JSON.stringify(data)},
            url: "/XCWY/DoOrgEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("编辑成功", 2000, function () {
                        $("#divEditOrg").modal("hide");
                        getList();
                    });
                } else {
                    App.showTips("编辑失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("编辑失败");
            }
        });
    }

    function delmall(id) {
        if (confirm("确认删除所属商场吗?")) {
            var pageContent = $('#divList');
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { id: id },
                url: "/XCWY/DoDelMall",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips("删除成功", 1000, function () {
                            getList();
                        });
                    } else {
                        App.showTips("删除失败");
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("删除失败");
                }
            });
        }
    }
    //加载树
    function loadTree() {
        var $tree = $("#tree_category");
        $tree.jstree({
            "core": {
                "themes": {
                    "responsive": false,
                    "icons": false
                },
                "multiple": false,
                "check_callback": true,
                'data': function (node, callback) {
                    var pageContent = $(".main-content")
                    if (node.id === '#')
                    {
                        App.blockUI(pageContent, false);
                    }
                    $.ajax({
                        type: "POST",
                        data: { superiorHid: node.id === '#' ? '' : node.id, groupid: groupid },
                        url: "/XCWY/GetOrgTree",
                        success: function (res) {
                            //第一集的时候默认展开
                            if (node.id === '#') {
                                App.unblockUI(pageContent);
                            }
            
                            console.log(this)
                            callback.call(this, res.data);
                        },
                        error: function (res) {
                            if (node.id === '#') {
                                App.unblockUI(pageContent);
                            }
                            callback.call(this, []);
                        }
                    });
                }
            },
            "types": {
                "default": {
                    "icon": false
                },
                "file": {
                    "icon": "fa fa-file icon-state-warning icon-lg"
                }
            },
            "state": { "key": "demo2" },
            "plugins": ["dnd", "state", "types"],
        }).on("changed.jstree", function (e, data) {
            var node = data.node;
            if (node&&selectNode != node.id) {
                selectNode = node.id
                getList(1);
            }
        }).on('select_node.jstree', function (e, data) {/*选中之后触发*/
            console.log("select_node.jstree", data)
            var inst = data.instance;
            var node = data.node;
            if (!node.state.opened) {
                inst.open_node(node.id)
            }
        }).on("open_node.jstree", function (e, data) {//打开节点的方法
            console.log("open_node.jstree",data)
            var inst = data.instance;
            var node = data.node;
            //刷新子节点
            if (node.children.length > 0) {
                $(node.children).each(function (index, item) {
                    inst.refresh_node(item)
                })
            }
            if (!node.state.selected) {//如果没有选中
                inst.deselect_node(selectNode, false)
                inst.select_node(node.id);
            }
          
        }).on('deselect_node.jstree', function (e, data) {/*取消选中触发*/
            console.log(e, data)
        }).on("loaded.jstree", function (e, data) {
            console.log("loaded.jstree")
            data.instance.clear_state();/*此句用来清除之前选中的数据不可以去掉*/
            //默认选中第一个
            var inst = data.instance;
            var obj = inst.get_node(e.target.firstChild.firstChild.lastChild);
            inst.select_node(obj.id);
            inst.open_node(obj.id)
        }).on("load_node.jstree", function (event, data, callback) {	/*加载node时候触发*/
            console.log("load_node.jstree", data, callback)
            var inst = data.instance;
            var node = data.node;
            if (node.children.length <= 0) {
                inst.disable_node(node.id)
            }
        }).on("create_node.jstree", function (event, data) {
            console.log("create_node.jstree", data)
        });
    }
    //选择商场
    function selectMall() {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var select_Mall = $("#editMallid").data("selectmall")
        console.log(select_Mall,"select_Mall")
        var orgLevel = $("input[name='editOrgLevel']:checked ").val();
        $.ajax({
            type: "post",
            xhrFields: { withCredentials: true },
            data: {
                groupid: groupid,
                multiple: (orgLevel+"" == "2" ? true : false),
                selectMallIDList: GetSelectMallIDList(select_Mall)
            },
            url: "/Common/SelectMall",
            success: function (res) {
                $("#mall_Content").html(res);
                App.unblockUI(pageContent);
                //
                $('#divSelectMall').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    //获取MallIDList
    function GetSelectMallIDList(data) {
        if (data) {
            var list = data.map(function (item) { return item.ID; })
            console.log(list)
            return list
        }
        return []
    }
    function GetSelectMallNameStr(data) {
        if (data) {
            var list = data.map(function (item) { return item.Name; })
            return list.join(",")
        }
        return ""
    }
    //确认选择商场
    function doSelectMall() {
        var select_mall = GetModalSelectMallList();
        if (select_mall.length<=0) {
            App.showTips('请选择商场!');
            return
        }
        $("#editMallid").data("selectmall", select_mall || []);
        $("#editMallid").val(GetSelectMallNameStr(select_mall || []));
        $("#divSelectMall").modal("hide")
    }

    function searchEmployee() {
        $("#EmployeeKey").val("")
        $("#searchRel").empty();
        $("#divSearchEmployee").modal("show")
    }

    function doSearchEmployee() {
        $.ajax({
            type: "POST",
            data: { EmployeeKey: $("#EmployeeKey").val(), GroupID: $("#GroupID").val() },
            url: "/XCWY/SearchEmployeeView",
            success: function (res) {
                $("#searchRel").html(res)
            },
            error: function (res) {
                App.showTips("搜索失败");
            }
        });
    }

    return {
        init: init,
        exportList: exportList,
        confirmImport: confirmImport,
        importList: importList,
        getList: getList,
        uploadExcelFile: uploadExcelFile,
        edit: edit,
        doEdit: doEdit,
        selectMall: selectMall,
        doSelectMall: doSelectMall,
        delmall: delmall,
        searchEmployee: searchEmployee,
        doSearchEmployee: doSearchEmployee
    }
}();