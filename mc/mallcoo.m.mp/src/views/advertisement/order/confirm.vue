<template>
  <div class="orderConfirm pg_hd">
    <div class="inner">
      <!--商户信息-->
      <div class="item">
        <div class="shopinfo">
          <img class="pic" src="https://i1.mallcoo.cn/sp_mall/6bld1a26-c1ae-4c8f-9ea7-294bb37e14ab_80x80_3_0_80.png" alt="" />
          <div class="con">
            <div class="name">{{ detailsData.Title }}</div>
            <div class="price">{{ detailsData.Price }}</div>
          </div>
        </div>
      </div>

      <!--价格-->
      <div class="item">
        <div class="cellitem" @click="HandleDialog(1)">
          <label>投放日期</label>
          <!-- <div class="con"> -->
          <span class="ellipsis">{{ selectedDateStr }}</span>
          <i class="iconfont2 icon2-jiantou"></i>
          <!-- </div> -->
        </div>
        <div class="cellitem" v-if="maxCount > 0">
          <div class="com">
            <label>广告位数量</label>
            <span class="limitnum">申请上限：{{ maxCount }}</span>
          </div>
          <Count v="1" min="1" :max="maxCount" @callback="callbackA" isTrue="true"></Count>
        </div>
        <div class="cellitem" v-if="!!priceData && priceData.Prices" @click="HandleDialog(2)">
          <label>单价</label>

          <span class="ellipsis">{{ priceData.Prices.join(';') }}</span>
          <i class="iconfont2 icon2-jiantou" v-if="priceData.showPriceDialog"></i>
        </div>
        <div class="cellitem" v-if="!!priceData && priceData.Amount">
          <label>应付金额</label>
          <span>{{ priceData.Amount }}元</span>
        </div>
        <div class="cellitem" v-if="!!priceData && priceData.Deposit">
          <label>应付押金</label>
          <span>{{ priceData.Deposit }}元</span>
        </div>
        <div class="cellitem" v-if="!!priceData && priceData.TotalAmount">
          <label>合计</label>
          <span>{{ priceData.TotalAmount }}元</span>
        </div>
        <div class="cellitem" v-if="!!detailsData && (detailsData.FormOfPayment == 2 || detailsData.FormOfPayment == 3)">
          <label>收费规则</label>
          <span>{{ detailsData.payTypeStr }}</span>
        </div>
        <div class="cellitem" v-if="!!detailsData && (detailsData.FormOfPayment == 2 || detailsData.FormOfPayment == 3)">
          <label>置换规格</label>
          <span>{{ detailsData.ReplaceRule }}</span>
        </div>
      </div>

      <!--申请说明-->
      <div class="item" v-if="detailsData.IsNeedCommitSchemeDesc">
        <div class="explaincon">
          <div class="tit">申请说明</div>
          <van-field v-model="Acontent" rows="3" autosize type="textarea" maxlength="100" show-word-limit placeholder="请输入申请内容" :border="false" />
        </div>
      </div>

      <!--文件上传-->
      <div class="item" v-if="detailsData.IsNeedCommitSchemeDesc">
        <div class="filecontents">
          <div class="tit">
            <span>附件</span>
            <em>{{ fileLgh }}/{{ maxLgh }}</em>
          </div>

          <div class="file-item" v-for="(item, index) in fileList" :key="item.ID">
            <img class="img" :src="item.fileIcon" />
            <span class="con">{{ item.fileName }}</span>
            <i class="iconfont2 icon2-trash del" @click="fileDel(index)"></i>
          </div>
          <van-uploader class="i-upload" :after-read="afterRead" v-if="fileLgh < maxLgh" :max-size="10 * 1024 * 1024" @oversize="onOversize">
            <div class="upbtn"><i class="iconfont2 icon2-added"></i><span>文件上传</span></div>
          </van-uploader>
        </div>
      </div>
    </div>

    <!--固底-->
    <div class="fixed_bottom">
      <div class="paytips">注意：该广告位/活动场地需上传申请说明及附件，用于审批</div>
      <div class="bottom-btns dis-flex ">
        <div class="bottom-btn" @click="handleApply">
          确认提交
        </div>
      </div>
    </div>

    <!-- -->
    <Dialog :isShow="showDialog" :dialogContent="dialogContent" @cancle="HandleDialogCancel" @confirm="HandleDialogConfirm">
      <!-- 时间与日期弹框-->
      <div class="category-box" :class="{ categorybox_close: isShowMore }" v-if="detailsData.PricingUnit == 2 && dialogType == 1">
        <div v-for="(items, indexs) in timeList" class="tag" :class="{ tag__cur: items.cur }" :key="indexs" @click.stop="selectTag(indexs)">
          {{ items.Name }}
        </div>
        <div class="unfoldtimes" v-if="isShowMore" @click="isShowMore = !isShowMore">
          <p class="unfold-text">更多</p>
          <div class="unfold-arrow"></div>
        </div>
      </div>
      <calendarAd
        v-if="dialogType == 1"
        ref="calendarMy"
        :selectedDates="selectedDateArray"
        :activeDays="dateList"
        :yearAndMonth="yearAndMonth"
        mode="range"
        @HandleYearAndMonth="HandleYearAndMonth"
        @input="HandleSelectedDate"
      ></calendarAd>
      <!-- 价格弹框-->
      <div class="priceDialog" v-if="dialogType == 2">
        <div class="pitem" v-for="(item, key) in priceData.PriceDetails" :key="key">
          <div class="tit" v-if="detailsData.PricingUnit != 1">{{ key }}</div>
          <div class="pinner">
            <div class="infor" v-for="items in item" :key="items">
              <div>{{ items.TimeArea }}</div>
              <div class="tit">{{ items.Price }}</div>
            </div>
          </div>
        </div>
      </div>
    </Dialog>
  </div>
</template>

<script>
import common_ad from '@/utils/common_ad'
import { adApply, getTimes, getDays, getAdDetails, CalcPrice } from '@/api/advertisement'
import Dialog from '@/components/Advertisement/Dialog'
import Count from '@/components/Advertisement/Count'
import calendarAd from '@/components/Advertisement/calendar.vue'

export default {
  name: 'Management',
  components: {
    Dialog: Dialog,
    Count: Count,
    calendarAd,
    Acontent: '', //申请内容
  },
  data() {
    return {
      id: '',
      count: 1,
      showDialog: false,
      dialogContent: {
        title: '请选择投放时间段和日期',
        subTit: '',
        showCancel: true,
        comfirmText: '确定',
        height: 'height:75%',
      },
      maxCount: 0,
      timeList: [],
      dateList: [],
      detailsData: {},
      selectedDateArray: [],
      selectedDateArrayOnly: [],
      selectedTimeArray: [],
      selectedDateStr: '投放日期',
      priceData: {},
      dialogType: 1, //1  日期选择 2 价格展示
      Acontent: '', //申请内容
      fileList: [], //上传文件列表 type: 0,txt 1,pdf, 2,excel 3,视频格式 4,音频格式 5,图片格式 6,其他格式
      FileList: [],
      fileLgh: 0,
      maxLgh: 10, //最大上传文件数量
      isFileUploading: false, //是否正在上传文件
      isShowMore: false, //时间控件多余9条时候展示
      yearAndMonth: { syear: new Date().getFullYear(), smonth: new Date().getMonth() + 1 },
    }
  },
  created() {
    this.id = this.$route.query.id
    this.getDetailData()
  },
  destroyed() {
    window.removeEventListener('scroll', this.onReachBottom)
  },
  mounted() {
    window.addEventListener('scroll', this.onReachBottom, false)
  },
  methods: {
    selectTag(e) {
      this.timeList.forEach((item, index) => {
        if (index == e) {
          item.cur = !item.cur
          if (item.cur) {
            if (!this.selectedTimeArray.includes(item.Name)) {
              this.selectedTimeArray.push(item.Name)
            }
          } else {
            if (this.selectedTimeArray.includes(item.Name)) {
              this.selectedTimeArray.splice(this.selectedTimeArray.indexOf(item.Name), 1)
            }
          }
        }
      })
      if (this.selectedTimeArray.length > 0) {
        this.getDays()
      }
    },
    getSelectData() {},
    HandleDialogCancel() {
      this.showDialog = false
    },
    HandleDialogConfirm() {
      this.showDialog = false
      if (this.selectedDateArray.length < 1) {
        common_ad.showToast({ title: '请选择投放日期' })
        return
      }
      //资源置换无需支付
      let sArr = []
      this.selectedDateArray.forEach(item => sArr.push(item.Date))
      this.selectedDateArrayOnly = sArr
      if (this.detailsData.FormOfPayment != 2) {
        this.getCalPrice()
      }
      if (this.selectedDateArrayOnly.length > 0) {
        this.selectedDateStr =
          this.selectedDateArrayOnly.length == 1
            ? this.selectedDateArrayOnly[0]
            : `${this.selectedDateArrayOnly[0]}至${this.selectedDateArrayOnly[this.selectedDateArrayOnly.length - 1]}`
      }
    },
    HandleDialog(type) {
      this.showDialog = true
      this.dialogType = type
      if (type == 2) {
        this.dialogContent = {
          title: '单价',
          subTit: '',
          showCancel: false,
          comfirmText: '确定',
          height: 'height:50%',
        }
      } else {
        this.dialogContent = {
          title: '请选择投放时间段和日期',
          subTit: '',
          showCancel: true,
          comfirmText: '确定',
          height: 'height:85%',
        }
        //没有投放时段 按天投放
        if (this.detailsData.PricingUnit == 1) {
          this.dialogContent.height = 'height:70%'
        }
      }
      //  else {
      //   this.$refs?.calendarMy?.isOnActive(this.dateList)
      // }
    },
    handleRadiosClick(indexCur) {
      this.radiosList.forEach((item, index) => {
        if (index == indexCur) {
          item.cur = !item.cur
        }
      })
    },
    async handleApply() {
      this.fileList.forEach(item => {
        this.FileList.push({
          Name: item.fileName,
          Url: item.uploadUrl,
          Type: item.fileType,
        })
      })
      if (this.detailsData.PricingUnit == 2 && this.selectedTimeArray.length < 1) {
        common_ad.showToast({ title: '请选择投放时段' })
        return
      }
      if (this.selectedDateArrayOnly.length < 1) {
        common_ad.showToast({ title: '请选择投放日期' })
        return
      }
      if (this.detailsData.IsNeedCommitSchemeDesc && this.FileList.length < 1) {
        common_ad.showToast({ title: '请提交相关资料' })
        return
      }
      if (this.detailsData.IsNeedCommitSchemeDesc && this.Acontent.length < 1) {
        common_ad.showToast({ title: '请填写申请说明' })
        return
      }

      let res = await adApply({
        AdId: this.id,
        Count: this.count,
        Days: this.selectedDateArrayOnly,
        InforTest: this.Acontent,
        Files: this.FileList,
        Hours: this.selectedTimeArray,
      })
      if (res?.m == 1) {
        this.$router.push({
          path: '/m/advertisement/order/payresult',
          query: { id: this.id, ContractTel: res.d.ContractTel, payResultType: 1 },
        })
      } else {
        this.$router.push({
          path: '/m/advertisement/order/payresult',
          query: { id: this.id, ContractTel: res.d.ContractTel, payResultType: 2, failReason: res.e },
        })
      }
    },
    async getTimes() {
      let res = await getTimes({
        AdId: this.id,
      })
      if (res?.m == 1) {
        let result = res.d
        let timeArr = []
        result.forEach(item => {
          timeArr.push({ Name: item })
        })
        // this.isShowMore = timeArr.length >9 ?true:false
        this.timeList = timeArr
      }
    },
    HandleYearAndMonth(yearAndMonth) {
      this.yearAndMonth = yearAndMonth
      // if (this.detailsData.PricingUnit == 2 && this.selectedTimeArray.length < 1) {
      //   common_ad.showToast({ title: '请选择投放时段' })
      //   return
      // }

      this.getDays()
    },
    async getDays() {
      let res = await getDays({
        AdId: this.id,
        Year: this.yearAndMonth.syear,
        Month: this.yearAndMonth.smonth,
        Hours: this.selectedTimeArray,
      })
      if (res?.m == 1) {
        this.dateList = res.d
        // if(!!this.$refs.calendarMy){
        // this.$refs?.calendarMy?.isOnActive(res.d)
        // }
      }
    },
    async getDetailData() {
      let res = await getAdDetails({
        AdId: this.id,
      })
      if (res?.m == 1 && res?.d) {
        let payTypeStr = ''
        if (res.d.FormOfPayment == 2) payTypeStr = '资源置换'
        if (res.d.FormOfPayment == 3) payTypeStr = '资源置换+金额'
        res.d.payTypeStr = payTypeStr
        this.detailsData = res.d

        if (this.detailsData.PricingUnit == 2) {
          //获取时段
          this.getTimes()
        } else {
          this.getDays()
        }
      }
    },
    HandleSelectedDate(selectedDateArray) {
      this.selectedDateArray = selectedDateArray
    },
    async getCalPrice() {
      let res = await CalcPrice({
        AdId: this.id,
        Count: this.count,
        Days: this.selectedDateArrayOnly,
        Hours: this.selectedTimeArray,
      })
      if (res?.m == 1 && res?.d) {
        let result = res.d
        this.priceData = res.d

        //判断单价数据是否显示按钮及弹框
        if (result?.PriceDetails) {
          let PriceDetails = this.priceData.PriceDetails
          let newarr = []
          for (let i in PriceDetails) {
            newarr.push(PriceDetails[i])
          }
          if (newarr.length > 1 || newarr[0].length > 1) {
            this.priceData.showPriceDialog = true
          }
          let arr = []
          this.selectedDateArray.forEach(item => arr.push(item.Remain))
          this.maxCount = Math.min(...arr)
        }
      }
    },
    callbackA(e) {
      this.count = e.count
      this.getCalPrice()
    },
    //文件上传
    onOversize(file) {
      this.isFileUploading = false
      common_ad.showToast({ title: '文件超出10MB无法上传，请压缩后重新上传' })
    },
    async afterRead(file) {
      if (this.isFileUploading) {
        return
      }
      this.isFileUploading = true
      // 此时可以自行将文件上传至服务器
      let param = new FormData()
      param.append('file', file.file)
      let res = await common_ad.uploadFile(file)
      console.log(res)
      if (res.m == 1) {
        let item = {
          uploadUrl: res.d,
          fileName: file.file.name,
        }
        let suffix = file.file.name.match(/\.(\S*)/)[1]
        item = this.getFileType(suffix, item)

        this.fileList.push(item)

        this.fileLgh = this.fileList.length
        this.isFileUploading = false
      } else {
        common_ad.showToast({ title: res.e })
        this.isFileUploading = false
      }
    },
    getFileType(suffix, item) {
      if (suffix.toLowerCase().indexOf('txt') != -1) {
        item.fileType = 0
        item.fileIcon = require('@/assets/advertisement/Image/file-txt.png')
        return item
      } else if (suffix.toLowerCase().indexOf('pdf') != -1) {
        item.fileType = 1
        item.fileIcon = require('@/assets/advertisement/Image/file-pdf.png')
        return item
      } else if (this.isExcel(suffix)) {
        item.fileType = 2
        item.fileIcon = require('@/assets/advertisement/Image/file-excel.png')
        return item
      } else if (this.isVideo(suffix)) {
        item.fileType = 3
        item.fileIcon = require('@/assets/advertisement/Image/file-video.png')
        return item
      } else if (this.isAudio(suffix)) {
        item.fileType = 4
        item.fileIcon = require('@/assets/advertisement/Image/file-audio.png')
        return item
      } else if (this.isImage(suffix)) {
        item.fileType = 5
        item.fileIcon = require('@/assets/advertisement/Image/file-img.png')
        return item
      } else {
        item.fileType = 6
        item.fileIcon = require('@/assets/advertisement/Image/file-other.png')
        return item
      }
    },
    isExcel(suffix) {
      return ['xls', 'xlsx', 'xlsm'].indexOf(suffix.toLowerCase()) !== -1
    },
    isImage(suffix) {
      return ['png', 'jpg', 'jpeg', 'bmp', 'gif'].indexOf(suffix.toLowerCase()) !== -1
    },
    isAudio(suffix) {
      return ['mp3', 'wav', 'wma', 'm4a', 'flac', 'aac'].indexOf(suffix.toLowerCase()) !== -1
    },
    isVideo(suffix) {
      return ['mp4', 'mpg', 'avi', 'mov', 'mpeg', 'mov'].indexOf(suffix.toLowerCase()) !== -1
    },
    fileDel(index) {
      this.fileList.splice(index, 1)
      this.fileLgh = this.fileList.length
    },
  },
}
</script>

<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';

.orderConfirm {
  padding-bottom: 100px;
  .inner {
    position: relative;
    z-index: 1;
    padding: 0 16px;
    margin-top: -40px;
    .item {
      box-shadow: 0px 0px 5px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      padding: 0 12px;
      margin-bottom: 10px;
      background: #fff;
      .shopinfo {
        display: flex;
        align-items: center;
        border-bottom: 1px #f4f4f4 solid;
        padding: 10px 0;
        .pic {
          width: 50px;
          height: 50px;
          border-radius: 8px;
          margin-right: 8px;
        }
        .con {
          .name {
            color: #333;
            font-weight: $font-weight-medium;
          }
          .price {
            color: $theme-color;
            margin-top: 5px;
          }
        }
      }
      .cellitem {
        display: flex;
        align-items: center;
        justify-content: space-between;
        font-size: 14px;
        padding: 17px 0;
        border-bottom: 1px solid #f4f4f4;
        label {
          color: $color_333;
          min-width: 5em;
        }
        > span {
          color: $color_666;
          flex: 1;
          text-align: right;
          padding-left: 30px;
          word-break: break-all;
        }
        .limitnum {
          margin-left: 10px;
          color: rgba(0, 0, 0, 0.25);
        }
      }
      .explaincon {
        padding: 18px 0;
        font-size: 14px;
        .tit {
          color: $color_666;
          margin-bottom: 6px;
        }
      }
      .filecontents {
        padding: 18px 0;
        .tit {
          color: $color_666;
          margin-bottom: 6px;
          display: flex;
          font-size: 14px;
          em {
            color: rgba(0, 0, 0, 0.25);
            margin-left: 5px;
          }
        }
        .shadowbg {
          background: #f7f7f7;
          border-radius: 8px;
          padding: 10px;
          margin-top: 10px;
          font-size: 14px;
          color: $color_999;
          font-weight: $font-weight-bold;
          line-height: 18px;
          .sico {
            display: inline-block;
            width: 15px;
            height: 17px;
            margin-right: 11px;
            background: url(https://i1.mallcoo.cn/sp_mall/61vebcb0-1207-4aae-b2f9-5a04d60393a4.png) no-repeat;
            background-size: 100% auto;
            vertical-align: middle;
          }
          .icon2-trash {
            float: right;
            color: #999;
          }
        }
        .upbtn {
          width: 100%;
          line-height: 36px;
          border: 1px #ccc solid;
          border-radius: 50px;
          text-align: center;
          margin-top: 8px;
          i {
            margin-right: 5px;
            color: $color_333;
          }
          span {
            font-weight: $font-weight-bold;
          }
        }
      }
    }
  }

  .paytips {
    background: rgba(230, 162, 60, 0.3);
    color: #e6a23c;
    font-weight: $font-weight-medium;
    padding: 8px 14px;
  }
  .fixed_bottom {
    position: fixed;
    bottom: 0;
    width: 100%;
    background: #fff;
    padding: 10px 0;
    z-index: 2;
    .bottom-btns {
      position: static;
    }
  }
}
.file-item {
  background: rgba(0, 0, 0, 0.05);
  border-radius: 4px;
  padding: 10px;
  position: relative;
  margin-bottom: 8px;
  display: flex;
  .img {
    width: 15px;
    height: 15px;
  }
  .con {
    font-size: 12px;
    color: #999;
    font-weight: 600;
    width: 80%;
    margin-left: 10px;
    align-self: center;
    display: inline-block;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  .del {
    position: absolute;
    right: 10px;
    font-size: 14px;
    color: #909399;
  }
}
::v-deep .i-upload {
  width: 100%;
  .van-uploader__input-wrapper {
    width: 100%;
  }
}
::v-deep .van-cell {
  padding: 0;
}
.category-box {
  margin-top: 20px;
  .tag {
    display: inline-block;
    font-size: 14px;
    color: #606266;
    background: rgba(96, 98, 102, 0.1);
    text-align: center;
    border-radius: 4px;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 11px 0px;
    width: calc((100% - 20px) / 3);
    &:nth-child(3n) {
      margin-right: 0;
    }
    &__cur {
      color: #fff;
      background-image: linear-gradient(135deg, #409eff 0%, #095cff 100%);
    }
  }
}
.categorybox_close {
  height: 71px;
}
.unfoldtimes {
  display: flex;
  justify-content: center;
  position: relative;
  left: 0;
  bottom: 25px;
  width: 100%;
  padding: 10px 0;
  background: linear-gradient(to bottom, rgba(#fff, 0.6) 0%, rgba(#fff, 1) 26%);
  z-index: 2;
  .unfold-text {
    font-size: 14px;
    color: $color_999;
    text-align: center;
  }
  .unfold-arrow {
    position: relative;
    text-align: center;
    @include arrow('bottom', #dedede, 8px, 8px);
    margin-left: 4px;
    margin-top: 2px;
  }
}
//单价弹框
.priceDialog {
  padding: 16px;
  .pitem {
    margin-bottom: 5px;
    .pinner {
      padding: 4px 0 10px;
    }
    .tit {
      font-weight: 500;
      font-size: 14px;
      color: #333;
      text-align: left;
      margin-bottom: 5px;
    }
    .infor {
      font-size: 12px;
      color: #999;
      text-align: left;
      display: flex;
      justify-content: space-between;
      padding: 8px 0;
    }
  }
}
</style>
