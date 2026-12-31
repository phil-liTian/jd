var mallChannelList = (function () {
  var searchList = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      mallId: $('#mallSelect').val(),
      jsFunc: 'mallChannelList.searchList',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json',
      url: mpGlobalUtils.createRequestPath('/MallPayChannel/ListView'),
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
          // 模板渲染完成后，加载listview.js并初始化
          loadListviewAndInit()
          $('#pager').mcPager({
            pageIndex: pageIndex,
            pageSize: App.PageSize,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'mallChannelList.searchList({0})',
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

  // 动态加载listview.js并执行init
  var listviewLoaded = false
  var loadListviewAndInit = function () {
    if (listviewLoaded) {
      // 已加载过脚本，直接调用init
      listview.init()
      return
    }
    var script = document.createElement('script')
    script.src = '/assets/scripts/listview.js'
    script.onload = function () {
      listviewLoaded = true
      listview.init()
    }
    document.body.appendChild(script)
  }

  var deleteById = function (id) {
    if (confirm('确定删除该条记录?')) {
      var postData = { id: id }
      $.ajax({
        type: 'POST',
        url: mpGlobalUtils.createRequestPath('/MallPayChannel/DeleteMallChannel'),
        data: JSON.stringify(postData),
        contentType: 'application/json',
        success: function (res) {
          var resD = res.d
          if (res.m == 1) {
            App.showTips(resD.Message, 1500, function () {
              setTimeout(function () {
                searchList(1)
              })
            })
          } else {
            App.showTips(res.e)
          }
        },
      })
    }
  }

  var handleForm = function () {
    searchList()
  }

  return {
    init: function () {
      handleForm()
    },
    searchList: searchList,
    deleteById: deleteById,
  }
})()
