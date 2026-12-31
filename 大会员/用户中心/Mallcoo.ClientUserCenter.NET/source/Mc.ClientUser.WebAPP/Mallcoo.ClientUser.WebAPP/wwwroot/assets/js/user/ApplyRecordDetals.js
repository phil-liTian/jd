;
var ApplyRecordDetals = function (id) {
    this.id = id;
    if (id > 0) {
        this.init();
    }
    else {
        // 参数错误
    }
}

function loadImage(url, callback) {
    var img = new Image(); //创建一个Image对象，实现图片的预下载
    img.onload = function () {
        img.onload = null;
        typeof callback==='function' && callback(img);
    }
    img.src = url;
}

ApplyRecordDetals.prototype = {
    init: function () {
        this.loadData();
        $("#revertupload").bind("click", this.Revoke)

    },
    loadData: function () {
        invokeAPI($SiteDomain_API + 'user/ApplyRecordDetals', { id: this.id }, {
            successCallback: function (res) {
                if (res.m != 1||res.d==null) {
                    $("#allscroll").hide();
                    lib.showError("数据不存在!");
                    setTimeout(function () {
                        app.gotoPage(domain + $mid + "/ApplyRecord");
                    }, 1000);
                }
                else {
                    var model = res.d;
                    switch (model.Status) {
                        case -1:// 驳回
                            $("#AuditNo").show();
                            $("#RejectedTxt").show();
                            $("#RejectedMsg").text(model.Reason);
                            break;
                        case 2:
                        case -2:
                        case 0: // 待审核
                            $("#AudiTunderway").show();
                            $("#Revoke").show();
                            break;
                        case 1://  已审核
                            $("#AuditYes").show();
                            $("#Amount").text(model.Bonus);
                            $("#GetPoints").show();
                            break;
                        default:
                    }
                    $("#UploadTime").html(util.dateFormat(model.CreateTime, "yyyy-MM-dd HH:mm:ss"));
                    if (model.PosTicketPhotoList != null && model.PosTicketPhotoList.length > 0) {
                        var tempArr = []
                        for (var i = 0, n = model.PosTicketPhotoList.length; i<n; i++) {
                            var img = $DynamicImagePath + $DynamicImgFolder + "/" + model.PosTicketPhotoList[i].replace(/\//g, '')
                            loadImage(img, (function(i,img){
                                return function(Image){
                                    var w = Image.width;
                                    var h = Image.height;
                                    tempArr[i] = "<figure itemprop='associatedMedia' itemscope><a href=" + img + " itemprop='contentUrl' data-size='" + w + 'x' + h + "'><img src=" + img + " itemprop='thumbnail' alt='Image description'/></a> </figure>";
                                    if(tempArr.length===n){
                                        $("#divApplyImg").html(tempArr.join(''));
                                        //图片放大初始化
                                        initPhotoSwipeFromDOM('.leadpics .my-gallery');
                                    }
                                }
                            })(i,img))
                        }
                    }
                }
            },
            errorCallback: function (res) {

            },
            showLoadingFun: function () { }
        });
    },
    Revoke: function () // 撤销
    {
        //alert(d.id);
        // app.gotoPage(domain + $mid + "/ApplyRecord?msgType=Revoke");

        lib.mcDialog('确定撤销？', '确定', function () {
            invokeAPI($SiteDomain_API + 'user/ApplyRecordRevoke', { MallID: $mid, id: d.id }, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        lib.showError("撤销成功");
                        setTimeout(function () {
                            app.gotoPage(domain + $mid + "/ApplyRecord");
                        }, 1000);
                    }
                }
            });
        }, '取消', function () { });
    }

}