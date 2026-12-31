<template>
  <view>
    <!-- <mc-head :title="pageTitle" backdelta="1" homeurl="123"></mc-head> -->
    <view class="wrap" :style="wrapStyle">
      <view class="s_movie-container">
        <view id="pageHeader">
          <view class="s_movie-header">
            <view class="s_movie-name">{{ filmName }}</view>
            <view class="s_movie-detail">
              <text class="s_movie-time">{{ filmDateStr }}</text>
              <text class="s_movie-type">{{ showVersionType }}</text>
            </view>
            <view class="s_movie-arealist" v-if="isSupportArea">
              分区价格：
              <view class="s_movie-areaitem" v-for="(item, index) in areaList" :key="index"> <view :class="'s_areaicon s_areaicon-' + (index + 1)"></view>{{ item.price }} </view>
            </view>
          </view>
        </view>

        <view class="s_movie-body" :style="'padding-bottom: ' + pageBottom + 'px;padding-top:' + pageTop + 'px;'">
          <view id="moveBody" class="s_movie-body-inner">
            <view class="s_hall-title" v-if="hallName">
              <view class="s_hall-name">
                <view class="s_hall-name-inner">
                  {{ hallName }}
                </view>
              </view>
            </view>

            <view class="s_row" v-if="seatData.length > 0" :style="'top: ' + top + 'px;'">
              <view class="s_row-list">
                <view v-for="(item, index) in seatData" :key="index" class="s_row-item" :style="'height: ' + seatHeight * scale + 'rpx;margin-bottom: ' + seatMargin * scale + 'rpx;'">{{ index + 1 }}</view>
              </view>
            </view>

            <scroll-view class="s_movie-move" :scroll-x="true" :scroll-left="scrollLeft" @scroll="getScrollPosition">
              <view class="s_movie-inner">
                <view class="s_hall-area" v-if="seatData.length > 0">
                  <view class="s_line-name">银幕中央</view>
                  <view class="s_seat-list" id="scrollID">
                    <view v-for="(rowsItem, index) in seatData" :key="index" class="s_seat_rows">
                      <view
                        v-for="(item, index2) in rowsItem.rowsData"
                        :key="index2"
                        @tap="seatTap"
                        :class="'s_seat-item ' + item.statusClass"
                        :style="'width: ' + seatWidth * scale + 'rpx;height: ' + seatHeight * scale + 'rpx;margin-bottom: ' + seatMargin * scale + 'rpx;margin-right: ' + seatMargin * scale + 'rpx;'"
                        :data-id="item.seatId"
                        :data-areaid="item.areaId"
                        :data-rows="item.rowNo"
                        :data-cols="item.columnNo"
                        :data-lovestatus="item.lovestatus"
                        :data-type="item.t"
                        :data-status="item.status"
                      >
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </scroll-view>
          </view>
        </view>

        <view id="fixbFooter" class="s_movie-footer" :style="'padding-bottom: ' + fixbBtnHeight + 'px;'">
          <view class="s_sel" v-if="selectSeatData.length">
            <view class="s_sel-tit"
              >已选座位<text class="s_sel-tip"> 一次最多选择{{ maxSelectNum }}张，可多次购买</text></view
            >
            <view class="s_sel-ul">
              <view
                v-for="(item, index) in selectSeatData"
                :key="index"
                @tap="delSelectSeat"
                :data-cindex="item.cindex"
                :data-lovestatus="item.lovestatus"
                :data-id="item.seatId"
                :data-areaid="item.areaId"
                :data-rows="item.rowNo"
                :data-cols="item.columnNo"
                :data-index="index"
                class="s_sel-li"
                hover-class="cur"
              >
                <view class="s_sel-li-no">{{ item.seatNo }}</view>
                <view class="s_sel-li-price">￥{{ item.price }}</view>
              </view>
            </view>
          </view>
          <view class="s_type-list" v-else>
            <text v-for="(item, index) in seatType" :key="index" :class="'s_type-item item' + index">{{ item }}</text>
          </view>
        </view>

        <view id="fixbBtn" class="fixb_btn">
          <button class="btn2" @tap="submitData">{{ payText }}</button>
        </view>
      </view>
    </view>
    <!-- 提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- <mc-confirm
      @confirmCallBack="confirmCallBack"
      @cancelCallBack="cancelCallBack"
      :isShow="isShow"
      :title="cTitle"
      :cancelText="cBtnCancel"
      :confirmText="cBtnCon"
      :isShowTitle="isShowTitle"
      :content="content"
      :btnType="btnType"
      :data-ctype="ctype"
    >
    </mc-confirm> -->
  </view>
</template>

<script>
  const util = require('../utils/util.js')
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        pageTitle: '',
        sid: 0,
        cid: 0,
        //restrictions: -1,//本场次最多允许售卖的座位数量
        filmDateStr: '',
        filmName: '',
        hallName: '',
        shopName: '',
        maxUsableBonus: -1,
        seatGroup: {},
        //后端返回的座位数据
        seatType: ['可选', '已选', '已售', '情侣座'],
        //可选座位类型
        seatWidth: 42,
        //座位宽
        seatHeight: 42,
        //座位高
        seatMargin: 10,
        //座位之间的边距
        seatData: [],
        //处理过的座位数据
        selectSeatData: [],
        //选择的座位数据
        price: 0,
        //票单价
        scale: 1,
        //放缩比例
        maxSelectNum: -1,
        //最大选座数
        payText: '请先选座',
        //支付文案提示
        fixbBtnHeight: 0,
        //座位区域距离底部按钮的距离
        scrollLeft: 0,
        //顶部厅跟随座位区域偏移距离
        scrollTop: 0,
        //每次刷新数据后，滚动条回到顶部 0
        moveBodyTop: '',
        scrollRefresh: 0,
        //滚动条手动刷新中间量
        isShow: false,
        cTitle: '',
        isShowTitle: false,
        cBtnCancel: '取消',
        cBtnCon: '确定',
        content: '',
        btnType: 1,
        ctype: 0,
        showVersionType: '',
        index2: '',
        wrapStyle: '',
        showId: '',
        fid: '',
        top: '',
        pageBottom: '',
        pageTop: '',
        isSupportArea: false,
        areaList: [],
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'ext']),
    },
    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const { SID, CID, FID, ShowID, title } = this.$Route.query
      this.sid = SID || 0
      this.cid = CID || 0
      this.showId = decodeURIComponent(ShowID || 0)
      this.fid = FID || 0
      this.pageTitle = decodeURIComponent(title || '')
      this.payText = '请先选座'
      this.getSeat()
    },
    methods: {
      showModalTips() {
        this.$showModal({
          name: 'mcModal',
          title: this.cTitle,
          content: this.content,
          cancelText: this.cBtnCancel,
          confirmText: this.cBtnCon,
          success: (res) => {
            if (res.confirm) {
              this.confirmCallBack()
            } else if (res.cancel) {
              this.cancelCallBack()
            }
          },
        })
      },
      hideModalTips() {
        this.$hideModal({ name: 'mcModal' })
      },
      async getSeat() {
        const postData = {
          MallID: this.mid,
          CinemaID: this.cid,
          FilmID: this.fid,
          PlayID: this.showId,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetSeatList',
          data: postData,
        })

        if (res.m == 1) {
          const data = res.d
          let areaList = []
          if (data == null || data.seats == null || data.seats.length == 0) {
            this.content = '座位数据延迟，请再次刷新尝试'
            this.ctype = 0
            this.showModalTips()
            return
          }

          if (data.IsSupportArea) {
            this.content = `当前场次支持分区定价，请选择对应座位`
            this.ctype = 3
            areaList = this.formateAreaPrice(data.AreaPrice)
            this.showModalTips()
          }

          // let showTime = data.FilmShowTime || ''
          // if (showTime != '' && !util.isToday(showTime)) {
          //   showTime = showTime.replace(new RegExp('-', 'g'), '/')
          //   this.content = `您选择的是${new Date(showTime).getMonth() + 1}月${new Date(showTime).getDate()}日的场次呦`
          //   this.ctype = 1
          //   this.showModalTips()
          // }
          this.maxUsableBonus = data.MaxUsableBonus
          this.maxColNo = (data.MaxColNo || 0) - 0
          this.maxRowNo = (data.MaxRowNo || 0) - 0

          this.areaList = areaList
          this.isSupportArea = data.IsSupportArea
          this.maxSelectNum = data.restrictions
          this.filmDateStr = data.FilmDateStr || ''
          this.filmName = data.FilmName || ''
          this.hallName = data.HallName || ''
          this.shopName = data.ShopName || ''
          this.showVersionType = data.ShowVersionType || ''
          this.price = data.SettlePrice || 0

          this.distanceTop(() => {
            this.getData(this.maxRowNo, this.maxColNo, data.seats)
          })
        } else {
          if (res != null && res.errMsg != null && res.errMsg != '' && res.errMsg.indexOf('request:fail') > -1) {
            this.content = `啊哦，没有网络呦`
            this.ctype = 2
            this.showModalTips()
          }
        }
      },

      // 格式化分区金额
      formateAreaPrice(areaPrice) {
        const aSeatClass = ['s_a1', 's_a2', 's_a3', 's_a4', 's_a5']
        const pairs = areaPrice.split(';')
        const result = pairs
          .map((item) => {
            const [areaStr, priceStr] = item.split(',')
            const areaId = areaStr.split(':')[1]
            const price = priceStr.split(':')[1]
            return { areaId, price: +price }
          })
          .sort((a, b) => a.price - b.price)
        result.forEach((item, index) => {
          item.className = aSeatClass[index]
        })
        return result
      },

      //模拟随机生成座位状态
      randomStatus() {
        const status = [0, 1]
        const i = Math.floor(Math.random() * (2 - 0)) + 0 // 0 1
        return status[i]
      },

      getData(rowsC, colsC, dataI) {
        const rows = rowsC
        const cols = colsC
        const seatData = dataI || []
        const data = {
          d: seatData, //seatNo,
        }
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        this.seatGroup = data
        this.rowsMax = rows
        this.colsMax = cols
        this.formatData()
        this.getScrollLeft()
        this.distanceBottom()
        uni.hideLoading()
      },

      //处理数据
      formatData() {
        const result = []
        const data = this.seatGroup.d
        const rowsMax = this.rowsMax
        const colsMax = this.colsMax
        for (let row = 1; row <= rowsMax; row++) {
          const rowsRes = []
          const rowsData = data.filter((item2) => {
            return item2.rowNo == row + ''
          })

          for (let c = 1; c <= colsMax; c++) {
            const item = rowsData.filter((item2) => {
              return item2.columnNo == c + ''
            })

            if (item.length > 0) {
              let statusClass = ''
              const areaSeat = this.areaList.find((sitem) => sitem.areaId == item[0].areaId)
              if (areaSeat) {
                statusClass = areaSeat.className
              }

              if (item[0].status == 'LK') {
                switch (item[0].lovestatus) {
                  case '0':
                    statusClass = 's_disable'
                    break

                  case '1':
                    statusClass = 's_lover_left_disable'
                    break

                  case '2':
                    statusClass = 's_lover_right_disable'
                    break
                }
              }

              item[0]['statusClass'] = statusClass
              item[0]['cindex'] = c - 1
              rowsRes.push(item[0])
            } else {
              rowsRes.push({
                seatId: '',
                rowNo: row + '',
                columnNo: c + '',
                statusClass: 's_null',
                cindex: c - 1,
              })
            }
          }
          result.push({
            rowsData: rowsRes,
          })
        }
        this.seatData = result
        this.selectSeatData = []
        this.scrollTop = 0
      },

      //初次进来向左偏移距离
      getScrollLeft() {
        this.$nextTick(() => {
          uni
            .createSelectorQuery()
            .select('#scrollID')
            .boundingClientRect()
            .exec((res) => {
              if (res[0] == null) return
              let r = res[0].width - this.windowWidth
              if (r > 0) {
                this.scrollLeft = r / 2
              }
            })
        })
      },

      //获取水平方向滚动位置
      getScrollPosition(e) {
        this.scrollRefresh = e.detail.scrollLeft
        this.getLinePosition()
      },

      //计算左侧行号位置
      getLinePosition() {
        this.$nextTick(() => {
          uni
            .createSelectorQuery()
            .select('#moveBody')
            .boundingClientRect()
            .exec((res) => {
              if (res[0] == null) return
              this.moveBodyTop = res[0].top
              uni
                .createSelectorQuery()
                .select('#scrollID')
                .boundingClientRect()
                .exec((res) => {
                  if (res[0] == null) return
                  this.top = res[0].top - this.moveBodyTop
                })
            })
        })
      },

      //解决切换座位时无法实时重绘页面的bug
      repairDedraw() {
        this.scrollLeft = this.scrollRefresh - 0.01
        setTimeout(() => {
          this.scrollLeft = this.scrollRefresh + 0.01
        }, 1e-20)
      },

      //监听顶部距离
      distanceTop(cb) {
        this.$nextTick(() => {
          uni
            .createSelectorQuery()
            .select('#pageHeader')
            .boundingClientRect()
            .exec((res) => {
              if (res[0] != null) {
                this.pageTop = res[0].height
              }
              cb()
            })
        })
      },

      //监听底部距离
      distanceBottom() {
        this.$nextTick(() => {
          uni
            .createSelectorQuery()
            .select('#fixbBtn')
            .boundingClientRect()
            .exec((res) => {
              if (res[0] == null) return
              this.fixbBtnHeight = res[0].height
              uni
                .createSelectorQuery()
                .select('#fixbFooter')
                .boundingClientRect()
                .exec((res2) => {
                  if (res2[0] == null) return
                  this.pageBottom = res2[0].height
                })
            })
        })
      },

      // 计算金额${this.data.maxUsableBonus * len}积分+
      calcPrice() {
        const len = this.selectSeatData.length
        const totalPrice = this.selectSeatData.reduce((prev, cur) => prev + cur.price, 0)
        const msg = `${util.signFigures(totalPrice)}元确认选座`
        this.payText = len == 0 ? '请先选座' : `${msg}`
      },

      //切换所选座位状态
      changeSeatStatus(ids, rowsData, rows) {
        const idSelect = ids || []
        idSelect.forEach((item, index) => {
          let statusClass = ''
          const areaSeat = this.areaList.find((sitem) => sitem.areaId == item.areaId)
          if (areaSeat) {
            statusClass = areaSeat.className
          }
          switch (item.lovestatus) {
            case 0:
              statusClass = 's_lock'
              break

            case 1:
              statusClass = 's_lover_left'
              break

            case 2:
              statusClass = 's_lover_right'
              break
          }
          this.$set(this.seatData[rows].rowsData[item.rowindex], 'statusClass', statusClass || '')
          this.$set(this.seatData[rows].rowsData[item.rowindex], 'status', item.status)
        })
      },

      // 删除选中座位数据
      delSelectSeat(e) {
        const dataset = e.currentTarget.dataset
        const i = dataset.index
        const id = dataset.id
        const areaId = dataset.areaid
        const rows = dataset.rows - 1
        const cindex = dataset.cindex
        const lovestatus = dataset.lovestatus - 0
        const ids = []
        const selectSeatData = this.selectSeatData
        const rowsData = this.seatData[rows].rowsData
        ids.push({
          id: id,
          areaId: areaId,
          lovestatus: -1,
          rowindex: cindex,
          status: 'N',
        })
        let num = 1
        if (lovestatus == 1 || lovestatus == 2) {
          num = 2
          const newI = lovestatus == 1 ? cindex + 1 : cindex - 1
          const itemO = rowsData[newI]
          ids.push({
            id: itemO.seatId,
            areaId: itemO.areaId,
            lovestatus: -1,
            rowindex: newI,
            status: 'N',
          })
          i = lovestatus == 1 ? i : i - 1
        }

        selectSeatData.splice(i, num)
        this.selectSeatData = selectSeatData
        this.changeSeatStatus(ids, rowsData, rows)
        if (selectSeatData.length == 0) {
          this.distanceBottom()
        }
        this.calcPrice()
      },

      // 点击选择座位数据,status ('LK'锁定【s_disable】,'N'可售【】,'NC'可售一点【s_lock】,情侣座（s_lover，s_lover_left，s_lover_left_disable）)
      seatTap(e) {
        const dataset = e.currentTarget.dataset
        const status = dataset.status
        const id = dataset.id
        const rows = dataset.rows - 1
        const lovestatus = dataset.lovestatus - 0
        const selectSeatData = this.selectSeatData
        const rowsData = this.seatData[rows].rowsData
        const maxSelectNum = this.maxSelectNum
        if (status == 'LK') return
        if (status == 'N' && (selectSeatData.length == maxSelectNum || (selectSeatData.length == maxSelectNum - 1 && lovestatus != 0))) {
          const msg = selectSeatData.length == maxSelectNum ? `最多可选${maxSelectNum}个座位` : `您当前选择的是情侣座，最多可选${maxSelectNum}个座位`
          uni.showToast({
            title: `${msg}`,
            icon: 'none',
            duration: 2000,
          })
          return
        }

        const ids = []
        var nowIndex = -1
        const nowData = []
        if (status == 'N') {
          rowsData.forEach((item, index) => {
            if (item.seatId == id) {
              nowIndex = index
              ids.push({
                id: id,
                areaId: item.areaId,
                lovestatus: item.lovestatus - 0,
                rowindex: index,
                status: 'NC',
              })
              const len = nowData.filter((nItem) => nItem.id == item.seatId).length
              if (len == 0) {
                nowData.push(item)
              }
            }
          })
          if (lovestatus == 1 || lovestatus == 2) {
            const newI = lovestatus == 1 ? nowIndex + 1 : nowIndex - 1
            const itemO = rowsData[newI]
            ids.push({
              id: itemO.seatId,
              areaId: itemO.areaId,
              lovestatus: itemO.lovestatus - 0,
              rowindex: newI,
              status: 'NC',
            })
            itemO.lovestatus = itemO.lovestatus - 0

            if (lovestatus == 1) {
              let len = nowData.filter((nItem) => nItem.id == itemO.seatId).length

              if (len == 0) {
                nowData.push(itemO)
              }
            } else if (lovestatus == 2) {
              nowData.unshift(itemO)
            }
          }

          nowData.forEach((item) => {
            item.price = this.price
            if (this.isSupportArea) {
              const areaSeat = this.areaList.find((item2) => item2.areaId == item.areaId)
              if (areaSeat) {
                item.price = areaSeat.price
              }
            }
          })

          this.selectSeatData = this.selectSeatData.concat(nowData)
          this.changeSeatStatus(ids, rowsData, rows)
        } else if (status == 'NC') {
          let dIndex = -1
          let dNum = 1
          selectSeatData.forEach((item, index) => {
            if (item.seatId == id) {
              ids.push({
                id: id,
                areaId: item.areaId,
                lovestatus: -1,
                rowindex: item.cindex,
                status: 'N',
              })
              nowIndex = item.cindex
              dIndex = index //selectSeatData.splice(index, 1)
            }
          })

          if (lovestatus == 1 || lovestatus == 2) {
            dNum = 2
            const newI = lovestatus == 1 ? nowIndex + 1 : nowIndex - 1
            const itemO = rowsData[newI]
            ids.push({
              id: itemO.seatId,
              areaId: itemO.areaId,
              lovestatus: -1,
              rowindex: itemO.cindex,
              status: 'N',
            })
            dIndex = lovestatus == 1 ? dIndex : dIndex - 1
          }

          selectSeatData.splice(dIndex, dNum)
          this.selectSeatData = selectSeatData
          this.changeSeatStatus(ids, rowsData, rows)
        }

        this.calcPrice()
        this.distanceBottom()
      },
      isBound(rowNo, columnNo) {
        const seatData = this.seatData || []
        let r1 = seatData[rowNo].rowsData[columnNo + 1] || {
          seatId: '',
        }
        let r2 = seatData[rowNo].rowsData[columnNo + 2] || {
          seatId: '',
        }
        let l1 = seatData[rowNo].rowsData[columnNo - 1] || {
          seatId: '',
        }
        let l2 = seatData[rowNo].rowsData[columnNo - 2] || {
          seatId: '',
        }
        let rb = r1.seatId != '' && r1.status != 'LK' && r1.status != 'NC' && (r2.seatId == '' || (r2.seatId != '' && (r2.status == 'LK' || r2.status == 'NC')))
        let lb = l1.seatId != '' && l1.status != 'LK' && l1.status != 'NC' && (l2.seatId == '' || (l2.seatId != '' && l2.status == 'LK' && l2.status == 'NC'))
        return rb || lb
      },

      isGap(selected) {
        const picked = selected || []
        const len = picked.length
        const handledArr = []
        const seatData = this.seatData || []

        for (let i = 0; i < len; i++) {
          var item = picked[i]

          if (handledArr.indexOf(item.rowNo) > -1) {
            continue
          }

          let rowArr = picked.filter((x) => x.rowNo == item.rowNo)

          if (rowArr.length > 1) {
            let tempArr = rowArr
              .map((x) => x.columnNo - 0)
              .sort((a, b) => {
                return a - b
              })

            for (let j = 0, tLen = tempArr.length - 1; j < tLen; j++) {
              if (Math.abs(tempArr[j] - tempArr[j + 1]) == 2) {
                let columnNo = tempArr[j] > tempArr[j + 1] ? tempArr[j] - 2 : tempArr[j] - 0
                let tem = seatData[item.rowNo - 1]
                let r1 = seatData[item.rowNo - 1].rowsData[columnNo] || {
                  seatId: '',
                }

                if (r1.seatId != '' && r1.status != 'LK') {
                  return true
                }
              }
            }
          }

          handledArr.push(item.rowNo)
        }

        return false
      },

      submitData(e) {
        const selected = this.selectSeatData || []
        if (selected.length == 0) {
          uni.showToast({
            title: `请先选座`,
            icon: 'none',
            duration: 2000,
          })
          return
        }

        const picked = []
        let flag = false
        flag = this.isGap(selected)

        if (!flag) {
          selected.forEach((item, index) => {
            if (flag) {
              return false
            }
            const rowNo = item.rowNo - 1
            const columnNo = item.columnNo - 1
            flag = this.isBound(rowNo, columnNo)

            if (!flag) {
              picked.push({
                desc: item.seatNo,
                id: item.seatId,
                areaId: item.areaId,
                price: +item.price,
              })
            }
          })
        }
        if (flag) {
          this.content = `请不要在旁边留下单个座位呦`
          this.ctype = 3
          this.showModalTips()
          return
        }
        const url = '/v/cinema/home/orderpay'
        const query = {
          CID: this.cid,
          FID: this.fid,
          SID: this.sid,
          ShowID: encodeURIComponent(this.showId),
          seat: encodeURIComponent(encodeURIComponent(JSON.stringify(picked))),
        }
        this.$common.goRoutePage({ url, query })
      },

      confirmCallBack(e) {
        const ctype = this.ctype
        this.content = ''
        this.hideModalTips()
        switch (ctype) {
          case 0:
            uni.navigateBack({
              delta: 1,
            })
            break

          case 2:
            this.getSeat()
            break
        }
      },

      cancelCallBack(e) {},
    },
  }
</script>
<style lang="scss">
  page {
    min-height: 100vh;
    background-color: $bg-gray-color;
  }
</style>
<style lang="scss" scoped>
  .wrap {
    height: inherit;
  }

  %s_default {
    background-image: url('https://i1.mallcoo.cn/sp_mall/79h8d557-6e43-44ea-a649-dd2a73df3003.png');
  }
  %s_lock {
    background-image: url('https://i1.mallcoo.cn/sp_mall/78hfdab9-0bdd-48b3-9820-70d285d7270a.png');
  }
  %s_disable {
    background-image: url('https://i1.mallcoo.cn/sp_mall/73h0db0c-2cc5-4f71-823b-a7bae615d552.png');
  }
  %s_lover_left {
    background-image: url('https://i1.mallcoo.cn/sp_mall/71h0d347-aa96-44a8-8eee-b85476774a46.png');
  }
  %s_lover_right {
    background-image: url('https://i1.mallcoo.cn/sp_mall/76h9d25b-9b76-4d93-acb8-cf78b2c2b055.png');
  }
  %s_lover {
    background-image: url('https://i1.mallcoo.cn/sp_mall/74h1d8da-0c74-4358-99b3-d62db9d50a5c.png');
  }
  %s_lover_left_disable {
    background-image: url('https://i1.mallcoo.cn/sp_mall/7ah8d15d-3226-4e54-882c-71092d6932be.png');
  }
  %s_lover_right_disable {
    background-image: url('https://i1.mallcoo.cn/sp_mall/75h4d7da-e737-42e1-a2fb-74fb36a9c651.png');
  }
  %s_lover-double {
    background-image: url('https://i1.mallcoo.cn/sp_mall/76h5d335-5086-4ec7-ac20-522f93425072.png');
  }
  %s_a1 {
    background-image: url('https://i1.mallcoo.cn/sp_mall/72h9d07c-ee80-4958-9a5e-48f3185baa8f.png');
  }
  %s_a2 {
    background-image: url('https://i1.mallcoo.cn/sp_mall/7bh4d14a-9f49-4422-b6fc-54f185243b70.png');
  }
  %s_a3 {
    background-image: url('https://i1.mallcoo.cn/sp_mall/74hfd4fb-349e-4059-8c7b-bea6b8b656f5.png');
  }
  %s_a4 {
    background-image: url('https://i1.mallcoo.cn/sp_mall/79h1dba3-27fc-4dfe-b6b8-69366dc7a2b6.png');
  }
  %s_a5 {
    background-image: url('https://i1.mallcoo.cn/sp_mall/7ah0db14-15e3-4dd4-8eec-836aa7907f1e.png');
  }

  ::-webkit-scrollbar {
    width: 0;
    height: 0;
    color: transparent;
  }

  ::-webkit-scrollbar-thumb {
    width: 0;
    height: 0;
    color: transparent;
  }

  .s_movie-container {
    position: relative;
    height: 100%;
  }

  .s_movie-header {
    position: relative;
    padding: 24rpx 27rpx;
    background-color: $block-bg-white;
    z-index: 3;
    .s_movie-name {
      font-size: 32rpx;
      color: $black;
    }
    .s_movie-detail {
      font-size: 24rpx;
      color: $gray-300;
      margin-top: 24rpx;
      .s_movie-time {
        margin-right: 32rpx;
      }
    }

    .s_movie-arealist {
      display: flex;
      align-items: center;
      font-size: 24rpx;
      color: $gray-300;
      margin-top: 24rpx;
      .s_movie-areaitem {
        display: inline-block;
        margin-right: 20rpx;
        line-height: 1;
        .s_areaicon {
          display: inline-block;
          vertical-align: top;
          width: 24rpx;
          height: 24rpx;
          margin-right: 6rpx;
          background-size: cover;
          background-repeat: no-repeat;
          &-1 {
            @extend %s_a1;
          }
          &-2 {
            @extend %s_a2;
          }
          &-3 {
            @extend %s_a3;
          }
          &-4 {
            @extend %s_a4;
          }
          &-5 {
            @extend %s_a5;
          }
        }
      }
    }
  }

  .s_movie-body {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    padding-top: 159rpx;

    .s_movie-body-inner {
      position: relative;
      height: 100%;
    }

    .s_movie-move {
      position: relative;
      text-align: center;
    }

    .s_movie-inner {
      position: relative;
      height: 100%;
      display: inline-block;
      padding-top: 80rpx;
    }

    .s_hall-area {
      position: relative;
      padding-top: 28rpx;
      display: inline-block;
    }

    .s_hall-title {
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      z-index: 3;
    }

    .s_hall-name {
      position: relative;
      min-width: 300rpx;
      line-height: 36rpx;
      text-align: center;
      font-size: 20rpx;
      background: #ddd;
      width: fit-content;
      max-width: 85%;
      margin: 0 auto;
      &::before {
        content: '';
        position: absolute;
        left: -24rpx;
        top: 0;
        width: 0;
        height: 0;
        border-top: 18rpx solid #ddd;
        border-right: 12rpx solid #ddd;
        border-bottom: 18rpx solid transparent;
        border-left: 12rpx solid transparent;
        z-index: -1;
      }
      &::after {
        content: '';
        position: absolute;
        right: -24rpx;
        top: 0;
        width: 0;
        height: 0;
        border-top: 18rpx solid #ddd;
        border-right: 12rpx solid transparent;
        border-bottom: 18rpx solid transparent;
        border-left: 12rpx solid #ddd;
        z-index: -1;
      }
      .s_hall-name-inner {
        white-space: nowrap;
        overflow: hidden;
        text-overflow: ellipsis;
      }
    }

    .s_line-name {
      position: absolute;
      top: 0;
      left: 50%;
      transform: translateX(-50%);
      font-size: 20rpx;
      padding: 0 6rpx;
      height: 32rpx;
      line-height: 32rpx;
      border-radius: 8rpx;
      border: 2rpx solid #dedede;
      color: $gray-300;
      background: $bg-gray-color;
      z-index: 2;
    }
  }

  .s_row {
    position: absolute;
    left: 24rpx;
    top: 110rpx;
    padding-top: 28rpx;
    z-index: 2;
    .s_row-list {
      height: 100%;
      width: 40rpx;
      border-radius: 34rpx;
      background-color: rgba(0, 0, 0, 0.25);
      .s_row-item {
        display: flex;
        align-items: center;
        justify-content: center;
        height: 42rpx;
        margin-bottom: 10rpx;
        text-align: center;
        color: $white;
        &:last-child {
          margin-bottom: 0 !important;
        }
      }
    }
  }

  .s_seat-list {
    position: relative;
    display: inline-block;
    padding: 28rpx 80rpx 18rpx;
    &::after {
      content: '';
      position: absolute;
      left: 50%;
      top: 0;
      height: 100%;
      transform: translateX(-50%);
      width: 0;
      border: 2rpx dashed #ddd;
      z-index: -1;
    }
    .s_seat_rows {
      white-space: nowrap;
      .s_seat-item {
        display: inline-block;
        vertical-align: top;
        width: 42rpx;
        height: 42rpx;
        margin: 0 10rpx 10rpx 0;
        background-size: 100% 100%;
        background-repeat: no-repeat;
        @extend %s_default;
        &:last-child {
          margin-right: 0 !important;
        }
        &.s_null {
          background: none;
        }
        &.s_a1 {
          @extend %s_a1;
        }
        &.s_a2 {
          @extend %s_a2;
        }
        &.s_a3 {
          @extend %s_a3;
        }
        &.s_a4 {
          @extend %s_a4;
        }
        &.s_a5 {
          @extend %s_a5;
        }
        &.s_lock {
          @extend %s_lock;
        }
        &.s_disable {
          @extend %s_disable;
        }
        &.s_lover_left {
          @extend %s_lover_left;
        }
        &.s_lover_right {
          @extend %s_lover_right;
        }
        &.s_lover {
          @extend %s_lover;
        }
        &.s_lover_left_disable {
          @extend %s_lover_left_disable;
        }
        &.s_lover_right_disable {
          @extend %s_lover_right_disable;
        }
      }
    }
  }

  .s_type-list {
    padding: 28rpx 0;
    text-align: center;
    background-color: $bg-gray-color;
    .s_type-item {
      display: inline-block;
      vertical-align: middle;
      line-height: 1;
      font-size: 24rpx;
      color: $gray-400;
      background-repeat: no-repeat;
      &:not(:last-child) {
        margin-right: 40rpx;
      }
      &.item0 {
        @extend %s_default;
        padding-left: 32rpx;
        background-size: 24rpx;
      }
      &.item1 {
        @extend %s_lock;
        padding-left: 32rpx;
        background-size: 24rpx;
      }
      &.item2 {
        @extend %s_disable;
        padding-left: 32rpx;
        background-size: 24rpx;
      }
      &.item3 {
        @extend %s_lover-double;
        padding-left: 58rpx;
        background-size: 50rpx;
      }
    }
  }

  .s_movie-footer {
    position: fixed;
    width: 100%;
    left: 0;
    bottom: 0;
    z-index: 3;
  }

  .s_sel {
    padding: 16rpx $padlr_normal;
    background-color: $block-bg-white;
    .s_sel-tit {
      display: flex;
      align-items: center;
      font-size: $h4-font-size;
      margin-bottom: 26rpx;
      .s_sel-tip {
        margin-left: 12rpx;
        font-size: $h5-font-size;
        color: $gray-300;
      }
    }
    .s_sel-ul {
      .s_sel-li {
        display: inline-block;
        vertical-align: top;
        font-size: 24rpx;
        border: 2rpx solid #ccc;
        width: 150rpx;
        padding: 8rpx 0;
        margin-right: 21rpx;
        border-radius: 4rpx;
        text-align: center;
        &.cur {
          border-color: $gray-400;
        }
        .s_sel-li-no {
          &::after {
            content: '×';
            display: inline-block;
            vertical-align: text-top;
            font-size: 32rpx;
            color: #ccc;
            margin-left: 10rpx;
          }
        }
        .s_sel-li-price {
          font-size: 24rpx;
          color: $theme-color;
          text-align: center;
          margin-top: 3rpx;
        }
      }
    }
  }
</style>
