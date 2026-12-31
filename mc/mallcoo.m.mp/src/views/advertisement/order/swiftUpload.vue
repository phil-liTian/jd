<template>
  <div class="swiftUpload pg_hd">
    <div class="inner">
      <div class="sitem">
        <div class="stit">
          <span class="tit">汇款信息</span>
          <span class="copyword" :data-clipboard-text="swiftData.hkinfo" @click="copyLink">复制<i class="iconfont2 icon2-fuzhi"></i></span>
        </div>
        <div class="scon">
          <div class="bar" v-if="!!swiftData && swiftData.BankName">
            <label>开户银行</label>
            <span>{{ swiftData.BankName }}</span>
          </div>
          <div class="bar" v-if="!!swiftData && swiftData.AccountName">
            <label>收款户名</label>
            <span>{{ swiftData.AccountName }}</span>
          </div>
          <div class="bar" v-if="!!swiftData && swiftData.AccountNo">
            <label>汇款账号</label>
            <span>{{ swiftData.AccountNo }}</span>
          </div>
          <div class="bar" v-if="!!swiftData && swiftData.TotalAmount">
            <label>汇款金额</label>
            <span>{{ swiftData.TotalAmount }}</span>
          </div>
          <div class="bar bar1" v-if="!!swiftData && swiftData.SfMoney">
            <label>实付金额</label>
            <span>{{ swiftData.SfMoney }}</span>
          </div>
          <div class="bar bar1" v-if="!!swiftData && swiftData.SfCash">
            <label>实付押金</label>
            <span>{{ swiftData.SfCash }}</span>
          </div>
          <div class="bar" v-if="!!swiftData && swiftData.AccountType">
            <label>汇款备注</label>
            <span>{{ swiftData.AccountType }}</span>
          </div>
          <div class="bar bar2" v-if="!!swiftData && swiftData.AccountRule">
            <label>汇款规则</label>
            <span>{{ swiftData.AccountRule }}</span>
          </div>
        </div>
      </div>

      <div class="sitem">
        <div class="sbar1">
          <label>汇款时间</label>
          <div class="timepick" :class="isPickShow ? 'show' : ''" @click="timepick">
            {{ startTime ? startTime : '请选择' }}
          </div>
        </div>

        <div class="sbar2">
          <div class="tit">汇款凭证</div>
          <van-uploader :after-read="afterRead" multiple max-count="5" v-model="imgList" :upload-text="imgNum" :before-read="beforeRead" />
        </div>

        <div class="explaincon">
          <div class="tit">汇款说明</div>
          <van-field v-model="Acontent" rows="3" autosize type="textarea" maxlength="100" show-word-limit placeholder="请输入申请内容" :border="false" />
        </div>
      </div>
    </div>

    <div class="bottom-btns">
      <button class="bottom-btn font16" @click="submitBtn">
        确定提交
      </button>
    </div>

    <!--选择年月日-->
    <div class="mask" v-if="isPickShow" @click="hidepop"></div>
    <van-datetime-picker
      v-if="isPickShow"
      v-model="currentDate"
      type="datetime"
      title="选择时间"
      :min-date="minDate"
      :max-date="maxDate"
      @change="timeChange"
      @confirm="timeConfim"
      @cancel="isPickShow = false"
    />
  </div>
</template>
<script>
import { getSwiftInfo, ReSubmit } from '@/api/advertisement'
// import { uploadSuccess } from '@/api/upload'
import Clipboard from 'clipboard'
import common from '@/utils/common'
import common_ad from '@/utils/common_ad'

export default {
  name: 'swiftUpload',
  data() {
    return {
      swiftData: {}, //汇款信息
      Acontent: '', //汇款说明

      minDate: new Date(2020, 0, 1),
      maxDate: new Date(2025, 10, 1),
      currentDate: new Date(),
      isPickShow: false,
      startTime: '',

      imgList: [], //上传图片列表
      Filelist: [],
      imgNum: '1/5',
      OrderId: '', //订单id
    }
  },
  created() {
    this.OrderId = this.$route.query.OrderId
  },
  mounted() {
    this.getSwiftInfo()
  },
  watch: {
    imgList() {
      switch (this.imgList.length) {
        case 0:
          this.imgNum = '1/5'
          break
        case 1:
          this.imgNum = '2/5'
          break
        case 2:
          this.imgNum = '3/5'
          break
        case 3:
          this.imgNum = '4/5'
          break
        case 4:
          this.imgNum = '5/5'
          break
        case 5:
          this.imgNum = ''
          break
      }
    },
  },
  methods: {
    //复制汇款信息
    copyLink() {
      const clipboard = new Clipboard('.copyword')
      clipboard.on('success', e => {
        common_ad.showToast({ title: '复制成功' })
        console.log('复制成功', e.text)
        e.clearSelection()
      })
      clipboard.on('error', e => {
        common_ad.showToast({ title: '复制失败，请重试' })
        console.log('复制失败', e)
      })
    },

    //时间选择
    timepick() {
      this.isPickShow = true
      if (!common.isNullOrEmpty(this.startTime)) {
        this.currentDate = new Date(this.startTime)
      }
    },
    hidepop() {
      this.isPickShow = false
    },
    formatDate(val) {
      let year = val.getFullYear()
      let month = val.getMonth() + 1
      let day = val.getDate()
      let hour = val.getHours()
      let minute = val.getMinutes()
      if (month >= 1 && month <= 9) {
        month = `0${month}`
      }
      if (day >= 1 && day <= 9) {
        day = `0${day}`
      }
      if (hour >= 0 && hour <= 9) {
        hour = `0${hour}`
      }
      if (minute >= 0 && minute <= 9) {
        minute = `0${minute}`
      }
      return `${year}-${month}-${day} ${hour}:${minute}`
    },
    timeConfim(val) {
      let time = this.formatDate(val)
      console.log(time)
      this.currentDate = time
      this.startTime = time
      this.isPickShow = false
    },
    timeChange(val) {
      let time = ''
      for (let i in val.getValues()) {
        if (val.getValues()[i].indexOf('日') != -1) {
          time += val.getValues()[i].replace(/[\u4e00-\u9fa5]/g, ' ')
        } else if (val.getValues()[i].indexOf('分') != -1) {
          time += val.getValues()[i].replace(/[\u4e00-\u9fa5]/g, '')
        } else if (val.getValues()[i].indexOf('时') != -1) {
          time += val.getValues()[i].replace(/[\u4e00-\u9fa5]/g, ':')
        } else {
          time += val.getValues()[i].replace(/[\u4e00-\u9fa5]/g, '-')
        }
      }
    },

    //上传图片
    async afterRead(file, detail) {
      if (this.isFileUploading) {
        return
      }
      this.isFileUploading = true
      // 此时可以自行将文件上传至服务器
      let res = await common_ad.uploadSuccess(file)

      this.imgList[detail.index].Url = res.fullPath
      this.imgList[detail.index].Name = res.fileName
      this.imgList[detail.index].Type = res.fileType
      this.isFileUploading = false
      let arr = []
      this.imgList.forEach(item => {
        arr.push(item.Url)
      })
      console.log(arr)
      this.Filelist = arr
    },

    //判断上传图片类型，非图片则不能上传提交
    beforeRead(file) {
      if (!(file.type == 'image/png' || file.type == 'image/jpeg' || file.type == 'image/jpg' || file.type == 'image/bmp' || file.type == 'image/gif')) {
        common_ad.showToast({ title: '上传图片的格式只能是 JPG或PNG 格式!' })
        return false
      }
      return true
    },

    //获取汇款信息
    async getSwiftInfo() {
      let param = {
        OrderId: this.OrderId,
      }
      let res = await getSwiftInfo(param)
      if (res.m == 1) {
        this.swiftData = res.d
        //手动拼接汇款信息
        let swiftData = this.swiftData
        swiftData.hkinfo = `开户银行:${swiftData.BankName};收款户名:${swiftData.AccountName};汇款账号:${swiftData.AccountNo};汇款金额:${swiftData.TotalAmount};
        实付金额:${swiftData.SfMoney};实付押金:${swiftData.SfCash};汇款备注:${swiftData.AccountType};汇款规则:${swiftData.AccountRule}`
      }
    },

    //提交汇款凭证
    async submitBtn() {
      if (common.isNullOrEmpty(this.Acontent) || this.imgList.length == 0 || common.isNullOrEmpty(this.startTime)) {
        common_ad.showToast({ title: '尚未完成信息填写，请填写完成后提交' })
      } else {
        let postData = {
          RemitDesc: this.Acontent, //申请内容
          Files: this.Filelist, //附件
          OrderId: this.OrderId, //订单id
          RemitTime: this.startTime, //汇款时间
        }
        let res = await ReSubmit(postData)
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
      }
    },
  },
}
</script>
<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.swiftUpload {
  padding-bottom: 60px;
  .inner {
    position: relative;
    padding: 20px 16px 0;
    z-index: 1;
    margin-top: -60px;
    .sitem {
      box-shadow: 0px 0px 10px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      background: #fff;
      margin-bottom: 28px;
      padding: 0 12px;
      .stit {
        display: flex;
        align-items: center;
        justify-content: space-between;
        padding: 17px 0 12px;
        border-bottom: 1px #f4f4f4 solid;
        font-size: 14px;
        .tit {
          color: $color_333;
          font-weight: $font-weight-medium;
        }
        .copyword {
          color: $theme-color;
        }
      }
      .scon {
        padding: 7px 0;
        .bar {
          display: flex;
          justify-content: space-between;
          color: $color_333;
          padding: 7px 0;
          font-size: 14px;
          &.bar1 {
            padding-left: 20px;
            color: $color_999;
            font-size: 12px;
          }
          &.bar2 {
            flex-direction: column;
            > span {
              background: #f7f7f7;
              border-radius: 8px;
              padding: 12px 10px;
              line-height: 20px;
              color: $color_333;
              margin-top: 10px;
            }
          }
          label {
            color: $color_999;
            min-width: 4em;
          }
          > span {
            padding-left: 60px;
          }
        }
      }
      .sbar1 {
        display: flex;
        justify-content: space-between;
        font-size: 14px;
        padding: 14px 0;
        border-bottom: 1px #f4f4f4 solid;
        label {
          color: $color_999;
        }
        .timepick {
          &:after {
            content: '';
            display: inline-block;
            width: 8px;
            height: 8px;
            border: 1px #666 solid;
            border-width: 1px 1px 0 0;
            transform: rotate(45deg);
          }
        }
      }
      .sbar2 {
        font-size: 14px;
        padding: 14px 0;
        border-bottom: 1px #f4f4f4 solid;
        .tit {
          color: $color_999;
          margin-bottom: 10px;
        }
      }
      .explaincon {
        padding: 18px 0;
        font-size: 14px;
        .tit {
          color: $color_999;
          margin-bottom: 6px;
        }
      }
    }
  }

  .bottom-btns {
    background: #fff;
    z-index: 2;
  }

  .van-picker {
    position: fixed;
    bottom: 0;
    left: 0;
    right: 0;
    width: 100%;
    z-index: 2;
  }
}
::v-deep .van-cell {
  padding: 0;
}
</style>
