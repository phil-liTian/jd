<template>
  <div class="list_bg">
    <div :class="scrollPictureList.length > 0 ? 'banner' : 'display-none'">
      <Swiper ref="mySwiper" :options="swiperOptions">
        <swiper-slide v-for="item in scrollPictureList" :key="item.ID"
          ><a :href="item.OutLink"><img class="image" :src="item.Picture1" alt=""/></a
        ></swiper-slide>
      </Swiper>
      <div class="swiper-pagination pagination-bullets" slot="pagination"></div>
    </div>
    <div class="category-pop" :class="{ 'display-none': !showPop }">
      <div class="pop-header">
        <span class="pop-title">选择分类</span>
        <i class="pop-arrow" @click="closePop"></i>
      </div>
      <div class="pop-list">
        <span
          :class="item.isSelect ? 'pop-item pop-select' : 'pop-item'"
          v-for="item in categoryList"
          :key="item.ID"
          @click="cateSelet(item.ID, item.IsHotPlugin)"
          >{{ item.Name }}</span
        >
      </div>
    </div>
    <div class="mask" :class="{ 'display-none': !showPop }" @click="closePop"></div>
    <div class="category" ref="cateTop" id="aaa">
      <div class="item-top" v-for="item in categoryList" :key="item.ID" :ref="'cate' + item.ID" @click="cateSelet(item.ID, item.IsHotPlugin)">
        <span :class="item.IsHotPlugin ? 'text gradient-text' : 'text'" :style="item.IsHotPlugin ? 'font-family: newfont1; font-size: 16px' : ''">{{
          item.Name
        }}</span>
        <span :class="item.isSelect ? 'focus' : 'display-none'"></span>
      </div>
      <div class="blank"></div>
      <div class="more" @click="openPop">
        <i class="arrow-b"></i>
      </div>
    </div>
    <div class="category" ref="cateBottom">
      <div
        :class="item.isSelect ? 'item-bottom item-bottom-select' : 'item-bottom'"
        v-for="item in subCategoryList"
        :key="item.ID"
        @click="subCateSelet($event, item.ID, item.ParentID)"
      >
        <span :class="item.isSelect ? 'text text-select' : 'text'">{{ item.Name }}</span>
      </div>
    </div>
    <div class="activity-list">
      <div class="activity-detail" v-for="item in pluginList" :key="item.ID">
        <div class="activity-img">
          <img class="image" :src="item.Photo" alt="" />
          <img :class="{ tag: IsHotPlugin, 'display-none': !IsHotPlugin }" alt="pic" src="@/assets/appstore/img/hot.png" />
        </div>
        <div class="activity-info">
          <div class="title">{{ item.Name }}</div>
          <div class="sub">{{ item.Introduction }}</div>
          <div class="more" @click="learnMore(item.ID, item.SerialNo)">查看介绍 ></div>
        </div>
        <div class="play" v-if="item.ExperienceType == 1">
          <div class="text" @click="paly(item.CUrl)">体验游戏</div>
        </div>
        <div class="par-c1" :style="{ display: item.ExperienceType == 2 ? 'flex' : 'none' }">
          <!-- <div class="par-c1" v-if="item.ExperienceType == 2"> -->
          <wx-open-launch-weapp
            style="width: 78px"
            id="launch-btn"
            :username="item.AppletsAccountID ? item.AppletsAccountID : 'gh_ddf9f08dfa47'"
            :path="item.AppletsUrl ? item.AppletsUrl : 'pages/index/index?q=https://m-t.mallcoo.cn/home/10008'"
          >
            <script type="text/wxtag-template">
              <style>
                .play{
                  padding: 0 10px;
                  height: 28px;
                  border-radius: 28px;
                  background: #fef2df;
                  flex-shrink: 0;
                  align-self: center;
                }
                .text{
                  font-size: 14px;
                  color: #f5a623;
                  text-align: center;
                  position: relative;
                  top: 50%;
                  transform: translateY(-50%);
                }
              </style>
              <div class='play'>
                <div class="text">体验游戏</div>
              </div>
            </script>
          </wx-open-launch-weapp>
        </div>
      </div>
    </div>
    <div class="contact-us">
      <img class="image" alt="pic" src="@/assets/appstore/img/phone.png" />
      <span class="text"><a href="tel:4000480848">联系我们</a></span>
    </div>
    <div class="mask-full" :class="{ 'display-none': !showCode }"></div>
    <div class="code-dialog" :class="{ 'display-none': !showCode }">
      <div class="dialog">
        <span class="title">微信内长按识别二维码 体验游戏</span>
        <vue-qr class="code" :text="codeUrl" :size="184"></vue-qr>
      </div>
      <img class="close" alt="pic" @click="closeCode" src="https://i1.mallcoo.cn/sp_mall/6fmfq697-1d68-4ebe-a063-8d40a39a97db.png" />
    </div>
  </div>
</template>

<script>
import { GetScrollPictureList, GetPluginTypeList, GetPluginList } from '@/api/appstore'
import axios from 'axios'
import common from '@/utils/common'
import { formatImgUrl } from '@/utils/img'
import { Swiper, SwiperSlide } from 'vue-awesome-swiper'
import vueQr from 'vue-qr'
import wx from 'weixin-js-sdk'
export default {
  name: '',
  props: {
    msg: String,
  },
  components: {
    Swiper,
    SwiperSlide,
    vueQr,
  },
  data() {
    return {
      showPop: false,
      scrollPictureList: [], //轮播图
      subPluginTypeList: [], //所有二级分类数据
      categoryList: [], //一级分类列表
      subCategoryList: [], //二级分类列表
      pageIndex: 1,
      pageSize: 10,
      pluginList: [], //插件列表
      isLoading: false,
      isOver: false,
      pluginTypeID: '',
      subPluginTypeID: '',
      IsHotPlugin: true,
      swiperOptions: {
        spaceBetween: 30,
        watchSlidesProgress: true,
        pagination: {
          el: '.swiper-pagination',
          type: 'custom',
          //autoplayDisableOnInteraction : false,
          renderCustom: function(swiper, current, total) {
            var paginationHtml = ' '
            for (var i = 0; i < total; i++) {
              // 判断是不是激活焦点，是的话添加active类，不是就只添加基本样式类
              if (i === current - 1) {
                paginationHtml += '<span class="bullet-focus"></span>'
              } else {
                paginationHtml += '<span class="bullet-default"></span>'
              }
            }
            return paginationHtml
          },
        },
        //自动轮播
        autoplay: {
          delay: 2000,
          //当用户滑动图片后继续自动轮播
          disableOnInteraction: false,
        },
        //开启循环模式
        loop: false,
      },
      showCode: false,
      codeUrl: '1234',
      firstLoad: true,
    }
  },
  mounted() {
    // 添加滚动事件，检测滚动到页面底部
    window.addEventListener('scroll', this.scrollBottom)
    this.getScrollPictureList()
    // this.getPluginTypeList();
    this.getPluginList()
    //初始化微信开发标签
    this.initWx()
  },
  methods: {
    initWx() {
      var _url = window.location.href

      if (_url.indexOf('#') != -1) {
        _url = _url.substring(0, _url.indexOf('#'))
      }

      let data = {
        MallID: 10000,
        SigUrl: _url,
      }

      let request = axios.create({
        // withCredentials: false
      })

      request({
        method: 'post',
        data: `MallID=${data.MallID}&SigUrl=${data.SigUrl}`,
        url: `${process.env.VUE_APP_WEIXIN_DOMAIN}api/home/MP/GetWxConfigForMGJ`,
      }).then(res => {
        const {
          data: { d },
        } = res
        const $wxConfig = d
        wx.config({
          debug: false, // 开启调试模式,调用的所有api的返回值会在客户端alert出来，若要查看传入的参数，可以在pc端打开，参数信息会通过log打出，仅在pc端时才会打印。
          appId: $wxConfig.appid, // 必填，公众号的唯一标识
          timestamp: $wxConfig.timestamp, // 必填，生成签名的时间戳
          nonceStr: $wxConfig.noncestr, // 必填，生成签名的随机串
          signature: $wxConfig.signature, // 必填，签名，见附录1
          jsApiList: ['onMenuShareTimeline', 'onMenuShareAppMessage'], // 必填，需要使用的JS接口列表，所有JS接口列表见附录2
          openTagList: ['wx-open-launch-weapp'], // 可选，需要使用的开放标签列表，例如['wx-open-launch-app']
        })
      })
    },
    initWeapp() {},
    scrollBottom() {
      var h = document.documentElement.clientHeight
      var h1 = document.documentElement.scrollHeight
      var h2 = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0
      // 离底部100px && 非加载中状态
      if (h2 >= h1 - h - 400 && !this.isLoading) {
        this.getPluginList()
      }
    },
    openPop() {
      this.showPop = true
      document.body.style.overflow = 'hidden'
    },
    closePop() {
      this.showPop = false
      document.body.style.removeProperty('overflow')
    },
    paly(url) {
      window.location.href = url
    },
    closeCode() {
      this.showCode = false
      document.body.style.removeProperty('overflow')
    },
    learnMore(id, serialNo) {
      let query = {
        id: id,
        sn: serialNo,
      }
      this.$router.push({ path: '/m/appstore/home/detail', query: query })
    },
    //获取轮播图列表
    async getScrollPictureList() {
      let res = await GetScrollPictureList()
      if (res.m == 1) {
        let list = res.d.map(item => {
          item.Picture1 = formatImgUrl(item.Picture1, 686, 320, 1, 100)
          return item
        })
        this.scrollPictureList = list
      }
    },
    //获取一级、二级分类列表
    async getPluginTypeList() {
      let res = await GetPluginTypeList()
      if (res.m == 1) {
        let pluginTypeList = res.d.filter(item => {
          item.IsHotPlugin = false
          item.isSelect = false
          return common.isNullOrEmpty(item.ParentID)
        })
        let subPluginTypeList = res.d.filter(item => {
          return !common.isNullOrEmpty(item.ParentID)
        })
        let hot = {
          ID: 'hot',
          ParentID: null,
          Name: '热门推荐',
          IsHotPlugin: true,
          isSelect: true,
        }
        if (!this.nohot) {
          pluginTypeList.unshift(hot)
          this.categoryList = pluginTypeList
          this.subPluginTypeList = subPluginTypeList
        } else {
          this.categoryList = pluginTypeList
          this.subPluginTypeList = subPluginTypeList
          this.$nextTick(() => {
            this.cateSelet(this.categoryList[0].ID)
          })
        }
        // let all = {
        //   ID: "all",
        //   ParentID: null,
        //   Name: "全部",
        //   IsHotPlugin: false,
        //   isSelect: false
        // }
        // pluginTypeList.unshift(all);
        // this.categoryList = pluginTypeList;
        // //console.log(JSON.stringify(pluginTypeList))
        // this.subPluginTypeList = subPluginTypeList;
      }
    },
    moveCategory(rect, isTop) {
      let halfScreenWidth = document.body.clientWidth / 2
      let categoryRefs
      if (isTop) {
        categoryRefs = this.$refs.cateTop
      } else {
        categoryRefs = this.$refs.cateBottom
      }
      let halfWidth = rect.width / 2
      let diff = rect.left - halfScreenWidth
      let moveDistance = diff + halfWidth
      let mScrollLeft = categoryRefs.scrollLeft
      let mMoveDistance = moveDistance
      if (moveDistance > 0) {
        let interval = window.setInterval(function() {
          categoryRefs.scrollLeft += 10
          moveDistance -= 10
          if (moveDistance <= 0) {
            categoryRefs.scrollLeft = mScrollLeft + mMoveDistance
            window.clearInterval(interval)
          }
        }, 2)
      } else {
        let interval = window.setInterval(function() {
          categoryRefs.scrollLeft -= 10
          moveDistance += 10
          if (moveDistance >= 0) {
            categoryRefs.scrollLeft = mScrollLeft + mMoveDistance
            window.clearInterval(interval)
          }
        }, 2)
      }
    },
    cateSelet(id, isHotPlugin) {
      let refs = this.$refs['cate' + id]
      let rect = refs[0].getBoundingClientRect()
      //let rect = e.target.getBoundingClientRect()
      this.moveCategory(rect, true)
      let list = this.categoryList.map(item => {
        item.ID == id ? (item.isSelect = true) : (item.isSelect = false)
        return item
      })
      let subList = this.subPluginTypeList.filter(item => {
        return item.ParentID == id
      })
      //console.log("subList = ", subList)
      this.categoryList = list
      if (subList.length > 0) {
        let all = {
          ID: 'subAll',
          ParentID: null,
          Name: '全部',
          IsHotPlugin: false,
          isSelect: true,
        }
        subList.unshift(all)
      }
      this.subCategoryList = subList
      this.closePop()
      this.IsHotPlugin = isHotPlugin
      this.pluginList = []
      this.isOver = false
      if (id == 'all' || id == 'hot') {
        this.pluginTypeID = ''
      } else {
        this.pluginTypeID = id
      }
      this.subPluginTypeID = ''
      this.pageIndex = 1
      this.getPluginList()
    },
    subCateSelet(e, id, parentID) {
      let rect = e.target.getBoundingClientRect()
      this.moveCategory(rect, false)
      let subList = this.subCategoryList.map(item => {
        item.ID == id ? (item.isSelect = true) : (item.isSelect = false)
        return item
      })
      this.subCategoryList = subList
      if (id == 'subAll') {
        //全部
        this.subPluginTypeID = ''
      } else {
        this.subPluginTypeID = id
      }
      this.pluginList = []
      this.isOver = false
      this.pageIndex = 1
      this.getPluginList()
    },
    async getPluginList() {
      if (this.isLoading || this.isOver) {
        return
      }
      this.isLoading = true
      let data = {
        pluginTypeID: this.pluginTypeID,
        subPluginTypeID: this.subPluginTypeID,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        IsHotPlugin: this.IsHotPlugin,
      }
      let res = await GetPluginList(data)
      if (res.m == 1) {
        //查看是否有热门推荐
        if (this.firstLoad && res.d.length == 0) {
          console.log('没有热门推荐')
          this.firstLoad = false
          this.nohot = true
          this.isLoading = false
          this.getPluginTypeList()
          return
        } else if (this.firstLoad) {
          this.firstLoad = false
          this.getPluginTypeList()
        }

        let list = res.d
        if (list.length < this.pageSize) {
          this.isOver = true
        }
        if (list.length > 0) {
          for (let i in list) {
            if (!common.isNullOrEmpty(list[i].Photo)) {
              list[i].Photo = formatImgUrl(list[i].Photo, 80, 80, 1, 100)
            }
          }
          this.pluginList = this.pluginList.concat(list)
          // this.pluginList = [...this.pluginList, ...list]
          this.pageIndex++
        }
        this.isLoading = false
      }
    },
  },
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style lang="scss">
.par-c1 {
  display: flex;
  align-items: center;
}
#launch-btn {
  width: 78px;
}
@import '@/assets/appstore/css/appstore.scss';
</style>
