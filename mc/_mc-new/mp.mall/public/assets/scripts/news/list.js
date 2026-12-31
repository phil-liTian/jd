;
var List = function () {
    var form = $('#formList');
    var formRank = $("#formRank");
    var gPageIndex = 1;


    /*排序相关*/
    var sortField = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("asc") > 0) {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        } else {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        }
        sortField = name;

        searchData();
    }

    //搜索
    var searchData = function (pageIndex) {
        gPageIndex = pageIndex || 1;

        var rqData = "title=" + $("#Title").val();
        //rqData += "&categoryID=" + $('#categoryID').val();
        rqData += "&jsFunc=searchData";
        rqData += "&pageIndex=" + gPageIndex;

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/News/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    //修改状态（删除）
    var changeStatus = function (newsId, status) {
        var rqData = "id=" + newsId + "&status=" + status;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/News/UpdateNewsStatus",
            success: function (res) {
                if (res != null && res != "") {
                    App.showTips(res.success ? "删除成功！" : res.err);
                    if (res.success) {
                        searchData(gPageIndex);
                    }
                }
            },
            error: function (res) {
                App.showTips("删除失败，请重试!");
            }
        });
    }
     
    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        formRank.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Rank: {
                    number: true,
                    required: true
                }
            },

            messages: {
                Rank: {
                    number: "请输入数字",
                    required: "请输入排序权重"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }

        });


        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData; 
            window.changeStatus = changeStatus; 
            window.toggleSort = toggleSort; 
            searchData();
        }
    };
}();