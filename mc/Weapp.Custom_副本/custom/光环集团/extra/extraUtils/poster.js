import {dealWidthImage} from './extraUtils'

export function checkSaveImage () {
  return new Promise(resolve => {
    wx.getSetting({
      success (res) {
        // 没有权限，发起授权
        if (!res.authSetting['scope.writePhotosAlbum']) {
          wx.authorize({
            scope: 'scope.writePhotosAlbum',
            success () {
              // 用户允许授权，保存图片到相册
              resolve()
            },
            fail () {
              wx.showModal({
                title: '提示',
                content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                success: res => {
                  res.confirm && // 用户点击拒绝授权，跳转到设置页，引导用户授权
                  wx.openSetting({
                    success () {
                      wx.authorize({
                        scope: 'scope.writePhotosAlbum',
                        success () {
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
          // 用户已授权，保存到相册
          resolve()
        }
      },
    })
  })
  // 判断用户是否授权"保存到相册"
}

export function saveImage (posterImgUrl) {
  return new Promise(resolve => {
    wx.getImageInfo({
      src: posterImgUrl,
      fail (err) {
        console.log(err)
      },
      success (res) {
        wx.saveImageToPhotosAlbum({
          filePath: res.path,
          success: function () {
            resolve()
          },
        })
      },
    })
  })
}

function imageLoadHandler (canvas, src) {
  return new Promise(resolve => {
    const image = canvas.createImage()
    image.src = src
    image.onload = () => {
      resolve(image)
    }
  })
}

export async function loadImages (imageList, canvas) {
  const promiseList = imageList?.map(n => imageLoadHandler(canvas, dealWidthImage(n)))
  try {
    return await Promise.all(promiseList).catch(n => console.log('%c ===>', 'font-size:20px;color:#5c5c;', n))
  } catch (error) {
    return new Error('图片加载失败')
  }
}

export function canvas2ImageSrc (canvas, {destWidth, destHeight, fileType = 'jpg', canvasId = 'myCanvas'}) {
  const {width, height} = canvas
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
      fail (err) {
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
export function drawTextMulti (ctx, canvasTitle, x, y, width, rowHeight, limitRowCount, fontSize, color) {
  ctx.save()
  ctx.moveTo(0,0)
  ctx.fillStyle = color
  ctx.font = fontSize
  const row = ['']
  let ellipse = false
  canvasTitle?.split('')?.forEach((n,i) => {
    const currentRow = row[row.length - 1]
    const nextNWidth = row.length === limitRowCount  ? ctx.measureText(`${currentRow + n}...`).width : ctx.measureText(currentRow + n).width
    const rowLength = row.length
    if (nextNWidth <= width && rowLength <= limitRowCount) {
      row[Math.max(row.length - 1, 0)] += n
    } else if (nextNWidth > width && rowLength < limitRowCount) {
      row.push(n)
    } else if (nextNWidth >= width && rowLength === limitRowCount && !ellipse &&  canvasTitle.length - 1  !== i) {
      row[Math.max(row.length - 1, 0)] += '...'
      ellipse = true
    }
  })
  row.forEach((n, i) => {
    ctx.fillText(n, x, y + (1 + i) * rowHeight)
  })
  ctx.restore()
}
export function drawText (ctx, canvasTitle, x, y, fontSize, color) {
  ctx.save()
  ctx.moveTo(0,0)
  ctx.fillStyle = color
  ctx.font = fontSize
  ctx.fillText(canvasTitle, x, y)
  ctx.restore()
}

export function drawRoundedRect (ctx, x, y, width, height, radius, backgroundColor) {
  ctx.save()
  ctx.moveTo(0,0)
  // 绘制圆角矩形
  ctx.beginPath()
  ctx.moveTo(x + radius, y)
  ctx.lineTo(x + width - radius, y)
  ctx.quadraticCurveTo(x + width, y, x + width, y + radius)
  ctx.lineTo(x + width, y + height - radius)
  ctx.quadraticCurveTo(x + width, y + height, x + width - radius, y + height)
  ctx.lineTo(x + radius, y + height)
  ctx.quadraticCurveTo(x, y + height, x, y + height - radius)
  ctx.lineTo(x, y + radius)
  ctx.quadraticCurveTo(x, y, x + radius, y)
  ctx.fillStyle = backgroundColor
  ctx.fill()
  ctx.restore()
}
export function roundImage (ctx, image, radius, x, y, width, height) {
  // 绘制圆角矩形作为遮罩层
  ctx.save()
  ctx.moveTo(0,0)
  ctx.beginPath()
  ctx.moveTo(x + radius, y)
  ctx.lineTo(x + width - radius, y)
  ctx.quadraticCurveTo(x + width, y, x + width, y + radius)
  ctx.lineTo(x + width, y + height - radius)
  ctx.quadraticCurveTo(x + width, y + height, x + width - radius, y + height)
  ctx.lineTo(x + radius, y + height)
  ctx.quadraticCurveTo(x, y + height, x, y + height - radius)
  ctx.lineTo(x, y + radius)
  ctx.quadraticCurveTo(x, y, x + radius, y)
  ctx.closePath()
  ctx.clip()

  ctx.drawImage(image, x, y, width, height)
  ctx.restore()
}

export function circleImg (ctx, img, x, y, r) {
  let d = 2 * r
  let cx = x + r
  let cy = y + r
  ctx.save()
  ctx.beginPath()
  ctx.arc(cx, cy, r, 0, 2 * Math.PI)
  ctx.clip()
  ctx.drawImage(img, x, y, d, d)
  ctx.restore()
}
