var List = function () {
    var form = $('#formInfo');
    var isGroup = false;
    var pareID = 0;//修改前的ID

    //添加/编辑
    var editPermission = function (isgroup, parentID, id, name, desc) {
        pareID = 0;
        if (isgroup) {
            $('#modalTitle').html("添加/编辑权限组信息");
            $('#parentID').closest('.form-group').hide();
        } else {
            $('#modalTitle').html("添加/编辑权限信息");
            $('#parentID').closest('.form-group').show();
            pareID = -1;
        }

        if (id != undefined) {
            $('#name').val(name);
            $('#desc').val(desc);
            $('#id').val(id);
            $('#parentID').val(parentID);          
            pareID = parentID;
        } else {
            $('#name').val("");
            $('#desc').val("");
            $('#id').val(0);
        }

        $('#permissionModal').modal('show');
        isGroup = isgroup;
    }

    //加载权限点
    var InitPermissionDiv = function () {

        var pageContent = $('#permissionForm');
        App.blockUI(pageContent, false);

        var formDate = {
            siteID: $("#siteID").val()
        }
        $.ajax({
            type: "POST",
            data: formDate,
            url: "/Permission/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divformPermissionID").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
               
            }
        });
    }
    ///加载弹出框
    var InitModalFadeDiv = function () {
        var pageContent = $('#formInfo');
        App.blockUI(pageContent, false);

        var formDate = {
            siteID: $("#siteID").val()
        }
        $.ajax({
            type: "POST",
            data: formDate,
            url: "/Permission/ModalFade",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#formInfo").html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }

    //删除数据
    var delPermission = function (id) {
        if (confirm("确认要删除此权限/权限组？")) {

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: 'permissionID=' + id,
                url: "/Permission/DelPermission",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            selChange();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);


                }
            });
        }
    }

    //拷贝权限点(预发布拷贝测试环境、正式环境拷贝预发布)
    //sid 站点ID  pname 权限名称   isParent 是否是组
    var copyPermission=function(id,sid,pname,isParent)
    {
        if (confirm("确认要复制权限/权限组数据？")) {
            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);
            var postData = {
                id: id,
                siteID: sid,
                perName: pname,
                isParent: isParent
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Permission/CopyPermission",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            selChange();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);


                }
            });

        }
    }

    //提交数据
    var postData = function () {
        var name = $('#name').val();
        var desc = $('#desc').val();
        var id = $('#id').val();
        var parentID = $('#parentID').val();
        var siteID = $("#siteID").val();

        if (pareID == -1)//新增权限
        {
            if (parentID == null || parentID == '')
            {
                window.alert('请填选择权限组');
                return;
            }
        }

        if (name == '') {
            window.alert('请填写名称');
            return;
        }
        
        if (siteID==null || siteID == '') {
            window.alert('请选择站点');
            return;
        }

        if (desc == '') {
            window.alert('请填写描述');
            return;
        }

        $('#permissionModal').modal('hide');

        var pageContent = $('.portlet-body');
        App.blockUI(pageContent, false);

        var postData = {
            ID: id,
            Name: name,
            Desc: desc,
            ParentID: isGroup ? null : parentID,
            SiteID: siteID
        };

        console.info(postData);


        $.ajax({
            type: "POST",
            data: 'postData=' + encodeURI(JSON.stringify(postData)),
            url: "/Permission/PostEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                        selChange();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试！');
            }
        });
    }

    var selChange = function () {
        InitPermissionDiv();
        InitModalFadeDiv();
    }

    var handleForm = function () {

        $('#btnSaveModal').click(function () {
            postData();
        });
        selChange();
    }

    return {
        init: function () {
            handleForm();

            window.editPermission = editPermission;
            window.delPermission = delPermission;
            window.copyPermission = copyPermission;
            window.selChange = selChange;
        }
    };
}();