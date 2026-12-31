import MegaPixImage from './MegaPixImage'

function makeThumb(options) {
  var isSupportFilereader = !!(window.File && window.FileReader && window.FileList && window.Blob)
  var setting = {
    file: null,
    width: 0, // thumbnail width
    height: 0, //thumbnail height
    type: 'image/jpeg', // mime-type for thumbnail ('image/jpeg' | 'image/png')
    success: null, // success callback after thumbnail has been created.
    fail: null, // fail callback
    before: null, // befor anything to do
  }
  var IMG_FILE = /image.*/

  var opts = { ...setting, ...options }

  // android 2.3.7 don't support window.FileReader
  if (!isSupportFilereader || !options.file) return

  if (opts.before && typeof opts.before === 'function') {
    opts.before()
  }

  var self = this
  var file = options.file

  var canvas = document.createElement('canvas')

  var callback = function (fEvt) {
    var dataURL = canvas.toDataURL(opts.type)
    if (opts.success && typeof opts.success === 'function') {
      opts.success.apply(self, [dataURL, file, fEvt])
    }
  }

  var drawImage = function (exif, img) {
    var orientation = exif.Orientation
    // 限制最小边(长小票图片)
    if (opts.min) {
      if (img.width >= img.height) {
        opts.height = opts.min
      } else {
        opts.width = opts.min
      }
    }

    canvas.width = opts.width
    canvas.height = opts.height

    var mpImg = new MegaPixImage(file)
    mpImg.onrender = function (fEvt) {
      return callback(fEvt)
    }
    mpImg.render(canvas, { maxWidth: opts.width, maxHeight: opts.height, orientation: orientation })
  }

  var loadImage = function (exif, src) {
    var image = new Image()
    image.onload = function () {
      drawImage.apply(null, [exif, this])
    }
    image.onerror = function () {
      if (opts.fail && typeof opts.fail === 'function') opts.fail.apply(self, [file])
    }
    image.src = src
  }

  var readDataURL = function () {
    return new Promise(function (resolve, reject) {
      var reader = new FileReader()
      reader.readAsDataURL(file)
      reader.onload = function (e) {
        resolve(e.target.result)
      }
      reader.onerror = function (e) {
        reject(e)
      }
    })
  }

  var readBuffer = function () {
    return new Promise(function (resolve, reject) {
      var reader = new FileReader()
      reader.readAsArrayBuffer(file)
      reader.onload = function (e) {
        resolve(e.target.result)
      }
      reader.onerror = function (e) {
        reject(e)
      }
    })
  }

  if (IMG_FILE.test(file.type)) {
    Promise.all([readBuffer(), readDataURL()])
      .then(function (res) {
        var EXIF = require('exif-js')
        loadImage(EXIF.readFromBinaryFile(res[0]), res[1])
      })
      .catch(function (err) {
        console.error('image read error:', err)
        if (opts.fail && typeof opts.fail === 'function') opts.fail.apply(self, [file])
      })
  } else {
    if (opts.fail && typeof opts.fail === 'function') opts.fail.apply(self, [file])
  }
}

export default makeThumb
