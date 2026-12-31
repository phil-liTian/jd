<template>
  <div class="wrap">
    <van-search v-model="inputkey" @input="couponSearchHandler" show-action left-icon="" placeholder="请输入券码">
      <template #action>
        <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
      </template>
      <template #right-icon> <van-icon name="scan" @click="qrscanHandler" color="#4b9cff" /> </template>
    </van-search>
    <template v-if="pageObj.showResult">
      <van-cell-group title="搜索结果" inset>
        <van-row justify="center" style="padding: 12px 0 12px 12px">
          <van-col :span="3">
            <div :class="'tickt-icons ' + couponData.icontype"><i class="tickt-icon"></i></div>
          </van-col>
          <van-col :span="20">
            <van-cell :title="couponData.CardVoucherRuleName" :label="couponData.Subtitle" value=""></van-cell>
          </van-col>
        </van-row>
        <van-field label="券码：" v-model="inputkey"></van-field>
        <van-field label="简介：" v-model="couponData.Desc"></van-field>
        <van-cell-group title="核销信息">
          <van-field label="核销时间：" v-model="couponData.OperatorTime" input-align="right"></van-field>
          <van-field label="核销对象：" v-model="couponData.OperatorName" input-align="right"></van-field>
          <van-field label="用户昵称：" v-model="couponData.couponUserName" input-align="right"></van-field>
          <van-field label="手机号码：" v-model="couponData.Mobile" input-align="right"></van-field>
        </van-cell-group>
      </van-cell-group>
      <van-cell-group title="退圈原因" inset>
        <van-cell center label-width="280" :title="item.value" v-for="item in refundReason" :key="item.id">
          <template #right-icon>
            <van-checkbox style="width:32px" v-model="item.checked" shape="square" />
          </template>
        </van-cell>
        <van-field v-model="couponData.refundReason" rows="3" autosize label="其他" type="textarea"
          placeholder="请输入退券原因，便于核实" />
      </van-cell-group>
    </template>
  </div>
  <div class="fixb_btn" v-if="pageObj.showResult">
    <div class="button btn2" @click="handlebtmBtns">撤销核销</div>
  </div>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
import { showConfirmDialog } from 'vant'
const route = useRoute()
const use_Router = useRouter()
const inputkey = ref(route.query.vcode?.replace(/(.{4})(?!$)/g, '$1 ') || '')
const couponData = ref<any>({})
const pageObj = ref<any>({ showResult: false })
const refundReason = ref([
  { value: '由于服务人员失误，多核销了一张', id: '2', checked: false },
  { value: '核销错了，应该核销其他的券', id: '3', checked: false },
])
onMounted(() => {
  if (!isNullOrEmpty(inputkey)) {
    searchHandler()
  }
})
const couponSearchHandler = () => {
  const valueinput = inputkey.value.replace(/\s+/g, '')
  inputkey.value = valueinput.replace(/(.{4})(?!$)/g, '$1 ')
}
const searchHandler = async () => {
  if (isNullOrEmpty(inputkey.value)) {
    showToast.fail('请输入券码')
    return
  }

  const res: any = await CouponCancelCheckAPI({ VCode: inputkey.value.replace(/\s+/g, '') })
  if (res.m != 1) {
    showToast.fail(getErrorDesc(res))
    pageObj.value.showResult = false
  } else {
    const result = res.d
    //type=1代金券type=2折扣券展示核销金额
    couponData.value.icontype = `icon${result.Type}`
    couponData.value.OperatorName = result.Verification == 3 ? result.OperatorShopName : result.OperatorMallName
    couponData.value.couponUserName = result?.UserName || result?.NickName
    couponData.value = { ...result, ...couponData.value }
    pageObj.value.showResult = true
  }
}
const handlebtmBtns = async () => {
  const cancelType = refundReason.value.filter((item: any) => item.checked)?.map((item: any) => item.id)
  if (couponData.value.refundReason?.length) {
    cancelType.push(3)
  }
  if (cancelType?.length < 1) {
    showToast.fail('请选择或填写撤销原因')
    return
  }
  const res: any = await CouponCancelCancelVerifyAPI({ VCode: inputkey.value.replace(/\s+/g, ''), CancelTypeList: cancelType, CancelDesc: couponData.value.refundReason })
  if (res.m == 1) {
    showConfirmDialog({
      title: '撤销成功',
      message: '该券将于2小时内退回券包',
      confirmButtonText: '返回首页',
      cancelButtonText: '继续操作',
    })
      .then(() => {
        // on confirm
        openNewPage(`${config.m2Domain}`)
      })
      .catch(() => {
        inputkey.value = ''
        pageObj.value.showResult = false
        // on cancel
      })
  } else {
    showConfirmDialog({
      title: '撤销失败',
      message: getErrorDesc(res),
      showCancelButton: false,
    })
      .then(() => {
        // on confirm
      })
      .catch(() => {
        // on cancel
      })
  }
}

//扫描二维码
const qrscanHandler = () => {
  scanQRCode(1, 1, '', function (result: any) {
    inputkey.value = result?.replace(/(.{4})(?!$)/g, '$1 ')
  })
}
function getErrorDesc(res: any) {
  var tip
  switch (res.m) {
    case 1:
      tip = '成功'
      break
    case 6:
      tip = '券码输入有误'
      break
    case 7006:
      tip = '券状态异常无法核销'
      break
    case 7007:
      tip = '券尚未使用，无法进行撤销核销操作'
      break
    case 641:
      tip = '当前账号无此券撤销核销权限'
      break
    case 666:
      tip = '不能撤销核销，请联系商场管理员'
      break
    case 667:
      tip = '已超过撤销核销时间，请联系商场管理员'
      break
    case 668:
      tip = '该券已达到撤销核销次数上限，请联系管理员'
      break
    default:
      tip = res.e
  }
  return tip
}
</script>
<style lang="scss" scoped>
.wrap {
  padding-bottom: 64px;
}

.searchbtn {
  background: #4b9cff;
  color: #fff;
  size: 24px;
  padding: 0 12px;
}

.tickt-icons {
  margin-right: 10px;

  .tickt-icon {
    display: inline-block;
    width: 40px;
    height: 40px;
    background: url(https://i1.mallcoo.cn/sp_mall/7drfn3b0-f822-45e1-af26-358590ae5d34.png) 0 0 no-repeat;
    background-size: 40px auto;
  }
}

/*代1*/
.icon1 .tickt-icon {
  background-position: 0 -50px !important;
}

/*折2*/
.icon2 .tickt-icon {
  background-position: 0 -200px !important;
}

/*兑3*/
.icon3 .tickt-icon {
  background-position: 0 -100px !important;
}

/*惠4*/
.icon4 .tickt-icon {
  background-position: 0 -150px !important;
}

/*停5*/
.icon5 .tickt-icon {
  background-position: 0 -250px !important;
}

/*团6*/
.icon6 .tickt-icon {
  background-position: 0 0 !important;
}

/*入7*/
.icon7 .tickt-icon {
  background-position: 0 -300px !important;
}
</style>
