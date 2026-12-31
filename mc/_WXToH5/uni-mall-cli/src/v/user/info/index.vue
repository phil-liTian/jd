<template>
  <view>
    <!--views/user/info/index.wxml-->
    <mc-head title="账号设置"></mc-head>
    <view :class="'infopage' + (showcropper ? '  touchscroll' : '')" :style="wrapStyle">
      <view class="infoinner">
        <view class="set-head">
          <view class="headimg">
            <image :src="userData.Avatar" @tap="changeAvtar"></image>
            <view class="camera">
              <view class="uiconfont uicon-camera"></view>
            </view>
          </view>
        </view>
        <view class="infolist">
          <block v-for="(item, index) in infolist" :key="index">
            <view class="info-item" url @click="gotoPage" :data-url="item.url">
              <view class="name">{{ item.name }}</view>
              <view class="value" v-if="item.value">{{ item.value }}</view>
              <view class="righticon"></view>
            </view>
          </block>
        </view>
      </view>
      <view class="fd">
        <view class="dropout" @tap="loginOut">退出当前账户</view>
        <text class="word">如使用过程中出现账号相关异常情况\n可尝试使用退出当前账户解决</text>
      </view>

      <view class="topCropper dis_flex" v-if="showcropper">
        <button class="cancelCropper" @tap="cancelCropper" hover-class="none">取消</button>
        <button class="submitCropper" @tap="submitCropper" hover-class="none">确定</button>
      </view>
      <mcimgcropper ref="refimageCropper" :showImgCropper="showcropper" :img="src"></mcimgcropper>
      <!-- 弹框 -->
      <mc-modal ref="mcModal"></mc-modal>
    </view>
  </view>
</template>

<script>
  import mcimgcropper from '../components/mc-imgcropper/mc-imgcropper'
  export default {
    data() {
      return {
        userData: {
          Avatar: '',
        },
        //用户消息
        infolist: [],
        showcropper: false,
        src: '',
        width: 250,
        //宽度
        height: 250,
        //高度
        avtarImg: '',
        submitBtnText: '退出登录',
        isChangeAccount: false,
        isShowComfirm: false,
        customdata: '',
      }
    },
    components: { mcimgcropper },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},
    onShow: function () {
      this.getuserInfo() //获取用户消息
    },

    methods: {
      //获取用户数据
      async getuserInfo() {
        const postData = {
          MallID: this.$store.getters.mid,
        }
        const res = await this.$axios({
          url: `api/user/user/GetUserAndMallcardSetting`,
          data: postData,
        })
        if (res?.m === 1) {
          const data = res.d
          const strMobile = res.d.Mobile
          let customdata = '退出后需要使用当前手机号验证登录'
          if (this.$common.isNullOrEmpty(data.Avatar)) {
            data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
          } else {
            data.Avatar = this.$common.formatImgUrl(data.Avatar, 400, 400, 1, 100, '_raw', 1)
          }
          const list = [] // self.data.infolist;
          list.push({
            name: '修改昵称',
            url: `/v/user/nickname/index?name=${data.NickName}`,
            value: '',
          })
          list.push({
            name: '更新会员资料',
            url: `/v/user/cardinfo/index`,
            value: '',
          }) //是否允许更换账号

          if (res.d.IsChangeAccount) {
            this.isChangeAccount = true
            this.submitBtnText = '切换账号'
          }
          let isShowMobileChangePassword = true
          let showbindmobile = false //绑定手机号是否显示

          if ((!this.$common.isNullOrEmpty(strMobile) && strMobile.indexOf('Pho') > -1) || this.$common.isNullOrEmpty(strMobile)) {
            isShowMobileChangePassword = false
            showbindmobile = true
            customdata += '\n当账号未绑定手机号，退出后将导致当前账号无法再次登录'
          }
          if (res.d.IsHasPwd) {
            //是否需要修改密码
            list.push({
              name: '修改登录密码',
              url: `/v/user/password/index?showcode=${isShowMobileChangePassword}`,
              value: '',
            }) //
          }
          if (showbindmobile) {
            list.push({
              name: '绑定手机号',
              url: `v/user/bindmobile?redirectUrl=${this.pageUrl}`,
              value: '',
            })
          }
          if (!this.$common.isNullOrEmpty(strMobile) && strMobile.indexOf('Pho') < 0) {
            // const showMobile = this.$common.mobileDimmed(strMobile)
            if (res.d.IsAllowChangeMobile) {
              list.splice(4, 0, {
                name: '更换手机号',
                url: `/v/user/changemobile?redirectUrl=${this.pageUrl}`,
                value: strMobile,
              })
              this.getRealMobile()
            }
          }
          list.push(
            {
              name: '商场简介',
              url: `${this.$store.getters.domain}a/home/${this.$store.getters.mid}/Mall/Introduction`,
              value: '',
            },
            {
              name: '关于',
              url: `${this.$store.getters.domain}a/home/${this.$store.getters.mid}/Mall/About`,
              value: '',
            }
          )
          this.userData = data
          this.customdata = customdata
          // await this.getMallConfig(list) //获取商场配置，判断是否展示个人资料导出
          this.infolist = list
          this.$forceUpdate()
        }
      },
      //获取商场配置（个人资料导出相关）
      async getMallConfig(list) {
        try {
          const res = await this.$axios({
            url: 'api/user/Mall/GetMallConfig',
            data: {
              MallID: this.mid,
            },
          })
          if (res?.m === 1 && res?.d) {
            if (res.d.CanExportPersonalData) {
              const insertIndex = Math.max(0, list.length - 2)
              list.splice(insertIndex, 0, {
                name: '个人资料导出',
                url: `/v/user/dataexport/index?mid=${this.mid}`,
                value: '',
              })
            }
          }
        } catch (e) {}
      },
      //获取真实手机号避免国际号
      async getRealMobile() {
        var requestData = { MallID: this.$store.getters.mid }
        const res = await this.$axios({
          url: `api/user/user/GetUser`,
          data: requestData,
        })
        if (res?.m === 1 && res?.d?.Mobile) {
          this.infolist.forEach((item) => {
            if (item.name === '更换手机号') {
              item.value = this.$common.mobileDimmed(res.d.Mobile)
            }
          })
        }
      },
      //获取用户数据
      loginOut: function () {
        this.$showModal({
          title: '确认退出',
          content: this.customdata,
          confirmText: '确认退出',
          success: (res) => {
            this.isShowComfirm = false
            if (res.confirm) {
              this.confirm()
            }
          },
        })
      },
      async confirm() {
        const requestData = {
          UserID: this.$store.getters.uid,
          OpenID: this.$store.getters.wxOpenId || '',
          MiniOpenID: this.$store.getters.miniOpenId || '',
          MallID: this.$store.getters.mid,
          SNSType: this.$store.state.base.snsType,
        }
        const res = await this.$axios({
          url: `api/user/user/LoginOut`,
          data: requestData,
        })
        if (res.m === 1) {
          //清除本地保存的uid token phone
          this.$store.commit('user/cleanStorage')
          this.$common.setCookie(this.$siteCommon.Cookie_User_Checkin_Group, '0')
          this.$common.goRoutePage({
            url: `v/home/index/index`,
            routeType: 'replaceAll',
          })
        } else {
          this.$common.showToast(res?.e)
        }
      },

      cropperload() {
        // console.log('cropper初始化完成')
      },

      loadimage(e) {
        //重置图片角度、缩放、位置
        this.cropper.imgReset()
      },

      //修改头像按钮点击事件
      changeAvtar: function () {
        this.$common.chooseImage({
          count: 1,
          sizeType: ['original', 'compressed'],
          sourceType: ['album', 'camera'],
          success: (res) => {
            const tempFilesItem = res.tempFiles[0]
            this.src = tempFilesItem.path
            this.showcropper = true
          },
          fail: function (res) {},
          complete: function (res) {},
        })
      },

      //取消
      cancelCropper() {
        this.showcropper = false
      },
      //提交裁剪图片
      submitCropper() {
        this.$refs?.refimageCropper.getImageData((obj) => {
          const imgSrc = obj.url
          this.showcropper = false
          this.setImgData(imgSrc)
        })
      },

      //设置图片值
      setImgData: function (base64img) {
        uni.showLoading({
          title: '头像上传中',
        })

        this.$common.uploadBase64('1.jpg', this.$common.img_folder, base64img, {
          successCallback: (res) => {
            uni.hideLoading()
            this.uploadUserAvtar(res)
          },
          errorCallback: (res) => {
            uni.hideLoading()
          },
        })
      },
      async uploadUserAvtar(imgres) {
        const res = await this.$axios({
          url: `api/user/user/UpdateUser`,
          data: {
            Avatar: this.$common.img_folder + '/' + imgres.filePath,
            MallID: this.$store.getters.mid,
          },
        })
        if (res?.m === 1) {
          this.$common.showToast('头像修改成功')
          this.getuserInfo() //获取用户消息
        } else {
          this.$common.showToast('头像修改失败请重试')
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: $bg-pg-full;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .touchscroll {
    position: fixed;
    width: 100%;
  }

  .infopage {
    .infoinner {
      padding-bottom: 290rpx;
    }

    .set-head {
      padding-top: 80rpx;
      margin-bottom: 20rpx;

      .headimg {
        width: 160rpx;
        height: 160rpx;
        margin: 0 auto;
        position: relative;

        image {
          display: block;
          width: 160rpx;
          height: 160rpx;
          margin: 0 auto;
          border-radius: 80rpx;
        }

        .camera {
          position: absolute;
          right: 0;
          bottom: 0;
          width: 44rpx;
          height: 44rpx;
          border-radius: 22rpx;
          background: $theme-color;
          display: flex;
          align-items: center;
          justify-content: center;

          .uiconfont {
            font-size: 22rpx;
            color: $text-btn;
          }
        }
      }
    }

    .infolist {
      margin-top: 60rpx;
      padding: 0 32rpx;

      .info-item {
        line-height: 54rpx;
        padding: 30rpx 50rpx 30rpx 0;
        font-size: $h3-font-size;
        color: $gray-300;
        border-bottom: 1rpx solid $bg-gray-color;
        position: relative;

        &:last-child {
          border-bottom: none;
        }

        .name {
          display: inline-block;
        }

        .value {
          float: right;
        }

        .righticon {
          position: absolute;
          top: 54rpx;
          right: 10rpx;

          &::before {
            content: '';
            display: block;
            position: absolute;
            top: 0;
            left: 0;
            width: 1rpx;
            height: 16rpx;
            background: #c6cad3;
            transform: rotate(45deg);
          }

          &::after {
            content: '';
            display: block;
            position: absolute;
            top: -10rpx;
            left: 0;
            width: 1rpx;
            height: 16rpx;
            background: #c6cad3;
            transform: rotate(-45deg);
          }
        }
      }
    }
  }

  .fd {
    padding: 50rpx 0;
    text-align: center;
    position: fixed;
    bottom: 0;
    width: 100%;
    background: $bg-overlay;

    .dropout {
      background: $bg-input;
      border-radius: 44rpx;
      padding: 25rpx 0;
      margin: 0 32rpx 28rpx;
      color: $text-lv1;
      font-size: 28rpx;
    }

    .word {
      color: $text-lv2;
      line-height: 30rpx;
    }
  }

  .topCropper {
    position: absolute;
    width: 100%;
    top: 20px;
    /* #ifdef MP-WEIXIN */
    top: 100px;
    /* #endif */
    z-index: 10;
    overflow: hidden;
    display: flex;
    align-items: center;
    justify-content: space-evenly;

    button {
      display: block;
      font-size: 28rpx;
      z-index: 2;
      padding: 0 40rpx;
      height: 60rpx;
      line-height: 60rpx;
      color: $text-btn;
    }
  }
</style>
