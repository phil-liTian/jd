$(function () {
  jQuery.fn.extend({
    cropper: function (obj) {
      //生成iframe标签
      if ($('#iframewindowCropper').length == 0) {
        var iframeUrl = obj && obj.message && obj.message.iframeUrl
        if (!iframeUrl) {
          var hostname = window.location.hostname
          if (hostname.includes('-t.')) {
            iframeUrl = window.location.protocol + '//mp-t.mallcoo.cn/a/publicpage/cropper?v=' + Date.now()
          } else {
            // 生产环境考虑本地化项目（香港）
            if (hostname.includes('mallcoo.net')) {
              iframeUrl = window.location.protocol + '//mp.mallcoo.net/a/publicpage/cropper'
            } else {
              iframeUrl = window.location.protocol + '//mp.mallcoo.cn/a/publicpage/cropper'
            }
          }
        }
        var iframeHTML =
          '<iframe src=' +
          iframeUrl +
          ' id="iframewindowCropper" style="width: 100%; height: 100%;border: 0 ;position:fixed;top:0;left:0;z-index:2000; display: none;"></iframe>'
        $('body').append(iframeHTML)
      }
      //input外面包一层div
      $(this).each(function () {
        var key = $(this).attr('key')
        var settings = {
          buttonText: '上传',
          buttonClass: '',
          width: '56',
          height: '25',
        }
        settings = Object.assign(settings, obj.settings)
        settings.id = 'uploadifive-' + key
        $button = $('<div id="' + settings.id + '" class="uploadifive-button">' + settings.buttonText + '</div>')
        if (settings.buttonClass) {
          $button.addClass(settings.buttonClass)
        }
        $button.css({
          height: settings.height,
          'line-height': settings.height + 'px',
          overflow: 'hidden',
          position: 'relative',
          'text-align': 'center',
          width: settings.width,
        })
        $(this).before($button).appendTo($button).hide()

        $inputTemplate = $('<input type="file" accept="image/*">').css({
          'font-size': settings.height + 'px',
          opacity: 0,
          position: 'absolute',
          right: '-3px',
          top: '-3px',
          'z-index': 999,
        })
        if (obj.hasOwnProperty('fixed')) {
          obj.option.fixedNumber = [obj.option.autoCropWidth, obj.option.autoCropHeight]
        }
        var opt = Object.assign({}, obj.option)
        var input = $inputTemplate.clone()
        input.bind('change', function (e) {
          var file = e.target.files[0]
          var imgTypesLimit = opt.imgTypesLimit
          imgTypesLimit =
            imgTypesLimit && imgTypesLimit.length > 0 ? imgTypesLimit : ['gif', 'jpg', 'jpeg', 'png', 'bmp']
          var valuetype = e.target.value.split('.').pop()
          if (valuetype && !imgTypesLimit.includes(valuetype.toLowerCase())) {
            var str = imgTypesLimit.toString()
            alert(`图片类型必须是${str}中的一种`)
            return false
          }
          var options = Object.assign({ imageFile: file, key: key, uploadType: 'leftRight', maxSize: 1 }, opt)
          var size = options.maxSize
          if (file.size > size * 1024 * 1024) {
            alert('图片不能大于' + size + 'MB')
            return false
          }
          document.getElementById('iframewindowCropper').contentWindow.postMessage(
            {
              type: 'mp-parentmessage',
              fromSource: options,
              disabled: obj.disabled,
            },
            '*'
          )
          $(this).val('')
          document.getElementById('iframewindowCropper').style.display = 'block'
        })
        $button.append(input)
      })

      window.addEventListener('message', (e) => {
        var type = e.data.type
        var fromSource = e.data.fromSource
        if (type == 'mp-childmessage') {
          obj.callback(fromSource)
          //隐藏ifame
          document.getElementById('iframewindowCropper').style.display = 'none'
        }
      })
    },
  })
})
