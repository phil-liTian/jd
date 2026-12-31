// formePackage/components/share/index.js
import fn from './fn';
import {debounce} from '../../utils/utils';
/**
 * this.selectComponent("#页面内组件id").shareWx();
 */
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    imgUrl: {
      type: String,
      value: '',
      observer: function (newVal, oldVal) {}

    },
    qrcode: {
      type: String,
      value: '',
      observer: function (newVal, oldVal) {}

    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    shareUrl: '',
  },
  ready() {
  },

  /**
   * 组件的方法列表
   */
  methods: {
    ...fn,
    shareWx:debounce(function(e){
      let peopleCount = e[0];
      let fn = e[1];
      console.log(peopleCount,'--------',fn)
      if(this.data.qrcode == '' || this.data.imgUrl == ''){
        wx.showToast({
          title: '缺少必要分享数据',
          icon:'none',
          duration:3000
        })
        return;
      }
      this.renderer(peopleCount,() => {
        console.log('shareWx ready');
        if (!this.data.shareUrl) return;
        wx.showShareImageMenu({
          path: this.data.shareUrl,
          success(res) {
            console.log(res)
            if(res.errMsg == 'showShareImageMenu:ok'){
              fn && fn()
            }
          },
          fail(){
            // fn && fn()
          }
        })
      })
    }),
    // shareWx(peopleCount,fn) {
    //   console.log(this.data)  
    //   if(this.data.qrcode == '' || this.data.imgUrl == ''){
    //     wx.showToast({
    //       title: '缺少必要分享数据',
    //       icon:'none',
    //       duration:3000
    //     })
    //     return;
    //   }
    //   this.renderer(peopleCount,() => {
    //     console.log('shareWx ready');
    //     if (!this.data.shareUrl) return;
    //     wx.showShareImageMenu({
    //       path: this.data.shareUrl,
    //       success(res) {
    //         console.log(res)
    //         if(res.errMsg == 'showShareImageMenu:ok'){
    //           fn && fn()
    //         }
    //       }
    //     })
    //   })


    // },
    downLoad() {
      if (!this.data.shareUrl) return;
      wx.saveImageToPhotosAlbum({
        filePath: this.data.shareUrl,
        success(res) {
          wx.showToast({
            title: '保存成功',
            icon: 'none'
          })
        }
      })
    },
  }
})