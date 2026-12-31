const app = getApp();
import _interface from '../../utils/interface';
import {
  requestUrl
} from '../../utils/global';
const windowWidth = 480;
const windowHeight = 900;
export default {
  async renderer(peopleCount = 1,fn) {
    if (this.data.shareUrl) {
      fn()
      return;
    }
    let res = await this.randerShare(peopleCount);
    console.log('生成地址：', res)
    this.setData({
      shareUrl: res || ''
    })
    fn()

  },
  async randerShare(peopleCount = 1) {
    let {
      node: canvas
    } = await this.getCanvas('share');
    let ctx = this.setContext({
      canvas,
      width: windowWidth,
      height: windowHeight
    });
    ctx.fillStyle = '#fff';
    ctx.fillRect(0, 0, windowWidth, windowHeight)
    //背景图
    await this.drawUserBg(ctx, canvas)
    //title
    ctx.fillRect(0, 750, 480, 150)
    ctx.fillStyle = '#434343';
    ctx.font = "28px sans-serif";
    this.drawText(ctx, `${peopleCount == 1?'快来生成属于你的作品吧':'快来与我一起合拍吧~'}`, 30, 784, 332, 32);
    //detail
    ctx.fillStyle = '#8c8c8c';
    ctx.font = "24px sans-serif";
    this.drawText(ctx, `${peopleCount == 1?'YOU你定义~':'就等你来填空了,快来吧~'}`, 30, 832, 308, 24);
    //二维码
    await this.drawQrcode(ctx, canvas)
    return new Promise((resolve, reject) => {
      setTimeout(() => {
        wx.canvasToTempFilePath({
          x: 0,
          y: 0,
          width: 480,
          height: 900,
          destWidth: 480*2,
          destHeight: 900*2,
          canvas: canvas,
          success: (res) => {
            // 获得图片临时路径
            resolve(res.tempFilePath);


          }
        });
      }, 500);
    });

  },
  //绘制用户头像
  drawQrcode(ctx, canvas) {
    return new Promise((resolve, reject) => {
      let img = canvas.createImage();
      img.onload = (e) => {
        ctx.drawImage(img, 354, 774, 92, 92);
        resolve();
      }
      img.onerror = (e) => {
        console.log('二维码img加载失败:' + this.data.qrcode || '无二维码地址')
        reject();
      }
      img.src = this.data.qrcode
    });

  },
  drawUserBg(ctx, canvas) {
    let that =this;
    return new Promise((resolve, reject) => {
      wx.downloadFile({
        url: `${that.data.imgUrl}`,
        success(res) {
          let img = canvas.createImage();
          img.onload = (e) => {
            ctx.drawImage(img, 0, 0, 480, 750);
            resolve();
          }
          img.onerror = (e) => {
            reject();
            console.log('背景img加载失败:' + that.data.imgUrl || '无imgUrl地址')
          }
          img.src = res.tempFilePath;
        },
        error() {
          console.log('没有引入进来')
        }
      })

    });
  },
  /**
   * 绘制文字
   *
   * @export
   * @param {*} ctx canvas的 2d 对象
   * @param {string} t 绘制的文字
   * @param {number} x
   * @param {number} y
   * @param {number} w 文字宽度
   * @param {number} [l=30] 行高
   * @param {number} [limit=2] 行数
   */
  drawText(ctx, t, x, y, w, l = 30, limit = 1) {
    // 参数说明
    // ctx：canvas的 2d 对象，t：绘制的文字，x,y:文字坐标，w：文字最大宽度
    let chr = t.split('');
    let temp = '';
    let row = [];
    let limitIndex = 0;
    let wordsNum = 0;

    for (let a = 0; a < chr.length; a++) {
      wordsNum++;
      if (ctx.measureText(temp).width < w && ctx.measureText(temp + (chr[a])).width <= w) {
        temp += chr[a];
      } else {
        // 行数+1
        limitIndex++;
        if (limitIndex < limit) {
          row.push(temp);
          temp = chr[a];
        } else {
          break;
        }
      }
    }
    // 最后一行超出最大字数
    if (limitIndex === limit && chr.length > wordsNum) {
      temp = temp.substring(0, temp.length - 1) + '...';
    }

    row.push(temp);
    for (let b = 0; b < row.length; b++) {
      // 每行字体y坐标间隔30
      ctx.fillText(row[b], x, y + (b + 1) * l);
    }
  },

  getCanvas(id) {
    return new Promise((resolve, reject) => {
      let quert = wx.createSelectorQuery().in(this)
      quert.select(`#${id}`)
        .fields({
          node: true,
          size: true
        })
        .exec(res => {
          res ? resolve(res[0]) : reject(null);
        });
    });
  },
  setContext(res) {
    let {
      canvas,
      width,
      height
    } = res;
    const ctx = canvas.getContext('2d');

    const dpr = wx.getSystemInfoSync().pixelRatio;
    // 防止重复放大处理
    if (canvas.width !== width * dpr) {
      // 设置画布绘画尺寸 = CSS尺寸 * 设备像素比率。
      canvas.width = width * dpr;
      canvas.height = height * dpr;
      // 通过dpr缩放所有绘图操作
      ctx.scale(dpr, dpr);
    }

    return ctx;
  },
}