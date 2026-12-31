// formePackage/components/verified/index.js
import _interface from '../../utils/interface';
import Ajax from '../../utils/ajax.js';
Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    verifiedVisible:false,
    isSubmit:false,
    name: '',
    code: '',
    avatar:'',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    async login(){
      wx.showLoading();
      this.setData({
        isSubmit:true
      })
      try{
        let res = await new Ajax({
          path: _interface.myVerified,
          data: {
            name:this.data.name,
            idNumber:this.data.code,
            base64:this.data.avatar,
          }
        })
        this.setData({
          isSubmit:false
        })
        
        if(res.code != 0)return;
        wx.hideLoading();
        wx.showToast({
          title: '实名认证成功',
          icon:'none',
        })
        this.closeVerified();
        this.triggerEvent('getVerified',true)
      }catch(err){
        this.setData({
          isSubmit:false
        })
        wx.hideLoading();
      }
    },
    showVerified(){
      this.setData({
        verifiedVisible:true
      })
    },
    closeVerified(){
      this.setData({
        verifiedVisible:false
      })
    },
    chooseImg(){
      if(!this.data.name || !this.data.code || this.data.code.length != 18){
        wx.showToast({
          title: '请输入正确信息',
          icon:'none'
        })
        return;
      }
      let that = this;
      wx.chooseMedia({
        count: 1,
        mediaType: ['image'],
        sourceType: ['album', 'camera'],
        camera: 'front',
        success(res) {
          console.log(res.tempFiles)
          wx.getFileSystemManager().readFile({
            filePath: res.tempFiles[0].tempFilePath,
            encoding: "base64", 
            success(ares) {
              console.log(ares)
              that.setData({
                // avatar: 'data:image/png;base64,' + ares.data
                avatar: ares.data
              },()=>{
                that.login();
              })
            }
          })
        }
      })
    },
    nameInput({
      detail
    }) {
      this.setData({
        name: detail.value
      })
    },
    codeInput({
      detail
    }) {
      this.setData({
        code: detail.value
      })
    },
  }
})