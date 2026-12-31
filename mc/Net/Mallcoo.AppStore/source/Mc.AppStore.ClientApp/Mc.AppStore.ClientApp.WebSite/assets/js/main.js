$(function () {
    var mySwiper = new Swiper('.swiper-container', {
        direction: 'horizontal',
        speed: 300,
        loop: true,
        // 如果需要分页器
        //pagination: '.swiper-pagination',
        pagination: {
            el: '.swiper-pagination',
            clickable: true,
        },
        autoplayDisableOnInteraction: false,
        paginationClickable: true,
        autoplay: true,
        navigation: {
            nextEl: '.swiper-button-next',
            prevEl: '.swiper-button-prev',
        },
    });
    //鼠标覆盖停止自动切换与隐藏前进后退按钮
    mySwiper.el.onmouseover = function () {
        mySwiper.navigation.$nextEl.removeClass('hide');
        mySwiper.navigation.$prevEl.removeClass('hide');
    }
    //鼠标覆盖停止自动切换与隐藏前进后退按钮
    mySwiper.el.onmouseout = function () {
        mySwiper.navigation.$nextEl.addClass('hide');
        mySwiper.navigation.$prevEl.addClass('hide');
    }
    //切换详情页tab（属于拓展内容，如果需要）
    $('.full-infor').delegate('.switchtab li', 'click', function () {
        var i = $(this).index();
        $('.switchtab li').removeClass('active');
        $(this).addClass('active');
        $(".switchlist").find('.switchitem').removeClass('active').eq(i).addClass('active');
    });
});