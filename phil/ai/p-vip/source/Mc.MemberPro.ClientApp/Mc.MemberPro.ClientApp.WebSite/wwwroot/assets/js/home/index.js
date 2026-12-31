; (function () {

    //获取付费会员配置数据
    var index = {
        init: function () {

            //获取付费会员配置基本信息
            var data = {
                MallID: $mid
            }
            invokeAPI($SiteDomain_API + "MemberPlus/Get", data, {
                successCallback: function (res) {
                    if (res.d == null) {
                        document.title = "超级会员专享";
                        $("#proCateTitle").html("超级会员专享");

                        var forbidUseTempHtml = forbidUseTemp();
                        $("#mpPage").append(forbidUseTempHtml);
                    }
                    else {
                        var data = res.d;
                        document.title = data.Title;
                        var htmlStr = '<h3 class="tit font18" style="text-overflow:ellipsis;overflow:hidden;white-space:nowrap;" id="proCateTitle">' + data.Title + '</h3>';
                        appNative.header.onHeaderTitle(htmlStr, "", "");
                        if (util.isNullOrEmpty($("#proCateTitle").html())) {

                            $("#proCateTitle").html(data.Title);
                        }

                        //付费会员首页
                        var tempPage = doT.template($('#mpPageTemplate').html());
                        $('#mpPage').html(tempPage(data));

                        //设置付费会员首页菜单样式
                        $('#envelope_boxDiv').removeClass("envelope_box notabmenus");
                        if (data.PageMenuList == null || data.PageMenuList.length <= 0) {
                            $('#envelope_boxDiv').addClass("envelope_box notabmenus");
                        }
                        else {
                            $('#envelope_boxDiv').addClass("envelope_box");
                        }

                        //付费会员首页菜单                  
                        $('#div_pageMenu').html(pageMenuTemp(data.PageMenuList));

                        //会员权益
                        var mppList = data.MemberPlusPrivilegeList, listSize = mppList.length;
                        var mppData = { mpStatus: data.MemberPlusStatus, mppList: mppList };
                        if (listSize > 0) {
                            var tempMsg = doT.template($("#mppListTemplate").html());
                            strHtml = tempMsg(mppData);
                            $('#mppList').append(strHtml);
                        }

                        //广告位 轮播图
                        $("#div_slideShow").html(slideShowTemp(data.SlideShowList));
                        index.focusSwiper();

                        //跑马提示灯
                        wrapper = document.getElementById('loop');
                        if (wrapper != null && data.MemberPlusStatus == 4) {
                            p = document.getElementsByTagName('p')[0];
                            p_w = p.offsetWidth;
                            wrapper_w = wrapper.offsetWidth;

                            tipRunning();
                        }

                        //createMarquee({
                        //});
                    }
                }
            });
        },

        //滚屏
        focusSwiper: function () {
            if ($("#div_slideShow").children(".swiper-container").find('.swiper-slide').length > 1) {
                var swiper = new Swiper('.swiper-container-top', {
                    pagination: '.swiper-top',
                    paginationClickable: true,
                    autoplay: 5000,
                    loop: true, //自动循环

                    autoplayDisableOnInteraction: false,
                });
            }
        },
    }

    function tipRunning() {
        if (wrapper_w > p_w) {
            return false;
        }
        wrapper.innerHTML += wrapper.innerHTML;
        setTimeout("fun1()", 2000);
    }


    app.onAction(function () {
        index.init();
    })
})()
