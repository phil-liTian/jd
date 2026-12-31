<template>
  <div class="orderDetail">
    <!-- <countDown class="paytips" v-if="orderdata.OrderState==4" :order="orderdata" :type="2" /> -->
    <div class="paytips" v-if="orderdata.OrderState == 4">{{ orderdata.Tips }}</div>

    <div class="inner">
      <!-- 订单信息 -->
      <div class="item">
        <div class="shopinfo">
          <img :src="orderdata.Photo" class="pic" />
          <div class="con">
            <div class="name">{{ orderdata.Title }}</div>
            <div class="price" v-if="orderdata.MinPrice">{{ orderdata.MinPrice }}</div>
          </div>
        </div>
        <div class="oitem">
          <div class="bar">
            <label>投放时间</label>
            <span>{{ orderdata.LaunchTime }}</span>
          </div>
          <div class="bar">
            <label>购买数量</label>
            <span>{{ orderdata.BuyAccount }}</span>
          </div>
          <div class="bar" v-if="!!orderdata && orderdata.Prices">
            <label>单价</label>
            <span class="ellipsis">{{ orderdata.Prices }}</span><i class="iconfont2 icon2-jiantou" v-if="orderdata.showPriceDialog" @click="PriceDialog(2)"></i>
          </div>
          <div class="bar" v-if="!!orderdata && (orderdata.FormOfPayment == 2 || orderdata.FormOfPayment == 3)">
            <label>收费规则</label>
            <span>{{ orderdata.FormOfPaymentStr }}</span>
          </div>
          <div v-if="!!orderdata && (orderdata.FormOfPayment == 1 || orderdata.FormOfPayment == 2)">
            <div class="bar" v-if="orderdata.PayAvailable">
              <label>应付金额</label>
              <span>{{ orderdata.PayAvailable }}元</span>
            </div>
            <div class="bar" v-if="orderdata.CashAvailable">
              <label>应付押金</label>
              <span>{{ orderdata.CashAvailable }}元</span>
            </div>
          </div>
          <div class="bar" v-if="orderdata.TotalAmount">
            <label>合计</label>
            <span>{{ orderdata.TotalAmount }}元</span>
          </div>
          <div v-if="!!orderdata && orderdata.FormOfPayment == 1">
            <div class="bar" v-if="orderdata.PayOver">
              <label>实付金额（调整定价）</label>
              <span class="fc_default">{{ orderdata.PayOver }}元</span>
            </div>
            <div class="bar" v-if="orderdata.CashOver">
              <label>实付押金（调整定价）</label>
              <span class="fc_default">{{ orderdata.CashOver }}元</span>
            </div>
          </div>
          <div class="bar bar1" v-if="orderdata.Content">
            <label>申请内容</label>
            <div class="shadowbg1">{{ orderdata.Content }}</div>
          </div>
          <div class="bar bar1" v-if="orderdata.Files && orderdata.Files.length > 0">
            <label>附件</label>
            <div class="shadowbg2" v-for="(item, index) in orderdata.Files" :key="index">
              <img class="img" :src="item.fileIcon" />
              <span class="con">{{ item.name }}</span>
            </div>
          </div>
        </div>
      </div>

      <!-- 订单明细 -->
      <div class="item">
        <div class="oitem">
          <div class="otit">订单明细</div>
          <div class="bar">
            <label>订单编号</label>
            <span>{{ orderdata.OrderNo }}<span class="iconfont2 icon2-fuzhi" :data-clipboard-text="orderdata.OrderNo" @click="copyLink"></span></span>
          </div>
          <div class="bar" v-if="orderdata.ResourceType">
            <label>资源类型</label>
            <span>{{ orderdata.ResourceType }}</span>
          </div>
          <div class="bar" v-if="orderdata.ResourceSort">
            <label>资源分类</label>
            <span>{{ orderdata.ResourceSort }}</span>
          </div>
          <div class="bar" v-if="orderdata.ResourceAddress">
            <label>资源位置</label>
            <span>{{ orderdata.ResourceAddress }}</span>
          </div>
          <div class="bar" v-if="orderdata.ApplyShop">
            <label>申请商户</label>
            <span>{{ orderdata.ApplyShop }}</span>
          </div>
          <div class="bar" v-if="orderdata.ApplyAccount">
            <label>申请账户</label>
            <span>{{ orderdata.ApplyAccount }}</span>
          </div>
          <div class="bar" v-if="orderdata.ApplyTime">
            <label>申请时间</label>
            <span>{{ orderdata.ApplyTime }}</span>
          </div>
        </div>
      </div>

      <!-- 审批状态 -->
      <div class="item">
        <div class="oitem">
          <div class="otit">审批状态</div>
          <div class="steplist">
            <div class="sbar" v-for="(item, index) in orderdata.ApproveState" :key="index">
              <div class="iconfont2 icon2-CombinedShapeCopy"></div>
              <div class="scon">
                <div class="stit">
                  <span class="state">{{ item.Astate }}</span>
                  <span class="time">{{ item.Atime }}</span>
                </div>
                <div class="slog">{{ item.Aname }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!--申请驳回-->
    <div class="bottom-btns" v-if="orderdata.OrderState == 2">
      <button class="bottom-btn bottom-btn--default font16" @click="handleDialog(1)">
        放弃申请
      </button>
      <button class="bottom-btn font16" @click="reSubmit()">
        重新提交
      </button>
    </div>

    <!--待汇款 或 汇款驳回-->
    <div class="bottom-btns" v-if="orderdata.OrderState == 4 || orderdata.OrderState == 6">
      <button class="bottom-btn bottom-btn--default font16" @click="handleDialog(2)">
        放弃汇款
      </button>
      <button class="bottom-btn font16" @click="linkswiftpg()">
        提交汇款凭证
      </button>
    </div>

    <!--待资料上传 或 资料审核驳回-->
    <div class="bottom-btns" v-if="orderdata.OrderState == 9 || orderdata.OrderState == 11" @click="linkdatapg()">
      <button class="bottom-btn font16">
        提交广告素材
      </button>
    </div>

    <!--放弃申请弹框 1-->
    <van-dialog v-model="dialogApplyShow" confirm-button-text="确定" show-cancel-button @confirm="confirmBtn('confirm', 1)">
      <div class="ad_dialog">
        <div class="d-txt">确认是否放弃申请</div>
      </div>
    </van-dialog>

    <!--放弃汇款弹框 2-->
    <van-dialog v-model="dialogSendShow" confirm-button-text="确定" show-cancel-button @confirm="confirmBtn('confirm', 2)">
      <div class="ad_dialog">
        <div class="d-txt">确认是否放弃汇款</div>
      </div>
    </van-dialog>

    <!--重新提交 4-->
    <van-dialog v-model="dialogSubmitShow" confirm-button-text="确定" show-cancel-button @confirm="confirmBtn('confirm', 4)">
      <div class="ad_dialog">
        <div class="d-txt">确认是否重新提交</div>
      </div>
    </van-dialog>

    <!--单价弹框-->
    <Dialog :isShow="showDialog" :dialogContent="dialogContent" @cancle="HandleDialogCancel" @confirm="HandleDialogConfirm">
      <div class="priceDialog">
        <div class="pitem" v-for="(item, key) in orderdata.PriceDetails" :key="key">
          <!--PricingUnit 1:元/天，2：元/小时 -->
          <div class="tit" v-if="orderdata.PricingUnit != 1">{{ key }}</div>
          <div class="pinner">
            <div class="infor" v-for="items in item" :key="">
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
import { getOrderDetail, CancelSubmit } from '@/api/advertisement'
import Dialog from '@/components/Advertisement/Dialog'
import Clipboard from 'clipboard'
import countDown from './countDown'
import common from '@/utils/common'
import common_ad from '@/utils/common_ad'

export default {
  name: 'orderDetail',
  data() {
    return {
      OrderId: '', //订单id
      orderdata: {}, //订单数据  订单状态OrderState 1:申请待审核 2:申请驳回 3:订单取消 4:待汇款 5:汇款待审核 6:汇款审核驳回 7:超时未支付 8:放弃汇款 9:待资料上传 10:资料待审核 11:资料审核驳回 12:已到期 13:已下架 14:展示中
      dialogApplyShow: false, //申请弹框
      dialogSendShow: false, //汇款弹框
      dialogSubmitShow: false, //重新提交
      showDialog: false,
      dialogContent: {},
    }
  },
  components: { countDown, Dialog },
  created() {
    this.OrderId = this.$route.query.OrderId
  },
  mounted() {
    this.getOrderDetail()
  },
  methods: {
    //复制
    copyLink() {
      const clipboard = new Clipboard('.icon2-fuzhi')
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

    //获取订单详情
    async getOrderDetail() {
      let param = {
        OrderId: this.OrderId,
      }
      let res = await getOrderDetail(param)

      if (res.m == 1) {
        this.orderdata = res.d
        if (!common.isNullOrEmpty(this.orderdata)) {
          if (this.orderdata.Files && this.orderdata.Files.length > 0) {
            this.orderdata.Files.forEach(item => {
              let json = {
                uploadUrl: item.fileurl,
                fileName: item.name,
              }
              let suffix = item.name.match(/\.(\S*)/)[1]
              item.fileIcon = this.getFileType(suffix, json).fileIcon
            })
          }

          this.orderdata.Prices = this.orderdata.Prices.join(',')

          //判断单价数据是否显示按钮及弹框
          if (!common.isNullOrEmpty(this.orderdata.PriceDetails)) {
            let PriceDetails = this.orderdata.PriceDetails
            let newarr = []
            for (let i in PriceDetails) {
              newarr.push(PriceDetails[i])
            }
            if (newarr.length > 1 || newarr[0].length > 1) {
              this.orderdata.showPriceDialog = true
            }
          }
        }
      }
    },

    //判断文件类型 type: 0,txt 1,pdf, 2,excel 3,视频格式 4,音频格式 5,图片格式 6,其他格式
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

    //放弃汇款|放弃申请
    async cancelEmit(ctype) {
      //CancelType 1:取消申请 2：取消汇款 3：取消提交资料 4:重新提交
      let param = {
        OrderId: this.OrderId,
        CancelType: ctype,
      }
      let res = await CancelSubmit(param)
      if (res.m == 1) {
        this.$router.go(-1) //返回订单列表页
      } 
    },

    //弹框
    handleDialog(idx) {
      if (idx == 1) {
        this.dialogApplyShow = true
      } else {
        this.dialogSendShow = true
      }
    },

    //谈款确认
    confirmBtn(action, ctype) {
      if (action === 'confirm') {
        if (ctype == 1) {
          this.cancelEmit(1) //放弃申请
        } else if (ctype == 2) {
          this.cancelEmit(2) //放弃汇款
        } else if (ctype == 4) {
          this.cancelEmit(4) //重新提交
        }
      } else {
        if (ctype == 1) {
          this.dialogApplyShow = false
        } else if (ctype == 2) {
          this.dialogSendShow = false
        } else if (ctype == 4) {
          this.dialogSubmitShow = false
        }
      }
    },

    //单价弹框
    HandleDialogCancel() {
      this.showDialog = false
    },
    HandleDialogConfirm() {
      this.showDialog = false
    },
    PriceDialog(type) {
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
      }
    },

    //重新提交
    reSubmit() {
      this.dialogSubmitShow = true
    },

    //跳转汇款上传页
    linkswiftpg() {
      this.$router.push({
        path: '/m/advertisement/order/swiftUpload',
        query: { OrderId: this.OrderId },
      })
    },

    //跳转资料上传页
    linkdatapg() {
      this.$router.push({
        path: '/m/advertisement/order/dataUpload',
        query: { OrderId: this.OrderId },
      })
    },
  },
}
</script>
<style lang="scss" scoped>
@import '~@/assets/advertisement/css/variables';
.orderDetail {
  padding-bottom: 60px;
  .paytips {
    background: rgba(230, 162, 60, 0.3);
    color: #e6a23c;
    font-weight: $font-weight-medium;
    padding: 8px 14px;
  }
  .inner {
    padding: 10px 16px 0;
    .item {
      box-shadow: 0px 0px 5px 0px rgba(204, 204, 204, 0.3);
      border-radius: 8px;
      padding: 0 10px;
      margin-bottom: 10px;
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
      .oitem {
        padding: 5px 0 10px;
        .otit {
          color: $color_333;
          font-size: 14px;
          font-weight: $font-weight-medium;
          padding: 12px 0 8px;
        }
        .bar {
          display: flex;
          align-items:center;
          justify-content: space-between;
          padding: 6px 0;
          font-size: 14px;
          label {
            color: $color_999;
            min-width: 4em;
          }
          > span {
            padding-left: 70px;
            word-break: break-all;
            flex:1;
            text-align:right;
          }
          .icon2-jiantou {
            padding: 3px 5px;
          }
          .icon2-fuzhi {
            color: $c1;
            margin-left: 3px;
          }
          &.bar1 {
            display:block;
            .shadowbg1 {
              background: #f7f7f7;
              border-radius: 8px;
              padding: 15px 10px;
              margin-top: 10px;
              font-size: 14px;
              color: $color_333;
              flex:1;
            }
            .shadowbg2 {
              background: #f7f7f7;
              border-radius: 8px;
              padding: 10px;
              margin-top: 10px;
              font-size: 14px;
              color: $color_999;
              font-weight: $font-weight-bold;
              line-height: 18px;
              .img {
                display: inline-block;
                width: auto;
                height: 18px;
                margin-right: 11px;
              }
            }
          }
        }
        .steplist {
          padding-top: 10px;
          .sbar {
            display: flex;
            margin-bottom: 10px;
            &:nth-child(1) {
              .icon2-CombinedShapeCopy:before {
                color: $c3;
              }
            }
            .icon2-CombinedShapeCopy {
              color: #c0c4cc;
              font-size: 20px;
              margin-right: 14px;
            }
            .scon {
              background: #f7e3c4;
              border-radius: 4px;
              padding: 9px 12px;
              color: $color_999;
              flex: 1;
              .stit {
                font-size: 14px;
                display: flex;
                justify-content: space-between;
                margin-bottom: 5px;
                .state {
                  font-weight: $font-weight-medium;
                  color: $color_333;
                }
              }
              .slog {
                margin-bottom: 5px;
              }
            }
            &.disabled {
              .icon2-CombinedShapeCopy {
                color: #c0c4cc;
              }
            }
          }
        }
      }
    }
  }

  .bottom-btns {
    padding: 13px 12px;
  }
  .bottom-btn--default {
    width: 140px;
    flex: none;
    margin-right: 13px;
  }
}

//确认提示弹框
.ad_dialog {
  text-align: center;
  .d-txt {
    padding: 50px 0 40px;
    font-size: 16px;
  }
}

::v-deep {
  .van-dialog__confirm {
    color: $theme-color;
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
