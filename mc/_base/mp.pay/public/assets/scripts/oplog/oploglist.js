var OPLogList = (function () {
  var searchList = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      type: $('#ddl_Type').val() || 0,
      tablename: $('#ddl_TableName').val() || 0,
      jsFunc: 'OPLogList.searchList',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json',
      url: mpGlobalUtils.createRequestPath('/OPLog/ListView'),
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
            pageIndex: pageIndex == null ? 1 : pageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'OPLogList.searchList({0})',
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

  var diffUsingJS = function (viewType) {
    'use strict'
    var byId = function (id) {
        return document.getElementById(id)
      },
      base = difflib.stringAsLines(byId('baseText').value),
      newtxt = difflib.stringAsLines(byId('newText').value),
      sm = new difflib.SequenceMatcher(base, newtxt),
      opcodes = sm.get_opcodes(),
      diffoutputdiv = byId('diffoutput')

    diffoutputdiv.innerHTML = ''
    diffoutputdiv.appendChild(
      diffview.buildView({
        baseTextLines: base,
        newTextLines: newtxt,
        opcodes: opcodes,
        baseTextName: '修改前',
        newTextName: '修改后',
        viewType: viewType,
      }),
    )
  }

  var ShowTextView = function (id) {
    $('#' + id)
      .closest('tr')
      .addClass('success')
    $(
      $('#' + id)
        .closest('tr')
        .siblings(),
    ).removeClass('success')

    $.ajax({
      type: 'POST',
      url: mpGlobalUtils.createRequestPath('/OPLog/GetData'),
      data: 'id=' + id,
      dataType: 'json',
      success: function (res) {
        $('#baseText').val(res.d.sbefore)
        $('#newText').val(res.d.safter)
        diffUsingJS(0)
        $('#divData').show()
      },
    })
  }

  var handleForm = function () {
    $('#btnSearch').click(function () {
      searchList()
    })
    searchList()
  }

  return {
    init: function () {
      handleForm()
    },
    searchList: searchList,
    ShowTextView: ShowTextView,
    diffUsingJS: diffUsingJS,
  }
})()
