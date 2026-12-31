var List = (function () {
  var _currentPageIndex = 0
  var getting = false

  var getlist = function (pageIndex) {
    if (getting) return
    getting = true
    _currentPageIndex = pageIndex == null ? 1 : pageIndex
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      searchModel: {
        MallId: $('#hidmallID').val(),
        Id: $('#txt_Id').val(),
        State: $('#proState').val(),
        OrderNo: $('#txt_PayorderId').val(),
        Channel: $('#payChannel').val(),
        TransactionId: $('#txt_TransactionId').val(),
      },
      jsFunc: 'List.getlist',
      pageIndex: _currentPageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefund/ListView'),
      success: function (res) {
        App.unblockUI(pageContent)
        if (res && res.m === 1) {
          var list = res.d.List || []
          var dataList = list

          mpGlobalUtils.renderNjkTemplate({
            containerId: 'divList',
            templateId: 'b-template',
            data: { dataList: dataList },
          })
          $('#pager').mcPager({
            pageIndex: _currentPageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'List.getlist({0})',
          })
          fixedTableColumn('', '', 1)
        } else {
          $('#divList').html('暂无数据')
        }
        getting = false
      },
      error: function (res) {
        App.unblockUI(pageContent)
        getting = false
      },
    })
  }

  var batchProcess = function (id) {
    $('#hidIds').val(id)
    var time = new Date()
    var timeStr = time.Format('yyyy-MM-dd hh:mm:ss')
    console.log('timeStr:', timeStr)
    $('#processTime').val(timeStr)
    $('#processTime').attr('readonly', '')
    $('#myModal').modal({ backdrop: 'static' })
  }

  var postData = function (data) {
    $.ajax({
      type: 'POST',
      data: JSON.stringify(data),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefund/ProcessManualRefund'),
      success: function (res) {
        var resD = res.d
        if (res.m === 1) {
          $('#myModal').modal('toggle')
          getlist(_currentPageIndex)
        } else {
          alert(res.e)
        }
      },
      error: function (res) {
        alert('批量处理失败')
      },
    })
  }

  var reRefund = function (ids) {
    $.ajax({
      type: 'POST',
      data: JSON.stringify({ ids: ids }),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefund/ReRefund'),
      success: function (res) {
        if (res.m === 1) {
          getlist(_currentPageIndex)
        } else {
          App.showTips(res.e)
        }
      },
      error: function (res) {
        App.showTips('重新退款失败')
      },
    })
  }

  var process = function (isSuccess) {
    var remark = $('#remark').val()
    var ids = $('#hidIds').val()
    if (!isSuccess) {
      if ($('#remark').val() === '') {
        alert('取消退款，请输入备注')
        return
      }
    }
    if (ids.length === 0) {
      alert('请选择需要处理的数据')
      return
    }
    var data = {
      Ids: ids,
      Remark: remark,
      IsProcessed: isSuccess,
      ProcessTime: $('#processTime').val(),
      TransactionId: $('#refundNo').val(),
      RefundChannel: $('#refundChannel').val(),
      RefundSellerId: $('#refundSeller').val(),
      ReciveAccount: $('#reciveAccount').val(),
    }
    postData(data)
  }

  var btnExport = function () {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)
    var data = {
      searchModel: {
        MallId: $('#hidmallID').val(),
      },
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(data),
      contentType: 'application/json;charset=UTF-8',
      url: mpGlobalUtils.createRequestPath('/ManualRefund/ManualRefundOrderExport'),
      success: function (res) {
        App.unblockUI(pageContent)
        $('#divMsg').html(res.d.mess)
        $('#divTipsForm').modal('show')
      },
      error: function (res) {
        App.unblockUI(pageContent)
      },
    })
  }

  var handForm = function () {
    $('#btnSearch').click(function () {
      getlist()
    })
    $(document).delegate('#selectAll', 'click', function () {
      var allSelects = $('input[name=refund]')
      var selecteds = $('input[name=refund]:checked')
      var notallSelected = allSelects.length > selecteds.length
      for (var i = 0; i < allSelects.length; i++) {
        if (notallSelected) {
          $(allSelects[i]).attr('checked', 'checked')
          $(this).attr('checked', 'checked')
        } else {
          $(allSelects[i]).removeAttr('checked')
          $(this).removeAttr('checked')
        }
      }
    })
    $(document).delegate('.select', 'click', function () {
      if ($(this).attr('checked') !== 'checked') $('#selectAll').removeAttr('checked')
    })
    $(document).delegate('a[name=process]', 'click', function () {
      var id = $(this).data('id')
      batchProcess(id)
    })
    $(document).delegate('a[name=retry]', 'click', function () {
      var id = $(this).data('id')
      var ids = [id]
      if (confirm('确定重新退款?')) {
        reRefund(ids)
      }
    })
    $('#batchProcess').click(function () {
      if (confirm('您确定重新退款吗？')) {
        var selected = $('input[name=refund]:checked')
        if (selected.length == 0) {
          App.showTips('请选择需要重新退款的订单')
          return false
        }
        var ids = []
        for (var i = 0; i < selected.length; i++) {
          ids.push($(selected[i]).data('id'))
        }
        reRefund(ids)
      }
    })
    $(document).delegate('#proCanceled', 'click', function () {
      process(false)
    })
    $(document).delegate('#proSuccess', 'click', function () {
      process(true)
    })
    $('#processTime').daterangepicker({
      singleDatePicker: true,
      timePicker: true,
      timePickerSeconds: true,
      timePicker24Hour: true,
      autoUpdateInput: false,
      locale: {
        format: 'YYYY-MM-DD HH:mm:ss',
        applyLabel: '确定',
        cancelLabel: '取消',
      },
    })
    $('#processTime').on('apply.daterangepicker', function (ev, picker) {
      $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'))
    })
    $('#processTime').on('cancel.daterangepicker', function () {
      $(this).val('')
    })

    var proStateSelect = App.getURLParameter('proState')
    if (proStateSelect) {
      $('#proState').val(proStateSelect)
    }

    $('#unProcessDownload').click(function () {
      btnExport()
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
