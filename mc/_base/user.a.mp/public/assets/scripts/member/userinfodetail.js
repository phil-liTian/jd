var Edit = function () {
    var form = $('#formInfo');
    var historyId = ''
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                CardTypeID: {
                    required: true,
                },
                Mobile: {
                    required: true,
                    //mobile: true,
                    isMobile: true,
                    MobileRepeat: $("#formInfo #ID").val() == "0" ? true : false
                },
                UserName: {
                    required: $("#UserName").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#UserName").attr("minlen")), parseInt($("#UserName").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                IDNum: {
                    required: $("#IDNum").attr("ismust") == "True" ? true : false,
                    isIDNum: $("#IDNum").val(),
                },
                Address: {
                    required: $("#Address").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Address").attr("minlen")), parseInt($("#Address").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Business: {
                    required: $("#Business").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Business").attr("minlen")), parseInt($("#Business").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Age: {
                    required: $("#Age").attr("ismust") == "True" ? true : false,
                    min: 1,
                    max: 100,
                    digits: true,
                    rangelength: [parseInt($("#Age").attr("minlen")), parseInt($("#Age").attr("maxlen"))],
                },
                Email: {
                    required: $("#Email").attr("ismust") == "True" ? true : false,
                    email: true,
                    rangelength: [parseInt($("#Email").attr("minlen")), parseInt($("#Email").attr("maxlen"))],
                },
                Wechat: {
                    required: $("#Wechat").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Wechat").attr("minlen")), parseInt($("#Wechat").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                Reference: {
                    required: $("#Reference").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#Reference").attr("minlen")), parseInt($("#Reference").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                InviteCode: {
                    required: $("#InviteCode").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#InviteCode").attr("minlen")), parseInt($("#InviteCode").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                ThirdCardNo: {
                    required: $("#ThirdCardNo").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#ThirdCardNo").attr("minlen")), parseInt($("#ThirdCardNo").attr("maxlen"))],
                    isSpecialCharacter: [1]
                },
                CarNO: {
                    required: $("#CarNO").attr("ismust") == "True" ? true : false,
                    rangelength: [parseInt($("#CarNO").attr("minlen")), parseInt($("#CarNO").attr("maxlen"))],
                    isSpecialCharacter: [1],
                    isVehicleNumber: [13]
                },

                Gender: {
                    required: $("#Gender").attr("ismust") == "True" ? true : false,
                },
                Education: {
                    required: $("#Education").attr("ismust") == "True" ? true : false,
                },
                Marital: {
                    required: $("#Marital").attr("ismust") == "True" ? true : false,
                },
                HasChildren: {
                    required: $("#HasChildren").attr("ismust") == "True" ? true : false,
                },
                Income: {
                    required: $("#Income").attr("ismust") == "True" ? true : false,
                },
                Conveyance: {
                    required: $("#Conveyance").attr("ismust") == "True" ? true : false,
                },
                IsPostal: {
                    required: $("#IsPostal").attr("ismust") == "True" ? true : false,
                },


                Birthday: {
                    required: $("#Birthday").attr("ismust") == "True" ? true : false
                },

                ChildrenCount: {
                    required: $("#ChildrenCount").attr("ismust") == "True" ? true : false,
                    digits: true,
                    rangelength: [parseInt($("#ChildrenCount").attr("minlen")), parseInt($("#ChildrenCount").attr("maxlen"))]
                },

                HobbyList: {
                    required: $("#HobbyList").attr("ismust") == "True" ? true : false,
                },
                FocusInfoList: {
                    required: $("#FocusInfoList").attr("ismust") == "True" ? true : false,
                },
                AcceptInfoTypeList: {
                    required: $("#AcceptInfoTypeList").attr("ismust") == "True" ? true : false,
                },
                ShoppingInterestList: {
                    required: $("#ShoppingInterestList").attr("ismust") == "True" ? true : false,
                },
                ActiveInterestList: {
                    required: $("#ActiveInterestList").attr("ismust") == "True" ? true : false,
                },

                ProvincialAreas: {
                    required: $("#ProvincialAreas").attr("ismust") == "True" ? true : false,
                },

                //Provinces: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},
                //Citys: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},
                //Districts: {
                //    required: $("#Provinces").attr("ismust") == "True" ? true : false,
                //},


                Remark1: {
                    required: $("#Remark1").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark1").attr("remarktype"), $("#Remark1").attr("minlen"), $("#Remark1").attr("maxlen"), $("#Remark1").attr("ismust")],
                    isNumber: [$("#Remark1").attr("remarktype"), $("#Remark1").attr("minlen"), $("#Remark1").attr("maxlen"), $("#Remark1").attr("ismust")],
                    isSpecialCharacter: [$("#Remark1").attr("remarktype")],
                    isVehicleNumber: [$("#Remark1").attr("remarktype")],
                },
                Remark2: {
                    required: $("#Remark2").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark2").attr("remarktype"), $("#Remark2").attr("minlen"), $("#Remark2").attr("maxlen"), $("#Remark2").attr("ismust")],
                    isNumber: [$("#Remark2").attr("remarktype"), $("#Remark2").attr("minlen"), $("#Remark2").attr("maxlen"), $("#Remark2").attr("ismust")],
                    isSpecialCharacter: [$("#Remark2").attr("remarktype")],
                    isVehicleNumber: [$("#Remark2").attr("remarktype")]
                },
                Remark3: {
                    required: $("#Remark3").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark3").attr("remarktype"), $("#Remark3").attr("minlen"), $("#Remark3").attr("maxlen"), $("#Remark3").attr("ismust")],
                    isNumber: [$("#Remark3").attr("remarktype"), $("#Remark3").attr("minlen"), $("#Remark3").attr("maxlen"), $("#Remark3").attr("ismust")],
                    isSpecialCharacter: [$("#Remark3").attr("remarktype")],
                    isVehicleNumber: [$("#Remark3").attr("remarktype")]
                },
                Remark4: {
                    required: $("#Remark4").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark4").attr("remarktype"), $("#Remark4").attr("minlen"), $("#Remark4").attr("maxlen"), $("#Remark4").attr("ismust")],
                    isNumber: [$("#Remark4").attr("remarktype"), $("#Remark4").attr("minlen"), $("#Remark4").attr("maxlen"), $("#Remark4").attr("ismust")],
                    isSpecialCharacter: [$("#Remark4").attr("remarktype")],
                    isVehicleNumber: [$("#Remark4").attr("remarktype")]
                },
                Remark5: {
                    required: $("#Remark5").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark5").attr("remarktype"), $("#Remark5").attr("minlen"), $("#Remark5").attr("maxlen"), $("#Remark5").attr("ismust")],
                    isNumber: [$("#Remark5").attr("remarktype"), $("#Remark5").attr("minlen"), $("#Remark5").attr("maxlen"), $("#Remark5").attr("ismust")],
                    isSpecialCharacter: [$("#Remark5").attr("remarktype")],
                    isVehicleNumber: [$("#Remark5").attr("remarktype")]
                },
                Remark6: {
                    required: $("#Remark6").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark6").attr("remarktype"), $("#Remark6").attr("minlen"), $("#Remark6").attr("maxlen"), $("#Remark6").attr("ismust")],
                    isNumber: [$("#Remark6").attr("remarktype"), $("#Remark6").attr("minlen"), $("#Remark6").attr("maxlen"), $("#Remark6").attr("ismust")],
                    isSpecialCharacter: [$("#Remark6").attr("remarktype")],
                    isVehicleNumber: [$("#Remark6").attr("remarktype")]
                },
                Remark7: {
                    required: $("#Remark7").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark7").attr("remarktype"), $("#Remark7").attr("minlen"), $("#Remark7").attr("maxlen"), $("#Remark7").attr("ismust")],
                    isNumber: [$("#Remark7").attr("remarktype"), $("#Remark7").attr("minlen"), $("#Remark7").attr("maxlen"), $("#Remark7").attr("ismust")],
                    isSpecialCharacter: [$("#Remark7").attr("remarktype")],
                    isVehicleNumber: [$("#Remark7").attr("remarktype")]
                },
                Remark8: {
                    required: $("#Remark8").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark8").attr("remarktype"), $("#Remark8").attr("minlen"), $("#Remark8").attr("maxlen"), $("#Remark8").attr("ismust")],
                    isNumber: [$("#Remark8").attr("remarktype"), $("#Remark8").attr("minlen"), $("#Remark8").attr("maxlen"), $("#Remark8").attr("ismust")],
                    isSpecialCharacter: [$("#Remark8").attr("remarktype")],
                    isVehicleNumber: [$("#Remark8").attr("remarktype")]
                },
                Remark9: {
                    required: $("#Remark9").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark9").attr("remarktype"), $("#Remark9").attr("minlen"), $("#Remark9").attr("maxlen"), $("#Remark9").attr("ismust")],
                    isNumber: [$("#Remark9").attr("remarktype"), $("#Remark9").attr("minlen"), $("#Remark9").attr("maxlen"), $("#Remark9").attr("ismust")],
                    isSpecialCharacter: [$("#Remark9").attr("remarktype")],
                    isVehicleNumber: [$("#Remark9").attr("remarktype")]
                },
                Remark10: {
                    required: $("#Remark10").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark10").attr("remarktype"), $("#Remark10").attr("minlen"), $("#Remark10").attr("maxlen"), $("#Remark10").attr("ismust")],
                    isNumber: [$("#Remark10").attr("remarktype"), $("#Remark10").attr("minlen"), $("#Remark10").attr("maxlen"), $("#Remark10").attr("ismust")],
                    isSpecialCharacter: [$("#Remark10").attr("remarktype")],
                    isVehicleNumber: [$("#Remark10").attr("remarktype")]
                },
                Remark11: {
                    required: $("#Remark11").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark11").attr("remarktype"), $("#Remark11").attr("minlen"), $("#Remark11").attr("maxlen"), $("#Remark11").attr("ismust")],
                    isNumber: [$("#Remark11").attr("remarktype"), $("#Remark11").attr("minlen"), $("#Remark11").attr("maxlen"), $("#Remark11").attr("ismust")],
                    isSpecialCharacter: [$("#Remark11").attr("remarktype")],
                    isVehicleNumber: [$("#Remark11").attr("remarktype")]
                },
                Remark12: {
                    required: $("#Remark12").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark12").attr("remarktype"), $("#Remark12").attr("minlen"), $("#Remark12").attr("maxlen"), $("#Remark12").attr("ismust")],
                    isNumber: [$("#Remark12").attr("remarktype"), $("#Remark12").attr("minlen"), $("#Remark12").attr("maxlen"), $("#Remark12").attr("ismust")],
                    isSpecialCharacter: [$("#Remark12").attr("remarktype")],
                    isVehicleNumber: [$("#Remark12").attr("remarktype")]
                },
                Remark13: {
                    required: $("#Remark13").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark13").attr("remarktype"), $("#Remark13").attr("minlen"), $("#Remark13").attr("maxlen"), $("#Remark13").attr("ismust")],
                    isNumber: [$("#Remark13").attr("remarktype"), $("#Remark13").attr("minlen"), $("#Remark13").attr("maxlen"), $("#Remark13").attr("ismust")],
                    isSpecialCharacter: [$("#Remark13").attr("remarktype")],
                    isVehicleNumber: [$("#Remark13").attr("remarktype")]
                },
                Remark14: {
                    required: $("#Remark14").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark14").attr("remarktype"), $("#Remark14").attr("minlen"), $("#Remark14").attr("maxlen"), $("#Remark14").attr("ismust")],
                    isNumber: [$("#Remark14").attr("remarktype"), $("#Remark14").attr("minlen"), $("#Remark14").attr("maxlen"), $("#Remark14").attr("ismust")],
                    isSpecialCharacter: [$("#Remark14").attr("remarktype")],
                    isVehicleNumber: [$("#Remark14").attr("remarktype")]
                },
                Remark15: {
                    required: $("#Remark15").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark15").attr("remarktype"), $("#Remark15").attr("minlen"), $("#Remark15").attr("maxlen"), $("#Remark15").attr("ismust")],
                    isNumber: [$("#Remark15").attr("remarktype"), $("#Remark15").attr("minlen"), $("#Remark15").attr("maxlen"), $("#Remark15").attr("ismust")],
                    isSpecialCharacter: [$("#Remark15").attr("remarktype")],
                    isVehicleNumber: [$("#Remark15").attr("remarktype")]
                },
                Remark16: {
                    required: $("#Remark16").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark16").attr("remarktype"), $("#Remark16").attr("minlen"), $("#Remark16").attr("maxlen"), $("#Remark16").attr("ismust")],
                    isNumber: [$("#Remark16").attr("remarktype"), $("#Remark16").attr("minlen"), $("#Remark16").attr("maxlen"), $("#Remark16").attr("ismust")],
                    isSpecialCharacter: [$("#Remark16").attr("remarktype")],
                    isVehicleNumber: [$("#Remark16").attr("remarktype")]
                },
                Remark17: {
                    required: $("#Remark17").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark17").attr("remarktype"), $("#Remark17").attr("minlen"), $("#Remark17").attr("maxlen"), $("#Remark17").attr("ismust")],
                    isNumber: [$("#Remark17").attr("remarktype"), $("#Remark17").attr("minlen"), $("#Remark17").attr("maxlen"), $("#Remark17").attr("ismust")],
                    isSpecialCharacter: [$("#Remark17").attr("remarktype")],
                    isVehicleNumber: [$("#Remark17").attr("remarktype")]
                },
                Remark18: {
                    required: $("#Remark18").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark18").attr("remarktype"), $("#Remark18").attr("minlen"), $("#Remark18").attr("maxlen"), $("#Remark18").attr("ismust")],
                    isNumber: [$("#Remark18").attr("remarktype"), $("#Remark18").attr("minlen"), $("#Remark18").attr("maxlen"), $("#Remark18").attr("ismust")],
                    isSpecialCharacter: [$("#Remark18").attr("remarktype")],
                    isVehicleNumber: [$("#Remark18").attr("remarktype")]
                },
                Remark19: {
                    required: $("#Remark19").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark19").attr("remarktype"), $("#Remark19").attr("minlen"), $("#Remark19").attr("maxlen"), $("#Remark19").attr("ismust")],
                    isNumber: [$("#Remark19").attr("remarktype"), $("#Remark19").attr("minlen"), $("#Remark19").attr("maxlen"), $("#Remark19").attr("ismust")],
                    isSpecialCharacter: [$("#Remark19").attr("remarktype")],
                    isVehicleNumber: [$("#Remark19").attr("remarktype")]
                },
                Remark20: {
                    required: $("#Remark20").attr("ismust") == "True" ? true : false,
                    isText: [$("#Remark20").attr("remarktype"), $("#Remark20").attr("minlen"), $("#Remark20").attr("maxlen"), $("#Remark20").attr("ismust")],
                    isNumber: [$("#Remark20").attr("remarktype"), $("#Remark20").attr("minlen"), $("#Remark20").attr("maxlen"), $("#Remark20").attr("ismust")],
                    isSpecialCharacter: [$("#Remark20").attr("remarktype")],
                    isVehicleNumber: [$("#Remark20").attr("remarktype")]
                },

            },
            messages: {
                CardTypeID: {
                    required: "请选择会员卡",
                },
                Mobile: {
                    required: "请输入手机号码",
                    //mobile: "手机号码格式不正确",
                    isMobile: "手机号码格式不正确",
                    MobileRepeat: "该手机号已存在"
                },

                UserName: {
                    required: "请输入用户名",
                    rangelength: "请输入" + parseInt($("#UserName").attr("minlen")) + "到" + parseInt($("#UserName").attr("maxlen")) + "个字符"
                },
                IDNum: {
                    required: "请输入身份证号码",
                    isIDNum: "身份证不正确"
                },
                Address: {
                    required: "请输入详细地址",
                    rangelength: "请输入" + parseInt($("#Address").attr("minlen")) + "到" + parseInt($("#Address").attr("maxlen")) + "个字符"
                },
                Business: {
                    required: "请输入职业",
                    rangelength: "请输入" + parseInt($("#Business").attr("minlen")) + "到" + parseInt($("#Business").attr("maxlen")) + "个字符"
                },
                Age: {
                    required: "请输入年龄",
                    min: "请输入大于0的整数",
                    max: "请输入小于100的整数",
                    digits: "请输入整数",
                    rangelength: "请输入" + parseInt($("#Age").attr("minlen")) + "到" + parseInt($("#Age").attr("maxlen")) + "个字符"
                },
                Email: {
                    required: "请输入邮箱",
                    email: "邮箱格式不正确",
                    rangelength: "请输入" + parseInt($("#Email").attr("minlen")) + "到" + parseInt($("#Email").attr("maxlen")) + "个字符"
                },
                Wechat: {
                    required: "请输入微信号",
                    rangelength: "请输入" + parseInt($("#Wechat").attr("minlen")) + "到" + parseInt($("#Wechat").attr("maxlen")) + "个字符"
                },
                Reference: {
                    required: "请输入推荐人",
                    rangelength: "请输入" + parseInt($("#Reference").attr("minlen")) + "到" + parseInt($("#Reference").attr("maxlen")) + "个字符"
                },
                InviteCode: {
                    required: "请输入授权码",
                    rangelength: "请输入" + parseInt($("#InviteCode").attr("minlen")) + "到" + parseInt($("#InviteCode").attr("maxlen")) + "个字符"
                },
                ThirdCardNo: {
                    required: "请输入第三方卡号",
                    rangelength: "请输入" + parseInt($("#ThirdCardNo").attr("minlen")) + "到" + parseInt($("#ThirdCardNo").attr("maxlen")) + "个字符"
                },
                CarNO: {
                    required: "请输入车牌号",
                    rangelength: "请输入" + parseInt($("#CarNO").attr("minlen")) + "到" + parseInt($("#CarNO").attr("maxlen")) + "个字符"
                },

                Gender: {
                    required: "请选择性别",
                },
                Education: {
                    required: "请选择学历",
                },
                Marital: {
                    required: "请选择婚姻状况",
                },
                HasChildren: {
                    required: "请选择是否有子女",
                },
                Income: {
                    required: "请选择收入范围",
                },
                Conveyance: {
                    required: "请选择交通工具",
                },
                IsPostal: {
                    required: "请选择是否接受邮递",
                },

                Birthday: {
                    required: "请选择生日"
                },

                ChildrenCount: {
                    required: "请输入子女个数",
                    digits: "格式不正确",
                    rangelength: "请输入" + parseInt($("#ChildrenCount").attr("minlen")) + "到" + parseInt($("#ChildrenCount").attr("maxlen")) + "个字符"
                },

                HobbyList: {
                    required: "请选择业余爱好",
                },
                FocusInfoList: {
                    required: "请选择关注信息",
                },
                AcceptInfoTypeList: {
                    required: "请选择接收信息方式",
                },
                ShoppingInterestList: {
                    required: "请选择购物喜好",
                },
                ActiveInterestList: {
                    required: "请选择活动喜好",
                },

                ProvincialAreas: {
                    required: "请选择省市区",
                },

                //Provinces: {
                //    required: "请选择省份",
                //},
                //Citys: {
                //    required: "请选择城市",
                //},
                //Districts: {
                //    required: "请选择区县",
                //},

                Remark1: {
                    required: "请输入备注1",
                },
                Remark2: {
                    required: "请输入备注2",
                },
                Remark3: {
                    required: "请输入备注3",
                },
                Remark4: {
                    required: "请输入备注4",
                },
                Remark5: {
                    required: "请输入备注5",
                },
                Remark6: {
                    required: "请输入备注6",
                },
                Remark7: {
                    required: "请输入备注7",
                },
                Remark8: {
                    required: "请输入备注8",
                },
                Remark9: {
                    required: "请输入备注9",
                },
                Remark10: {
                    required: "请输入备注10",
                },
                Remark11: {
                    required: "请输入备注11",
                },
                Remark12: {
                    required: "请输入备注12",
                },
                Remark13: {
                    required: "请输入备注13",
                },
                Remark14: {
                    required: "请输入备注14",
                },
                Remark15: {
                    required: "请输入备注15",
                },
                Remark16: {
                    required: "请输入备注16",
                },
                Remark17: {
                    required: "请输入备注17",
                },
                Remark18: {
                    required: "请输入备注18",
                },
                Remark19: {
                    required: "请输入备注19",
                },
                Remark20: {
                    required: "请输入备注20",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-9'));
            },

            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $('.date-picker').datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            language: 'cn',
        }).on("change", function (ev) {
            if ($("#zsskTimeEnd").val() != "" && $("#zsskTimeStart").val() != "") {

                var start = moment($("#zsskTimeStart").val(), 'YYYY-MM-DD');
                var end = moment($("#zsskTimeEnd").val(), 'YYYY-MM-DD');

                if (!start.isValid() || !end.isValid()) {
                    App.showTips('请确保输入的日期格式正确！');
                    return;
                }

                // 只变动年月，日期不变。如果日期不存在，则默认取月底最后一天
                var startTime = moment($("#zsskTimeStart").val()).add(3, "months").valueOf();
                var endTime = moment($("#zsskTimeEnd").val()).valueOf();

                if (endTime > startTime) {
                    App.showTips('开始日期和结束日期之间的时间间隔不得超过3个月！');
                    $("#zsskTimeEnd").val("");
                }
           }
        });
        

        InitProCityDistrict();

        $('#zsskHuiDouListSearch').click(function () {
            zsskHuiDouListSearch();
        });
        
    }

    var InitProCityDistrict = function () {
        
        ////////////////////////////////////Start Code/////////////////////////////////////////

        if ($("#diyProvinces_1").val() !== undefined) {
            diyinit($("#diyProvinces_1").val(), "diyCity", 1);
            diyinit($("#diyCitys_1").val(), "diyDistrict", 1);
        }

        if ($("#diyProvinces_2").val() !== undefined) {
            diyinit($("#diyProvinces_2").val(), "diyCity", 2);
            diyinit($("#diyCitys_2").val(), "diyDistrict", 2);
        }

        if ($("#diyProvinces_3").val() !== undefined) {
            diyinit($("#diyProvinces_3").val(), "diyCity", 3);
            diyinit($("#diyCitys_3").val(), "diyDistrict", 3);
        }

        if ($("#diyProvinces_4").val() !== undefined) {
            diyinit($("#diyProvinces_4").val(), "diyCity", 4);
            diyinit($("#diyCitys_4").val(), "diyDistrict", 4);
        }

        if ($("#diyProvinces_5").val() !== undefined) {
            diyinit($("#diyProvinces_5").val(), "diyCity", 5);
            diyinit($("#diyCitys_5").val(), "diyDistrict", 5);
        }

        if ($("#diyProvinces_6").val() !== undefined) {
            diyinit($("#diyProvinces_6").val(), "diyCity", 6);
            diyinit($("#diyCitys_6").val(), "diyDistrict", 6);
        }

        if ($("#diyProvinces_7").val() !== undefined) {
            diyinit($("#diyProvinces_7").val(), "diyCity", 7);
            diyinit($("#diyCitys_7").val(), "diyDistrict", 7);
        }

        if ($("#diyProvinces_8").val() !== undefined) {
            diyinit($("#diyProvinces_8").val(), "diyCity", 8);
            diyinit($("#diyCitys_8").val(), "diyDistrict", 8);
        }

        if ($("#diyProvinces_9").val() !== undefined) {
            diyinit($("#diyProvinces_9").val(), "diyCity", 9);
            diyinit($("#diyCitys_9").val(), "diyDistrict", 9);
        }

        if ($("#diyProvinces_10").val() !== undefined) {
            diyinit($("#diyProvinces_10").val(), "diyCity", 10);
            diyinit($("#diyCitys_10").val(), "diyDistrict", 10);
        }

        if ($("#diyProvinces_11").val() !== undefined) {
            diyinit($("#diyProvinces_11").val(), "diyCity", 11);
            diyinit($("#diyCitys_11").val(), "diyDistrict", 11);
        }

        if ($("#diyProvinces_12").val() !== undefined) {
            diyinit($("#diyProvinces_12").val(), "diyCity", 12);
            diyinit($("#diyCitys_12").val(), "diyDistrict", 12);
        }

        if ($("#diyProvinces_13").val() !== undefined) {
            diyinit($("#diyProvinces_13").val(), "diyCity", 13);
            diyinit($("#diyCitys_13").val(), "diyDistrict", 13);
        }

        if ($("#diyProvinces_14").val() !== undefined) {
            diyinit($("#diyProvinces_14").val(), "diyCity", 14);
            diyinit($("#diyCitys_14").val(), "diyDistrict", 14);
        }

        if ($("#diyProvinces_15").val() !== undefined) {
            diyinit($("#diyProvinces_15").val(), "diyCity", 15);
            diyinit($("#diyCitys_15").val(), "diyDistrict", 15);
        }

        if ($("#diyProvinces_16").val() !== undefined) {
            diyinit($("#diyProvinces_16").val(), "diyCity", 16);
            diyinit($("#diyCitys_16").val(), "diyDistrict", 16);
        }

        if ($("#diyProvinces_17").val() !== undefined) {
            diyinit($("#diyProvinces_17").val(), "diyCity", 17);
            diyinit($("#diyCitys_17").val(), "diyDistrict", 17);
        }

        if ($("#diyProvinces_18").val() !== undefined) {
            diyinit($("#diyProvinces_18").val(), "diyCity", 18);
            diyinit($("#diyCitys_18").val(), "diyDistrict", 18);
        }

        if ($("#diyProvinces_19").val() !== undefined) {
            diyinit($("#diyProvinces_19").val(), "diyCity", 19);
            diyinit($("#diyCitys_19").val(), "diyDistrict", 19);
        }

        if ($("#diyProvinces_20").val() !== undefined) {
            diyinit($("#diyProvinces_20").val(), "diyCity", 20);
            diyinit($("#diyCitys_20").val(), "diyDistrict", 20);
        }

        ////////////////////////////////////End Code//////////////////////////////////////////

        if ($("#Provinces_0").val() !== undefined) {
            init($("#Provinces_0").val(), "City", 0);
            init($("#Citys_0").val(), "District", 0);
        }

        if ($("#Provinces_1").val() !== undefined) {
            init($("#Provinces_1").val(), "City", 1);
            init($("#Citys_1").val(), "District", 1);
        }
        if ($("#Provinces_2").val() !== undefined) {
            init($("#Provinces_2").val(), "City", 2);
            init($("#Citys_2").val(), "District", 2);
        }
        if ($("#Provinces_3").val() !== undefined) {
            init($("#Provinces_3").val(), "City", 3);
            init($("#Citys_3").val(), "District", 3);
        }
        if ($("#Provinces_4").val() !== undefined) {
            init($("#Provinces_4").val(), "City", 4);
            init($("#Citys_4").val(), "District", 4);
        }
        if ($("#Provinces_5").val() !== undefined) {
            init($("#Provinces_5").val(), "City", 5);
            init($("#Citys_5").val(), "District", 5);
        }
        if ($("#Provinces_6").val() !== undefined) {
            init($("#Provinces_6").val(), "City", 6);
            init($("#Citys_6").val(), "District", 6);
        }
        if ($("#Provinces_7").val() !== undefined) {
            init($("#Provinces_7").val(), "City", 7);
            init($("#Citys_7").val(), "District", 7);
        }
        if ($("#Provinces_8").val() !== undefined) {
            init($("#Provinces_8").val(), "City", 8);
            init($("#Citys_8").val(), "District", 8);
        }
        if ($("#Provinces_9").val() !== undefined) {
            init($("#Provinces_9").val(), "City", 9);
            init($("#Citys_9").val(), "District", 9);
        }
        if ($("#Provinces_10").val() !== undefined) {
            init($("#Provinces_10").val(), "City", 10);
            init($("#Citys_10").val(), "District", 10);
        }
        if ($("#Provinces_11").val() !== undefined) {
            init($("#Provinces_11").val(), "City", 11);
            init($("#Citys_11").val(), "District", 11);
        }
        if ($("#Provinces_12").val() !== undefined) {
            init($("#Provinces_12").val(), "City", 12);
            init($("#Citys_12").val(), "District", 12);
        }
        if ($("#Provinces_13").val() !== undefined) {
            init($("#Provinces_13").val(), "City", 13);
            init($("#Citys_13").val(), "District", 13);
        }
        if ($("#Provinces_14").val() !== undefined) {
            init($("#Provinces_14").val(), "City", 14);
            init($("#Citys_14").val(), "District", 14);
        }
        if ($("#Provinces_15").val() !== undefined) {
            init($("#Provinces_15").val(), "City", 15);
            init($("#Citys_15").val(), "District", 15);
        }
        if ($("#Provinces_16").val() !== undefined) {
            init($("#Provinces_16").val(), "City", 16);
            init($("#Citys_16").val(), "District", 16);
        }
        if ($("#Provinces_17").val() !== undefined) {
            init($("#Provinces_17").val(), "City", 17);
            init($("#Citys_17").val(), "District", 17);
        }
        if ($("#Provinces_18").val() !== undefined) {
            init($("#Provinces_18").val(), "City", 18);
            init($("#Citys_18").val(), "District", 18);
        }
        if ($("#Provinces_19").val() !== undefined) {
            init($("#Provinces_19").val(), "City", 19);
            init($("#Citys_19").val(), "District", 19);
        }
        if ($("#Provinces_20").val() !== undefined) {
            init($("#Provinces_20").val(), "City", 20);
            init($("#Citys_20").val(), "District", 20);
        }
    };

    var init = function (parentid, obj, index) {
        var optionStr = "";
        var childName = $("#" + obj + "_" + index).val();

        var postData = {
            parentId: parentid
        };
        if (childName !== "") {
            $("#s2id_" + obj + "s_" + index).find('.select2-chosen').text(childName);
        }
        if(!parentid){
            return false;
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
            success: function (res) {
                if (res !== null && res !== "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == childName) {
                                optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                $("#" + obj + "_" + index).val(item.Name);
                                $("#" + obj + "ID_" + index).val(item.Id);
                            } else {
                                optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                            }
                            $("#" + obj + "s_" + index).html(optionStr);
                        });
                }
            }
        });
    };

    var diyinit = function (code, obj, index) {
        var optionStr = "";
        var childName = $("#" + obj + "_" + index).val();

        var postData = {};
        if (obj == "diyCity") {
            postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_" + index).val(),
                name: "Remark" + index,
                subcode: "",
                level: 1
            };
        } else {
            postData = {
                mid: $("#mallID").val(),
                code: $("#diyProvinces_" + index).val(),
                name: "Remark" + index,
                subcode: $("#diyCitys_" + index).val(),
                level: 2
            };
        }

        if (childName !== "") {
            $("#s2id_" + obj + "s_" + index).find('.select2-chosen').text(childName);
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetOptionsListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List, function (i, item) {
                        if (item.Name == childName) {
                            optionStr += "<option value='" + item.Code + "' selected>" + item.Name + "</option>";
                            $("#" + obj + "_" + index).val(item.Name);
                            $("#" + obj + "ID_" + index).val(item.Code);
                        }
                        else {
                            optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                        }
                        $("#" + obj + "s_" + index).html(optionStr);
                    });
                }
            }
        });
    }


    //编辑会员等级
    var doChangeRank = function() {
        var postData = {
            id: $("#formInfo #ID").val(),
            mallid: $("#mallID").val(),
            cardtypeid: $("#r_cardTypeID").val(),
            cardtype: $("#r_cardTypeID").find("option:selected").text()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Member/ChangeCardType"),
            success: function(res) {
                if (res !== null && res !== "") {
                    if (res.success) {
                        App.showTips(res.success ? "会员等级修改成功！" : res.Message);
                        $("#divShowRank").modal("hide");
                        if ($("#edittag").val() == "edit") {
                            JumpUrl("/Member/MallMemberDetail/" +
                                $("#formInfo #ID").val() +
                                "?mallID=" +
                                $("#mallID").val());
                        } else {
                            window.location.reload();
                        }
                    } else {
                        App.showTips(res.Message);
                    }
                }
            },
            error: function(res) {
                App.showTips('修改失败，请重试!');
            }
        });
    };

    //执行启用操作
    var changeEnabledStatus = function(id) {
        $('#divEnabled').modal('show');        
        $("#btnEnabled").unbind().bind("click",
            (function() {
                var rqData = {
                    id: id,
                    mallID:$("#mallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_User"),
                    success: function(res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function() {
                                    window.location.reload();
                                },
                                3000);
                        } else {
                            window.location.reload();
                        }

                    },
                    error: function(res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));

        $("#btnEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeEnabledStatus_All?mallId=" + $("#mallID").val()),
                    success: function (res) {
                        App.showTips(res.success ? "恢复成功！" : res.Message);
                        if (!res.success) {
                            setTimeout(function () {
                                window.location.reload();
                            },
                                3000);
                        } else {
                            window.location.reload();
                        }

                    },
                    error: function (res) {
                        App.showTips('恢复失败，请重试!');
                    }
                });
            }));
    };

    //执行禁用操作
    var changeDisabledStatus = function(id) {
        $('#divEnabled').modal('show');
        $("#btnEnabled").unbind().bind("click",
            (function() {
                var rqData = {
                    id: id,
                    mallID: $("#mallID").val(),
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_User"),
                    success: function(res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        window.location.href = mpGlobalUtils.createPageRoutePath( "/Member/UserInfoDetail?userid=" + $("#UID").val() +"&mallID=" + $("#mallID").val());
                        //window.location.reload();
                    },
                    error: function(res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
        $("#btnEnabledAll").unbind().bind("click",
            (function () {
                var rqData = {
                    id: id,
                    remark: escape($("#UpdateUserStatusRemark").val())
                };

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: mpGlobalUtils.createRequestPath("/Member/ChangeDisabledStatus_All?mallId=" + $("#mallID").val()),
                    success: function (res) {
                        App.showTips(res.success ? "冻结成功！" : res.Message);
                        window.location.href = mpGlobalUtils.createPageRoutePath( "/Member/UserInfoDetail?userid=" + $("#UID").val() +"&mallID=" + $("#mallID").val());
                        //window.location.reload();
                    },
                    error: function (res) {
                        App.showTips('冻结失败，请重试!');
                    }
                });
            }));
    };

    var changeStatus = function() {
        var id = $("#ID").val();
        var tag = $("#memberStatus").val();
        if (tag == 1) {
            changeDisabledStatus(id);
        } else {
            changeEnabledStatus(id);
        }
    };

    var ulTabsClick = function (obj) {
        var index = $(obj).attr("data-index");
        $("li[name='liTab']").removeClass("active");
        $(obj).addClass("active");
        $("div[name='divContent']").hide();
        $("#divContent" + index).show();
    }

    //积分历史列表
    var offsetTops = 1050;
    var pageIndex = 2;
    var searchBonusData = function () {
        pageIndex = pageIndex || 2;

        var rqData = "mallid=" + $('#mallID').val();
        rqData += "&uid=" + $('#UID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;

        //var pageContent = $('#bonusTable').closest('.portlet');
        var pageContent = $('#bonusTable');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GetBonusHistoryListByUser"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    var bonusStr = "";
                    for (var i = 0; i < res.data.length; i++) {

                        bonusStr += "<tr class='tableTheadTbodyTr'><td>"+res.data[i].MallName+"</td><td>" + res.data[i].BonusTime + "</td><td>" + res.data[i].BonusType + "</td><td>" + res.data[i].Desc + "</td><td>" + res.data[i].Bonus + "</td></tr>";
                    }

                    if (bonusStr != "") {
                        //$("#bonusTable tbody").addClass("tableTbody");
                        //$("#bonusTable thead").addClass("tableThead");
                        //$("#bonusTable thead").addClass("tableTheadTbodyTr");
                        $("#bonusTable tbody tr").addClass("tableTheadTbodyTr");

                        $("#bonusTable tbody").append(bonusStr);
                        //$("#bonusTable tbody").scrollTop($("#bonusTable tbody tr:last").offset().top);
                    }

                    if (res.data.length < 20) {
                        $("#bonusTable tfoot tr td").text("已加载全部数据....");
                    }

                    //$("html,body").animate({ scrollTop: offsetTops }, 0);
                    $("#bonusTable tbody").animate({ scrollTop: offsetTops }, 0);

                    pageIndex += 1;
                    offsetTops += 700;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var refreshMallCardBonus = function () {
        var rqData = {
            mallID: $("#mallID").val(),
            userID: $("#UID").val()
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GetMallCard"),
            success: function (res) {
                if (res != null) {
                    if (res.success) {
                        window.location.reload();
                        //$("#MallCardBonus").text(res.data.Data.Bonus);
                    } else {
                        App.showTips('刷新失败，请重试。失败原因：' + res.msg);
                    }
                } else {
                    App.showTips('刷新失败，请重试!');
                }
            },
            error: function (res) {
                App.showTips('刷新失败，请重试!');
            }
        });
    }

    var searchUserInfoChangeHistoryData = function (userInfoPageIndex) {
        userInfoPageIndex = userInfoPageIndex || 1;

        var rqData = "mallid=" + $('#mallID').val();
        rqData += "&userid=" + $('#UID').val();
        rqData += "&pageIndex=" + userInfoPageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchUserInfoChangeHistoryData";

        var pageContent = $('#bonusTable').closest('.portlet');
        var pageContent = $('#UserInfoChangeHistoryList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/UserInfoChangeHistoryListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    // $('#UserInfoChangeHistoryList').html(res);
                    const { List, PageIndex, PageSize, TotalCount } = res.Data
                    const _data = {
                        list: List,
                        totalCount: TotalCount,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                    }

                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'UserInfoChangeHistoryList',
                        templateId: 'b-template',
                        data: _data
                    });

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: userInfoPageIndex || _data.pageIndex,
                        pageSize: _data.pageSize || 10,
                        totalPageCount:_data.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.searchUserInfoChangeHistoryData({0})"
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var selUserInfoChangeHistory = function ( pageIndex, id) {
        if (id) {
            $('#historyId').val(id)
        }
        pageIndex = pageIndex || 1;
        var rqData = "mallid=" + $('#mallID').val();
        rqData += "&userid=" + $('#UID').val();
        rqData += "&historyid=" + $('#historyId').val();

        var pageContent = $('#UserInfoChangeHistoryList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/UserInfoChangeHistoryDetail"),
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divUserInfoChangeDetail").modal('show');
                if (res.success) {
                    // $('#UserInfoChangeHistList').html(res);
                    const { List, PageIndex, PageSize, TotalCount }  = res.Data
                    const _data = {
                        list: List,
                        totalCount: TotalCount,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                    }
                    console.log(111, _data)
                    // 渲染搜索表单区域
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'UserInfoChangeHistList',
                        templateId: 'c-template',
                        data: _data
                    });

                    // 初始化分页组件
                    $("#detail_pager").mcPager({
                        pageIndex: pageIndex || _data.pageIndex,
                        pageSize: _data.pageSize || 10,
                        totalPageCount: _data.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "Edit.selUserInfoChangeHistory({0})"
                    });

                    $("#divUserInfoChangeDetail").modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var zsskHuiDouListSearch = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "mallid=" + $('#mallID').val();
        rqData += "&userid=" + $('#UID').val();
        rqData += "&startTime=" + $('#zsskTimeStart').val();
        rqData += "&endTime=" + $('#zsskTimeEnd').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=zsskHuiDouListSearch";

        //var pageContent = $('#bonusTable').closest('.portlet');
        var pageContent = $('#ZsskHuiDouList');
        App.blockUI(pageContent, false);

        // MpService 中缺少此接口，暂时保留 $.ajax 调用
        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Bonus/ZsskHuiDouListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#ZsskHuiDouList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    var checkboxClick = function (name) {
        var list = [];
        $("#" + name + "s input:checkbox:checked").each(function () {
            list.push($(this).val());
        });
        if ($("#" + name + "s").attr("isPre") == 1) {
            $("#" + name + "List").val(list.join(','));
        } else {
            $("#" + name).val(list.join(','));
        }
    }

    return {
        init: function (isShop) {
            handleForm();
            searchUserInfoChangeHistoryData();
            // window.changeStatus = changeStatus;
            // window.ulTabsClick = ulTabsClick;
            // window.searchBonusData = searchBonusData;
            // window.refreshMallCardBonus = refreshMallCardBonus;
            // window.searchUserInfoChangeHistoryData = searchUserInfoChangeHistoryData;
            // window.zsskHuiDouListSearch = zsskHuiDouListSearch;
            // window.selUserInfoChangeHistory = selUserInfoChangeHistory;
        },
        ulTabsClick: ulTabsClick,
        searchUserInfoChangeHistoryData: searchUserInfoChangeHistoryData,
        changeStatus: changeStatus,
        searchBonusData: searchBonusData,
        refreshMallCardBonus: refreshMallCardBonus,
        zsskHuiDouListSearch: zsskHuiDouListSearch,
        selUserInfoChangeHistory: selUserInfoChangeHistory,
        checkboxClick: checkboxClick
    };
}();