<template>
  <view>
    <!--有头图时用这个-->
    <mc-head backgroundValue="rgba(255,255,255,0)" capsuletype="tint" v-if="shopDetailData.shopPhoto"></mc-head>

    <!--没头图时用这个-->
    <mc-head capsuletype="tint" v-if="!shopDetailData.shopPhoto"></mc-head>

    <view class="wrap" :style="!shopDetailData.shopPhoto ? wrapStyle : ''">
      <!--头部-->
      <detailHead :shopDetailData="shopDetailData" />

      <!--优惠、活动、电影等业务-->
      <detailBusiness :shopDetailData="shopDetailData" :dsdata="dsdata" :recommendData="recommendData" :sid="sid"
        ref="businessref" />

      <!--评论留言-->
      <detailComment :sid="sid" ref="commentref" />

      <!--固底菜单-->
      <detailBottom :shopDetailData="shopDetailData" :shareData="shareData" :sid="sid" />
    </view>
  </view>
</template>
<script>
// views/shop/detail/index.js
import detailHead from './components/detailHead.vue'
import detailBusiness from './components/detailBusiness.vue'
import detailComment from './components/detailComment.vue'
import detailBottom from './components/detailBottom.vue'
import { mapGetters } from 'vuex'

export default {
  components: { detailHead, detailBusiness, detailComment, detailBottom },
  data() {
    return {
      signid: 0,
      sid: '', //商铺id,
      pageTitle: '商户详情',
      shopDetailData: {
        shopPhoto: false,
        Corner: '',
        OpStatus: '',
        tagOShow: false,
        logo: '',
        Name: '',
        PerCost: '',
        MallcooPayHomeUrl: '',
        HasResv: false,
        PromotionInfo: '',
        AddressExt: '',
        BusinessHours: '',
        mapURL: '',
        HasMap: false,
        TelphoneString: '',
        shopQueueStatusList: '',
        HasQueue: false,
        ShopType: 0,
        Desc: '',
        tagList: [],
        IsComment: '',
        STitle: '',
      }, //商户详情数据
      recommend: 0, //商户推荐位
      recommendData: {
        Title: '',
        Photo: '',
        Desc1: '',
        ResUrl: '',
      }, //商户推荐位
      dsdata: {
        shopsList: [], //电商列表
        isHaveShops: false, //是否有电商商品
      },
    }
  },

  computed: {
    ...mapGetters(['platform']),
  },

  onLoad() {
    const { id } = this.$Route.query
    this.sid = id
    this.signid = id //埋点需要
    this.getShopDetail() // 获取商户数据
    this.recommendFun()
    // this.getShops()
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow(options) {
    setTimeout(() => {
      this.$refs.commentref.commentList()
    }, 100)
  },
  methods: {
    /**
     * 获取商户详情
     */
    async getShopDetail() {
      let source = 1
      if (this.platform === 'mp-weixin') {
        source = 1 // 微信小程序
      } else if (this.platform === 'h5') {
        source = 2 // H5
      } else if (this.platform === 'mp-alipay') {
        source = 3 // 支付宝小程序
      }
      const res = await this.$axios({
        url: 'api/home/shop/get',
        data: {
          ID: this.sid,
          Source: source,
          MallID: this.$store.getters.mid,
        },
      })

      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        if (res == null || res.d == null) return
        const result = res.d
        // 关联埋点
        this.Sa = {
          ...this.Sa,
          sid: this.sid,
          id: this.sid,
          tit: result.Name,
        }
        const floorID = res.d.FloorID == null ? 0 : res.d.FloorID

        //电影院的情况下去查看开通接口是否开启
        if (result.ShopType === 3) {
          this.GetCinemaConfig(result.IsComment, floorID, result.HasMap && result.ShopMode === 2)
        }

        //商户简介查看更多
        result.Desc = this.$common.formatRichText(res.d.Desc)

        //头图
        if (this.$common.isNullOrEmpty(res.d.Photo)) {
          result.shopPhoto = ''
        } else {
          result.shopPhoto = this.$common.formatImgUrl(res.d.Photo, 750, 562, '', '', '', '', 2) //头图
        }

        //非营业中要显示营业状态
        if (!this.$common.isNullOrEmpty(res.d.OpStatus) && res.d.OpStatus !== '营业中') {
          result.tagOShow = true
          result.OpStatus = res.d.OpStatus
        } else {
          result.tagOShow = false
          result.OpStatus = ''
        }

        //商户logo
        if (this.$common.isNullOrEmpty(res.d.Logo)) {
          result.logo = 'https://i1.mallcoo.cn/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
        } else {
          result.logo = this.$common.formatImgUrl(res.d.Logo, 160, 160)
        }

        //分享图片
        if (result.SPhoto !== '') {
          result.SPhoto = this.$common.formatImgUrl(res.d.SPhoto, 300, 240, 1, 100, '_raw')
        }

        //卡优惠
        if (this.$common.isNullOrEmpty(result.PromotionInfo)) {
          result.PromotionInfo = ''
        }

        //地址
        if (this.$common.isNullOrEmpty(result.AddressExt)) {
          result.AddressExt = ''
        }

        //营业时间
        if (this.$common.isNullOrEmpty(result.BusinessHours)) {
          result.BusinessHours = ''
        }

        //联系商家
        if (!this.$common.isNullOrEmpty(result.TelphoneList)) {
          const telArr = []

          for (const telItem of result.TelphoneList) {
            if (!this.$common.isNullOrEmpty(telItem.Phone)) {
              telArr.push(telItem.Phone)
            }
          }

          result.TelphoneString = telArr.join()
          result.TelPhoneStringCopy = telArr.join('，')
        } else {
          result.TelphoneString = ''
          result.TelPhoneStringCopy
        }

        //虚拟商户无地址
        if (result.ShopMode === 2) {
          const isAddress = 0
          this.setData({
            isAddress: isAddress,
          })
        }

        //到这去
        result.mapURL = this.$store.getters.domain + 'a/map/' + this.$store.getters.mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + this.sid

        //商户简介
        if (this.$common.isNullOrEmpty(result.Desc)) {
          result.Desc = ''
        }

        //简介标签
        if (!this.$common.isNullOrEmpty(result.Tag)) {
          const tagArr = result.Tag.split(',')
          const tagList = []
          tagArr.forEach((item) => {
            const obj = {}
            obj.tagName = item
            obj.tagUrl = `/v/shop/index/index?key=${encodeURI(item)}`
            tagList.push(obj)
          })
          result.tagList = tagList
        }

        //人均消费
        if (result.PerCost) {
          result.PerCost = result.PerCost.toFixed(2)
        }
        this.shopDetailData = result
        this.getshareData()

        //是否显示排号
        if (result.HasQueue) {
          this.getLineList()
        }

        if (result.HasGift) {
          this.$refs.businessref.getgift()
        }
      }
    },

    //获取分享数据
    getshareData() {
      if (this.shopDetailData.STitle !== '') {
        this.shareData.title = this.shopDetailData.STitle
      } else {
        this.shareData.title = this.shopDetailData.Name
      }
      if (this.shopDetailData.SPhoto !== '') {
        this.shareData.imageUrl = this.shopDetailData.SPhoto
      } else {
        this.shareData.imageUrl = this.shopDetailData.shopPhoto
      }
      // 动态设置分享数据
      this.shareData = Object.assign({}, this.shareData)
    },

    /**
     * 获取电影院配置
     */
    async GetCinemaConfig(IsComment, floorID, hasMap) {
      const isComment = IsComment || false

      const res = await this.$axios({
        url: `api/cinema/Cinema/GetCinemaConfig`,
        data: {
          MallID: this.$store.getters.mid,
          ShopID: this.sid,
        },
      })

      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        const data = res.d
        this.canBuy = true
        this.cinemaUrl = `${this.$store.getters.domain}a/cinema/${this.$store.getters.mid}/home/selectMovie?SID=${data.ShopID}&SName=${encodeURIComponent(data.ShopName || '')}&CID=${data.CinemaID}&MName=${encodeURIComponent(
          data.MallName || ''
        )}&isComment=${isComment}&Address=${encodeURIComponent(data.Position || '')}&floorID=${floorID}&hasMap=${hasMap}`
      }
    },

    //排号
    async getLineList() {
      const shopDetailData = this.shopDetailData

      if (shopDetailData) {
        const ids = []
        ids.push(shopDetailData.ID)

        const res = await this.$axios({
          url: this.$store.getters.domain + 'api/catering/Restaurant/GetLineStatusBatch',
          data: {
            MallID: this.$store.getters.mid,
            ShopIDList: ids,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const isQueue = res.d.IsQueue
          const shopQueueStatusList = res.d.ShopQueueStatusList

          if (isQueue && shopQueueStatusList != null) {
            for (var i in shopQueueStatusList) {
              if (shopQueueStatusList[i].ShopID === shopDetailData.ID) {
                const status = shopQueueStatusList[i].ShopQueueStatus
                let number = 0

                switch (status) {
                  case 0:
                    const seatModelList = shopQueueStatusList[i].SeatModelList

                    for (const m in seatModelList) {
                      number += seatModelList[m].WaitNum
                    }

                    shopQueueStatusList[i].numStr = number + shopQueueStatusList[i].QueueUnit
                    shopQueueStatusList[i].statusStr = '正在排队'
                    shopQueueStatusList[i].isNeednLineUp = true
                    shopQueueStatusList[i].lineUpUrl = this.$store.getters.domain + 'a/catering/' + this.$store.getters.mid + '/food/lineup?sid=' + shopQueueStatusList[i].ShopID
                    break

                  case 1:
                    shopQueueStatusList[i].statusStr = '需要现场取号'
                    shopQueueStatusList[i].isNeednLineUp = false
                    break

                  case 2:
                    shopQueueStatusList[i].statusStr = '当前不需要排队'
                    shopQueueStatusList[i].isNeednLineUp = false
                    break

                  case 3:
                    shopQueueStatusList[i].statusStr = '休息中'
                    shopQueueStatusList[i].isNeednLineUp = false
                    break

                  case 4:
                    shopQueueStatusList[i].statusStr = '暂停取号~'
                    shopQueueStatusList[i].isNeednLineUp = false
                    break

                  case 5:
                    shopQueueStatusList[i].statusStr = '暂停取号'
                    shopQueueStatusList[i].isNeednLineUp = false
                    break
                }

                shopDetailData.shopQueueStatusList = shopQueueStatusList[i]
              }
            }

            this.shopDetailData = shopDetailData
          }
        }
      }
    },

    //商户详情推荐位
    async recommendFun() {
      const res = await this.$axios({
        url: `api/content/Recommend/GetRecommend`,
        data: {
          MallID: this.$store.getters.mid,
          RefID: this.sid,
          ModuleID: 1, //1、 商户
          SubModuleID: 11, //11、商户详情
        },
      })

      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        if (res == null || res.d == null) return
        const recommend = 1
        const result = res.d
        result.Photo = this.$common.formatImgUrl(result.Photo, 710, 360, 3, 80, 'png')
        this.recommendData = result
        this.recommend = recommend
      }
    },

    // 到家电商列表
    async getShops(first) {
      const res = await this.$axios({
        url: `api/shopping/Product/GetList?_mid=${this.$store.getters.mid}&categoryId=&typeId=401&pi=1&ps=10&sid=${this.sid}`,
      })
      if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
        this.dsdata.isHaveShops = true

        if (!this.$common.isNullOrEmpty(res.d.ProducList)) {
          const list = []

          for (let i = 0; i < res.d.ProducList.length; i++) {
            if (i < 2) {
              const data = res.d.ProducList[i]
              const urlold = 'i1.mallcoo.cn/'
              let url = data.PhotoDefault

              if (!this.$common.isNullOrEmpty(url) && url.indexOf(urlold) !== -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }

              data.img = this.$common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg')
              data.pageurl = this.$store.getters.domain + 'a/shopping/' + this.$store.getters.mid + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
              list.push(data)
            }
          }

          this.dsdata.shopsList = list
        }
      }
    },
  },

  //用户点击右上角分享  这个方法只能写在父组件上
  onShareAppMessage(res) {
    return this.shareData
  },
}
</script>
<style lang="scss" scoped>
.wrap {
  @include iphoneBottom(padding-bottom, 150rpx);
}
</style>
