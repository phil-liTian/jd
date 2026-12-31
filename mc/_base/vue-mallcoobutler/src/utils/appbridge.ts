import { useRouter } from 'vue-router'
import { useUserStore } from '@/store/user'

export function openCamera(callbackok: any, callbackerr: any) {
  const { platform } = useUserStore()
  if (platform === '1') {
    //安卓
    if (window?.mallcoo?.photo?.opendCamera) {
      var params = { APPUpLoad: 'opendCamera', type: '1' }
      window.mallcoo.photo.opendCamera(callbackok, callbackerr, params)
    } else if (window?.MallcooJavaScriptInterface?.openCamera) {
      window.callbackok = function (dataURL: any) {
        callbackok(dataURL)
        delete window.callbackok
      }
      window.callbackerr = function (error: any) {
        callbackerr(error)
        delete window.callbackerr
      }
      window.MallcooJavaScriptInterface.openCamera('callbackok', 'callbackerr', '1')
    }
  }
}
export function openAlbum(callbackok: any, callbackerr: any) {
  const { platform } = useUserStore()
  if (platform === '1') {
    //安卓
    if (window?.mallcoo?.photo?.openAlbum) {
      var params = { APPUpLoad: 'openAlbum', type: '1' }
      window.mallcoo.photo.openAlbum(callbackok, callbackerr, params)
    } else if (window?.MallcooJavaScriptInterface?.openAlbum) {
      window.callbackok = function (dataURL: any) {
        callbackok(dataURL)
        delete window.callbackok
      }
      window.callbackerr = function (error: any) {
        callbackerr(error)
        delete window.callbackerr
      }
      window.MallcooJavaScriptInterface.openAlbum('callbackok', 'callbackerr', '1')
    }
  }
}
export function appOpenNewPage(url: string) {
  const { platform } = useUserStore()
  if (platform === '1' && window?.MallcooJavaScriptInterface?.openPage) {
    window.MallcooJavaScriptInterface.openPage(url)
  } else if (platform === '2' && window?.webkit?.messageHandlers?.openPage) {
    window.webkit.messageHandlers.openPage.postMessage({ url })
  } else {
    window.location.href = url
  }
}
export function appScanQRCode(callback: any) {
  const { platform } = useUserStore()
  if (platform === '1') {
    if (window?.cloudSky && window?.cloudSky?.zBar) {
      const params = { text_title: '' }
      window.cloudSky.zBar.scan(
        callback,
        function (error) {
          alert('error = ' + error)
        },
        params
      )
    } else if (window?.MallcooJavaScriptInterface?.onQrScan) {
      window.callback = function (result: any) {
        callback(result)
        delete window.callback
      }
      window.callbackError = function (error: any) {
        console.log(error)
        delete window.callbackError
      }
      window.MallcooJavaScriptInterface.onQrScan('callback', 'callbackError', '')
      return
    }
  }
  if (platform === '2' && window?.webkit?.messageHandlers?.callQRScan) {
    window.callback = function (result: any) {
      callback(result)
      delete window.callback
    }
    window.webkit.messageHandlers.callQRScan.postMessage({ callbackfunction: 'callback' })
    return
  }
}
export function saveImage(image: any, callback: any) {
  const { platform } = useUserStore()
  if (platform === '1' && window?.MallcooJavaScriptInterface?.onSaveImage) {
    window.callback = function () {
      callback()
      delete window.callback
    }
    window.MallcooJavaScriptInterface.onSaveImage(image, 'callback')
    return
  }
  if (platform === '2' && window?.webkit?.messageHandlers?.onSaveImage) {
    window.callback = function () {
      callback()
      delete window.callback
    }
    window.webkit.messageHandlers.onSaveImage.postMessage({ image: image, callback: 'callback' })
    return
  }
}
export function callPhone(phoneNumber: any, callback: any) {
  const { platform } = useUserStore()
  if (platform === '1' && window?.MallcooJavaScriptInterface?.callPhone) {
    window.callback = function () {
      callback()
      delete window.callback
    }
    window.MallcooJavaScriptInterface.callPhone(phoneNumber, 'callback')
    return
  }
  if (platform === '2' && window?.webkit?.messageHandlers?.callPhone) {
    window.callback = function () {
      callback()
      delete window.callback
    }
    window.webkit.messageHandlers.callPhone.postMessage({ phoneNumber, callback: 'callback' })
    return
  }
}
