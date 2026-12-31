
(function () {
    function list() {
        this.pageIndex = 1;
        this.pageSize = 15;//单页15条
        this.over = false;
        this.loading = false;

        this.init();

        window.addEventListener('scroll', this.next.bind(this), false);
    }
    list.prototype = {
        //加载数据
        init: function () {
            _this = this;
            if (this.over) {
                return false;
            }
           
            this.loading = true; // 加载中

            var requestData = { MallID: $mid, PageIndex: _this.pageIndex, PageSize: _this.pageSize };
            invokeAPI($SiteDomain_API + "MemberPlus/GetPrivilegeRecordList", requestData, {
                successCallback: function (res) {
                    // 加载结束
                    _this.loading = false;

                    var result = res.d;

                    if (_this.pageIndex == 1) {
                        if (!result || result.length <= 0) {
                            $(".nodatas").show();
                        }
                    }
                    else {
                        // 最后一页
                        if (result == null || result.length < _this.pageSize) {
                            _this.over = true;
                            if ($('#thelist .nodata').length == 0) {
                                $('#loadmsg').html('以上为全部');
                            }
                        }
                        else {
                            $('#loadmsg').html('<span>正在加载中...</span>');
                        }

                    }
                    $('#thelist').append(listTemp(result));
                    _this.pageIndex += 1;

                },
                showLoadingFun: function () {
                    $('#loadmsg').html('<span>正在加载中...</span>');
                },
                hideLoadingFun: function () {
                    $('#loadmsg').html('');
                }
            });
        },
        // 加载下一批
        next: function () {
            var h = document.documentElement.clientHeight;
            var h1 = document.documentElement.scrollHeight;
            var h2 = document.body.scrollTop || document.documentElement.scrollTop;

            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !this.loading) {
                this.init();
            }
        }
    }
    //$.loadList = list;

    var RecordList = new list();

    //app.onReady(function () {
    //    console.log(22);
    //    list.init();
    //});
})();
