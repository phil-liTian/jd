var buttonId = 6;//按钮id
var svgHtml = ''; //按钮icon svg
var menu = {
    init: function () {
        svgHtml += '<svg aria-hidden="true" style="position: absolute; width: 0; height: 0; overflow: hidden;" version="1.1" xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink">';
        svgHtml += '<symbol id="icon-ass" viewBox="0 0 32 32">';
        svgHtml += '<path d="M32 0l-32 10.909 16 5.031 5.091 16.060 10.909-32z"></path>';
        svgHtml += '</symbol>';
        //icon-picon{parkBtnList[i].ParkingButtonType} or icon-picon{parkBtnList[i].ParkingButtonType}_{parkBtnList[i].SubFunction.ID} 区分车牌缴费和扫码缴费
        //<!--车牌缴费svg-->
        svgHtml += '<symbol id="icon-picon0_6" viewBox="0 0 32 32">';
        svgHtml += '<path d="M25.857 17.761c-4.552 0-8.241 3.654-8.241 8.163 0 2.413 1.058 4.581 2.741 6.076h-17.125c-1.777 0-3.232-1.441-3.232-3.199v-25.601c0-1.76 1.455-3.2 3.232-3.2h19.393c1.777 0 3.232 1.44 3.232 3.2v14.561zM18.766 11.888h-1.772l2.257-3.708c0.049-0.081 0.059-0.179 0.031-0.281-0.042-0.16-0.174-0.313-0.351-0.411l-0.638-0.346c-0.304-0.165-0.672-0.125-0.798 0.082l-2.839 4.666h-4.102l-0.027-0.044-2.811-4.624c-0.125-0.203-0.5-0.243-0.794-0.080l-0.64 0.348c-0.177 0.096-0.308 0.25-0.352 0.409-0.028 0.103-0.017 0.202 0.032 0.282l2.258 3.708h-1.771c-0.347 0-0.63 0.275-0.63 0.614v0.703c0 0.338 0.283 0.612 0.63 0.612h5.165v3.707h-5.165c-0.347 0-0.63 0.274-0.63 0.612v0.703c0 0.337 0.283 0.613 0.63 0.613h5.165v3.614c0 0.339 0.282 0.613 0.629 0.613h0.726c0.347 0 0.628-0.274 0.628-0.613v-3.614h5.168c0.348 0 0.629-0.276 0.629-0.613v-0.703c0-0.336-0.281-0.612-0.629-0.612h-5.168v-3.707h5.168c0.348 0 0.629-0.274 0.629-0.612v-0.703c0.001-0.339-0.281-0.615-0.628-0.615zM25.857 32c-3.391 0-6.141-2.723-6.141-6.080s2.75-6.080 6.141-6.080c3.393 0 6.143 2.723 6.143 6.080s-2.75 6.080-6.143 6.080zM29.276 24.768c0-1.399-0.814-2.096-2.443-2.096h-3.304v6.895h1.516v-2.685h1.771c1.635 0 2.46-0.703 2.46-2.114zM25.205 25.774h1.447c0.438 0 0.754-0.080 0.959-0.239 0.194-0.158 0.3-0.414 0.3-0.765 0-0.347-0.105-0.604-0.309-0.746-0.203-0.156-0.521-0.238-0.95-0.238h-1.444v1.988h-0.003z"></path>';
        svgHtml += '</symbol>';
        //<!--扫码缴费svg-->
        svgHtml += '<symbol id="icon-picon0_7" viewBox="0 0 32 32">';
        svgHtml += '<path d="M4.571 20.57h-4.571v11.43h11.429v-4.57h-6.858v-6.86zM0 11.429h4.621v-6.858h6.808v-4.571h-11.429v11.429zM27.43 27.43h-6.857v4.57h11.427v-11.43h-4.57v6.86zM20.57 0v4.571h6.857v6.857h4.573v-11.428h-11.43zM24.889 18.311h-17.778v-4.622h17.778v4.622z"></path>';
        svgHtml += '</symbol>';
        //<!--车位寻车svg--><!--视频寻车svg-->
        svgHtml += '<symbol id="icon-picon2" viewBox="0 0 32 32">';
        svgHtml += '<path d="M31.29 27.759v0c0.953 0.958 0.953 2.531-0.024 3.514-0.465 0.479-1.064 0.729-1.686 0.729-0.6 0-1.221-0.25-1.687-0.729l-3.285-3.377c-2.596 2.1-5.858 3.353-9.409 3.353-8.388 0-15.202-7.002-15.202-15.625s6.813-15.625 15.202-15.625 15.202 7.002 15.202 15.625c0 3.193-0.931 6.159-2.53 8.623l3.419 3.512zM4.799 15.509c0 5.821 4.733 10.561 10.55 10.561 5.839 0 10.573-4.74 10.573-10.561 0-5.823-4.758-10.561-10.573-10.561-5.817 0-10.55 4.739-10.55 10.561z"></path>';
        svgHtml += '</symbol>';
        //<!--缴费记录svg-->
        svgHtml += '<symbol id="icon-picon6" viewBox="0 0 32 32">';
        svgHtml += '<path d="M27.063 3.198h-6.606c-0.665-1.856-2.401-3.2-4.457-3.2-2.055 0-3.793 1.344-4.457 3.2h-6.605c-1.739 0-3.161 1.44-3.161 3.201v22.403c0 1.759 1.422 3.2 3.161 3.2h22.126c1.738 0 3.16-1.441 3.16-3.2v-22.403c0-1.761-1.422-3.201-3.161-3.201zM16 3.198c0.868 0 1.58 0.72 1.58 1.601 0 0.879-0.712 1.6-1.58 1.6s-1.58-0.721-1.58-1.6c0-0.881 0.711-1.601 1.58-1.601zM17.58 25.602h-9.481v-3.202h9.481v3.202zM23.902 19.2h-15.803v-3.2h15.804v3.2zM19.16 12.8h-11.061v-3.201h11.061v3.201z"></path>';
        svgHtml += '</symbol>';
        //<!--车辆管理svg-->
        svgHtml += '<symbol id="icon-picon4" viewBox="0 0 32 32">';
        svgHtml += '<path d="M28.303 3.418c-0.356-1.062-1.353-1.818-2.525-1.818h-19.556c-1.172 0-2.15 0.757-2.524 1.818l-3.698 10.782v14.4c0 0.991 0.8 1.801 1.778 1.801h1.777c0.978 0 1.778-0.81 1.778-1.801v-1.8h21.333v1.8c0 0.991 0.8 1.801 1.777 1.801h1.778c0.979-0.001 1.779-0.81 1.779-1.801v-14.4l-3.697-10.782zM6.222 21.4c-1.475 0-2.666-1.207-2.666-2.7 0-1.494 1.191-2.7 2.666-2.7 1.476 0 2.667 1.206 2.667 2.7 0 1.493-1.191 2.7-2.667 2.7zM25.778 21.4c-1.476 0-2.667-1.207-2.667-2.7 0-1.494 1.191-2.7 2.667-2.7 1.475 0 2.665 1.206 2.665 2.7 0 1.493-1.19 2.7-2.665 2.7zM3.556 12.399l2.666-8.1h19.557l2.665 8.1h-24.888zM11.2 20.8h9.6v3.2h-9.6v-3.2z"></path>';
        svgHtml += '</symbol>';
        //<!--记车位svg-->
        svgHtml += '<symbol id="icon-picon1" viewBox="0 0 32 32">';
        svgHtml += '<path d="M25.213 25.654c0 3.506-5.642 6.346-12.606 6.346s-12.607-2.84-12.607-6.346c0-2.047 1.923-3.871 4.901-5.029l1.008 1.443c-1.702 0.714-2.758 1.697-2.758 2.792 0 2.189 4.24 3.967 9.455 3.967s9.454-1.777 9.454-3.967c0-1.095-1.055-2.078-2.757-2.792l1.009-1.443c2.978 1.158 4.901 2.982 4.901 5.029zM23.868 2.8h7.647v13.999h-9.56l-0.546-2.8h-7.648v9.799h-2.731v-23.798h12.292l0.546 2.8z"></path>';
        svgHtml += '</symbol>';
        //<!--自定义链接svg-->
        svgHtml += '<symbol id="icon-picon3" viewBox="0 0 32 32">';
        svgHtml += '<path d="M24.474 8.986c-1.88 0-3.654 0.732-4.923 1.999l-3.696 3.277-1.984 1.75h0.013l-3.514 3.123c-0.836 0.835-1.945 1.293-3.134 1.293-2.442 0-4.429-1.973-4.429-4.416s1.985-4.414 4.429-4.414c1.189 0 2.298 0.458 3.186 1.345l1.477 1.306 1.972-1.75-1.646-1.45c-1.331-1.332-3.11-2.064-4.989-2.064-3.892 0-7.053 3.16-7.053 7.026 0 3.867 3.161 7.027 7.053 7.027 1.879 0 3.657-0.732 4.923-1.999l3.696-3.266 0.013 0.013 1.971-1.775h-0.013l3.516-3.122c0.834-0.835 1.943-1.292 3.132-1.292 2.443 0 4.429 1.972 4.429 4.414 0 2.443-1.984 4.416-4.429 4.416-1.173 0-2.298-0.459-3.186-1.347l-1.49-1.318-1.972 1.748 1.657 1.464c1.333 1.32 3.097 2.051 4.989 2.051 3.893 0 7.053-3.146 7.053-7.026 0.001-3.878-3.159-7.013-7.051-7.013z"></path>';
        svgHtml += '</symbol>';
        //<!--扫一扫svg-->
        svgHtml += '<symbol id="icon-picon7" viewBox="0 0 32 32">';
        svgHtml += '<path d="M4.571 20.57h-4.571v11.43h11.429v-4.57h-6.858v-6.86zM0 11.429h4.621v-6.858h6.808v-4.571h-11.429v11.429zM27.43 27.43h-6.857v4.57h11.427v-11.43h-4.57v6.86zM20.57 0v4.571h6.857v6.857h4.573v-11.428h-11.43zM24.889 18.311h-17.778v-4.622h17.778v4.622z"></path>';
        svgHtml += '</symbol>';
         //<!--扫一扫icon-->
        svgHtml += '<symbol id="icon-scan" viewBox="0 0 32 32">';
        svgHtml += '<path d="M22.634 0h9.366v9.366h-1.906v-7.461h-7.46v-1.905zM9.084 0v1.905h-7.179v7.461h-1.905v-9.366h9.084zM22.634 32v-1.906h7.46v-7.458h1.906v9.364h-9.366zM9.084 32h-9.084v-9.364h1.905v7.458h7.179v1.906zM0.516 15.391l31.072 0.008v1.903l-31.072-0.083v-1.828z"></path>';
        svgHtml += '</symbol>';
        $(".wrap").append(svgHtml);
    },
    loadHomeMenu: function (res) {
        $("#homeMenu").empty();
        var btnName = "";
        var btnUrl = "";
        var btnIcon = "";
        var btnType = "";
        var btnId;
        var parkBtnList = res.d.ParkingButtonList;
        if (parkBtnList != null && parkBtnList.length > 0) {
            var btnurldata = parkBtnList.filter(function (item) { return (item.ButtonUrl != null && item.ButtonUrl.length > 0); });
            if (btnurldata != null && btnurldata.length > 0) {
                for (var i = 0; i < parkBtnList.length; i++) {
                    btnUrl = parkBtnList[i].ButtonUrl;
                    btnName = parkBtnList[i].ButtonShowName;
                    btnType = parkBtnList[i].ParkingButtonType;
                    btnId = parkBtnList[i].SubFunction.ID;

                    //console.log("ParkingButtonType=" + btnType + "   icon=" + parkBtnList[i].ButtonIcon);
                    var defIcon = buttonFunctionArray[btnType];
                    if (defIcon.indexOf(parkBtnList[i].ButtonIcon) > -1) {
                        //缴费 特殊处理
                        if (btnType == 0) {
                            btnIcon = '<svg class="icon icon-picon' + btnType + '_' + btnId + '"><use xlink:href="#icon-picon' + btnType + '_' + btnId + '"></use></svg>';
                        }
                        else {
                            btnIcon = '<svg class="icon icon-picon' + btnType + '"><use xlink:href="#icon-picon' + btnType + '"></use></svg>';
                        }
                    }
                    else {
                        btnIcon = '<i style="background-image:url(' + util.formatImgUrl(parkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>';
                    }

                    //btnIcon = '<i style="background-image:url(' + util.formatImgUrl(parkBtnList[i].ButtonIcon, 300, 300, 1, 60, '_raw') + ');"></i>'

                    if (parkBtnList[i].IsUsed) {
                        $("#homeMenu").append('<li class="footer_href' + (btnId == buttonId ? " cur" : " disabled") + '" data-href="' + btnUrl + '">' + btnIcon + '<p class="tit">' + btnName + '</p></li>');
                    }
                }
            }
        }
    },
    parkDetail: function (parkId, id, park) {
        if (park != null) {
            menu.loadHomeMenu(park);
            return false;
        }
        buttonId = id;
        var postData = {
            ParkID: parkId
        };

        invokeAPI($SiteDomain_API + "Park/ParkBaseInfoWithoutDesc", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    menu.loadHomeMenu(res);
                }
            },
            errorCallback: function (res) {

            }
        }, 1);
    }
}
menu.init();
//ParkingButtonDict 按钮code 对应默认icon
var buttonFunctionArray = [];
buttonFunctionArray["0"] = "mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png,mc/63/08/h8/e8-7e66-46b1-a1f2-f0b13479497b.png,mc/6b/04/ha/5e-8d6a-4339-87eb-b14af7117613.png";//车牌缴费|扫码缴费
//buttonFunctionArray["0"] = "mc/6d/01/ff/ff-1d41-4f12-a0b0-7ed84241caba.png";//扫码缴费
buttonFunctionArray["2"] = "mc/5a/q8/x0/8d-b559-4060-b6a2-8b472d49c865.png,mc/62/02/h1/57-aee9-4afb-a9b4-70780a488e86.png";//车位寻车|视频寻车
buttonFunctionArray["1"] = "mc/58/q6/x6/41-bac2-495b-b418-1d004b980637.png,mc/6a/03/ha/91-4c80-4aa4-923d-3cb43663edce.png";//记车位
buttonFunctionArray["4"] = "mc/52/ta/u2/09-c28f-44c9-9685-13d7e94ad73b.png,mc/69/03/hd/32-0ca4-4162-8960-ac01f8d8ddec.png";//车辆管理
buttonFunctionArray["3"] = "mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.jpg,mc/6b/00/hf/ed-9a5e-4b58-8666-018def3fed3c.png";//自定义链接
buttonFunctionArray["5"] = "";//预定车位
buttonFunctionArray["6"] = "mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png,mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png";//缴费记录
