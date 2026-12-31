var MallAccountList = (function () {
  var searchList = function (pageIndex) {
    var pageContent = $('#divList')
    App.blockUI(pageContent, false)

    var postData = {
      id: Number($('#MallID').val()),
      jsFunc: 'MallAccountList.searchList',
      pageIndex: pageIndex == null ? 1 : pageIndex,
      pageSize: App.PageSize,
    }

    $.ajax({
      type: 'POST',
      data: JSON.stringify(postData),
      contentType: 'application/json',
      url: mpGlobalUtils.createRequestPath('/MallAccount/ListView'),
      success: function (res) {
        App.unblockUI(pageContent)
        if (res && res.m === 1) {
          var list = res.d.List || []

          var data = {
            dataList: list,
          }
          mpGlobalUtils.renderNjkTemplate({
            containerId: 'divList',
            templateId: 'b-template',
            data: data,
          })
          $('#pager').mcPager({
            pageIndex: pageIndex,
            pageSize: res.d.PageSize || 10,
            totalPageCount: res.d.TotalCount || 0,
            className: 'pagination',
            ajaxProviderFormat: 'MallAccountList.searchList({0})',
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

  var deleteById = function (id) {
    if (confirm('确定删除该条记录?')) {
      var postData = {}
      postData.id = id
      $.ajax({
        type: 'POST',
        url: mpGlobalUtils.createRequestPath('/MallAccount/Delete'),
        data: JSON.stringify(postData),
        contentType: 'application/json',
        dataType: 'json',
        success: function (res) {
          var resD = res.d
          if (res.m == 1) {
            App.showTips(resD.Message, 1500, function () {
              setTimeout(function () {
                searchList(1)
              })
            })
          } else {
            App.showTips(response.Message)
          }
        },
      })
    }
  }

  var ClearSelMall = function () {
    $('#txt_ID').val('')
    $('#s2id_txt_ID').find('.select2-chosen').text('')
    $('#MallID').val('')
    $('#MallName').val('')
  }

  var handleForm = function () {
    $('#keywords').keypress(function (e) {
      if (e.which == 13) {
        searchList()
      }
    })

    $('#btnClearMall').click(function () {
      ClearSelMall()
    })

    $('#txt_ID').select2({
      placeholder: '请输入项目名称',
      minimumInputLength: 1,
      ajax: {
        type: 'POST',
        url: mpGlobalUtils.createRequestPath('/Service/GetMallList'),
        dataType: 'json',
        data: function (term, page) {
          return {
            name: term,
            limit: 10,
            city: '',
          }
        },
        results: function (data, page) {
          return {
            results: data.d.Malls,
          }
        },
      },
      initSelection: function (element, callback) {
        var vals = element.val()
        var texts = $('#mallName').val()
        callback({ ID: vals, FullName: texts })
      },
      id: function (obj) {
        return obj.ID
      },
      formatResult: function (mall) {
        var markup = "<table class='movie-result'><tr>"
        if (mall.Logo !== '' && mall.Logo !== null && mall.Logo !== undefined) {
          if (mall.Logo.substr(0, 2) == 'mc') {
            markup += "<td valign='top'><img src=" + App.ImgBaseURL + 'mc/' + App.getNewImage(mall.Logo, 50, 50) + "'/></td>"
          } else {
            markup += "<td valign='top'><img src=" + App.ImgBaseURL + 'sp_mall/' + App.getNewImage(mall.Logo, 50, 50) + "'/></td>"
          }
        } else {
          markup += "<td valign='top'><img src='/assets/img/avatar.png'/></td>"
        }
        markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + '</h5>'
        markup += '</td></tr></table>'
        return markup
      },
      formatSelection: function (mall) {
        $('#MallID').val(mall.ID)
        $('#MallName').val(mall.Name)
        return mall.FullName
      },
      dropdownCssClass: 'bigdrop',
      escapeMarkup: function (m) {
        return m
      },
    })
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
