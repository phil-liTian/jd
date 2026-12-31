var list = function () {
    var selectNode = ""
    var selectRoleObj = ""
    var isBatchEdit = false;
    var currentPageIndex = 0;
    var batchID = [];
    //初始化
    var init = function () {
        loadTree()
        //getPositionList()
       // getEmployeeList()
        //选择全部
        $("#selectAll").live("click", function () {
            var checked = !!$("#selectAll").attr("checked");
            $("#divPositionList #selectItem").each(function (i, item) {
                if (checked) {
                    $(item).attr("checked", "checked");
                } else {
                    $(item).removeAttr("checked");
                }
            });
        });
        //选择单个
        $("#selectItem").live("click", function () {
            var checkLength = 0;
            $("#divPositionList #selectItem").each(function () {
                var checked = !!$(this).attr("checked");
                if (checked) {
                    checkLength++;
                }
            })
            if (checkLength >= 10) {
                $("#selectAll").attr("checked", "checked")
            } else {
                $("#selectAll").removeAttr("checked");
            }
        })
    }
    //加载树
    var loadTree = function() {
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
                    //var pageContent = $(".main-content")
                    //if (node.id === '#') {
                    //   // App.blockUI(pageContent, false);
                    //}
                    $.ajax({
                        type: "POST",
                        data: { superiorHid: node.id === '#' ? '' : node.id, groupid: groupid },
                        url: "/XCWY/GetOrgTree",
                        success: function (res) {
                            //第一集的时候默认展开
                            //if (node.id === '#') {
                            //    App.unblockUI(pageContent);
                            //}

                            console.log(this)
                            callback.call(this, res.data);
                        },
                        error: function (res) {
                            //if (node.id === '#') {
                            //    App.unblockUI(pageContent);
                            //}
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
            if (node && selectNode != node.id) {
                selectNode = node.id
                $("#divEmployeeList").html("")
                //重置
                resetBatch()
                getPositionList(1);
            }
        }).on('select_node.jstree', function (e, data) {/*选中之后触发*/
            console.log("select_node.jstree", data)
            var inst = data.instance;
            var node = data.node;
            if (!node.state.opened) {
                inst.open_node(node.id)
            }
        }).on("open_node.jstree", function (e, data) {//打开节点的方法
            console.log("open_node.jstree", data)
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
            //var inst = data.instance;
            //var node = data.node;
            ////if (node.children.length <= 0) {
            ////    inst.disable_node(node.id)
            ////}
        }).on("create_node.jstree", function (event, data) {
            console.log("create_node.jstree", data)
        });
    }
    //获取岗位列表
    var getPositionList = function (pageIndex) {
        var pageContent = $("#divPositionList");
        App.blockUI(pageContent, false);
        if (currentPageIndex != pageIndex) {
            resetBatch()
        }
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc:"list.getPositionList",
            OrgID: selectNode,
            isBatchEdit: isBatchEdit,
            groupid: groupid
        }
        currentPageIndex = pageIndex
        $.ajax({
            type: "POST",
            data: postData,
            url: "/XCWY/PositionListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divPositionList').html(res);
                } else {
                    $('#divPositionList').html("暂无数据");
                }
               // fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
   //获取人员列表
    var getEmployeeList = function (pageIndex) {
        var pageContent = $("#divEmployeeList");
        App.blockUI(pageContent, false);
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "list.getEmployeeList",
            PositionID: positionID,
            orgid: selectNode,
            groupid:groupid
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/XCWY/EmployeeListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divEmployeeList').html(res);
                } else {
                    $('#divEmployeeList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    //选择岗位
    var selectPosition = function (obj) {
        if ($(obj).hasClass("action")) {
            return;
        }
        positionID = $(obj).data("positionid");
        $(obj).addClass("action").siblings().removeClass("action")
        getEmployeeList(1)
    }
    //编辑岗位
    var editPosition = function (obj)
    {
        var parentObj = $(obj).closest("tr")
        $(parentObj).find('.editBtn').hide();
        $(parentObj).find('.roleText').hide();
        $(parentObj).find('.saveBtn').show();
        $(parentObj).find(".roleSelect").show();
        event.stopPropagation(); 
    }
    //选择角色
    var selectRoles = function (obj)
    {
        selectRoleObj = $(obj).closest("tr");
        var pageContent = $("#divPositionList");
        App.blockUI(pageContent, false);
        select_RoleIDList = $(selectRoleObj).find(".roleSelect").data("roles") || []
        $.ajax({
            type: "post",
            xhrFields: { withCredentials: true },
            data: {
                groupid: groupid,
                orgid: selectNode
            },
            url: "/XCWY/SelectRoles",
            success: function (res) {
                App.unblockUI(pageContent);
                if (typeof res == "object")
                {
                    App.showTips(res.message);
                    return 
                }
                $("#Roles_Content").html(res);
                $('#divSelectRoles').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
        event.stopPropagation(); 
        return false
    }
    //确认选择角色
    var doSelectRole = function ()
    {
        if (isBatchEdit) {
            batchSaveRole();
            return
        }
        var role = $(selectRoleObj).data("roles")
        var select_role = GetModalSelectRoleList();
        if ((!role || role.length <= 0) && select_role.length <= 0) {
            App.showTips('请选择角色!');
            return
        }
        $(selectRoleObj).find(".roleSelect").data("roles", select_role)
        $(selectRoleObj).find(".roleSelect input").val(select_role.map(item => item.Name).join("-"))
        selectRoleObj=""
        $('#divSelectRoles').modal('hide');
    }
    //保存角色
    var savePosition = function (obj) {
        var pageContent = $("#divPositionList");
        App.blockUI(pageContent, false);
        var parentObj = $(obj).closest("tr")
        var positionID = $(parentObj).data("positionid")
        var select_role = $(parentObj).find(".roleSelect").data("roles") || []
        $.ajax({
            type: "POST",
            data: {
                groupid: groupid,
                positionID: positionID,
                McRoleIdList: select_role,
                orgid: selectNode
            },
            url: "/XCWY/AddRoles",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("编辑成功", 2000, function () {
                        $(parentObj).data("roles", select_role)
                        $(parentObj).find('.roleText').attr("data-original-title", select_role.map(item => item.Name).join("-"))
                        $(parentObj).find('.roleText').html(select_role.map(item => item.Name).join("-"))
                        resetEdit(parentObj)
                    });
                } else {
                    App.showTips(res.message||"编辑失败");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("编辑失败");
            }
        });
        event.stopPropagation(); 
    }
    var resetEdit = function (obj) {
        $(obj).find('.editBtn').show();
        $(obj).find('.roleText').show();
        $(obj).find('.saveBtn').hide();
        $(obj).find(".roleSelect").hide();
    }
    //展示商场
    var showMall = function (obj) {
        var pageContent = $('#divPositionList');
        App.blockUI(pageContent, false);
        var select_Mall = $(obj).data("malllist")
        var orgLevel = $(obj).data("level");
        if (!select_Mall || !orgLevel) {
            return 
        }
        var selectMallObj = JSON.parse(select_Mall);
        $.ajax({
            type: "post",
            xhrFields: { withCredentials: true },
            data: {
                groupid: groupid,
                multiple: (orgLevel == 2 ? true : false),
                selectMallIDList: GetSelectMallIDList(selectMallObj),
                isselect: false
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
    var GetSelectMallIDList = function (data) {
        if (data) {
            var list = data.map(function (item) { return item.ID; })
            console.log(list)
            return list
        }
        return []
    }
    //批量添加的操作
    var batchAddRoles = function () {
        isBatchEdit = true;
        $("#doBatchAddRoles").show();
        $("#cancelBatchAddRoles").show();
        $("#batchAddRoles").hide();
        getPositionList(currentPageIndex)
    }
    //重置
    var resetBatch = function () {
        isBatchEdit = false;
        $("#doBatchAddRoles").hide();
        $("#cancelBatchAddRoles").hide();
        $("#batchAddRoles").show();
        batchID=[]
    }
    //取消
    var cancelBatchAddRoles = function () {
        resetBatch();
        getPositionList(currentPageIndex)
    }
    //确认批量增加
    var doBatchAddRoles = function () {
        var ids = [];
        $("#divPositionList #selectItem").each(function () {
            var checked = !!$(this).attr("checked");
            if (checked) {
                ids.push($(this).data("id"))
            }
        })
        if (ids.length <= 0)
        {
            App.showTips('请先选择岗位');
            return
        }
        var pageContent = $("#divPositionList");
        select_RoleIDList = [];
        App.blockUI(pageContent, false);
        $.ajax({
            type: "post",
            xhrFields: { withCredentials: true },
            data: {
                groupid: groupid,
                orgid: selectNode
            },
            url: "/XCWY/SelectRoles",
            success: function (res) {
                App.unblockUI(pageContent);
                if (typeof res == "object") {
                    App.showTips(res.message);
                    return
                }
                $("#Roles_Content").html(res);
                $('#divSelectRoles').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    //批量保存添加角色
    var batchSaveRole = function () {
        var pageContent = $("#divPositionList");
        App.blockUI(pageContent, false);
        var ids = [];
        $("#divPositionList #selectItem").each(function () {
            var checked = !!$(this).attr("checked");
            if (checked) {
                ids.push($(this).data("id"))
            }
        })
        if (ids.length <= 0) {
            App.showTips('请先选择岗位');
            return
        }
        var select_role = GetModalSelectRoleList();
        if (select_role.length <= 0) {
            App.showTips('请选择角色!');
            return
        }
        $.ajax({
            type: "POST",
            data: {
                groupid: groupid,
                positionIDs: ids,
                McRoleIdList: select_role,
                orgid: selectNode
            },
            url: "/XCWY/BatchRoles",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips('操作成功', 1500, function () {
                        $('#divSelectRoles').modal('hide');
                        resetBatch()
                        getPositionList(currentPageIndex);
                    });
                }
                else if (res.data && res.data.length) {
                    var htmlStr = ``
                    var errorCount = 0;
                    var Count = 0;
                    var successCount = 0;
                    res.data.forEach(function (item, index) {
                        Count++;
                        if (item.success) {
                            successCount++;
                        } else {
                            errorCount++;
                        }
                        htmlStr += `<tr><td>${item.positionID}</td><td>${item.success ? "成功" : "失败"}</td><td style="white-space: pre-wrap !important;
        word-break: break-all !important;">${item.message || ""}</td></tr>`
                        console.log(htmlStr)
                    });
                    $("#errorBody #table-erroeMsg tbody").html(htmlStr)
                    $("#errorBody h4").html(`共批量操作${Count}条，操作失败${errorCount}条，操作成功成功${successCount}条`)
                    $("#errorBody").show()
                    $("#errorModal").modal("show")
                    $('#divSelectRoles').modal('hide');
                    resetBatch()
                    getPositionList(currentPageIndex);
                }else {
                    App.showTips(res.message || '操作失败');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("编辑失败");
            }
        });
    }


    var changeEmployeeStatus = function (id, status) {
        if (confirm("确定" + status == 0 ? '冻结' : '启用' + "该用户吗?")) {
            $.ajax({
                type: "post",
                xhrFields: { withCredentials: true },
                data: {
                    id: id,
                    status: status
                },
                url: "/XCWY/changeEmployeeStatus",
                success: function (res) {
                    getEmployeeList(1)
                },
                error: function (res) {
                    
                }
            });
        }
        
    }
    return {
        init: init,
        getPositionList: getPositionList,
        getEmployeeList: getEmployeeList,
        selectPosition: selectPosition,
        editPosition: editPosition,
        selectRoles: selectRoles,
        savePosition: savePosition,
        doSelectRole: doSelectRole,
        showMall: showMall,
        batchAddRoles: batchAddRoles,
        cancelBatchAddRoles: cancelBatchAddRoles,
        doBatchAddRoles: doBatchAddRoles,
        changeEmployeeStatus: changeEmployeeStatus
    }
}();