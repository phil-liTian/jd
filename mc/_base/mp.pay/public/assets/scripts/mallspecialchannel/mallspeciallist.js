var mallSpecialList = (function () {
  var getlist = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      MallId: $('#mallId').val(),
      jsFunc: 'mallSpecialList.getlist',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json',
      url: mpGlobalUtils.createRequestPath('/MallSpecialChannel/ListView'),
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
            pageIndex: pageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'mallSpecialList.getlist({0})',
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

  var handForm = function () {
    $(document).delegate('a[name=del]', 'click', function () {
      if (window.confirm('确定删除吗？')) {
        var id = $(this).data('id')
        var postData = { id: id }
        $.ajax({
          type: 'POST',
          url: mpGlobalUtils.createRequestPath('/MallSpecialChannel/Remove'),
          data: JSON.stringify(postData),
          contentType: 'application/json',
          success: function (res) {
            var resD = res.d
            if (res.m == 1) {
              getlist()
            } else {
              alert(res.e)
            }
          },
          error: function (res) {},
        })
      }
    })
    $('#btnSearch').click(function () {
      getlist()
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
