var RoleEdit = function () {

    var initPer = function () {
        var pageContent = $('#div_AuthorityList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Post",
            data: {},
            url: "/API/Authority/GetAuthorityClassifyAndAuthority/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                    return;
                }
                if (res.Data.length > 0) {
                    var template = authorityHtml();// $("#template_AuthorityClassify").html();
                    var html = new EJS({ text: template }).render({ tempList: res.Data });
                    $("#div_AuthorityList").html(html);
                }
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
            }
        });
    }
    //非空判断
    var CheckPostData= function () {
        if ($("#txt_RoleName").val().trim() == "") {
            ShowError("[角色名称]不能为空！");
            return false;
        }
        if ($("#txt_RoleDesc").val().trim() == "") {
            ShowError("[角色简介]不能为空！");
            return false;
        }
        if ($("input[name='AuthIDList']:checked").length == 0) {
            ShowError("[授权接口]至少选择一个！");
            return false;
        }
        return true;
    }
    //提交
    var DataSubmit = function () {
        if (CheckPostData) {
            var pageContent = $('#div_AuthorityList');
            App.blockUI(pageContent, false);
            var form=$("#form_Role");
            if (form.validate().form())
            {
                var formJson = form.serializeObject();
                formJson.AuthorityIDList = formJson.AuthorityIDList.split(',');
                var url = "";
                if ($("#hidID").val() != "0") {
                    url="/API/OpenRole/UpdateOpenRole/";
                } else {
                    url="/API/OpenRole/OPRoleAdd/";
                }
                $.ajax({
                    type: "Post",
                    data: formJson,
                    url: url,
                    success: function (res) {
                        if (res.Code != 1) {
                            ShowError(res.Message);
                            App.unblockUI(pageContent);
                            return;
                        }
                        ShowError(res.Message);
                        App.unblockUI(pageContent);

                        location.href = Menu.siteUrl + "OpenRole/List";

                    },
                    error: function (a, b, c) {
                        App.unblockUI(pageContent);
                    }
                });
            }
            App.unblockUI(pageContent);
        }
    }

    var authorityHtml = function () {
        var str=' <%if(tempList.length>0){for( var i = 0 ;i < tempList.length ; i++){var authorityItem=tempList[i];var authList=authorityItem.AuthorityList;if(authList!=null && authList.length>0){ %><div class="panel panel-primary"> <div class="panel-heading"><div class="authorityClassify-hade"><div class="authorityClassify-hade-title"><span><%=authorityItem.ACName %></span> </div> </div></div><div class="panel-body"> <div class="checkbox-list"><%for(var j=0;j< authList.length;j++){var authItem=authList[j]; %><label class="checkbox-inline authority"><label> <div><span><input type="checkbox" id="cb_A_<%=authItem.AuthID %>" name="AuthorityIDList" value="<%=authItem.AuthID %>"></span></div> </label> <span><%=authItem.AuthName%></span>[<span><%=authItem.APIName %></span>] </label> <% } %> </div> </div></div> <% }}} %>';
                        return str;
    }

    return {
        Init: function () {
            //initPer();

            $("#btn_Save").click(function () {
                DataSubmit();
            });

        }
    }
}();