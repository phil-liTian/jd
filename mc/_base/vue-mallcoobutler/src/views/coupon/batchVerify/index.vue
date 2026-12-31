<template>
  <div class="wrap">
    <van-search v-if="!verifyResult.isVerified" v-model="inputkey" @input="couponSearchHandler" show-action left-icon="" placeholder="请输入券码">
      <template #action>
        <div class="searchbtn" @click="searchHandler"><van-icon name="search" /></div>
      </template>
      <template #right-icon> <van-icon name="scan" @click="qrscanHandler" color="#4b9cff" /> </template>
    </van-search>
    <van-cell-group inset v-if="verifyResult.isVerified">
      <van-row justify="center" style="padding: 24px" :gutter="[20, 20]">
        <van-col :span="6"> <van-image style="width: 80px; height: 80px" :src="verifyResult.img"></van-image> </van-col>
        <van-col :span="24" style="text-align: center"> {{ verifyResult.tip }} </van-col>
      </van-row>
    </van-cell-group>
    <!-- <template> -->
    <van-cell-group :title="verifyResult.isVerified ? '核销' : '搜索结果'" inset v-if="couponsInfos?.length">
      <van-row justify="center" style="padding: 12px 0 12px 12px">
        <van-col :span="3">
          <div :class="'tickt-icons ' + couponData.icontype"><i class="tickt-icon"></i></div>
        </van-col>
        <van-col :span="20">
          <van-cell :title="couponData.Name" :label="couponData.Subtitle" :value="`${verifyResult.isVerified ? `x${selectCount}` : ''}`"></van-cell>
        </van-col>
      </van-row>
      <van-field label="券码：" v-model="inputkey"></van-field>
      <van-field label="简介：" v-model="couponData.Desc"></van-field>
      <van-cell-group title="券详情">
        <van-field label="使用时段：" v-model="couponData.UsePartTime"></van-field>
        <van-field label="商家电话：" v-model="couponData.ConsumerHotline"></van-field>
        <van-field label="使用须知：" v-model="couponData.UseDesc"></van-field>
      </van-cell-group>
    </van-cell-group>
    <van-cell-group title="核销信息" inset v-if="!verifyResult.isVerified && (couponData.showShop || couponsInfos?.length)">
      <van-field label="核销对象" v-if="couponData.showShop" v-model="couponData.selectShopName" center placeholder="请选择使用券的商户名或编号" readonly @click="shopListSearchHandler">
        <template #button>
          <van-button size="small" type="primary" @click.stop="shopStoreHandler">记住上一次</van-button>
        </template>
      </van-field>
      <van-field label="核销数量" readonly :placeholder="`最多可核销${couponsInfos.length}张`" center v-if="couponsInfos.length">
        <template #button> <van-stepper v-model="selectCount" integer min="1" :max="couponsInfos.length"></van-stepper> </template>
      </van-field>
    </van-cell-group>
    <van-cell-group title="核销金额" v-if="couponData.showVerifyFund" inset>
      <van-field :readonly="verifyResult.isVerified" v-model="verifyFund" type="number" label="核销金额" placeholder="请输入当前券对应订单金额" input-align="right" />
    </van-cell-group>
    <!-- </template> -->
    <div class="fixb_btn" v-if="couponsInfos?.length">
      <template v-if="verifyResult.isVerified">
        <div class="button btn1" @click="handlebtmBtns('gostatistic')">核销统计</div>
        <div class="button btn2" @click="handlebtmBtns('gohome')">返回首页</div>
      </template>
      <div class="button btn2" @click="handlebtmBtns('verify')" v-if="!verifyResult.isVerified">{{ verifyBtnName }}</div>
    </div>
  </div>
  <van-dialog v-model:show="dialogObj.showselfPickup" show-cancel-button center @confirm="dialogHandler" confirm-button-text="前往自提核销">
    <template #title>
      <van-row center style="padding: 0 24px 24px">
        <van-col :span="4"><van-icon name="warning-o" /></van-col>
        <van-col :span="20">该核销码为自提码，需使用自提核销功能进行核销</van-col>
      </van-row>
    </template>
    <van-row>
      <van-image class="diaimg" src="https://i1.mallcoo.cn/sp_mall/6aletf8b-cb41-4f93-9379-8e4119a385ce.png" />
    </van-row>
  </van-dialog>
  <van-popup v-model:show="dialogObj.showShopList" position="bottom">
    <van-search @blur="handleShopSearch" @clear="handleShopSearch" v-model="shopKeyWord" input-align="center" placeholder="请输入搜索关键词" />
    <van-picker :columns-field-names="{ text: 'ShopName', value: 'ShopID' }" :columns="filterShopList" @confirm="pickerConfirm" @cancel="dialogObj.showShopList = false" />
  </van-popup>
</template>
<script lang="ts" setup>
import { showToast } from '@nutui/nutui'
const route = useRoute()
const use_Router = useRouter()
const inputkey = ref(route.query.sVcode?.replace(/(.{4})(?!$)/g, '$1 ') || '')
const verifyFund = ref('') //核销金额
const couponData = ref<any>({})
const couponsInfos = ref<any>([]) //需要和核销公用
const selectCount = ref('') //选中的核销券
const shopList = ref<any>()
const filterShopList = ref<any>()
const shopKeyWord = ref('')
const dialogObj = ref({
  showselfPickup: false, //自提码弹框
  showShopList: false, //展示商户列表
})
const verifyBtnName = ref('立即核销')
const verifyResult = ref<any>({ isVerified: false })
const couponSearchHandler = () => {
  const valueinput = inputkey.value.replace(/\s+/g, '')
  inputkey.value = valueinput.replace(/(.{4})(?!$)/g, '$1 ')
}
const searchHandler = async () => {
  if (isNullOrEmpty(inputkey.value)) {
    showToast.fail('请输入券码')
    return
  }
  if (inputkey.value.substring(0, 3) === '952') {
    //952为自提核销需要券码提示跳转到自提核销
  }
  const res: any = await batchCheckVCodeAPI({ VCode: inputkey.value.replace(/\s+/g, '') })
  if (res.m != 1) {
    showToast.fail(getErrorDesc(res.m, res.e))
  } else {
    const verifyData = res.d
    const verify = verifyData.Verfication //核销类型verify, 2：商场券 3：商家券
    shopList.value = verifyData.ShopInfo || []
    //权限上面的一些判断
    //如果要核销商场券，商户用户和连锁商户用户都不行
    if (verify == 2 && (useUserStore().utype == 3 || useUserStore().utype == 5)) {
      showToast.fail('对不起，您无权限核销该券！')
      return false
    }
    //对于可选店铺进行筛选
    if (verify == 3 && (useUserStore().utype == 3 || useUserStore().utype == 5)) {
      var tempShopList: any = []
      shopList.value.forEach((item: any) => {
        if (useUserStore().shopIDList?.includes(item.ShopID)) {
          tempShopList.push(item)
        }
      })
      if (tempShopList.length < 1) {
        //当前权限中不包含可以核销的商户
        showToast.fail('对不起，您无权限核销该券！')
        return
      }
      shopList.value = tempShopList //转换可以核销的商户列表
    }
    //将查询的券放置到第一张，使核销的时候，保证能核销输入的券码
    //需求：1191 商场核销门店券的时候，显示【立即带商户核销】按钮
    if (verify == 3 && useUserStore().utype == 2) {
      verifyBtnName.value = '立即带商户核销'
    }
    const nowcodeIndex = verifyData.CouponInfos.findIndex((item: any) => item.VCode === inputkey.value)
    if (nowcodeIndex > -1) {
      verifyData.CouponInfos.splice(nowcodeIndex, 1)
      verifyData.CouponInfos.splice(0, 0, verifyData.CouponInfos[nowcodeIndex])
    }
    couponsInfos.value = verifyData.CouponInfos.filter((item: any) => Number(item.UseState) === 3)
    //type=1代金券type=2折扣券展示核销金额
    //展示核销金额
    couponData.value.showVerifyFund = [1, 2].includes(verifyData.CouponInfos[0].Type)
    couponData.value.icontype = `icon${verifyData.CouponInfos[0].Type}`
    //加减控件初始化
    couponsInfos.value.length > 50 && (couponsInfos.value = couponsInfos.slice(0, 50))
    //控制核销对象显示
    //控制核销列表对象显示
    couponData.value.selectShopID = shopList.value.length > 0 ? shopList.value[0].ShopID : 0
    couponData.value.selectShopName = shopList.value.length > 0 ? shopList.value[0].ShopName : ''
    couponData.value.showShop = !(shopList.value.length < 1 || verify == 2 || useUserStore().utype == 3)
    couponData.value = { ...verifyData, ...couponData.value }
  }
}
//核销接口
const handlebtmBtns = async (type: string) => {
  if (type === 'verify') {
    const vcodeList: any = []
    //筛选出当前要使用的优惠券
    for (var i = 0; i < selectCount.value; i++) {
      vcodeList.push({ VCode: couponsInfos.value[i].VCode })
    }

    //这个逻辑考虑通过交互过滤掉，交互已经过滤
    if (vcodeList.length < 1) {
      showToast.fail('请至少选中一张券')
      return
    }
    //判断是否选择了商户
    if (couponData.value.showShop && couponsInfos.length && couponData.value.selectShopID == 0) {
      showToast.fail('请至少选择一个核销对象')
      return
    }
    //开始整理模型，调用批量核销的接口
    const postData = {
      UseInfoList: vcodeList,
      UseShopID: couponData.value.selectShopID,
      UseShopName: couponData.value.selectShopName,
      OrderAmount: verifyFund.value,
    }
    const res: any = await CouponBatchVerifyAPI(postData)
    if (res.m === 1) {
      //核销成功
      verifyResult.value = {
        isVerified: true,
        img: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlesuc-v3.png',
        tip: '核销成功',
      }
    } else {
      //核销失败
      verifyResult.value = {
        isVerified: true,
        img: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png',
        tip: '核销失败',
      }
    }
  } else if (type === 'gostatistic') {
    //确定跳转
    const url = `${config.local}/m/butler/coupon/statistics/verifyStatistics?sVcode=${inputkey.value}`
    openNewPage(url)
  } else if (type === 'gohome') {
  }
}
const dialogHandler = () => {
  //确定跳转
  const url = `${config.local}/m/butler/shopping/order/selfExpressOrderList?sVcode=${inputkey.value}`
  openNewPage(url)
}
//扫描二维码
const qrscanHandler = () => {
  scanQRCode(1, 1, '', function (result: any) {
    inputkey.value = result?.replace(/(.{4})(?!$)/g, '$1 ')
  })
}
//选中商户列表
const pickerConfirm = ({ selectedOptions }) => {
  dialogObj.value.showShopList = false
  couponData.value.selectShopID = selectedOptions[0]?.ShopID
  couponData.value.selectShopName = selectedOptions[0]?.ShopName
  setCookie('shop-id', selectedOptions[0]?.ShopID)
  setCookie('shop-name', selectedOptions[0]?.ShopName)
}
//输入值
const handleShopSearch = () => {
  filterShopList.value = shopList.value.filter((item: any) => item.ShopName.indexOf(shopKeyWord.value) > -1)
}
//匹配输入的商户名称
const shopListSearchHandler = () => {
  filterShopList.value = shopList.value.filter((item: any) => item.ShopName.indexOf(shopKeyWord.value) > -1)
  dialogObj.value.showShopList = true
}
//处理记住上一次
const shopStoreHandler = () => {
  const selectId = getCookie('shop-id')
  const selectName = getCookie('shop-name')
  const filterArr = shopList.value.filter((item: any) => item.ShopID === selectId)
  if (filterArr?.length) {
    couponData.value.selectShopID = selectId
    couponData.value.selectShopName = selectName
  } else {
    showToast.fail('上一次保存的商户，在本次的核销对象中并未找到，请重新选择')
  }
}
function getErrorDesc(errorCode: any, errorMsg: string) {
  var _errorTip = ''
  switch (
    errorCode // 只有在默认全部失败或者全是错误的情况下采用这种方法处理
  ) {
    case 1:
      _errorTip = '核销成功'
      break
    case 2:
      _errorTip = '券码输入有误'
      break
    case 3:
    case 618:
    case 7003:
    case 7005:
      _errorTip = '服务器错误(' + errorCode + ')'
      break
    case 615:
      _errorTip = '券尚未领取，无法核销'
      break
    case 616:
      _errorTip = '已被核销，无法再次核销'
      break
    case 617:
      _errorTip = '已过期，核销失败'
      break
    case 626:
      _errorTip = '目前不在券使用时段内，核销失败'
      break
    case 641:
      _errorTip = '无权限核销此券，核销失败'
      break
    case 642:
      _errorTip = '券已被删除'
      break
    case 678:
      _errorTip = '本次核销券不支持在猫管家中进行核销'
      break
    case 7002:
      _errorTip = '券码不匹配，核销失败请重试'
      break
    case 7004:
      _errorTip = '券状态异常，核销失败'
      break
    case 7500:
      _errorTip = '不能核销商场卡券'
      break
    case 7501:
      _errorTip = '不能核销其他商户卡券'
      break
    case 7502:
      _errorTip = '没有可以核销此券的商户'
      break
    case 7503:
      _errorTip = '券码输入有误'
      break
    case -199:
      _errorTip = '无权限访问'
      break
    case 320:
      _errorTip = '当前账号已在其他设备上退出，请重新登录'
      break
    default:
      _errorTip = errorMsg || '请求失败(' + errorCode + ')'
      break
  }
  return _errorTip
}
</script>
<style lang="scss" scoped>
.wrap {
  padding-top: 12px;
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
.diaimg {
  width: 210px;
  height: 160px;
  margin: 0 auto;
}
</style>
