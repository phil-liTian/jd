"use strict";

var pageSize = 12;
var AllSubPluginTypeList = [];
var _pluginTypeID = "";
var _subPluginTypeID = "";
var tab_w = "";
var tab_layout_w = "";
var Index = {
    firstGetList: function () {
        if (!$("#hideHotPlugin").val())
        {
            Index.getList(1, "", "", true);
        } else
        {
            Index.getList(1, $("#hideHotPlugin").val());
        }
    },
    getList: function getList(pageIndex, pluginTypeID = "", subPluginTypeID = "", isHotPlugin = false, pluginName="") {
        //var pageIndex = arguments.length <= 0 || arguments[0] === undefined ? 1 : arguments[0];
        //var pluginTypeID = arguments.length <= 1 || arguments[1] === undefined ? "" : arguments[1];
        //var subPluginTypeID = arguments.length <= 2 || arguments[2] === undefined ? "" : arguments[2];
        if (!!Tools.getCookie("PluginTypeID")) {
            pluginTypeID = Tools.getCookie("PluginTypeID");
            $("#" + pluginTypeID).find("a").addClass("current");
            $("#" + pluginTypeID).siblings().find("a").removeClass("current");
            Index.getSubPluginType(pluginTypeID,false,true);
            isHotPlugin = false;
        }
        if (!!Tools.getCookie("SubPluginTypeID")) {
            subPluginTypeID = Tools.getCookie("SubPluginTypeID");
            
            isHotPlugin = false;
        }

        Tools.clearCookie("PluginTypeID");
        Tools.clearCookie("SubPluginTypeID");

        _pluginTypeID = pluginTypeID;
        _subPluginTypeID = subPluginTypeID;
        var Data = {
            pluginName: pluginName,
            pluginTypeID: pluginTypeID,
            subPluginTypeID: subPluginTypeID,
            isHotPlugin: isHotPlugin,
            pageIndex: pageIndex ||1,
            pageSize: pageSize
        };
        $('#pageHtml').html("");
        $('#PluginList').html("");

        $.ajax({
            type: "POST",
            data: Data,
            url: "/AppStore/GetPluginList",
            success: function success(res) {
                if (res.Code == 1) {
                    var html = pluginListTemplate(res.result.PluginList);
                    var pageHtml = "";
                    if (res.result.Count > 0) {
                        
                        if (pageIndex == 1) {
                            pageHtml += "<li><a>首页</a></li>";
                            pageHtml += "<li><a>&lt;</a></li>";
                        } else {
                            pageHtml += "<li><a onclick=Index.getList(" + 1 + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin + "','" + pluginName + "')>首页</a></li>";
                            pageHtml += "<li><a onclick=Index.getList(" + (pageIndex - 1) + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin +"','" + pluginName+ "')>&lt;</a></li>";
                        }
                        var count = 0;
                        if (res.result.Count - parseInt(res.result.Count / pageSize) * pageSize > 0) {
                            count = parseInt(res.result.Count / pageSize) + 1;
                        } else {
                            count = parseInt(res.result.Count / pageSize);
                        }
                        for (var i = 1; i <= count; i++) {
                            if (pageIndex == i) {
                                pageHtml += "<li><a class=\"active\" onclick=Index.getList(" + i + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin + "','"+pluginName +  "')>" + i + "</a></li>";
                            } else {
                                if (Math.abs(i - pageIndex) <= 5) {
                                    pageHtml += "<li><a onclick=Index.getList(" + i + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin + "','" + pluginName + "')>" + i + "</a></li>";
                                }
                            }
                        }
                        if (pageIndex < count) {
                            pageHtml += "<li><a onclick=Index.getList(" + (pageIndex + 1) + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin + "','" + pluginName + "')>&gt;</a></li>";
                            pageHtml += "<li ><a disabled='disabled' onclick=Index.getList(" + count + ",'" + _pluginTypeID + "','" + _subPluginTypeID + "','" + isHotPlugin + "','" + pluginName + "')>尾页</a></li>";
                        } else {
                            pageHtml += "<li><a>&gt;</a></li>";
                            pageHtml += "<li><a>尾页</a></li>";
                        }
                        
                        
                    }
                    $('#pageHtml').html(pageHtml);
                    $('#PluginList').html(html);

                    
                }
            },
            error: function error(res) { }
        });
    },
    //获取所有的二级分类数据
    getAllSubPluginTypeList: function getAllSubPluginTypeList() {
        $.ajax({
            type: "POST",
            async:false,
            url: "/AppStore/GetAllSubPluginTypeList",
            success: function success(res) {
                if (res.Code == 1) {
                    AllSubPluginTypeList = res.result;
                }
            },
            error: function error(res) { }
        });
    },

    AddContactInfo: function AddContactInfo() {
        if (!$("#name").val() || !$("#mobile").val()) {
            alert('请输入姓名和手机！');
            return;
        }

        var Data = {
            name: $("#name").val().trim(),
            mobile: $("#mobile").val().trim()
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/AppStore/AddContactInfo",
            success: function success(res) {
                if (res.success) {
                    $("#name").val("");
                    $("#mobile").val("");
                    alert('提交成功！');
                } else {
                    alert(res.Message);
                }
            },
            error: function error(res) { }
        });
    },
    specialType: function (type) {
        if (type == 1) {
            Index.getList(1)
        } else if (type == 2) {
            Index.getList(1, '', '', true)
        }
        $("#subPluginType").html("");
    },



    //根据一级分类获取二级分类
    getSubPluginType: function getSubPluginType(parentID,isHotPlugin = false,isCookie = false) {
        //var parentID = arguments.length <= 0 || arguments[0] === undefined ? "" : arguments[0];
        $("#allType").hide();
        var list = AllSubPluginTypeList.filter(function (t) {

            return t.ParentID == parentID;
        });
        
        //Index.updateUrl("PluginTypeID", parentID);
        var html = "";
        if (list.length > 0) {
            html += "<li onclick=\"Index.getList(1,'" + parentID + "')\" ><a href='javascript:void(0);' class=\"current\">" + "全部" + "</a></li>";
        }
        for (var i = 0; i < list.length; i++) {
            html += "<li id='" + list[i].ID+"' onclick=\"Index.getList(1,'" + parentID + "','" + list[i].ID + "')\"><a href='javascript:void(0);'>" + list[i].Name + "</a></li>";
        }
        $("#subPluginType").html("");
        $("#subPluginType").append(html);
        Index.init();
        if (!isCookie) {//默认
            Index.getList(1, parentID, "", isHotPlugin);
        } else {
            if (!!Tools.getCookie("SubPluginTypeID")) {
                var subPluginTypeID = Tools.getCookie("SubPluginTypeID");

                $("#" + subPluginTypeID).find("a").addClass("current");
                $("#" + subPluginTypeID).siblings().find("a").removeClass("current");
            }
            
        }
    },
    init: function init() {
        $(".tab li").click(function () {
            $(this).find("a").addClass("current");
            $(this).siblings().find("a").removeClass("current");
        });
        $(".second-tab li").click(function () {
            $(this).find("a").addClass("current");
            $(this).siblings().find("a").removeClass("current");
        });

        $(window).keydown(function (event) {
            var val = $("#search-input").val();
            if (event.keyCode == 13) {
                Index.getList(1, "", "", false, val);
                //选中全部分类
               
                $("#allType").find("a").addClass("current");
                $("#allType").siblings().find("a").removeClass("current");
                $("#allType").show();
                //二级分类清楚
                $("#subPluginType").html("");
            }
        });
        $("#search-icon").click(function () {
            var val = $("#search-input").val();
            Index.getList(1, "", "", false, val);
            //选中全部分类
    
            $("#allType").find("a").addClass("current");
            $("#allType").show();
            //二级分类清楚
            $("#allType").siblings().find("a").removeClass("current");
        })

        var tab_w = $("#tab").innerWidth();
        var tab_layout_w = $("#tab-layout").innerWidth() - 40;
        var next_width = 1;
        var is_end_next = false;
        var is_end_prev = false;
        //alert(tab_w+"fafasdfa"+tab_layout_w);
        if (tab_w > tab_layout_w) {
            $("#tab-layout-s").addClass("is-scrollable");
        } else {
            $("#tab-layout-s").removeClass("is-scrollable");
        }
        $("#detail-sidebar-thumb").click(function () {
            $('#sidebar-list-content').addClass("is-visible");
            $("#detail-sidebar-thumb").addClass("is-open");
        })
        $('#close').click(function () {
            $('#sidebar-list-content').removeClass("is-visible");
            $("#detail-sidebar-thumb").removeClass("is-open");
        });
        $("#arrow-next").click(function () {
            tab_w = $("#tab").innerWidth();
            tab_layout_w = $("#tab-layout").innerWidth() - 40;
            if (!is_end_next) {
                var w = tab_w - tab_layout_w * next_width;
                console.log(w + "," + tab_layout_w);
                if (w / tab_layout_w > 1) {
                    $("#tab").css("transform", "translateX(-" + (tab_layout_w * next_width) + "px)");
                    next_width++;
                } else {
                    $("#tab").css("transform", "translateX(-" + (tab_layout_w * next_width + w - tab_layout_w + 45 - 40) + "px)");
                    next_width = 1;
                    is_end_next = true;
                }
            }
        })
        $("#arrow-prev").click(function () {
            //var w = $("#tab").innerWidth()-$("#tab-layout").innerWidth();
            $("#tab").css("transform", "translateX(0px)");
            is_end_next = false;
            next_width = 1;
        })
    }
};

$(function () {
    Index.getAllSubPluginTypeList();
    Index.init();
    Index.firstGetList();
});