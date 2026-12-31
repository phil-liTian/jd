<template>
  <view>
    <view :style="'position:' + (!hiddenCateBox ? 'fixed' : 'static') + ';width:100%'">
      <!-- 顶部导航 -->
      <mc-head :title="setTingData.projectName"></mc-head>
      <!-- 主体内容 -->
      <view class="wrap" :style="wrapStyle">
        <!-- 顶部海报图 -->
        <view class="commentview" v-if="setTingData.indexPosterImg" @touchmove.stop.prevent="preventTouchMove">
          <image class="img" :src="setTingData.indexPosterImg"></image>
        </view>
        <!-- 商场券以及支付宝券切换MP-ALIPAY -->
        <!-- #ifdef  MP-ALIPAY -->
        <view class="tabsView" v-if="setTingData.thirdputInCoupon">
          <mc-tabs :curtab="tabsCur" :tabsarr="tabsArr" @changetabs="changetabs"></mc-tabs>
        </view>
        <!-- #endif -->
        <!-- 查询条件 -->
        <view class="lim-box" :style="!setTingData.thirdputInCoupon ? 'top:228rpx' : ''">
          <!-- 分类筛选 -->
          <view style="position: relative" v-if="categories.length > 1">
            <!-- 分类筛选 - 横向展示 -->
            <view class="prokind" style="position: static" @touchmove.stop.prevent="preventTouchMove">
              <scroll-view class="swiper-box" :scroll-x="true" :scroll-into-view="'sitem_' + indexNum" :scroll-with-animation="true">
                <view v-for="(item, index) in categories" :key="index" :id="'sitem_' + index" :class="'sitem ' + (indexNum == index ? 'cur' : '')" :data-index="index" @click="checkviolation">{{ item.name }}</view>
              </scroll-view>
              <view class="switchbtn" @click="toggletab">
                <view class="arrowtouch">
                  <view class="arrow-b"></view>
                </view>
              </view>
            </view>
            <!-- 分类筛选 - 下拉菜单 -->
            <view :class="'t_submenu ' + (isShow ? 'dis_block' : 'dis_none')" @click="toggletab">
              <view class="tit"
                >选择分类
                <view class="arrow-b fr"></view>
              </view>
              <scroll-view scroll-y="true" class="list">
                <view v-for="(item, index) in categories" :key="index" :class="'item ' + (indexNum == index ? 'cur' : '') + ' itemmaxwidth'" :data-index="index" @click="checkviolation">{{ item.name }} </view>
              </scroll-view>
            </view>
          </view>
          <!-- 通用筛选 -->
          <view class="hd_nav doub-hd" style="z-index: 23" @touchmove.stop.prevent="preventTouchMove">
            <view class="nav-sear nav-sec">
              <view v-for="(item, index) in navBarData" :key="index" :class="'section font14 ' + (item.selected ? 'cur' : '')" :data-type="item.type" @click="selectedNavMenu">
                <view>
                  <view :class="item.iconName + ' seciton-icon uiconfont'"></view>
                  <text class="section-txt">{{ item.title }}</text>
                </view>
              </view>
            </view>
          </view>
          <view class="searbox_mask" @click="resetBoxStatus" v-if="!hiddenCateBox" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
          <view class="sear_showbox1 show-box" v-if="!hiddenCateBox" id="showbox_0" @touchmove.stop.prevent="preventTouchMove">
            <view class="tw-box-con tw-box-display">
              <view class="tw-tit">{{ selectedData.tit }}</view>
              <view class="type-box">
                <template v-for="(item, index) in selectedData.tag">
                  <view :key="index" :class="'type-tag ' + (item.selected ? 'type-tag-light' : '')" v-if="selectedData.type == 'cate'" @click="selectTag" :data-index="index">{{ item.Name }}</view>
                  <view :key="index" :class="'sortype ' + (item.selected ? 'sortype-light' : '')" v-if="selectedData.type == 'sort'" @click="selectTag" :data-index="index">{{ item.Name }}</view>
                </template>
              </view>
              <view class="bottombtn" v-if="selectedData.type == 'cate'">
                <view class="btngray" @click="resetSort">重置</view>
                <view class="btnlight" @click="sureSort">确定</view>
              </view>
            </view>
          </view>
        </view>
        <!-- 列表数据 -->
        <view class="mallList paddingbottom">
          <template v-if="listdata && dataNone != 'block'">
            <view class="acttfield">
              <view class="promotion-content">
                <mcAliQuan v-if="tabsCur == 1" :customQuanData="customQuanData" @handleQuanExtData="clickReceive"></mcAliQuan>
                <mc-quan ref="mcquan" v-if="tabsCur == 0" :customQuanData="customQuanData" @handleQuanExtData="clickReceive"></mc-quan>
              </view>
            </view>
            <view class="loadnew" id="loadmsg"> {{ loadmsg }} </view>
          </template>
          <view class="datanone" :style="'display:' + dataNone + ';'">
            <view class="inner" style="top: 20%">
              <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
              <view class="state font16">空空如也哦...</view>
            </view>
          </view>
        </view>
        <!-- 底部按钮 -->
        <view class="flm-footer">
          <button class="acct-btn font16" @click="recordsBtn">领取记录</button>
        </view>
      </view>
      <!-- 券组件领防刷验证弹框 -->
      <mc-modal ref="captchkeyModal" class="dis_flex">
        <view class="veribox dis_flex">
          <view class="inner">
            <input type="text" v-model="captchkeyData.inputText" placeholder="右侧验证符" auto-focus />
            <image @click="refreshCaptch" :src="captchkeyData.captch" mode="widthFix"></image>
          </view>
        </view>
      </mc-modal>
      <!-- 券组件领取结果弹窗 -->
      <mc-alert :isShow="aliCouponData.showCoupon">
        <view class="main">
          <view class="right" @click="closeReceivePop">
            <text class="close">×</text>
          </view>
          <template v-if="tabsCur == 1">
            <template v-if="aliCouponData.type == 'faile'">
              <image class="success-img" src="https://i1.mallcoo.cn/sp_mall/72scj671-1c54-4c3b-98d9-fac6dc5c5393.png"></image>
              <view class="srccess-text faile-text">领取失败</view>
              <view class="main-content">
                <view class="text1">{{ aliCouponData.info }}</view>
              </view>
            </template>
            <templat v-else>
              <image class="success-img" src="https://i1.mallcoo.cn/sp_mall/78id4f50-eb28-4a12-b5e0-5f1cff7eba99.png"></image>
              <view class="main-content">
                <view class="text1">请点击领取按钮领取支付宝券</view>
              </view>
              <!-- senderMerchantId="2088031120421747"'2023082100826004390324924190' -->
              <get-coupon
                :senderMerchantId="aliCouponData.pId"
                :boxBounding="centerBoxBounding"
                :params="[{ activityId: aliCouponData.activityId, outBizNo: aliCouponData.outBizNo }]"
                onGetCouponSuccess="onGetCouponSuccess"
                onGetCouponFail="onGetCouponFail"
                onClose="onClose"
                :zIndex="9998"
              >
                <view class="alert-btn">确认领取</view>
              </get-coupon>
            </templat>
          </template>
          <template v-else>
            <image class="success-img" src="https://i1.mallcoo.cn/sp_mall/7fs7jc28-12e8-4481-9cd6-805f08c861f4.png"></image>
            <view class="srccess-text">已领取</view>
            <view class="main-content">
              <view class="text1">可点击下方按钮查看发放结果</view>
            </view>
            <view class="alert-btn" @click="recordsBtn">查看领取记录</view>
          </template>
        </view>
      </mc-alert>
      <!-- 不符合领取资格弹窗 -->
      <view class="limitbox_mask" v-if="hiddenLimitBox" @touchmove.stop.prevent="preventTouchMove"></view>
      <view class="limitbox" v-if="hiddenLimitBox">
        <view class="limitbox_con">
          <image class="_image" src="https://i1.mallcoo.cn/sp_mall/77pdn619-1592-46c8-bb28-551b1183436d.png" />
          <view class="lc_t">很抱歉，您当前不符合领取资格</view>
          <view class="lc_m">
            <view class="lc_m_t">领取权益说明</view>
            <view class="lc_m_text">
              <text>{{ limittext }}</text>
            </view>
          </view>
          <view class="uiconfont uicon-close lc_close" @click="handleCloseLimit"></view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcAliQuan from './componets/mc-quan/mc-quan'

  export default {
    components: { mcAliQuan },
    data() {
      return {
        // 页面配置信息
        setTingData: {
          projectName: '领券中心',
          indexPosterImg: 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg',
        },

        // 券分类数据源
        categories: [
          {
            id: 0,
            name: '全部',
          },
        ],
        // 当前选择的分类索引
        indexNum: 0,
        // 分类筛选下拉菜单是否显示
        isShow: false,
        // 当前选择分类ID
        tagId: 0,

        // 是否隐藏通用筛选下拉
        hiddenCateBox: true,
        // 通用筛选一级展示配置
        navBarData: [
          {
            type: 'cate',
            title: '筛选条件',
            defaultTitle: '筛选条件',
            iconName: 'uicon-Group',
            selected: false,
          },
          {
            type: 'sort',
            title: '默认排序',
            defaultTitle: '默认排序',
            iconName: 'uicon-sort',
            selected: false,
          },
        ],
        // 通用筛选二级下拉配置
        selectedData: {
          tit: '',
          type: '',
          tag: [],
        },
        sortData: [
          {
            tit: '筛选条件',
            type: 'cate',
            tag: [
              {
                Name: '代金券',
                type: '1',
                selected: false,
              },
              {
                Name: '折扣券',
                type: '2',
                selected: false,
              },
              {
                Name: '兑换券',
                type: '3',
                selected: false,
              },
              {
                Name: '优惠券',
                type: '4',
                selected: false,
              },
              {
                Name: '停车券',
                type: '5',
                selected: false,
              },
              // {
              //   Name: '团购券',
              //   type: '6',
              //   selected: false,
              // },
              // {
              //   Name: '入场券',
              //   type: '7',
              //   selected: false,
              // },
            ],
          },
          {
            tit: '排序规则',
            type: 'sort',
            tag: [
              {
                Name: '综合排序',
                type: '1',
                selected: false,
              },
              {
                Name: '即将过期',
                type: '4',
                selected: false,
              },
              {
                Name: '最新上架',
                type: '2',
                selected: false,
              },
              {
                Name: '人气最高',
                type: '3',
                selected: false,
              },
            ],
          },
        ],
        // 当前选择筛选条件
        cvrTypeList: [],
        // 当前选择排序规则
        sortType: 0,

        // 列表数据
        listdata: [],
        // 券组件数据对象
        customQuanData: {},
        // 查询第几页
        pageIndex: 1,
        // 每页多少条
        pageSize: 10,
        // 表格下方显示文案
        loadmsg: '加载中',
        // 无数据UI显示隐藏控制
        dataNone: 'none',
        // 是否可以加载数据控制
        loadData: true,
        // 加载状态
        loading: false,
        //tabs
        tabsArr: [
          { name: '商户券', cur: true, value: 3, type: 'paneTabs' },
          { name: '支付宝商家券', cur: false, value: 4, type: 'paneTabs' },
        ],
        tabsCur: 0,
        aliCouponData: { type: '', showCoupon: false, activityId: '', outBizNo: '', pId: '' },
        showCoupon: false,
        centerBoxBounding: {},
        captchkeyData: {
          captch: '',
          captchkey: '',
          inputText: '',
          itemData: '',
          title: '输入验证码',
        },
        ptype: 0, //1:jd
        // 不符合领取资格弹窗
        hiddenLimitBox: false,
        // 不符合领取资格说明文案
        limittext: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.tabsCur = this.$Route.query.tabs || 0
      this.ptype = this.$Route.query.ptype
      this.getSet()
      this.getTagList()
      this.searchList(true)
      // #ifdef MP-ALIPAY
      this.$scope.onClose = this.onClose.bind(this)
      this.$scope.onGetCouponSuccess = this.onGetCouponSuccess.bind(this)
      this.$scope.onGetCouponFail = this.onGetCouponFail.bind(this)
      // #endif
    },
    /**
     * 页面相关事件处理函数--监听用户上拉动作
     */
    onReachBottom() {
      this.loadMore()
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      return this.shareData
    },
    methods: {
      onGetCouponSuccess(resultList, { extraData }) {
        console.log('触发了 onGetCouponSuccess 事件')
        console.log(resultList)
      },
      onGetCouponFail(result, { extraData }) {
        console.log('触发了 onGetCouponFail 事件')
        console.log(result)
        uni.showToast({
          title: '领券失败，请重试！',
        })
      },
      onClose(event, { extraData }) {
        this.aliCouponData.showCoupon = false
        console.log('触发了 onClose 事件')
      },
      changetabs(e) {
        this.tabsCur = e.curIndex
        this.pageIndex = 1
        this.loadmsg = '加载中'
        this.dataNone = 'none'
        this.loadData = true
        this.loading = false
        this.listdata = []
        this.customQuanData = {}
        this.searchList(true)
      },
      // 获取页面配置信息
      async getSet() {
        const res = await this.$axios({
          url: 'api/cougethub/advancesetting/get',
          data: {
            mallId: this.mid,
          },
        })
        if (res.d && res.d.data) {
          res.d.data.projectName = this.$common.isNullOrEmpty(res.d.data.projectName) ? '领券中心' : res.d.data.projectName
          if (!this.$common.isNullOrEmpty(res.d.data.indexPosterImg)) {
            res.d.data.indexPosterImg = this.$common.formatImgUrl(res.d.data.indexPosterImg, 686, 200, 1, 100, '_raw')
          } else {
            res.d.data.indexPosterImg = 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg'
          }
          this.setTingData = res.d.data
          // 动态设置页面标题
          this.$common.setNavigationBarTitle({
            title: res.d.data.projectName,
          })
          // 动态设置分享数据
          const shareTitle = this.$common.isNullOrEmpty(res.d.data.shareTitle) ? res.d.data.projectName : res.d.data.shareTitle
          const sharePosterImg = this.$common.isNullOrEmpty(res.d.data.sharePosterImg)
            ? this.$common.formatImgUrl(res.d.data.indexPosterImg, 500, 400, 1, 100, '_raw')
            : this.$common.formatImgUrl(res.d.data.sharePosterImg, 500, 400, 1, 100, '_raw')
          this.shareData = Object.assign({}, this.shareData, {
            title: shareTitle,
            imageUrl: sharePosterImg,
          })
        }
      },

      //获取券分类数据源
      async getTagList() {
        const res = await this.$axios({
          url: 'api/cougethub/tag/getAll',
          data: {
            mallId: this.mid,
          },
        })
        if (res.d && res.d.data && res.d.data.tagList && res.d.data.tagList.length > 0) {
          this.categories = this.categories.concat(res.d.data.tagList)
        }
      },

      //分类筛选下拉菜单显示隐藏切换
      toggletab(e) {
        this.isShow = !this.isShow
        this.hiddenCateBox = true
      },

      // 选择某个分类
      checkviolation(e) {
        const index = e.currentTarget.dataset.index
        const tagId = this.categories[index].id
        this.indexNum = index
        this.tagId = tagId
        this.pageIndex = 1
        this.loadmsg = '加载中'
        this.dataNone = 'none'
        this.loadData = true
        this.loading = false
        this.listdata = []
        this.customQuanData = {}
        this.searchList(true)
      },

      // 通用筛选下拉菜单显示隐藏切换
      selectedNavMenu(e) {
        var type = e.currentTarget.dataset.type
        this.navBarData.forEach((item) => {
          if (item.type == type) {
            item.selected = true
            this.selectedData = type == 'cate' ? this.sortData[0] : this.sortData[1]
            this.hiddenCateBox = false
          } else {
            item.selected = false
          }
        })
        this.navBarData = this.navBarData.concat()
      },

      // 点击通用筛选下拉菜单遮罩
      resetBoxStatus() {
        this.hiddenCateBox = true
      },

      // 选择通用筛选
      selectTag(e) {
        const nowIndex = e.currentTarget.dataset.index
        const cvrArray = []
        this.selectedData.tag.forEach((item, index) => {
          if (this.selectedData.type === 'cate') {
            if (nowIndex == index) {
              item.selected = !item.selected
            }

            if (item.selected) {
              cvrArray.push(item.type)
            }
          } else {
            if (nowIndex == index) {
              item.selected = true
            } else {
              item.selected = false
            }
          }
        })
        this.selectedData = Object.assign({}, this.selectedData)

        if (this.selectedData.type == 'cate') {
          this.cvrTypeList = cvrArray
        } else {
          this.navBarData[1].title = this.selectedData.tag[nowIndex].Name
          this.navBarData = this.navBarData.concat()
          this.sortType = this.selectedData.tag[nowIndex].type
          this.hiddenCateBox = true
          this.pageIndex = 1
          this.loadmsg = '加载中'
          this.dataNone = 'none'
          this.loadData = true
          this.loading = false
          this.listdata = []
          this.customQuanData = {}
          this.searchList(true)
        }
      },

      // 通用筛选 - 确认
      sureSort() {
        this.hiddenCateBox = true
        this.pageIndex = 1
        this.loadmsg = '加载中'
        this.dataNone = 'none'
        this.loadData = true
        this.loading = false
        this.listdata = []
        this.customQuanData = {}
        this.searchList(true)
      },

      // 通用筛选 - 重置
      resetSort() {
        this.sortData[0].tag.forEach((item) => {
          item.selected = false
        })
        this.selectedData = Object.assign({}, this.selectedData)
        this.cvrTypeList = []
      },

      // 查询列表数据
      async searchList(first) {
        if (!this.loadData) return
        this.loading = true
        let err = null
        let res = null
        if (this.tabsCur == 1) {
          ;[err, res] = await this.$axios({
            url: 'api/cougethub/alipay/getActivityList',
            data: {
              mallId: this.mid,
              pageIndex: this.pageIndex,
              pageSize: this.pageSize,
              tagId: this.tagId,
              typeList: this.cvrTypeList,
              sortType: this.sortType,
            },
          })
            .then((res) => [null, res])
            .catch((err) => [err, null])
        } else {
          ;[err, res] = await this.$axios({
            url: this.ptype == 1 ? 'api/cougethub/rule/jdPlus/getList' : 'api/cougethub/rule/getList',
            data: {
              mallId: this.mid,
              pageIndex: this.pageIndex,
              pageSize: this.pageSize,
              tagId: this.tagId,
              cvrTypeList: this.cvrTypeList,
              sortType: this.sortType,
            },
          })
            .then((res) => [null, res])
            .catch((err) => [err, null])
        }

        if (res) {
          var list = null

          if (res.d) {
            if (res.d.data == null || res.d.data.ruleList.length < 1) {
              let loadmsg
              let dataNone = 'none'

              if (first) {
                loadmsg = ''
                dataNone = 'block'
              } else {
                loadmsg = '以上为全部'
              }

              this.loadData = false
              this.loadmsg = loadmsg
              this.dataNone = dataNone
            } else {
              list = res.d.data.ruleList

              if (list.length < this.pageSize) {
                this.loadData = false
                this.loadmsg = '以上为全部'
              }
              this.filterData(list)

              this.pageIndex += 1
            }

            this.loading = false
          } else {
            this.loadmsg = ''
            this.dataNone = 'block'
          }
        }
        if (err) {
          this.$common.showToast(err?.e)
          this.loadmsg = ''
          this.dataNone = 'block'
        }
      },

      // 上拉加载
      loadMore() {
        this.searchList(false)
      },

      // 过滤列表数据
      filterData(data) {
        data.forEach((item) => {
          item.title = '立即领取'
          item.disabled = false

          if (item.noQuate) {
            item.title = this.tabsCur == 1 ? '已领完' : '今日已领完'
            item.disabled = true
          }

          if (item.noStock) {
            item.title = '已领完'
            item.disabled = true
          }

          if (item.rightLimit && !item.noQuate && !item.noStock) {
            item.title = '会员专享'
          }
          if (this.ptype == 1 && !item.noQuate && !item.noStock) {
            item.title = '立即领取'
          }
          if (!this.$common.isNullOrEmpty(item.btnDesc)) {
            item.title = item.btnDesc
            item.disabled = true
          }
          if (this.tabsCur == 1) {
            this.listdata.push({
              ...item,
              showCustomText: true,
              quanExtData: {
                text: item.title,
                disabled: item.disabled,
                id: item.id,
                openHighVerify: item.openHighVerify,
              },
            })
          } else {
            this.listdata.push({
              ID: item.putInId,
              showCustomText: true,
              quanExtData: {
                text: item.title,
                disabled: item.disabled,
                id: item.id,
                openHighVerify: item.openHighVerify,
              },
            })
          }
        })
        this.customQuanData = {
          quanList: this.listdata,
        }
      },

      // 点击券组件 - 领取券
      clickReceive(e) {
        const item = e.detail
        if (item.disabled) return
        this.captchkeyData.itemData = item
        if (item.openHighVerify) {
          this.captchkeyData.title = '输入验证码'
          this.refreshCaptch()
          this.showCaptchModal()
          return
        } else {
          this.handleSubmitFn(item)
        }
      },
      // 显示图形验证码弹窗
      showCaptchModal() {
        this.$showModal({
          name: 'captchkeyModal',
          title: this.captchkeyData.title,
          cancelText: '取消',
          confirmText: '提交',
          success: (res) => {
            if (res.confirm) {
              //验证码提交
              this.handleSubmitFn(this.captchkeyData.itemData)
            } else if (res.cancel) {
              this.captchkeyData.captch = ''
              this.captchkeyData.captchkey = ''
              this.captchkeyData.inputText = ''
              this.captchkeyData.title = '输入验证码'
            }
          },
        })
      },
      async handleSubmitFn(item) {
        let err = null
        let res = null
        if (this.tabsCur == 1) {
          ;[err, res] = await this.$axios({
            url: 'api/cougethub/alipay/receivedActivity',
            data: {
              mallId: this.mid,
              id: item.id,
              graphicType: 2,
              graphicVCode: this.captchkeyData.inputText,
              keyword: this.captchkeyData.captchkey,
              scene: '7',
            },
          })
            .then((res) => [null, res])
            .catch((err) => [err, null])
        } else {
          ;[err, res] = await this.$axios({
            url: 'api/cougethub/order/submit',
            data: {
              mallId: this.mid,
              ruleId: item.id,
              graphicVCode: this.captchkeyData.inputText,
              keyWord: this.captchkeyData.captchkey,
              graphicType: 2,
              scene: 7,
            },
          })
            .then((res) => [null, res])
            .catch((err) => [err, null])
        }

        if (res) {
          this.captchkeyData.inputText = ''
          this.captchkeyData.captchkey = ''
          if (res.d?.bizCode == 1) {
            this.aliCouponData.showCoupon = true
            if (this.tabsCur == 1) {
              this.aliCouponData = { type: 'suc', pId: res.d.data.pId, showCoupon: true, activityId: res.d.data.thirdId, outBizNo: res.d.data.outBizNo }
            }
            // #ifdef MP-ALIPAY
            this.$nextTick(() => {
              my.createSelectorQuery()
                .selectAll('.main')
                .boundingClientRect()
                .selectViewport()
                .boundingClientRect()
                .exec((result) => {
                  const centerBoxRect = result[0][0]
                  const viewportRect = result[1]
                  this.centerBoxBounding = {
                    left: centerBoxRect.left,
                    // bottom 值为两值相减
                    bottom: viewportRect.height - centerBoxRect.bottom,
                  }
                })
            })
            // #endif
            this.pageIndex = 1
            this.loadmsg = '加载中'
            this.dataNone = 'none'
            this.loadData = true
            this.loading = false
            this.listdata = []
            this.customQuanData = {}
            this.searchList(true)
          } else if (res?.d?.bizCode == 9) {
            //没有输入验证码
            this.captchkeyData.title = '输入验证码'
            this.refreshCaptch()
            this.showCaptchModal()
          } else if (res?.d?.bizCode == 10) {
            //验证码错误
            this.captchkeyData.title = '验证码输入错误，请重新输入'
            this.refreshCaptch()
            this.showCaptchModal()
          } else if (res?.d?.bizCode == 11) {
            //不符合领取资格
            this.hiddenLimitBox = true
            this.limittext = res.d.msg
          } else {
            if (this.tabsCur == 1) {
              this.aliCouponData.type = 'faile'
              this.aliCouponData.info = res?.d?.msg || '领取失败'
              this.aliCouponData.showCoupon = true
            } else {
              this.$common.showToast(res?.d?.msg)
            }
          }
        }
        if (err) {
          this.captchkeyData.inputText = ''
          this.captchkeyData.captchkey = ''
          if (this.tabsCur == 1) {
            this.aliCouponData.type = 'faile'
            this.aliCouponData.showCoupon = true
          } else {
            this.$common.showToast(err?.e)
          }
        }
      },
      async refreshCaptch() {
        const res = await this.$axios({
          url: 'api/user/GraphicVcode/Get',
          data: {
            MallId: this.mid,
            type: 2,
            Scene: 7,
            width: 60,
            Height: 30,
          },
        })
        if (res?.d) {
          this.captchkeyData.captchkey = res.d.Keyword
          this.captchkeyData.captch = res.d.Image
        }
      },
      // 关闭领取结果弹窗
      closeReceivePop() {
        this.aliCouponData.showCoupon = false
      },

      // 关闭不符合领取资格弹窗
      handleCloseLimit() {
        this.hiddenLimitBox = false
        this.limittext = ''
      },

      // 跳转到领取记录页
      recordsBtn() {
        this.aliCouponData.showCoupon = false
        const url = `v/marketing/promotion/couponRecords?pageType=couponCenter&tabscur=${this.tabsCur}`
        this.$common.goRoutePage({
          url,
        })
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  .wrap {
    position: relative;
    .tabsView {
      padding: 0 32rpx;
      background: #fff;
      height: 98rpx;
      position: sticky;
      z-index: 10;
      top: 228rpx;
    }
  }

  // 从smc_coupon切割
  .doub-hd {
    position: relative;
    z-index: 1000;
    .uicon-Group,
    .uicon-sort {
      margin-right: 12rpx;
      font-size: $h4-font-size;
      vertical-align: middle;
    }
    .nav-sear {
      width: 100%;
      line-height: 70rpx;
      padding: 6rpx 0;
      background-color: $block-bg-white;
      min-height: 88rpx;
      .section {
        color: #4f4f4f;
        position: relative;
        &:nth-of-type(1) {
          width: 40%;
          float: left;
          text-align: center;
        }
        &:nth-of-type(2) {
          width: 40%;
          float: right;
          text-align: center;
        }
        .seciton-icon {
          display: inline-block;
          line-height: 32rpx;
          color: #ddd;
          .section-txt {
            display: inline-block;
            max-width: 160rpx;
            line-height: 32rpx;
            vertical-align: middle;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
        }
      }
    }
  }

  .doub-hd .nav-sear .cur,
  .nav-sear .cur .seciton-icon:before {
    color: $theme-color;
  }
  .doub-hd .nav-sear .section.curr,
  .nav-sear .section.curr [class^='uicon-']:before {
    color: $theme-color;
  }
  // 从smc_coupon切割

  .prokind {
    background-color: $block-bg-white;
    z-index: 11;
    position: fixed;
    left: 0;
    right: 0;
    border-bottom: 1rpx #eee solid;
    .swiper-box {
      height: 100rpx;
      white-space: nowrap;
      .sitem {
        font-size: $h4-font-size;
        line-height: 100rpx;
        text-align: center;
        position: relative;
        color: $gray-300;
        display: inline-block;
        padding: 0 40rpx;
        margin-right: 30rpx;
        white-space: nowrap;
        &:last-child {
          margin-right: 100rpx;
        }
        &.cur {
          color: $black;
        }
        &.cur::after {
          content: '';
          display: block;
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
          border-radius: 3px;
          width: 40rpx;
          height: 3px;
          background-color: $theme-color;
        }
      }
    }
    .switchbtn {
      position: absolute;
      right: 0;
      top: 0;
      width: 100rpx;
      height: 100rpx;
      padding: 0 20rpx;
      vertical-align: top;
      text-align: right;
      background: $white;
      z-index: 1;
      icon:before {
        font-size: 16rpx;
      }
    }
  }
  .prokind::-webkit-scrollbar {
    width: 10rpx;
    height: 4rpx;
  } /*滚动条样式*/
  .prokind::-webkit-scrollbar-thumb {
    background: rgba(221, 221, 221, 0.8);
  }
  .arrowtouch {
    position: absolute;
    right: 40rpx;
    top: 28rpx;
  }
  .arrow-b {
    display: inline-block;
    width: 10rpx;
    height: 10rpx;
    border: 1rpx #545454 solid;
    border-width: 0 0 1rpx 1rpx;
    transform: rotate(-45deg);
  }
  .t_submenu {
    background-color: $block-bg-white;
    box-shadow: 0px 2px 10px #e7e7e7;
    font-size: $h4-font-size;
    position: absolute;
    top: 0;
    left: 0;
    right: 0;
    z-index: 100;
    .tit {
      position: relative;
      padding: 36rpx 60rpx;
      color: $black;
      .arrow-b {
        transform: rotate(135deg);
        margin-top: 5px;
        margin-right: -20rpx;
      }
    }
    .list {
      padding: 0 40rpx 30rpx 60rpx;
      width: 100%;
    }
    .item {
      display: inline-block;
      padding: 30rpx 0 40rpx;
      margin-right: 36rpx;
      color: $gray-300;
      &.cur {
        color: $black;
      }
    }
  }
  .commentview {
    display: flex;
    background: #fff;
    padding-top: 28rpx;
    justify-content: center;
    position: sticky;
    top: 0;
    z-index: 10;
    .img {
      width: 686rpx;
      height: 200rpx;
      border-radius: 16rpx;
    }
  }
  .lim-box {
    display: flex;
    flex-direction: column;
    position: sticky;
    top: 228rpx;
    /* #ifdefin MP_ALIPAY  */
    top: 326rpx;
    /* #endif */
    z-index: 10;
  }

  .sear_showbox1 {
    top: 88rpx;
    left: 0;
    z-index: 23;
    background-color: #fff;
    max-height: 540rpx;
    min-height: 230rpx;
    overflow-y: scroll;
    -webkit-overflow-scrolling: touch;
    .tw-box-con {
      font-size: 0;
      background-color: #fff;
      margin: 0 32rpx;
    }
    .tw-box-display {
      display: flex;
      flex-direction: column;
      .tw-tit {
        font-size: 28rpx;
        color: #000;
        text-align: left;
        margin: 32rpx 0;
      }
      .type-box {
        display: flex;
        flex-wrap: wrap;
        .type-tag {
          border-radius: 16rpx;
          height: 57rpx;
          line-height: 57rpx;
          color: #606266;
          font-size: 28rpx;
          padding: 0 28rpx;
          background: rgba(0, 0, 0, 0.06);
          margin: 16rpx 16rpx 16rpx 0;
        }
        .sortype {
          font-size: 28rpx;
          color: #999;
          margin: 16rpx 40rpx 16rpx 0;
        }
        .sortype-light {
          color: $theme-color;
        }
        .type-tag-light {
          background: $theme-color;
          color: #fff;
        }
      }
      .bottombtn {
        display: flex;
        justify-content: space-between;
        margin: 32rpx 0;
        .btngray {
          height: 80rpx;
          line-height: 80rpx;
          width: 50%;
          border-radius: 44rpx;
          border: 2rpx solid #eee;
          background: #eee;
          color: #999;
          font-size: 32rpx;
          text-align: center;
          margin-right: 20rpx;
        }
        .btnlight {
          height: 80rpx;
          line-height: 80rpx;
          width: 50%;
          border-radius: 44rpx;
          border: 2rpx solid #eee;
          background-image: $btn-bg;
          color: #fff;
          font-size: 32rpx;
          text-align: center;
          font-weight: bold;
        }
      }
    }
  }

  .show-box {
    width: 100%;
    left: 0;
  }

  .searbox_mask {
    position: fixed;
    top: 550rpx;
    bottom: 0;
    width: 100%;
    background: rgba(0, 0, 0, 0.8);
    z-index: 22;
  }
  .acttfield {
    background-color: #fff;
    padding: 0 32rpx 12rpx;
    .promotion-content {
      padding-bottom: 12rpx;
    }
  }
  .paddingbottom {
    padding-bottom: calc(126rpx + var(--safe-bottom));
  }
  .flm-footer {
    display: flex;
    width: 100%;
    padding: 18rpx 20rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    justify-content: center;
    background-color: #fff;
    position: fixed;
    left: 0;
    bottom: 0;
    .acct-btn {
      width: 276rpx;
      height: 90rpx;
      line-height: 90rpx;
      border-radius: 48rpx;
      color: $white;
      font-family: PingFangSC-Regular;
      background-image: $btn-bg;
      box-shadow: 0 4rpx 40rpx 0 rgba(244, 167, 0, 0.5);
    }
  }
  .itemmaxwidth {
    max-width: 215rpx;
    text-overflow: ellipsis;
    white-space: nowrap;
    overflow: hidden;
  }
  .main {
    padding: 0 31rpx;
    width: 590rpx;
    padding-bottom: 36rpx;
    background: #fff;
    border-radius: 15rpx;
    box-sizing: border-box;
    overflow: hidden;
    text-align: center;

    .right {
      width: 100rpx;
      height: 100rpx;
      position: absolute;
      right: 0rpx;
      top: 0rpx;

      .close {
        color: $gray-300;
        text-align: center;
        font-size: 50rpx;
        position: absolute;
        right: 15rpx;
        top: 0rpx;
        font-weight: 100;
      }
    }

    .success-img {
      width: 128rpx;
      height: 128rpx;
      border-radius: 70rpx;
      background-size: 100% 100%;
      font-size: 100rpx;
      margin-top: 80rpx;
    }

    .srccess-text {
      color: #45bb44;
      font-family: PingFangSC-Regular;
      font-size: 34rpx;
      letter-spacing: 0;
      text-align: center;
      line-height: 32rpx;
      margin-top: 40rpx;
      &.faile-text {
        color: red;
      }
    }

    .title {
      font-family: PingFangSC-Regular;
      font-size: 36rpx;
      color: #444444;
      letter-spacing: 0;
      text-align: center;
      line-height: 32rpx;
      margin-top: 60rpx;
    }

    .main-content {
      margin-top: 70rpx;

      .text1 {
        color: #999;
        font-family: PingFangSC-Regular;
        font-size: 34rpx;
        letter-spacing: 0;
        text-align: center;
        line-height: 38rpx;
      }
    }

    .alert-btn {
      background-image: $btn-bg;
      border-radius: 40rpx;
      text-align: center;
      line-height: 80rpx;
      font-family: PingFangSC-Regular;
      font-size: 32rpx;
      color: #ffffff;
      letter-spacing: 0;
      width: 90%;
      text-align: center;
      margin: 0 auto;
      margin-top: 50rpx;
    }
  }
  .datanone {
    .inner {
      position: static;
      transform: none;
      margin: 60rpx auto 0;
    }
  }
  .veribox {
    .inner {
      margin: 20rpx 0;
      text-align: center;
      width: 100%;
      input {
        display: inline-block;
        margin-top: 20rpx;
        margin-right: 40rpx;
        padding-right: 20rpx;
        border-right: 1rpx $gray-200 solid;
        text-align: center;
        width: 200rpx;
      }
      image {
        width: 200rpx;
        height: 50rpx;
      }
    }
  }
  .limitbox_mask {
    position: fixed;
    left: 0;
    top: 0;
    right: 0;
    bottom: 0;
    background: rgba(0, 0, 0, 0.8);
    z-index: 25;
  }
  .limitbox {
    position: fixed;
    z-index: 26;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
    .limitbox_con {
      width: 590rpx;
      min-height: 500rpx;
      background: #ffffff;
      border-radius: 10px;
      padding: 40rpx 32rpx;
      text-align: center;
      position: relative;
      ._image {
        width: 78rpx;
        height: 78rpx;
      }
      .lc_t {
        font-size: 32rpx;
        color: #000;
        line-height: 45rpx;
        margin: 25rpx 0 28rpx;
      }
      .lc_m {
        background: #f5f5f5;
        border-radius: 16rpx;
        padding: 24rpx;
        font-size: 28rpx;
        color: #444444;
        text-align: left;
        .lc_m_t {
          font-size: 24rpx;
          color: #999999;
          line-height: 24rpx;
        }
        .lc_m_text {
          margin-top: 12rpx;
          line-height: 43rpx;
        }
      }
      .lc_close {
        font-size: 80rpx;
        color: #fff;
        position: absolute;
        z-index: 1;
        bottom: -186rpx;
        left: 50%;
        transform: translate(-50%, 0);
      }
    }
  }
</style>
