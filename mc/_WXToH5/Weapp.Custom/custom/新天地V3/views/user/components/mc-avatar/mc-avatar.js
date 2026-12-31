// components/mc-camera/mc-camera.js
var common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const baseBehavior = require('../../../../utils/behavior/baseBehavior.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer(newVal, oldVal) {
        if (newVal) {
          let userhead = this.data.userhead
          userhead.NickName1 = userhead.NickName
          userhead.avatarUrl = userhead.avatarUrl
          this.setData({
            isShow: newVal,
            rechooseimg: false,
            pindex: null,
            userhead,
            isinput: false,
          })
        }
      }
    },
    avatarUrl:{
      type: String,
      value: '',
      observer(newVal, oldVal) {
        let avatarUrl = this.data.avatarUrl
        avatarUrl = newVal?avatarUrl:this.data.userhead.Avatar
        this.setData({
          avatarUrl,
        })
      }
      
    },
    userhead: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        let userhead = this.data.userhead
        let avatarUrl = this.data.avatarUrl
        let disabled = this.data.disabled
        userhead.NickName1 = oldVal.NickName1===''?'':oldVal.NickName1
        avatarUrl = userhead.Avatar
        disabled = oldVal.NickName1===''?true:false

        this.setData({
          userhead,
          avatarUrl,
          disabled,
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    avatarUrl: '',
    headpics: [
      ['https://i1.mallcoo.cn/sp_mall/71gd605a-d6c4-41ad-ae31-fd34a4ca5414.png', 'https://i1.mallcoo.cn/sp_mall/75gd6187-8efd-40b8-81fb-7758cce4d6d7.png', 'https://i1.mallcoo.cn/sp_mall/7cga6595-b325-462f-9f26-95999af69e45.png', 'https://i1.mallcoo.cn/sp_mall/75g06e54-7078-4a23-bfe6-ed50f232b5f6.png'],
      ['https://i1.mallcoo.cn/sp_mall/7bg06ab9-ea87-4202-974c-7346f03ffe58.png', 'https://i1.mallcoo.cn/sp_mall/79g360e0-136c-4bb6-9826-282b5157defd.png', 'https://i1.mallcoo.cn/sp_mall/76gf6a35-6167-4ad7-a1ee-afb30d52ed65.png', 'https://i1.mallcoo.cn/sp_mall/78g963a7-1bb1-457e-aafa-5d130ca734ea.png'],
      ['https://i1.mallcoo.cn/sp_mall/7fgb6d2d-639d-47d4-81b8-605de0624f2d.png', 'https://i1.mallcoo.cn/sp_mall/7fg86ffc-ac4c-4d2b-b65e-42eb52dfde96.png', 'https://i1.mallcoo.cn/sp_mall/7egc69b2-576c-4e3f-9731-ff718dc9daa9.png', 'https://i1.mallcoo.cn/sp_mall/79g86359-346f-442e-a9e8-80f27490e34d.png'],
      ['https://i1.mallcoo.cn/sp_mall/76ga6d59-7e79-4696-8391-33bcd3ce4855.png', 'https://i1.mallcoo.cn/sp_mall/78g06274-7cb8-4603-8bde-4c4075ab3eca.png', 'https://i1.mallcoo.cn/sp_mall/79g36dcf-7a6f-45d6-b47d-32f7812c0143.png', 'https://i1.mallcoo.cn/sp_mall/77gf67f1-f214-4627-8f03-425cd8fa5225.png']
    ],
    pindex: null,
    addnum: 0,
    headarr: [],
    userhead: null,
    disabled: false,
    rechooseimg: false,
    isinput: false, //昵称正在编辑中
  },

  attached() {
    this.setData({
      headarr: this.data.headpics[this.data.addnum]
    })
  },

  pageLifetimes: {
    show(){
      this.setData({
        pindex:null,
      })
    },
    hide() {
      this.setData({
        rechooseimg:false,
      })
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //换一换
    exchangepic() {
      let headarrs = this.data.headpics
      let headarr = this.data.headarr
      let addnum = this.data.addnum
      addnum = addnum < 3 ? addnum + 1 : 0
      headarr = headarrs[addnum]
      this.setData({
        headarr,
        addnum,
        pindex: null,
      })
    },

    //选择某一个系统头像
    headchoose(e) {
      let idx = e.currentTarget.dataset.index
      let headarr = this.data.headarr
      let avatarUrl = this.data.avatarUrl
      let rechooseimg = this.data.rechooseimg
      rechooseimg = headarr[idx] != avatarUrl ? true : false
      this.setData({
        avatarUrl: headarr[idx],
        pindex: idx,
        rechooseimg,
      })
    },

    //更换头像调用原生组件
    onChooseAvatar(e) {
      const { avatarUrl } = e.detail
      console.log('------e',e)
      let rechooseimg = this.data.rechooseimg
      let userhead = this.data.userhead
      let avatarUrln = this.data.avatarUrl
      // Avatar1 是临时储存的图片，如果未保存关闭弹框则清除
      userhead.Avatar1 = avatarUrl
      // userhead.Avatar = avatarUrl

      rechooseimg = avatarUrl != avatarUrln ? true : false
      this.setData({
        avatarUrl,
        pindex: null,
        rechooseimg,
        userhead,
      })
    },

    //关闭弹框
    HandleClose() {
      let userhead = this.data.userhead
      let avatarUrl = this.data.avatarUrl
      userhead.NickName1 = !userhead.NickName1 ? userhead.NickName : userhead.NickName1
      avatarUrl = userhead.Avatar
      this.setData({
        isShow: false,
        userhead,
        avatarUrl,
        disabled: false,
      })
    },

    //已输入
    inputshow1(e) {
      let text = e.detail.value
      let disabled = this.data.disabled
      let userhead = this.data.userhead
      userhead.NickName1 = text.replace(/^\s+|\s+$/g,'')
      disabled = userhead.NickName1 ? false : true
      this.setData({
        disabled,
        userhead,
        isinput: true,
      })
    },

    //focus || blur
    inputshow2(e){
      //失去焦点时如果input 没有值时则为false否则为true
      let text = e.detail.value
      let isinput = this.data.isinput
      isinput = text==''?false:true
      this.setData({
        isinput,
      })
    },

    //清除昵称
    delename() {
      let userhead = this.data.userhead
      userhead.NickName1 = ''
      this.setData({
        userhead,
        disabled: true,
        isinput: false,
      })
    },

    //确认修改信息
    confirminfo() {
      if (this.data.disabled) return
      this.setInfo([this.data.avatarUrl], (finalAvatar) => {
        // 把最新的头像/昵称回传给外层组件，避免外层拿不到 detail 只能兜底旧值
        const userhead = this.data.userhead || {}
        // finalAvatar 优先使用 setInfo 里回传的服务器最终地址（避免本地临时路径）
        const avatar = finalAvatar || this.data.avatarUrl
        this.triggerEvent('confirminfo', {
          Avatar: avatar,
          NickName: userhead.NickName1 || userhead.NickName || '',
          avatarUrl: avatar,
          NickName1: userhead.NickName1 || '',
        })
        this.setData({
          isShow: false,
        })
      })
    },

    //处理图片数据
    strInsert(str, length) {
      var reg = new RegExp('\\w{1,' + length + '}', 'g');
      let ma = str.match(reg);
      return ma.join('/');
    },

    //设置图片值
    setInfo(arr, callback) {
      let self = this
      console.log('arr',arr)
      if (self.data.rechooseimg) {
        //修改了头像
        if(arr[0].indexOf('_320x320_0_0_80') > 0){
          arr[0]=arr[0].replace('_320x320_0_0_80','')
        }
        if (arr[0].indexOf('sp_mall') > 0) {
          //如果是模板库中的头像或没有修改头像，则要处理下图片格式
          let lnum = arr[0].lastIndexOf("sp_mall")
          let last = arr[0].substring(lnum + 8, arr[0].length)
          let stepstr = last.substring(0, 6)
          let laststr = '/' + last.substring(6, last.length)
          let beforestr = this.strInsert(stepstr, 2)
          let newword = beforestr + laststr
          // 传回服务器最终地址：common.img_folder + '/' + newword
          self.sendInfo(2, newword, () => {
            callback && callback(common.img_folder + '/' + newword)
          })
        } else {
          //通过系统相册或拍照
          var fs = wx.getFileSystemManager(),
            base64Array = [];

          arr.forEach((item, index, array) => {
            let base64 = ['data:image/jpg;base64,' + fs.readFileSync(item, 'base64')];
            base64Array = base64Array.concat(base64);
          })
          common.uploadBase64("1.jpg", common.img_folder, base64Array[0], {
            successCallback: (res) => {
              // 上传成功：res.filePath 是服务器相对路径，拼上 img_folder 才是完整地址
              self.sendInfo(2, res.filePath, () => {
                callback && callback(common.img_folder + '/' + res.filePath)
              })
            }
          })
        }
      } else {
        //只修改了昵称
        self.sendInfo(1, null, () => {
          // 只改了昵称，头像用当前 avatarUrl（一般是服务器已有的头像）
          callback && callback(self.data.avatarUrl)
        })
      }
    },

    //修改提交服务器：无论成功/失败都执行 callback 并关闭弹窗
    sendInfo(num, imgpath, callback) {
      let data1 = {
        NickName: this.data.userhead.NickName1,
        MallID: getApp().globalData.mallId,
      }

      let data2 = Object.assign({}, data1, { Avatar: common.img_folder + '/' + imgpath })
      let postData = {}
      postData = num == 1 ? data1 : data2

      // 保证 callback 只执行一次（无论走 success / error / complete）
      let done = false
      const runCallback = () => {
        if (done) return
        done = true
        console.log('postData', postData)
        callback && callback()
      }

      common.invokeAPI(api.ApiRootUrl_User + "user/UpdateUser", postData, {
        successCallback() {
          runCallback()
        },
        errorCallback() {
          runCallback()
        },
        completeCallback() {
          // 兜底：即使 success / error 回调未触发，也确保 callback 执行
          runCallback()
        }
      })
    }
  }
})