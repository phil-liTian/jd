import { dealWidthImage } from './extraUtils'

export function checkSaveImage() {
  return new Promise(resolve => {
    wx.getSetting({
      success(res) {
        //没有权限，发起授权
        if (!res.authSetting['scope.writePhotosAlbum']) {
          wx.authorize({
            scope: 'scope.writePhotosAlbum',
            success() {
              //用户允许授权，保存图片到相册
              resolve()
            },
            fail() {
              wx.showModal({
                title: '提示',
                content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                success: res => {
                  res.confirm && //用户点击拒绝授权，跳转到设置页，引导用户授权
                    wx.openSetting({
                      success() {
                        wx.authorize({
                          scope: 'scope.writePhotosAlbum',
                          success() {
                            resolve()
                          },
                        })
                      },
                    })
                },
              })
            },
          })
        } else {
          //用户已授权，保存到相册
          resolve()
        }
      },
    })
  })
  //判断用户是否授权"保存到相册"
}

export function saveImage(posterImgUrl) {
  return new Promise(resolve => {
    wx.getImageInfo({
      src: posterImgUrl,
      fail(err) {
        console.log(err)
      },
      success(res) {
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success: function() {
            resolve()
          },
        })
      },
    })
  })
}
function imageLoadHandler(canvas, src) {
  return new Promise((resolve, reject) => {
    const image = canvas.createImage()
    image.src = src
    image.onload = () => {
      resolve(image)
    }
    image.onerror = error => {
      reject(error)
    }
  })
}
export async function loadImages(imageList, canvas) {
  const promiseList = imageList?.map(n => imageLoadHandler(canvas, dealWidthImage(n)))
  try {
    return await Promise.all(promiseList).catch(n => console.log('%c ===>', 'font-size:20px;color:#5c5c;', n))
  } catch (error) {
    return new Error('图片加载失败')
  }
}

export function canvas2ImageSrc(canvas, { destWidth, destHeight, fileType = 'jpg', canvasId = 'myCanvas' }) {
  const { width, height } = canvas
  return new Promise((resolve, reject) => {
    wx.canvasToTempFilePath({
      canvas,
      width: width,
      height: height,
      destWidth,
      fileType,
      destHeight,
      canvasId,
      success: res => {
        resolve(res.tempFilePath)
      },
      fail(err) {
        reject(err)
      },
    })
  })
}
/**
 * @describe: 文本换行
 * @user: holmes
 * @date: 2022/6/20
 * @params:
 * @return:
 */
export function drawText(ctx, canvasTitle, x, y, width, rowHeight, limitRowCount) {
  const row = ['']
  let ellipse = false
  canvasTitle?.split('')?.forEach(n => {
    const currentRow = row[row.length - 1]
    const nextNWidth = row.length === limitRowCount ? ctx.measureText(currentRow + n + '...').width : ctx.measureText(currentRow + n).width
    const rowLength = row.length
    if (nextNWidth <= width && rowLength <= limitRowCount) {
      row[Math.max(row.length - 1, 0)] += n
    } else if (nextNWidth > width && rowLength < limitRowCount) {
      row.push(n)
    } else if (nextNWidth >= width && rowLength === limitRowCount && !ellipse) {
      row[Math.max(row.length - 1, 0)] += '...'
      ellipse = true
    }
  })
  row.forEach((n, i) => {
    ctx.fillText(n, x, y + i * rowHeight)
  })
}

/**
 * @describe: 画圆形图片
 * @user: holmes
 * @date: 2022/12/14
 * @params:
 * @return:
 */
export function drawCircleImage(ctx, image, r, x, y) {
  ctx.beginPath()
  ctx.arc(r / 2 + x, r / 2 + y, r / 2, 0, Math.PI * 2, false)
  ctx.clip()
  // ctx.fillStyle = '#fff'
  ctx.drawImage(image, x, y, r, r)
  ctx.restore()
}
