// edit
var Edit = function () {
    var form = $('#formInfo');
    var _mallID = $("#MallID").val();
    var _ID = $("#ID").val();
    //实体
    var model = {};
    //当前生效配置
    var activeModel = null;
    var _isPosting = false;//是否正在提交，防js重复提交
    var curStep = 0;//当前步骤：1|选择模权，2|导航（侧边栏），3|滚屏
    /*排序相关*/
    var sortField = "";
    var sortDirection = "";

    return {
        init: function () {
            handleEdit();
            getList();
        },
    };

    function handleEdit() {
        $("#btnSave").click(function () {
            save();
        });
    }

    function save() {

    }

}();