var accountconfigList = (function () {
  var getlist = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      model: {
        RuleId: $('#accountType').val(),
        MallId: $('#mallId').val(),
        AppId: $('#appId').val(),
        ProjectId: $('#projectId').val(),
      },
      jsFunc: 'accountconfigList.getlist',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json',
      url: mpGlobalUtils.createRequestPath('/MallAppConfig/ListView'),
      success: function (res) {
        App.unblockUI(pageContent)
        if (res && res.m === 1) {
          var list = res.d.List || []

          mpGlobalUtils.renderNjkTemplate({
            containerId: 'divList',
            templateId: 'b-template',
            data: { dataList: list },
          })

          $('#pager').mcPager({
            pageIndex: pageIndex || 1,
            pageSize: res.d.PageSize || 10,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'accountconfigList.getlist({0})',
          })
        } else {
          $('#divList').html('暂无数据')
        }
      },
      error: function () {
        App.unblockUI(pageContent)
      },
    })
  }

  var handForm = function () {
    $(document).delegate('a[name=del]', 'click', function () {
      if (window.confirm('确定删除吗？')) {
        var id = $(this).data('id')
        $.ajax({
          type: 'POST',
          url: mpGlobalUtils.createRequestPath('/MallAppConfig/Remove'),
          data: JSON.stringify({ id }),
          contentType: 'application/json',
          success: function (res) {
            if (res.m == 1) {
              getlist()
            } else {
              alert(res.e)
            }
          },
          error: function () {},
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
