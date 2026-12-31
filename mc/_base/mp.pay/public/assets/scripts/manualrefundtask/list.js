var List = (function () {
  //查询列表
  var getlist = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)
    var postData = {
      mallId: $('#hidmallID').val(),
      jsFunc: 'List.getlist',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefund/TaskListView'),
      success: function (res) {
        App.unblockUI(pageContent)
        if (res && res.m === 1) {
          var data = {
            dataList: res.d.List || [],
          }
          mpGlobalUtils.renderNjkTemplate({
            containerId: 'divList',
            templateId: 'b-template',
            data: data,
          })
          $('#pager').mcPager({
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d && res.d.TotalCount ? res.d.TotalCount : 0,
            className: 'pagination',
            ajaxProviderFormat: 'List.getlist({0})',
          })
        } else {
          $('#divList').html('暂无数据')
        }
      },
      error: function (res) {
        App.unblockUI(pageContent)
      },
    })
  }

  var uploadCompleted = function (file, res) {
    if (res) {
      var data = JSON.parse(res)
      if (data.m != 1) {
        alert(data.e)
      } else {
        getlist()
      }
    }
  }

  var handForm = function () {
    ///点击查询
    $('#refresh').click(function () {
      getlist()
    })
    $(document).ready(function () {
      var mallid = $('#hidmallID').val()
      $('#uploadFile').uploadifive({
        swf: '/assets/scripts/Plugins/jquery-uploadify-v3.2.1/uploadify.swf',
        uploadScript: '/manualrefund/uploadtask/' + mallid,
        buttonText: '上传处理文件',
        buttonClass: 'btn green',
        onUploadComplete: uploadCompleted,
        height: 35,
        width: 120,
        removeCompleted: true,
      })
      $('#uploadifive-uploadFile').css('line-height', '28px')
    })
  }

  return {
    init: function () {
      handForm()
      getlist()
    },
    getlist: getlist,
  }
})()
