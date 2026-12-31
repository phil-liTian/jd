<template>
  <view>
    <mc-head v-if="hiddenSearch" title="提交信息"></mc-head>
    <mc-head v-if="!hiddenSearch" :title="'自助' + jifen" :showHome="false" :showBack="!hiddenSearch" backdelta="-1" @goBack="showShopWrap"></mc-head>
    <view class="wrap padb60 pagebottom190" :style="wrapStyle" :hidden="!hiddenSearch">
      <view class="r_title">上传图片</view>
      <view class="photoinfor">
        <mc-uploadImg :imgCount="maxnum" :initImgs="initImgs" :needCheck="false" @uploadevent="uploadStatus" :width="2000" :height="2000"></mc-uploadImg>
      </view>
      <view v-if="bonusdata.IsUserInfo" class="r_title">信息填写</view>
      <view v-if="bonusdata.IsUserInfo" class="set-pg">
        <view v-if="shopNamedata.isshow" class="t0 dis_flex" @click="showShopSearch">
          <view class="name">{{ shopNamedata.title }}</view>
          <view class="snum box_flex">
            <input class="_input" :placeholder="shopNamedata.placeTitle" placeholder-class="place-holder" :value="selectShopdata.name" />
          </view>
          <view class="icon-arrow-r"></view>
        </view>
        <view v-if="sumdata.isshow" class="t0 dis_flex">
          <view class="name">{{ sumdata.title }}</view>
          <view class="snum box_flex">
            <input class="_input" @input="inputtext" :data-name="sumdata.name" :placeholder="sumdata.placeTitle" placeholder-class="place-holder" />
          </view>
        </view>
        <view v-if="timedata.isshow" class="t0 dis_flex">
          <view class="name">{{ timedata.title }}</view>
          <view class="snum box_flex" @click="pickerClick('isShowPicker')">
            <view :class="time ? 'color-font' : 'place-holder'">{{ time ? time : '请选择消费时间(' + timedata.placeTitle + ')' }}</view>
            <mc-picker :visible.sync="isShowPicker" mode="date" :value="time" :current="true" fields="second" @confirm="setDataTime($event, item)" :disabled-after="false"> </mc-picker>
          </view>
          <view class="icon-arrow-r"></view>
        </view>
        <view v-if="posIddata.isshow" class="t0 dis_flex">
          <view class="name">{{ posIddata.title }}</view>
          <view class="snum box_flex">
            <input class="_input" @input="inputtext" :data-name="posIddata.name" :placeholder="posIddata.placeTitle" placeholder-class="place-holder" />
          </view>
        </view>
        <view v-if="dealdata.isshow" class="t0 dis_flex">
          <view class="name">{{ dealdata.title }}</view>
          <view class="snum box_flex">
            <input class="_input" @input="inputtext" :data-name="dealdata.name" :placeholder="dealdata.placeTitle" placeholder-class="place-holder" />
          </view>
        </view>
        <view v-if="payTpyedata.isshow" class="t0 dis_flex">
          <view class="name">{{ payTpyedata.title }}</view>
          <view class="snum box_flex" @click="pickerClick">
            <picker @change="bindPickerChange" :value="objectIndex" :range="payTpeycount" range-key="title">
              <view :class="objectTitle ? 'color-font' : 'place-holder'">{{ objectTitle ? objectTitle : payTpyedata.placeTitle }}</view>
            </picker>
          </view>
          <view class="icon-arrow-r"></view>
        </view>
        <view v-if="add1data.isshow" class="t0 dis_flex">
          <view class="name">{{ add1data.title }}</view>
          <view class="snum box_flex">
            <input class="_input" @input="inputtext" :data-name="add1data.name" :placeholder="add1data.placeTitle" placeholder-class="place-holder" />
          </view>
        </view>
        <view v-if="add2data.isshow" class="t0 dis_flex">
          <view class="name">{{ add2data.title }}</view>
          <view class="snum box_flex">
            <input class="_input" @input="inputtext" :data-name="add2data.name" :placeholder="add2data.placeTitle" placeholder-class="place-holder" />
          </view>
        </view>
      </view>
      <view class="warm-prompt">{{ bonusdata.PosTicketBonusBottomDesc }}</view>
      <view class="fixb_btn">
        <button class="btn2" @click="sendData">提交</button>
        <!--灰掉加disabled-->
      </view>
    </view>
    <view class="wrap" :style="wrapStyle" :hidden="hiddenSearch">
      <!--搜索-->
      <view class="hd_nav doub-hd" style="padding-bottom: 10rpx">
        <view class="navbar_sear_v2">
          <view class="nbar_c_v2" style="padding-right: 32rpx; margin: 0">
            <view class="search_v2">
              <view class="Sicon-glass"></view>
              <input placeholder-class="place-holder" @input="inputSearch" :focus="inputfocus" type="search" class="ipt_sear font14" placeholder="输入商户关键字搜索" />
            </view>
          </view>
        </view>
      </view>
      <!--搜索下拉列表-->
      <view class="sear_list sear_recording">
        <view class="sear_con">
          <block v-for="(item, index) in searchdata" :key="index">
            <view class="sear_con_item" @click="selectShopName" :data-shopdata="item">
              <view :class="'item ' + (!item.IsBonusShop ? 'dis_abled' : '')">
                <text class="shopname">{{ item.name }}</text>
                <text class="type">{{ item.SubCommercialTypeName }}</text>
                <text class="addr fr" v-if="!item.IsBonusShop">该商户不参与拍照{{ jifen }}</text>
              </view>
            </view>
          </block>
          <view v-if="searchdata.length < 1 && searchkey != ''" class="nodata">暂无数据</view>
        </view>
      </view>
      <view class="fixb_btn">
        <button class="btn2" @click="hiddenSearch = true">返回</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        scanType: 3,
        imgUrl: '65/94/b3/e4-537c-49bf-986b-58524af67744.png',
        userData: {},
        //用户积分资料
        maxnum: 1,
        ManyPhotoMinNumber: 1,
        ManyPhotoType: 0,
        isRetun: false,
        searchkey: '',
        //商户搜索输入内容
        searchdata: [],
        //商户搜索到的数据
        bonusDataList: [],
        bonusdata: {
          IsUserInfo: false,
          PosTicketBonusBottomDesc: '',
        },
        sumdata: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        inputsumtext: '',
        timedata: {
          isshow: false,
          title: '',
        },
        shopNamedata: {
          isshow: false,
          title: '',
          placeTitle: '',
        },
        posIddata: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        inputposIdtext: '',
        dealdata: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        inputdealtext: '',
        payTpyedata: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        objectIndex: 0,
        objectTitle: '',
        payTpeycount: [
          {
            id: '1',
            title: '现金',
          },
          {
            id: '2',
            title: '支付宝',
          },
          {
            id: '3',
            title: '微信',
          },
          {
            id: '4',
            title: '银行卡',
          },
        ],
        //
        inputpayTpyetext: '',
        add1data: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        inputadd1text: '',
        add2data: {
          isshow: false,
          title: '',
          placeTitle: '',
          name: '',
        },
        inputadd2text: '',
        bonusImgList: [],
        bounimagelength: '',
        issubmit: false,
        hiddenSearch: true,
        selectShopdata: {
          name: '',
        },
        inputfocus: false,
        //input是否自动获取焦点
        time: '',
        payType: '',
        initImgs: [],
        isDealRequired: false,
        //交易单号是否必填（全局）
        isDealShow: false, //交易单号是否显示（全局）
        jifen: '',
        isShowPicker: false,
      }
    },
    onLoad: function (options) {
      const _this = this
      this.jifen = _this.$store.getters.ext.jifen
      if(options.resFiles) {
        let resFiles = decodeURIComponent(options.resFiles).split(',')
        if(resFiles.length) {
          let initImgs = resFiles.map(m => {
            return {
              path: _this.$common.formatImgUrl(_this.$common.img_folder + '/' + m, 400, 400, 3, 100, '_raw'),
              filePath: m,
            }
          })
          this.initImgs = initImgs
          this.bonusImgList = resFiles
        }
      }else if (options.PosTicketPhoto) {
        const filePath = decodeURIComponent(options.PosTicketPhoto)
        const path = this.$common.formatImgUrl(_this.$common.img_folder + '/' + filePath, 160, 160, 1, 100, '_raw')
        this.bonusImgList = [filePath]
        this.initImgs = [
          {
            path,
            filePath,
          },
        ]
      }
    },
    onShow() {
      this.initBonusData()
    },
    methods: {
      //搜索商户
      async suggestJS(suggestStr) {
        var self = this
        var v = ''

        if (typeof suggestStr != 'undefined' && !self.$common.isNullOrEmpty(suggestStr)) {
          v = decodeURI(suggestStr.trim())
        }

        if (v != '') {
          const res = await self.$axios({
            url: 'api/user/user/GetShopList',
            data: {
              MallID: self.$store.getters.mid,
              ShopName: v,
            },
          })
          if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
            var shopdata = res.d

            for (var i = 0; i < res.d.length; i++) {
              var data = shopdata[i]
              var address =
                (!self.$common.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') +
                (!self.$common.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') +
                ' ' +
                (!self.$common.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '')
              var id = res.d[i].ID
              var name = res.d[i].Name
              var subCategory = res.d[i].SubCommercialTypeName
              data.address = address
              data.id = id
              data.name = name
              data.subCategory = subCategory
              shopdata[i] = data
            }
            self.searchdata = shopdata
          }
        } else {
          self.searchdata = []
        }
      },
      //初始化用户积分资料
      async initBonusData() {
        const self = this
        const res = await self.$axios({
          url: 'api/user/user/GetMallBonusConfig',
          data: {
            MallID: self.$store.getters.mid,
          },
        })
        if (res.m == 1 && res != null && res.d != null) {
          var alldata = res.d

          if (res.d.IsManyPhoto) {
            if (res.d.ManyPhotoType === 1) {
              self.maxnum = res.d.ManyPhotoMaxNumber
              self.ManyPhotoType = res.d.ManyPhotoType
              self.ManyPhotoMinNumber = res.d.ManyPhotoMinNumber
            } else {
              self.maxnum = res.d.PhotoNumber
              self.ManyPhotoType = res.d.ManyPhotoType
            }
          }

          if (!self.$common.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
            alldata.PosTicketBonusBottomDesc = res.d.PosTicketBonusBottomDesc
          } else {
            alldata.PosTicketBonusBottomDesc = ''
          }

          if (res.d.PosTicketBonusDataList != null && res.d.PosTicketBonusDataList.length > 0) {
            var bonusDatalist = res.d.PosTicketBonusDataList
            self.setData({
              bonusDataList: bonusDatalist,
            })

            for (var i = 0; i < res.d.PosTicketBonusDataList.length; i++) {
              var data = res.d.PosTicketBonusDataList[i]

              switch (data.Name) {
                case '消费金额':
                  self.setData({
                    sumdata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case '消费时间':
                  self.setData({
                    timedata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case '消费商户':
                  self.setData({
                    shopNamedata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case 'POS机号':
                  self.setData({
                    posIddata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case '交易单号':
                  self.setData({
                    dealdata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                    isDealRequired: data.IsRequired,
                    isDealShow: data.IsShow,
                  })
                  break

                case '支付方式':
                  self.setData({
                    payTpyedata: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case '附加1':
                  self.setData({
                    add1data: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break

                case '附加2':
                  self.setData({
                    add2data: {
                      isshow: data.IsShow,
                      name: data.Name,
                      title: data.ShowName,
                      placeTitle: data.IsRequired ? '必填' : '选填',
                    },
                  })
                  break
              }
            }
          }

          self.setData({
            bonusdata: alldata,
          })
        } else {
          self.$common.showToast(self.$common.errMsg(res.e))
        }
      },
      async sendpostData() {
        const self = this
        self.issubmit = true
        var infoData = {
          MallID: self.$store.getters.mid,
          //PosTicketPhoto: self.info.img,
          ShopID: self.selectShopdata.id,
          ShopName: self.selectShopdata.name,
          Amount: self.inputsumtext,
          TradeTimeStr: self.time,
          DeviceID: self.inputposIdtext,
          SerialNo: self.inputdealtext,
          PosTicketPhotoList: self.bonusImgList,
          Additional1: self.inputadd1text,
          Additional2: self.inputadd2text,
          PayType: self.payType,
        }
        const res = await self.$axios({
          url: 'api/user/user/RegisterPosTicket',
          data: infoData,
        })
        if (res) {
          if (res.m == 1) {
            self.$common.goRoutePage({
              url: 'v/user/selfintegralok/index?scanType=' + self.scanType,
              routeType: 'replace',
            })
          } else if (res.m == -1) {
            self.$common.showToast(res.e)
          } else if (res.m == 403) {
            self.gotoOBC(res.e)
          } else {
            self.$common.showToast(res.e)
          }

          setTimeout(function () {
            self.issubmit = false
          }, 10000)
        }
      },
      //数据提交
      sendData() {
        const self = this
        self.$common.throttle(
          (function () {
            if (!self.bonusImgList.length) {
              self.$common.showToast('请上传小票图片')
              return false
            } // if (self.data.bonusdata.IsUserInfo == false) {
            //   return true;
            // }

            if (self.bonusdata.IsUserInfo && self.bonusDataList != null && self.bonusDataList.length > 0) {
              for (var i = 0; i < self.bonusDataList.length; i++) {
                var data = self.bonusDataList[i]

                if (!data.IsRequired || !data.IsShow) {
                  continue
                }

                var showName = ''

                switch (data.Name) {
                  case '消费金额':
                    if (self.inputsumtext == '') {
                      self.$common.showToast(data.ShowName + '不能为空')
                      return false
                    } else {
                      var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/

                      if (fix_amountTest.test(self.inputsumtext) == false) {
                        self.$common.showToast('请输入有效的' + data.ShowName)
                        return false
                      } else if (self.inputsumtext <= 0) {
                        self.$common.showToast(data.ShowName + '必须大于0')
                        return false
                      }
                    }

                    break

                  case '消费时间':
                    showName = data.ShowName

                    if (self.time == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case '消费商户':
                    showName = data.ShowName

                    if (self.selectShopdata.name == '' || self.selectShopdata.id == '' || self.selectShopdata.id == null) {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case 'POS机号':
                    showName = data.ShowName

                    if (self.inputposIdtext == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case '交易单号':
                    showName = data.ShowName

                    if (self.inputdealtext == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case '支付方式':
                    showName = data.ShowName

                    if (self.objectTitle == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case '附加1':
                    showName = data.ShowName

                    if (self.inputadd1text == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break

                  case '附加2':
                    showName = data.ShowName

                    if (self.inputadd2text == '') {
                      self.$common.showToast(showName + '不能为空')
                      return false
                    }

                    break
                }
              }
            }

            if (self.issubmit) {
              return
            }

            if (self.ManyPhotoType === 1) {
              if (self.bonusImgList.length < self.ManyPhotoMinNumber) {
                self.$common.showToast('支持上传' + self.ManyPhotoMinNumber + '-' + self.maxnum + '张图片，请重新上传')
                return
              }
              self.sendpostData()
            } else if (self.bonusImgList.length < self.maxnum) {
              self.$common.showToast('至少上传' + self.maxnum + '张图片')
            } else {
              self.sendpostData()
            }
          })(),
          1500
        )
      },
      gotoOBC: function (message) {
        const self = this
        var url = 'v/user/obc/index?callbackUrl=' + encodeURIComponent(this.route)
        uni.showModal({
          title: '',
          content: 'message',
          showCancel: true,
          cancelText: '取消',
          confirmText: '去开卡',
          confirmColor: '',
          success: function (res) {
            if (res.confirm) {
              self.$common.goRoutePage({ url: url })
            }
          },
          fail: function (res) {},
          complete: function (res) {},
        })
      },
      showShopWrap: function () {
        this.setData({
          hiddenSearch: true,
        })
      },
      pickerClick: function (type) {
        uni.hideKeyboard()
        if (type === 'isShowPicker') {
          this.isShowPicker = true
        }
      },
      //需要输入的内容
      inputtext: function (e) {
        const self = this
        var titles = e.currentTarget.dataset.name
        var inputcontent = e.detail.value

        switch (titles) {
          case '消费金额':
            self.setData({
              inputsumtext: inputcontent,
            })
            break

          case '消费时间':
            break

          case '消费商户':
            break

          case 'POS机号':
            self.setData({
              inputposIdtext: inputcontent,
            })
            break

          case '交易单号':
            self.setData({
              inputdealtext: inputcontent,
            })
            break

          case '支付方式':
            break

          case '附加1':
            self.setData({
              inputadd1text: inputcontent,
            })
            break

          case '附加2':
            self.setData({
              inputadd2text: inputcontent,
            })
            break
        }
      },
      inputSearch: function (e) {
        const self = this
        var msg = e.detail.value
        self.setData({
          searchkey: msg,
        })
        self.suggestJS(msg)
      },
      bindPickerChange: function (e) {
        const self = this
        var title = self.payTpeycount[e.detail.value].title
        this.setData({
          payType: self.payTpeycount[e.detail.value].id,
          objectTitle: title,
        })
      },
      //点击按钮，执行图片上传操作
      uploadStatus: function (e) {
        if (e.detail.hasOwnProperty('baseFilePaths')) {
          this.setData({
            bonusImgList: e.detail.baseFilePaths,
          })
        }
      },
      //显示商户搜索
      showShopSearch: function () {
        this.setData({
          hiddenSearch: false,
          inputfocus: true,
        })
      },
      //选择商户名称
      selectShopName: function (e) {
        var shopdata = e.currentTarget.dataset.shopdata

        if (shopdata.IsBonusShop) {
          const bonusDataList = this.bonusDataList

          for (var i in bonusDataList) {
            if (bonusDataList[i].Name == '交易单号' && this.isDealShow) {
              bonusDataList[i].IsRequired = this.isDealRequired ? true : shopdata.IsStrongSerialNumberShop
            }
          }

          this.setData({
            selectShopdata: shopdata,
            hiddenSearch: true,
            inputfocus: false,
            dealdata: {
              isshow: this.isDealShow,
              name: this.dealdata.name,
              title: this.dealdata.title,
              placeTitle: this.isDealRequired ? '必填' : shopdata.IsStrongSerialNumberShop ? '必填' : '选填',
            },
            bonusDataList: bonusDataList,
          })
        }
      },
      // 设置选取的时间
      setDataTime: function (e) {
        this.time = e.value
      },
      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>

<style lang='scss'>
  page {
    background-color: $bg-gray-color;
  }
</style>
