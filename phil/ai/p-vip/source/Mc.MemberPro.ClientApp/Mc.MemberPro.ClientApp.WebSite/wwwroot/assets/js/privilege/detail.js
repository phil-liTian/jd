; (function () {
    var PrivilegeList = null;
    var detail = {
        init: function () {
            invokeAPI($SiteDomain_API + "MemberPlus/GetAll", { MallID: $mid }, {
                successCallback: function (res) {
                    var result = res.d;
                    if (result) {
                        var tempPriList = doT.template($('#priListTemp').html());
                        var priListHtml = tempPriList(result.PrivilegeList);
                        $('#priList').html(priListHtml);

                        PrivilegeList = result.PrivilegeList;

                        //默认获取第一个权益详情
                        var privilegeID=util.getQueryString('id');
                        var privilegeID = (privilegeID == null || privilegeID <= 0) ? result.PrivilegeList[0].ID : privilegeID

                        //获取选中得权益下表
                        var index = 0;
                        for (var i = 0; i < result.PrivilegeList.length; i++) {
                            if (result.PrivilegeList[i].ID == privilegeID) {
                                index = i;
                            }
                        }

                        detail.getPrivilegeDetail(privilegeID);

                        detail.focusSwiper(index);
                    }
                }
            })
        },

        //获取某权益信息
        getPrivilegeDetail: function (id) {
            invokeAPI($SiteDomain_API + "MemberPlus/GetPrivilegeDetail", { MallID: $mid, PrivilegeID: id }, {
                successCallback: function (res) {
                    var result = res.d;
                    if (result) {                      

                        var tempDetail = doT.template($('#detailTemp').html());
                        result.SupportCardList = result.SupportCardList.split(',');
                        var detailHtml = tempDetail(result);
                        $('#detail').html(detailHtml);
                    }
                }
            })
        },
        //滚屏
        focusSwiper: function (pID) {
            var swiper = new Swiper('.swiper-container', {
                slidesPerView: 3,
                spaceBetween: 30,
                centeredSlides: true,
                slideToClickedSlide:true,
                initialSlide:pID,
                pagination: {
                    el: '.swiper-pagination',
                    clickable: true,
                },
                onSlideChangeEnd: function (swiper) {
                    var privilege = PrivilegeList[swiper.activeIndex];
                    detail.getPrivilegeDetail(privilege.ID);

                },
                onTouchStart: function (swiper, event) {
                    var touch = event.touches[0];
                    startY = touch.pageY;
                    startX = touch.pageX;
                },
                onTouchMove: function (swiper, event) {
                    var touch = event.touches[0];
                    endX = touch.pageX - startX;
                    endY = touch.pageY - startY;
                }
            });
        },
        
    }

    app.onAction(function () {
        detail.init();
    })
})();

