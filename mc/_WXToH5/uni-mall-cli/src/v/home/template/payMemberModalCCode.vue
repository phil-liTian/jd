<template>
  <view>
    <view class="pm-m-content" :style="{ 'margin-top': `${MarginTop}px` }">
      <view class="pm-m-inner">
        <view class="pm-m-title" v-if="showTitle">
          <template v-if="TitleStyle === 1">
            <image class="t-i" :src="titleIcon" mode="widthFix" />
            <view class="t" :style="{ color: TitleColer }">{{ Title }}</view>
            <image class="t-i" :src="titleIcon" mode="widthFix" />
          </template>
          <template v-if="TitleStyle === 2">
            <image class="t-img" :src="TitleImg" mode="heightFix" />
          </template>
        </view>
        <view class="pm-m-row" v-if="style === 1 && Showeffect === 1">
          <view class="pm-m-item" v-for="(item, index) in list" :key="index" :style="{ width: rowWidth }" @tap="gotoPage" :data-url="item.mppDetailUrl">
            <view class="l">
              <view class="l-img"><image class="_img" :src="item.Photo" mode="widthFix" /></view>
            </view>
            <view class="r">
              <view class="r-c">
                <view class="r-t" :style="{ color: NameColor }">{{ item.Name }}</view>
              </view>
            </view>
          </view>
        </view>
        <swiper :style="{ height: `${150 * lineNum}rpx` }" v-if="style === 1 && Showeffect === 2">
          <block v-for="(listitem, listindex) in listItems" :key="listindex">
            <swiper-item>
              <view class="pm-m-row">
                <block v-for="(item, itemindex) in list" :key="itemindex">
                  <view class="pm-m-item" :style="{ width: rowWidth }" @tap="gotoPage" :data-url="item.mppDetailUrl" v-if="itemindex < (listindex + 1) * ShowCountByLine * lineNum && itemindex >= listindex * ShowCountByLine * lineNum">
                    <view class="l">
                      <view class="l-img"><image class="_img" :src="item.Photo" mode="widthFix" /></view>
                    </view>
                    <view class="r">
                      <view class="r-c">
                        <view class="r-t" :style="{ color: NameColor }">{{ item.Name }}</view>
                      </view>
                    </view>
                  </view>
                </block>
              </view>
            </swiper-item>
          </block>
        </swiper>
        <view class="pm-m-list" v-if="style === 2">
          <view class="pm-m-item" v-for="(item, index) in list" :key="index" :style="{ 'border-bottom-color': SplitLineColor }" @tap="gotoPage" :data-url="item.mppDetailUrl">
            <view class="l">
              <view class="l-img"><image class="_img" :src="item.Photo" mode="widthFix" /></view>
            </view>
            <view class="r">
              <view class="r-c">
                <view class="r-t" :style="{ color: NameColor }">{{ item.Name }}</view>
                <view class="r-b" :style="{ color: DescColor }" v-if="item.SubName">{{ item.SubName }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>
<script>
  import { mapState, mapGetters } from 'vuex'
  export default {
    data() {
      return {
        style: 2,
        MarginTop: '',
        TitleStyle: '',
        TitleColer: '',
        TitleImg: '',
        NameColor: '',
        DescColor: '',
        SplitLineColor: '',
        titleIcon: this.$common.formatImgUrl('sp_mall/7a55m0c4-a9df-4656-adda-c5b5b17e4d10.png', 20, 20, 1, 100, '_raw'),
        ShowCountByLine: 3,
        Showeffect: 1,
        rowWidth: '33.33%',
        lineNum: 1,
        list: [],
        listItems: 0,
        Title: '',
        showTitle: false,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'appId', 'payVipCardSwiper']),
      ...mapState({}),
    },
    watch: {
      messages: {
        handler(val) {
          if (!val) return
          const datas = val.datas
          if (datas.TitleImg) {
            datas.TitleImg = this.$common.formatImgUrl(datas.TitleImg, 48, 48, 4, 100, '_raw')
          }
          datas.style = datas.MemberCardStyle
          datas.rowWidth = `${Math.floor((100 / datas.ShowCountByLine) * 100) / 100}%`
          datas.lineNum = datas.RevealRows
          Object.assign(this.$data, datas)
        },
        immediate: true,
      },
      payVipCardSwiper: {
        handler(val) {
          const { CardLevelID, CardLevelName } = val
          this.getAll(CardLevelID, CardLevelName)
        },
        immediate: false,
        deep: true,
      },
    },
    mounted() {
      this.getAll()
    },
    methods: {
      async getAll(CardLevelID = '', CardLevelName = '') {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_VIP}/MemberPlus/GetByCardLevelID`,
          data: {
            MallID: this.mid,
            CardLevelID,
          },
        })
        if (res.m === 1) {
          this.list = res.d.PrivilegeList.map((m) => {
            m.Photo = this.$common.formatImgUrl(m.Photo, 100, 100, 1, 80, '_row')
            m.mppDetailUrl = this.domain + 'a/vip/' + this.mid + '/Privilege/Detail?id=' + m.ID
            m.SubName = m.SubName ? m.SubName : ''
            return m
          })
          this.Title = CardLevelName + '专享' + res.d.PrivilegeList.length + '项权益'
          this.showTitle = true
          this.countListItems()
        }
      },
      countListItems() {
        const listNum = this.list.length
        const lineNum = this.lineNum
        const rows = this.ShowCountByLine
        this.listItems = Math.ceil(listNum / (lineNum * rows))
      },
      gotoPage(e) {
        if (e.currentTarget.dataset.url) {
          this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        }
      },
    },
  }
</script>
<style lang="scss">
  .pm-m-content {
    .pm-m-inner {
      position: relative;
      padding-top: 36rpx;
      image {
        height: auto;
      }
      .pm-m-title {
        display: flex;
        justify-content: center;
        align-items: center;
        .t {
          font-size: 34rpx;
          font-weight: 600;
          margin: 0 16rpx;
        }
        .t-i {
          width: 37rpx;
        }
        .t-img {
          height: 48rpx;
        }
      }
      .pm-m-list {
        padding: 0 94rpx;
        width: 100%;
        .pm-m-item {
          padding: 26rpx 0;
          display: flex;
          justify-content: space-between;
          border-bottom: 2rpx solid #efefef;
          align-items: center;
          &:last-child {
            border-bottom: none;
          }
        }
        .l-img {
          width: 100rpx;
          height: 100rpx;
          display: inline-block;
          border: 2rpx solid rgba(0, 0, 0, 0.12);
          border-radius: 12rpx;
          overflow: hidden;
          ._img {
            width: 100%;
            height: auto;
          }
        }
        .r {
          width: 420rpx;
          font-weight: 400;
          .r-t {
            font-size: 28rpx;
            color: #444444;
          }
          .r-b {
            font-size: 24rpx;
            color: #999999;
            margin-top: 8rpx;
          }
        }
      }
      .pm-m-row {
        padding: 0 32rpx;
        display: flex;
        justify-content: flex-start;
        flex-wrap: wrap;
        .pm-m-item {
          width: 33.33%;
          text-align: center;
          padding: 20rpx 0;
        }
        .l-img {
          ._img {
            width: 60rpx;
            height: auto;
          }
        }
        .r-c {
          margin-top: 16rpx;
          font-size: 24rpx;
          line-height: 33rpx;
        }
      }
    }
  }
</style>
