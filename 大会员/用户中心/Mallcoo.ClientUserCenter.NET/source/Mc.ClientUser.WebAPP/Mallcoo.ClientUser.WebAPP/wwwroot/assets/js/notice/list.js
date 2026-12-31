// 消息中心
(function () {
    function list(opts) {
        this.pageSize = 15; //单页15条
        this.over = false; //未加载完毕
        this.loading = false; //加载状态
        this.lastItemID = '';
        this.lastItemTime = null;
        this.nodata = false; //暂无数据
        this.opts = opts || {};

        this.init();

        window.addEventListener('scroll', this.next.bind(this), false);
    }
    list.prototype = {
        // 加载数据
        init: function () {
            var _this = this;
            //加载中
            this.loading = true;
            var requestData = { mallid: $mid, LastId: this.lastItemID, LastTime: this.lastItemTime, pagesize: this.pageSize, ispaging: true };
            invokeAPI($SiteDomain_Home_API + "Message/GetList", requestData, {
                successCallback: function (res) {
                    var result = res.d;
                    if (result == null) { return }

                    if (result.TotalCount <= 0) {
                        $(".edit-menu").hide();
                        strHtml = '<div class="nodata">暂无数据</div>';
                        $('#thelist').append(strHtml);
                        return false;
                    }
                    if (_this.opts.$obj.isEdit) {
                        if (result.MsgList != null && result.MsgList.length>0) {
                        } else {
                            $(".edit-menu").hide();
                        }
                        return false;
                    }
                    //if (_this.over || _this.opts.$obj.isEdit) {
                    //    if (result.MsgList != null && result.MsgList.length>0) {
                    //    } else {
                    //        //$('.nodata').hide();
                    //        //$('#loadmsg').hide();
                    //        $(".edit-menu").hide();
                    //    }
                    //    return false;
                    //}
                    // 存储最后一条ID
                    if (result.LastMsg != null) {
                        _this.lastItemID = result.LastMsg.Id;
                        _this.lastItemTime = result.LastMsg.PageTime;
                    }
                    //else {
                    //    _this.lastItemID = '';
                    //}
                    console.log("lastItemID:" + _this.lastItemID);
                    if (res.m == 1) {
                        var strHtml = '';
                        var list = result.MsgList, listSize = list.length;
                        if (listSize > 0) {
                            var tempMsg = doT.template($("#mesListTemplate").html());
                            strHtml = tempMsg(list);
                            $(".edit-menu").show();
                            // 无数据且不存在上次最后一条数据,说明第一页就没数据,提示语为暂无
                        } else if (_this.lastItemID == '') {// if (_this.lastItemID != '')
                            strHtml = '<div class="nodata">暂无数据</div>';
                            //$(".edit-menu").hide();
                            _this.nodata = true;
                        }
                        console.log(listSize)
                        // 当前页条数小于单页条数，说明加载完毕
                        if (listSize < _this.pageSize) {
                            _this.over = true;
                            // 有数据且加载完毕时
                            if (_this.nodata == false) {
                                $('#loadmsg').html('以上为全部');
                            }
                        }

                        $('#thelist').append(strHtml);

                        // 加载结束
                        _this.loading = false;
                    }


                },
                showLoadingFun: function () {
                    $('#loadmsg').html('<span>正在加载中...</span>');
                },
                hideLoadingFun: function () {
                    $('#loadmsg').html('');
                }
            })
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
            //if (this.nodata) {
            //    $(".edit-menu").hide();
            //}
        }
    }
    $.loadList = list;
})();

// 侧滑
(function () {
    function sideMove(opts) {
        var ots = this.opts = $.extend({}, opts);
        this.$par = $(opts.$par); // 父级jquery
        this.el = opts.$el; //子级字符串
        this.isOpen = false; //侧滑单条状态, 默认关闭
        this.$curEle = ''; // 当前滑动项
        this.isStart = false; // 开始侧滑状态

        this.init();
    }
    sideMove.prototype = {
        init: function () {
            var _this = this;
            var $par = this.$par;
            var el = this.el;
            this.x = 0; //初始点
            this.x1 = 0; //moving中的点
            $par.delegate(el, 'touchstart', function (ev) {
                if (_this.isOpen) {
                    setTimeout(function () {
                        _this.reset()
                    }, 150);
                    return
                }
                if (Notice.isEdit) {
                    return
                }
                _this.isStart = true;
                _this.x0 = ev.originalEvent.targetTouches[0].clientX;
                _this.$curEle = $(ev.target).closest('.mes-item');
            })

            // move
            $par.delegate(el, 'touchmove', function (ev) {
                if (!_this.isStart) { return }
                var x = ev.originalEvent.targetTouches[0].clientX;
                var x1 = x - _this.x0;
                // 禁止左侧滑动
                if (x1 > 0) { x1 = 0 }
                // 滑动范围
                if (x1 <= -88) { x1 = -88 }
                _this.$curEle[0].style.webkitTransform = 'translate(' + x1 + 'px,0)';
                _this.x1 = x1;
            })

            // end
            $par.delegate(el, 'touchend', function (ev) {
                var x1 = _this.x1;
                _this.isStart = false;
                if (x1 > -40) {
                    _this.reset();
                } else {
                    x1 = -88;
                    _this.$curEle[0].style.webkitTransform = 'translate(' + x1 + 'px,0)';
                    _this.isOpen = true;
                }
                _this.x1 = x1;
            })
        },
        // 侧滑重置
        reset: function () {
            if (this.$curEle == '') { return false; }
            this.x1 = 0;
            this.isOpen = false;
            this.$curEle[0].style.webkitTransform = 'translate(0px,0)';
        }
    }
    $.sideMove = sideMove;
})();

// 消息中心
function notice() {
    this.isEdit = false; //是否是编辑状态
}
notice.prototype = {
    init: function () {
        this.loadList = new $.loadList({ $obj: this });
        this.sideMove = new $.sideMove({ $par: '#thelist', $el: '.mes-item' });
        this.active();
        this.clearUnReadMsg();
    },
    active: function () {
        var _this = this;
        // 委托绑定
        // 单条删除
        $('#thelist').delegate('.mes-del', "click", function () {
            _this.itemDel($(this));
            return false;
        })
        //
        //标记单条信息已读
        $('#thelist').delegate("a", 'click', function (ev) {
            return _this.itemRead($(this));
        });

        //单选
        $('#thelist').delegate('.mes-edit i', 'click', function () {
            _this.itemSelect($(this));
            return false
        })

        //取消
        $(".cancel-btn").click(function () {
            _this.isEdit = false;
            _this.resetAll();
            _this.loadList.init();
        });

        //全选
        $(".sign-btn").click(function () {
            _this.allSelect($(this));
        });

        //删除多条信息
        $(".delete-btn").click(function () {
            var msgIds = [];
            $('.mes-infor').closest("a").each(function () {
                if ($(this).find('.mes-edit i').hasClass('active')) {
                    msgIds.push($(this).attr("data-ID"))
                }
            })
            _this.removeMsgs(msgIds);
        });

        // 标记多条信息已读
        $(".mark-btn").click(function () {
            var msgIds = [];
            $('.mes-infor').closest("a").each(function () {
                if ($(this).find('i').hasClass('active')) {
                    msgIds.push($(this).attr("data-ID"))
                }
            })
            _this.readMsgs(msgIds);
        });

        //编辑
        $(".edit-btn").click(function () {
            _this.isEdit = true;
            $(".mes-edit").animate({ "margin-left": '-12px' }, "ease-in-out");
            $(".bottom-menu").animate({ "bottom": '0' }, "ease-in-out");
            $(".mark-btn").prop("disabled", true);
            $(".delete-btn").prop("disabled", true);
            $(".edit-menu").hide();
            //底部编辑栏遮挡了最后一条内容
            $('#thelist').css({ 'padding-bottom': '50px' });
            // 之前侧滑状态 需要恢复
            _this.sideMove.reset();
            // 隐藏时间，以防重叠
            $('.mes-time').hide();
        });
    },
    //编辑重置
    resetAll: function () {
        $(".sign-btn").text("全选");
        $(".edit-menu").show();
        $(".mes-edit i").removeClass("active");
        $(".mark-btn").removeClass("active");
        $(".delete-btn").removeClass("active");
        $(".mes-edit").animate({ "margin-left": '-52px' }, "ease-in-out");
        $(".bottom-menu").animate({ "bottom": '-50px' }, "ease-in-out");
        $(".mes-con a").attr("data-href", $(".mes-con a").attr("data-href-bak"));

        this.isEdit = false;//是否是编辑状态
        $('#thelist').css({ 'padding-bottom': 0 })
        $('.mes-time').show();
    },
    // 单条删除
    itemDel: function ($el) {
        var msgID = $el.closest("a").attr("data-ID");
        var isUnRead = $el.closest("a").attr("data-IsUnRead");
        if (isUnRead == "true") {
            this.readMessage(msgID);
        }
        this.removeMsg(msgID);
    },
    // 标记单条信息已读
    itemRead: function ($el) {
        // 编辑状态 不可点a标签
        if (this.isEdit || this.sideMove.isOpen) {
            return false;
        }
        $el.find('.mes-new').remove();
        var msgID = $el.attr("data-ID");
        var isUnRead = $el.attr("data-IsUnRead");
        var url = $el.attr('data-href-bak');
        if (isUnRead == "true") {
            this.readMessage(msgID, url);
        }
        else {
            app.gotoPage(url);
        }
    },
    // 单选
    itemSelect: function ($el) {
        var isCount = 0;
        $el.toggleClass("active");
        if ($('.Sicon-checker.active').length < $('.Sicon-checker').length) {
            $(".sign-btn").text("全选");
        } else {
            $(".sign-btn").text("取消全选");
        }
        if ($('.Sicon-checker.active').length > 0) {
            $(".delete-btn").addClass("active").prop("disabled", false);
        } else {
            $(".delete-btn").removeClass("active").prop("disabled", true);
        }

        $('.Sicon-checker.active').each(function () {
            if ($(this).parents(".mes-infor").find(".mes-tit span").length > 0) {
                isCount++;
            }
        })
        if (isCount == 0) {
            $(".mark-btn").removeClass("active").prop("disabled", true);
        } else {
            $(".mark-btn").addClass("active").prop("disabled", false);
        }
    },
    // 全选
    allSelect: function ($el) {
        if ($(".sign-btn").text() == "全选") {
            $(".mes-edit i").addClass("active");
            $(".sign-btn").text("取消全选");
        } else {
            $(".mes-edit i").removeClass("active");
            $(".sign-btn").text("全选");
        }
        $(".delete-btn").addClass("active").prop("disabled", false);
        if ($(".mes-tit span").length == 0) {
            $(".mark-btn").removeClass("active").prop("disabled", true);
        } else {
            $(".mark-btn").addClass("active").prop("disabled", false);
        }
        if ($(".mes-edit i.active").length == 0) {
            $(".sign-btn").text("全选");
            $(".delete-btn").removeClass("active").prop("disabled", true);
            $(".mark-btn").removeClass("active").prop("disabled", true);
        }
    },

    // 清除个人中心首页未读状态红点
    clearUnReadMsg: function () {
        invokeAPI($SiteDomain_Home_API + "App/ClearUnReadMsg", { mallid: $mid }, {

        });
    },
    //标记消息已读
    readMessage: function (msgId, url) {
        invokeAPI($SiteDomain_Home_API + "App/ReadMessage", { mallid: $mid, messageid: msgId }, {
            successCallback: function () {
                if (url) {
                    app.gotoPage(url);
                }
            }
        });
    },
    //删除消息
    removeMsg: function (msgId) {
        var _this = this;
        invokeAPI($SiteDomain_Home_API + "App/RemoveMsg", { mallid: $mid, messageid: msgId }, {
            successCallback: function () {
                $('[data-id="' + msgId + '"]').remove();
                _this.resetAll();
                _this.loadList.next();
            }
        });
    },

    //删除已选的消息
    removeMsgs: function (msgIds) {
        var _this = this;
        invokeAPI($SiteDomain_Home_API + "App/RemoveMsgs", { mallid: $mid, MsgIds: msgIds }, {
            successCallback: function () {
                msgIds.forEach(function (id) {
                    $('[data-id="' + id + '"]').remove();
                })
                _this.resetAll();
                //_this.loadList.next();
                _this.loadList.init();
            }
        });
    },
    //标记已选的消息已读
    readMsgs: function (msgIds) {
        var _this = this;
        invokeAPI($SiteDomain_Home_API + "App/ReadMsgs", { mallid: $mid, MsgIds: msgIds }, {
            successCallback: function () {
                msgIds.forEach(function (id) {
                    $('[data-id="' + id + '"] .mes-new').remove();
                })
                _this.resetAll();
            }
        });
    }
}

var Notice = new notice();
