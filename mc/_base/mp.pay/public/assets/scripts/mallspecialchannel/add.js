var mallSpecialAdd = (function () {
  /**
   * 验证表单
   *
   */
  var validateForm = function () {
    if ($('#mallId').val() == '0') {
      alert('请选择项目')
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
    var mall = $('#mallId').val().split("'")
    model.ID = mall[0]
    model.MallName = mall[1]
    model.Createtime = $('#CreateTime').val()
    model.SpecialChannels = []
    var channels = $('input[name=AllowChannels]:checked')
    for (var i = 0; i < channels.length; i++) {
      model.SpecialChannels.push($(channels[i]).val())
    }
    return model
  }

  var save = function () {
    if (!validateForm()) {
      return
    }
    var postData = serilizeForm()
    $.ajax({
      url: mpGlobalUtils.createRequestPath('/MallSpecialChannel/Add'),
      data: JSON.stringify(postData),
      contentType: 'application/json',
      type: 'post',
      success: function (res) {
        var resD = res.d
        if (res.m == 1) {
          $('#modal_tip_body').html('保存成功！')
          $('#modal_tip').modal('show')
          setTimeout(function () {
            $('#modal_tip').modal('hide')
            window.location.href = mpGlobalUtils.createPageRoutePath('/MallSpecialChannel/List')
          }, 2000)
        } else {
          $('#modal_tip_body').html(res.e)
          $('#modal_tip').modal('show')
        }
      },
    })
  }
  var handForm = function () {
    $('#btnSave').click(function () {
      save()
    })
  }
  return {
    init: handForm,
  }
})()
