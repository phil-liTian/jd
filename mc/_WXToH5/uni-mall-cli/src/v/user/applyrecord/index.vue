<template>
  <view>
    <mc-head title="拍照申请记录" :backurl="backurl"></mc-head>
    <block v-if="pageLoading">
      <view class="h_tab" @tap="handletaplist" v-if="version === 'V2'">{{isOcr?'历史申请记录':'当前申请记录'}}</view>
      <view class="wrap" :style="wrapStyle" v-if="isOcr">
          <view class="ocr_record_list" v-if="pageData.length">
            <template v-for="(item, index) in pageData">
              <view class="or_item" @tap='gotoPage' :data-url='item.url'>
                <view class="or_logo">
                  <image class="_image" mode="aspectFit" :src="item.shopLogo" />
                </view>
                <view class="or_msg">
                  <view class="n">{{item.shopName}}</view>
                  <view class="t">{{item.submitTime}}</view>
                </view>
                <view class="or_r">
                  <view class="b s1" v-if="item.riskSiftInfoDto && item.riskSiftInfoDto.riskSiftStatus === 3">复核驳回</view>
                  <view class="b" v-else-if="item.consumeStatus === 2">+{{item.consumeBonus}}积分</view>
                  <view class="b s1" v-else-if="item.consumeStatus === 3 || item.mainProcessStatus === 8">未通过审核</view>
                  <view class="b s2" v-else>审核中</view>
                </view>
                <view class="or_i">
                  <view class="uiconfont uicon-arrow-right-copy"></view>
                </view>
              </view>
            </template>
          </view>
          <view class="loadnew" id="loadmsg">{{loadmsg}}</view>
          <view class="datanone" :style="'display:' + dataNone + ';'">
            <view class="inner" style="top:30%;">
              <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
              <view class="state font16">空空如也哦...</view>
            </view>
          </view>
      </view>
      <view class="wrap" v-else>
        <view>
          <view class="photorecords">
            <block v-for="(item, index) in pageData" :key="index">
              <view class="item dis_flex" @click="gotoPage" :data-url="item.url">
                <image :src="item.img"></image>
                <view class="con box_flex">
                  <view v-if="item.Status == 0 || item.Status == -2 || item == 2" class="f-graytip">审核中...</view>
                  <view v-else-if="item.Status == 1" class="f-greentip">{{ item.strconsume }}</view>
                  <view v-else-if="item.Status == -1" class="f-redtip">审核未通过（点击查看）</view>
                  <view class="time">{{ item.CreateTime }}</view>
                </view>
              </view>
            </block>
          </view>
          <view class="loadnew" id="loadmsg">
            {{ loadmsg }}
          </view>

          <view class="datanone" :style="'display:' + dataNone + ';'">
            <view class="inner" style="top: 30%">
              <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
              <view class="state font16">空空如也哦...</view>
            </view>
          </view>
        </view>
      </view>
    </block>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageIndex: 1,
        pageSize: 15,
        over: false,
        loading: false,
        loadmsg: '',
        dataNone: 'none',
        pageData: [],
        backurl: 'v/user/selfintegral/index',
        pagekey: '',
        isOcr: false,
        pageLoading: false,
        version: ''
      }
    },
    async onLoad() {
      Object.assign(this.$data, this.$options.data())
      let isOcr = this.$Route.query.ocr == '1'
      this.isOcr = isOcr
      this.pageLoading = true
      await this.getVersion()
      this.getdata()
    },
    onReachBottom() {
      this.loadMore()
    },
    methods: {
      handletaplist() {
        this.pageIndex = 1
        this.pageSize = 15
        this.lastId = ''
        this.over = false
        this.loading = false
        this.loadmsg = ''
        this.dataNone = 'none'
        this.pageData = []
        const isOcr = this.isOcr
        this.isOcr = !isOcr
        if(!isOcr) {
          this.handleOcrData()
        }else {
          this.handleData()
        }
      },
      async handleData() {
        const self = this

        if (self.over) {
          return false
        }

        self.loading = true
        const requestData = {
          MallID: this.$store.getters.mid,
          PageIndex: self.pageIndex,
          PageSize: self.pageSize,
        }
        const res = await this.$axios({
          url: 'api/user/user/GetPosTicketBonusListAll',
          data: requestData,
        })
        if (res.m === 1) {
          var result = res.d

          if (self.pageIndex != 1) {
            // 最后一页
            if (result != null && result.length < self.pageSize) {
              //self.data.over = true;
              if (self.dataNone == 'none') {
                self.loadmsg = '以上为全部'
                self.over = true
              }

              if (result.length == 0) {
                return
              }
            } else {
              self.loadmsg = '正在加载中...'
            }
          }

          self.pageIndex += 1
          var listall = self.pageData
          var list = result

          if (list.length > 0) {
            for (var i = 0; i < list.length; i++) {
              var datalist = list[i]
              datalist.img = self.$common.formatImgUrl('sp_mall/' + list[i].PosTicketPhoto, 50, 50, 3, 80)
              datalist.url = 'v/user/applyrecorddetals/index?id=' + datalist.ID
              if (list[i].Status == 1) {
                if (list[i].IsOnlyMark) {
                  datalist.strconsume = '消费' + list[i].Amount + '元 审核通过'
                } else {
                  datalist.strconsume = '消费' + list[i].Amount + '元 获得' + list[i].Bonus + this.$store.getters.ext.jifen
                }
              }

              list[i].CreateTime = self.$common.dateFormat(list[i].CreateTime, 'yyyy-MM-dd HH:mm:ss')
              list[i] = datalist
              listall.push(datalist)
            }

            if (list.length < self.pageSize) {
              self.loadmsg = '以上为全部'
              self.over = true
            }

            self.pageData = listall
          } else {
            self.dataNone = 'block'
          }
          self.loading = false
        }
      },
      async handleOcrData() {
        const self = this
        if (self.over) {
          return false
        }
        self.loading = true
        const requestData = {
          mallId: this.$store.getters.mid,
          pageIndex: self.pageIndex,
          pageSize: self.pageSize,
          lastId: self.lastId,
        }
        const res = await this.$axios({
          url: 'api/photobonus/Ticket/GetList',
          data: requestData,
        })
        if (res?.d?.data) {
          const result = res.d.data.data
          if (self.pageIndex != 1) {
            if (result != null && result.length < self.pageSize) {
              if (self.dataNone == 'none') {
                self.loadmsg = '以上为全部'
                self.over = true
              }
              if (result.length == 0) {
                return
              }
            } else {
              self.loadmsg = '正在加载中...'
            }
          }
          self.pageIndex = self.pageIndex + 1
          if (result?.length) {
            const listAll = self.pageData
            result.forEach((f) => {
              if (f.receiptInfo) {
                const item = f.receiptInfo
                if (item.shopInfo?.length) {
                  if (item.shopInfo[0].shopLogo) {
                    item.shopInfo[0].shopLogo = self.$common.formatImgUrl(item.shopInfo[0].shopLogo, 80, 80, 3, 100, '_row')
                  }
                  Object.assign(item, item.shopInfo[0])
                }
                Object.assign(f, item)
              }
              if (!f.shopLogo) {
                f.shopLogo = 'https://i1.mallcoo.cn/sp_mall/77ncx673-e2ff-4e6b-8876-62e2eb4bf935_80x80_3_0_100.png'
              }
              f.url = 'v/user/applyrecorddetals/index?orderNo=' + f.orderNo + '&ocr=1'
              listAll.push(f)
            })
            if (result.length < self.pageSize) {
              self.loadmsg = '以上为全部'
              self.over = true
            }
            self.pageData = listAll
          } else {
            self.dataNone = 'block'
          }
        }
        self.loading = false
      },
      getdata() {
        if (this.isOcr) {
          this.handleOcrData()
        } else {
          this.handleData()
        }
      },
      loadMore() {
        this.getdata(true)
      },
      getVersion() {
        return new Promise(async (resolve, reject) => {
          const res = await this.$axios({
            url: 'api/photobonus/Ticket/GetBonusVersion',
            data: {
              mallId: this.$store.getters.mid,
            },
          })
          if(res?.d?.data) {
            this.isOcr = res.d.data === 'V2'
            this.version = res.d.data
          }
          resolve(res.d.data)
        })
        
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
