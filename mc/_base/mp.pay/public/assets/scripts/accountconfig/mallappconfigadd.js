var mallConfig = (function () {
  /**
   * 验证表单
   *
   */
  var validateForm = function () {
    if ($('#mallId').val() == '0' || $('#mallId').val() == "0'0'") {
      alert('请选择项目')
      return false
    }
    if ($('#appId').val() == '0' || $('#appId').val() == "0'0'") {
      alert('请选择应用')
      return false
    }
    var aType = $('#accountType').val()
    if (aType == '0') {
      alert('请选择使用的账号类型')
      return false
    }
    if (aType.indexOf("-2'") != -1 && $('#account').val() == '0') {
      alert('请选择集团账号')
      return false
    }
    if (aType.indexOf("-1'") != -1 && $('#account').val() == '0') {
      alert('请选择猫酷账号')
      return false
    }
    return true
  }
  /**
   * 序列化表单，生成提交数据
   * @returns {}
   */
  var serilizeForm = function () {
    var model = {}
    var id = $('#id').val()
    model.ID = id
    var mall = $('#mallId').val().split("'")
    model.MallId = mall[0]
    model.MallName = mall[1]
    var app = $('#appId').val().split("'")
    model.AppId = app[0]
    model.AppName = app[1]

    var rule = $('#accountType').val().split("'")
    model.RuleId = rule[0]
    model.RuleName = rule[1]
    var account = $('input[name=accountName]:checked')
    if (account) {
      model.AccountId = account.data('id')
      model.AccountName = account.data('name')
    }
    model.CreateTime = $('#CreateTime').val()
    model.Creator = $('#Creator').val()
    model.CreateUserId = $('#CreateUserId').val()
    model.Enabled = $('#cb_Enable').is(':checked')
    model.AllowRefund = $('#cb_AllowRefund').is(':checked')
    var plats = []
    var platDivs = $('div[data-type=plat]')
    for (var i = 0; i < platDivs.length; i++) {
      var plat = {}
      plat.PlatEnum = $(platDivs[i]).data('id')
      plat.PlatName = $(platDivs[i]).data('name')
      plat.GroupSelects = []
      var groupInputs = $(platDivs[i]).find('input[name=group]')
      for (var j = 0; j < groupInputs.length; j++) {
        var group = {}
        group.GroupId = $(groupInputs[j]).val()
        group.GroupName = $(groupInputs[j]).data('name')
        group.Selected = $(groupInputs[j]).is(':checked')
        plat.GroupSelects.push(group)
      }
      plats.push(plat)
    }
    model.AllowGroups = plats
    //var channels = [];
    //var selectChannels = $("input[name=AllowChannels]:checked");
    //var WebChannels = [];
    //var selectWebChannels = $("input[name=WebChannels]:checked");
    //for (var i = 0; i < selectWebChannels.length; i++) {
    //    WebChannels.push($(selectWebChannels[i]).val());
    //}
    //model.WebChannels = WebChannels;
    //var AppChannels = [];
    //var selectAppChannels = $("input[name=AppChannels]:checked");
    //for (var i = 0; i < selectAppChannels.length; i++) {
    //    AppChannels.push($(selectAppChannels[i]).val());
    //}
    //model.AppChannels = AppChannels;
    //var WechatChannels = [];
    //var selectWechatChannels = $("input[name=WechatChannels]:checked");
    //for (var i = 0; i < selectWechatChannels.length; i++) {
    //    WechatChannels.push($(selectWechatChannels[i]).val());
    //}
    //model.WechatChannels = WechatChannels;
    //var aliChannels = [];
    //var selectAliChannels = $("input[name=AliChannels]:checked");
    //for (var i = 0; i < selectAliChannels.length; i++) {
    //    aliChannels.push($(selectAliChannels[i]).val());
    //}
    //model.AliChannels = aliChannels;
    return model
  }

  var saveConfig = function () {
    if (!validateForm()) {
      return
    }
    var postData = serilizeForm()
    $.ajax({
      url: mpGlobalUtils.createRequestPath('/MallAppConfig/Add'),
      data: JSON.stringify(postData),
      type: 'post',
      contentType: 'application/json',
      success: function (res) {
        if (res.m == 1) {
          $('#modal_tip_body').html('保存成功！')
          $('#modal_tip').modal('show')
          setTimeout(function () {
            $('#modal_tip').modal('hide')
            window.location.href = mpGlobalUtils.createPageRoutePath('/MallAppConfig/List')
          }, 2000)
        } else {
          $('#modal_tip_body').html(res.e)
          $('#modal_tip').modal('show')
        }
      },
    })
  }
  var getAccountList = function () {
    var value = $('#accountType').val()
    if (value == 0) {
      $('#accountList').hide()
      return
    }
    var type = value.split("'")[0]
    var mallid = $('#mallId').val().split("'")[0]
    var appid = $('#appId').val().split("'")[0]
    $.ajax({
      type: 'POST',
      url: mpGlobalUtils.createRequestPath('/MallAppConfig/AccountSelect'),
      data: { ruleId: type, idFormat: $('#idFormat').val(), mallid: mallid, appid: appid },
      success: function (res) {
        if (res && res.m === 1) {
          mpGlobalUtils.renderNjkTemplate({
            containerId: 'accountList',
            templateId: 'account-select-template',
            data: {
              Name: res.d.Name || '',
              accountType: res.d.AccountType,
              accounts: res.d.Data || [],
              accountId: res.d.AccountId || '',
              ruleId: type,
            },
          })
          $('#accountList').show()
        }
      },
    })
  }
  var getAccountType = function (appid) {
    //todo 取数据并更新账号类型下拉框
    $.ajax({
      url: mpGlobalUtils.createRequestPath('/MallAppConfig/GetAccountType'),
      data: { appid: appid },
      success: function (res) {
        if (res != null && res.m == 1) {
          var list = res.d
          var currentRuleId = $('#ruleId').val()
          var html = '<option value="0" >请选择账号类型</option>'
          for (var i = 0; i < list.length; i++) {
            var item = list[i]
            var selected = String(item.Id) === String(currentRuleId) ? ' selected' : ''
            html += '<option value="' + item.Id + "'" + item.Name + '"' + selected + '>[' + item.Id + ']|' + item.Name + '</option>'
          }
          $('#accountType').html(html)
          getAccountList()
        } else {
          $('#modal_tip_body').html(res.Message)
          $('#modal_tip').modal('show')
        }
      },
    })
  }
  var getChannels = function () {
    var mallid = $('#mallId').val().split("'")[0]
    if (mallid == 0) return
    var appid = $('#appId').val().split("'")[0]
    if (appid == 0) return
    var rule = $('#accountType').val().split("'")
    var ruleid = rule[0]

    $.ajax({
      url: mpGlobalUtils.createRequestPath('/MallAppConfig/SelectChannels'),
      type: 'POST',
      data: { mallId: mallid, appId: appid, ruleId: ruleid },
      success: function (res) {
        if (res && res.m === 1) {
          mpGlobalUtils.renderNjkTemplate({
            containerId: 'selectChannels',
            templateId: 'select-channels-template',
            data: {
              platList: res.d.List || [],
            },
          })
        }
      },
    })
  }
  var handForm = function () {
    $('#btnSave').click(function () {
      saveConfig()
    })
    $('#accountType').change(function () {
      getAccountList()
      getChannels()
    })
    $('#appId').change(function () {
      var appid = $('#appId').val().split("'")[0]
      getAccountType(appid)
      getChannels()
    })
    var appid = $('#appId').val().split("'")[0]
    getAccountType(appid)

    $(document).delegate('#refreshAccount', 'click', function () {
      getAccountList()
    })
    $('#mallId').change(function () {
      getChannels()
    })
    getAccountList()
    getChannels()

    //垃圾代码以后移除，暂时处理微信支付和微信免密只需要配置一个问题
    $("input[data-name='微信']").live('click', function (item) {
      if ($(this).attr('checked')) {
        $(this).parent().parent().find("input[data-name='微信免密']").attr('checked', 'checked')
      } else {
        $(this).parent().parent().find("input[data-name='微信免密']").removeAttr('checked')
      }
    })

    $("input[data-name='小程序支付']").live('click', function (item) {
      if ($(this).attr('checked')) {
        $(this).parent().parent().find("input[data-name='微信免密']").attr('checked', 'checked')
      } else {
        $(this).parent().parent().find("input[data-name='微信免密']").removeAttr('checked')
      }
    })
  }
  return {
    init: handForm,
  }
})()
