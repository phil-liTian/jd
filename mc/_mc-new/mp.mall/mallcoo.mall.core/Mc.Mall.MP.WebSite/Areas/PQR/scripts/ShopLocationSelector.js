$(function () {
    var getInfo = {
        data: new Array(),
        dataCode: new Array(),
        pushId: new Array(),
        pushName: new Array(),

        init: function () {
            this.getContent = $('.get-content-shop');
            this.pushContent = $('.push-content-shop');
            this.getJson();
            this.isEvent();
        },
        getJson: function () {
            var that = this;

            that.getContent.html('');
            //请求成功
            //that.data = [
            //	{ ID: 130, Name: "服装1", Shops: [{ ShopId: 28822, ShopName: "PULL & BEAR1" }, { ShopId: 28823, ShopName: "优衣库1" }, { ShopId: 30443, ShopName: "VERO MODA1" }] },
            //	{ ID: 130, Name: "服装2", Shops: [{ ShopId: 11, ShopName: "PULL & BEAR2" }, { ShopId: 12, ShopName: "优衣库2" }, { ShopId: 13, ShopName: "VERO MODA2" }] },
            //	{ ID: 130, Name: "服装3", Shops: [{ ShopId: 14, ShopName: "PULL & BEAR3" }, { ShopId: 15, ShopName: "优衣库3" }, { ShopId: 16, ShopName: "VERO MODA3" }] }];
            //that.pushId = [11, 15];
            that.resetJson(that.data);
            that.getHtml();
            that.pushHtml();
        },
        resetJson: function () {
            for (var key in this.data) {
                this.data[key].isOpen = false;
                this.data[key].isCheck = false;
                if (this.data[key].Shops) {
                    var isCheckCount = 0;
                    for (var inKey in this.data[key].Shops) {
                        if (this.pushId.indexOf(this.data[key].Shops[inKey].ShopId) == -1) {
                            this.data[key].Shops[inKey].isCheck = false;
                        } else {
                            this.data[key].Shops[inKey].isCheck = true; isCheckCount++;
                        };
                        this.dataCode[this.data[key].Shops[inKey].ShopId] = key + ',' + inKey;
                    };
                    if (isCheckCount == this.data[key].Shops.length) { this.data[key].isCheck = true; };
                };
            };
        },
        resetPushData: function () {
            this.pushId = new Array();
            this.pushName = new Array();
            for (var key in this.data) {
                for (var inKey in this.data[key].Shops) {
                    if (this.data[key].Shops[inKey].isCheck) {
                        this.pushId[this.pushId.length] = this.data[key].Shops[inKey].ShopId;
                        this.pushName[this.pushName.length] = this.data[key].Shops[inKey].ShopName;
                    };
                };
            };
        },
        getHtml: function () {
            var getHtml = '';
            for (var key in this.data) {
                if (!this.data[key].isCheck) {
                    getHtml += '<div class="main_' + key + ' ' + (this.data[key].isOpen ? 'isOn' : '') + '">';
                    getHtml += '<strong isType="main" sort="' + key + '">' + this.data[key].Name + '</strong>';
                    if (this.data[key].Shops) {
                        getHtml += '<span class="btn-sub" sort="' + key + '"></span>';
                        for (var inKey in this.data[key].Shops) {
                            if (!this.data[key].Shops[inKey].isCheck) {
                                getHtml += '<div class="sub_' + key + '_' + inKey + '"><strong isType="sub" sort="' + key + ',' + inKey + '">' + this.data[key].Shops[inKey].ShopName + '</strong></div>';
                            };
                        };
                    };
                    getHtml += '</div>';
                };
            };

            this.getContent.html(getHtml);
        },
        pushHtml: function () {
            var pushHtml = '';
            var pushObj = [];
            for (var key in this.pushId) {
                var code = this.dataCode[this.pushId[key]].split(',');
                this.pushName[key] = this.data[code[0]].Shops[code[1]].ShopName;
                if (!pushObj[code[0]]) { pushObj[code[0]] = []; };
                pushObj[code[0]].push(code[1]);
            };
            for (var key in pushObj) {
                pushHtml += '<div class="main_' + key + ' ' + (this.data[key].isOpen ? 'isOn' : '') + '">';
                pushHtml += '<strong isType="main" sort="' + key + '">' + this.data[key].Name + '(' + pushObj[key].length + '/' + this.data[key].Shops.length + ')</strong><span class="btn-del-shop" isType="main"  sort="' + key + '"></span>';

                pushHtml += '<span class="btn-sub" sort="' + key + '"></span>';
                for (var inKey in pushObj[key]) {
                    pushHtml += '<div class="sub_' + key + '_' + pushObj[key][inKey] + '"><strong isTpe="sub" sort="' + key + ',' + pushObj[key][inKey] + '">' + this.data[key].Shops[pushObj[key][inKey]].ShopName + '</strong><span class="btn-del-shop" isType="sub" sort="' + key + ',' + pushObj[key][inKey] + '"></span></div>';
                };
                pushHtml += '</div>';
            };
            this.pushContent.html(pushHtml);
        },
        isEvent: function () {
            var that = this;

            that.getContent.off('click').on('click', '.btn-sub', function () {
                var sort = $(this).attr('sort');
                if ($('.main_' + sort).hasClass('isOn')) {
                    $('.main_' + sort).removeClass('isOn');
                    that.data[sort].isOpen = false;
                   
                } else {
                    $('.main_' + sort).addClass('isOn');
                    that.data[sort].isOpen = true;
                };
            });

            that.pushContent.off('click').on('click', '.btn-sub', function () {
                var sort = $(this).attr('sort');
                if ($('.main_' + sort).hasClass('isOn')) {
                    $('.main_' + sort).removeClass('isOn');
                    that.data[sort].isOpen = false;
                } else {
                    $('.main_' + sort).addClass('isOn');
                    that.data[sort].isOpen = true;
                };
            });

            that.getContent.on('click', 'strong', function () {
                var sort = $(this).attr('sort');
                var isType = $(this).attr('isType');
                if (isType == 'main') {
                    if (that.getContent.find('.main_' + sort + ' div').length == that.getContent.find('.main_' + sort + ' div.isChecked').length) {
                        that.getContent.find('.main_' + sort + ',.main_' + sort + ' div').removeClass('isChecked');
                        that.data[sort].isCheck = false;
                        for (var key in that.data[sort].Shops) { that.data[sort].Shops[key].isCheck = false; };
                    } else {
                        that.getContent.find('.main_' + sort + ',.main_' + sort + ' div').addClass('isChecked');
                        that.data[sort].isCheck = true;
                        for (var key in that.data[sort].Shops) { that.data[sort].Shops[key].isCheck = true; };
                    };
                } else {
                    sort = sort.split(',');
                    if (that.getContent.find('.sub_' + sort[0] + '_' + sort[1]).hasClass('isChecked')) {
                        that.getContent.find('.sub_' + sort[0] + '_' + sort[1]).removeClass('isChecked');
                        that.data[sort[0]].Shops[sort[1]].isCheck = false;
                    } else {
                        that.getContent.find('.sub_' + sort[0] + '_' + sort[1]).addClass('isChecked');
                        that.data[sort[0]].Shops[sort[1]].isCheck = true;
                    };
                    if (that.getContent.find('.main_' + sort[0] + ' div.isChecked').length == 0) {
                        that.getContent.find('.main_' + sort[0]).removeClass('isChecked');
                        that.data[sort[0]].isCheck = false;
                    } else {
                        that.getContent.find('.main_' + sort[0]).addClass('isChecked');
                        if (that.getContent.find('.main_' + sort[0] + ' div.isChecked').length == that.getContent.find('.main_' + sort[0] + ' div').length) { that.data[sort[0]].isCheck = true; } else { that.data[sort[0]].isCheck = false; };
                    };
                };
            });

            $('.data-button-add span').unbind('click').bind('click', function () {
                if (that.getContent.find('div.isChecked').length == 0) { return false; };
                that.resetPushData();
                that.getHtml();
                that.pushHtml();
            });

            that.pushContent.on('click', '.btn-del-shop', function () {
                var isType = $(this).attr('isType');
                var sort = $(this).attr('sort');
                if (isType == 'main') {
                    that.data[sort[0]].isCheck = false;
                    for (var key in that.data[sort[0]].Shops) {
                        that.data[sort[0]].Shops[key].isCheck = false;
                    }
                } else {
                    sort = sort.split(',');
                    that.data[sort[0]].Shops[sort[1]].isCheck = false;
                    if (that.pushContent.find('.main_' + sort[0] + ' div').length >= 1) {
                        that.data[sort[0]].isCheck = false;
                    }
                };
                that.resetPushData();
                that.getHtml();
                that.pushHtml();
            });
        },
    };
    //getInfo.init();
    $.getInfo = getInfo;
})