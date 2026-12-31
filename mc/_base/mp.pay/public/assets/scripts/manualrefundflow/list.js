var List = (function () {
  var getlist = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      searchModel: {
        MallID: $('#mallID').val(),
        ID: $('#txt_Id').val(),
        PayTarget: $('#sel_PayTarget').val(),
        OrderNo: $('#txt_orderNo').val(),
        RefundSeller: $('#txt_refundSeller').val(),
        RefundTransactionId: $('#txt_TransactionId').val(),
      },
      jsFunc: 'List.getlist',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefundFlow/ListView'),
      success: function (res) {
        App.unblockUI(pageContent)
        if (res && res.m === 1) {
          var list = res.d.List || []
          var appListData = window.appList

          var dataList = list.map(function (item) {
            var appName = ''
            for (var i = 0; i < appListData.length; i++) {
              if (appListData[i] && appListData[i].ID === item.AppId) {
                appName = appListData[i].Name || ''
                break
              }
            }
            item.AppName = appName
            return item
          })

          mpGlobalUtils.renderNjkTemplate({
            containerId: 'divList',
            templateId: 'b-template',
            data: { dataList: dataList },
          })
          $('#pager').mcPager({
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'List.getlist({0})',
          })
          fixedTableColumn('', '', 1)
        } else {
          $('#divList').html('暂无数据')
        }
      },
      error: function () {
        App.unblockUI(pageContent)
        $('#divList').html('暂无数据')
      },
    })
  }

  var btnExport = function () {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      searchModel: {
        MallID: $('#mallID').val(),
        ID: $('#txt_Id').val(),
        PayTarget: $('#sel_PayTarget').val(),
        OrderNo: $('#txt_orderNo').val(),
        RefundSeller: $('#txt_refundSeller').val(),
        RefundTransactionId: $('#txt_TransactionId').val(),
      },
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefundFlow/ManualRefundFlowExport'),
      success: function (res) {
        App.unblockUI(pageContent)
        $('#divMsg').html(res.d.mess)
        $('#divTipsForm').modal('show')
      },
      error: function () {
        App.unblockUI(pageContent)
      },
    })
  }

  var handleForm = function () {
    $('#btnSearch').click(function () {
      getlist()
    })

    $('#btnExport').click(function () {
      btnExport()
    })

    getlist()
  }

  return {
    init: function () {
      handleForm()
    },
    getlist: getlist,
  }
})()
