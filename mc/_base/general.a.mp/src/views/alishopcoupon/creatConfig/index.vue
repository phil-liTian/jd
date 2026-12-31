<!-- eslint-disable -->
<template>
  <!-- <div class="app-container"> -->
  <el-card style="margin: 0 12px;">
    <!-- 选择商户弹窗 -->
    <SelectMerchant ref="selectMerchantRef" @confirm="handleMerchantConfirm" />
    <h3>创建支付宝商家券</h3>
    <el-divider />
    <el-form ref="formRef" size="large" :model="form" :rules="rules" label-width="150px" :disabled="pagetype === 'see'">
      <!-- 券类型选择 -->
      <el-form-item label="券类型" prop="type">
        <el-radio-group v-model="form.type" :disabled="!canEdit">
          <el-radio :value="1">满减券</el-radio>
          <el-radio :value="2">折扣券</el-radio>
          <el-radio :value="3">兑换券</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 活动名称 -->
      <el-form-item label="活动名称" prop="activityName">
        <el-input v-model="form.activityName" placeholder="请输入活动名称" style="width: 400px" maxlength="15" show-word-limit
          clearable />
      </el-form-item>

      <!-- 商户品牌名称 -->
      <el-form-item label="商户品牌名称" prop="shopName">
        <el-input v-model="form.shopName" placeholder="请输入商户品牌名称" style="width: 400px" clearable />
      </el-form-item>

      <!-- 商户logo -->
      <el-form-item label="商户logo" prop="shopLogo" required>
        <aliUpload :setting="{
          fileList: shopLogoList,
          size: 0.2,
          accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif,.bmp',
          fileType: 1,
          listType: 'picture-card',
          tip: '上传图片尺寸600*600，支持格式：png、jpg、jpeg、bmp，大小不超过200k。',
          autoUpload: true,
          limit: 1,
          isSquare: false,
          width: 600,
          height: 600,
          phtype: 1,
        }" @change="handleUploadImg($event, 'shopLogo')"></aliUpload>
        <!-- <el-upload v-model:file-list="shopLogoList" :limit="1" accept=".jpg,.jpeg,.png" :before-upload="beforeUpload"
          :on-success="handleShopLogoSuccess">
          <el-button type="primary">点击上传</el-button>
          <template #tip>
            <div class="el-upload__tip">
              只能上传jpg/png文件，且不超过2MB
            </div>
          </template>
</el-upload> -->
      </el-form-item>

      <!-- 用户领券有效期 -->
      <el-form-item label="用户领券有效期" required style="width: 550px;">
        <el-date-picker v-model="dateRange" type="datetimerange" range-separator="至" start-placeholder="开始日期"
          end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime"
          :disabledDate="disabledDateRange" @change="handleDateRangeChange" />
      </el-form-item>

      <!-- 券详情说明 -->
      <el-form-item label="券详情说明" prop="desc">
        <el-input v-model="form.desc" type="textarea" :rows="4" placeholder="请输入券详情说明" style="width: 400px" />
      </el-form-item>

      <!-- 封面图片 -->
      <el-form-item label="封面图片" prop="coverPhoto">
        <aliUpload :setting="{
          fileList: coverPhotoList,
          size: 0.2,
          accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif,.bmp',
          fileType: 1,
          listType: 'picture-card',
          tip: '上传图片尺寸670*335，支持格式：png、jpg、jpeg、bmp，大小不超过200k。',
          autoUpload: true,
          limit: 1,
          isSquare: false,
          width: 670,
          height: 335,
          phtype: 2,
        }" @change="handleUploadImg($event, 'coverPhoto')"></aliUpload>
      </el-form-item>

      <!-- 券详情图列表 -->
      <el-form-item label="券详情图列表" prop="photoList">
        <aliUpload :setting="{
          fileList: photoList,
          size: 0.2,
          accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif.bmp',
          fileType: 1,
          listType: 'picture-card',
          tip: '上传图片尺寸600*600，支持格式：png、jpg、jpeg、bmp，大小不超过200k，最多可上传3张。',
          autoUpload: true,
          limit: 3,
          isSquare: false,
          width: 600,
          height: 600,
          phtype: 3,
        }" @change="handleUploadImg($event, 'photoList')"></aliUpload>
      </el-form-item>

      <!-- 兑换券商品名称 -->
      <el-form-item label="兑换券商品名称" prop="productName" v-if="form.type === 3" required>
        <el-input v-model="form.productName" placeholder="请输入兑换券商品名称" style="width: 400px" maxlength="32"
          show-word-limit clearable />
      </el-form-item>

      <!-- 券使用有效期类型 -->
      <el-form-item label="券使用有效期" prop="useTimeType" required>
        <el-radio-group v-model="form.useTimeType" :disabled="!canEdit">
          <el-radio :value="1">固定时间</el-radio>
          <el-radio :value="2">相对时间</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- 券使用有效期时间 -->
      <el-form-item v-if="form.useTimeType === 1" label="" required style="width: 550px;">
        <el-date-picker v-model="validTimeRange" type="datetimerange" range-separator="至" start-placeholder="开始日期"
          end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" :default-time="defaultTime" style="width: 400px" />
        <el-col><el-text type="info">仅限用户在以上有效期内可使用</el-text></el-col>
      </el-form-item>
      <template v-if="form.useTimeType === 2">
        <!-- 相对时间有效期 -->
        <el-form-item label="" prop="validDaysAfterReceive">
          <el-row>
            券生效后
            <el-input-number controls-position="right" v-model="form.validDaysAfterReceive" :min="1" :max="365"
              style="width: 200px;margin: 0 12px;" />
            天内可以使用
          </el-row>
        </el-form-item>

        <!-- 券生效时间 -->
        <el-form-item label="券领取后生效时间" prop="waitDaysAfterReceive">
          <el-radio-group v-model="form.waitDaysAfterReceiveType" @change="radiohandler">
            <el-radio :value="0">立即生效</el-radio>
            <el-radio :value="form.waitDaysAfterReceive">
              <el-input-number controls-position="right" v-model="form.waitDaysAfterReceive" :min="1" :max="30"
                :precision="0" style="width: 200px" />天后生效
            </el-radio>
          </el-radio-group>
          <!-- <span class="ml-2">天后生效（0表示立即生效）</span> -->
        </el-form-item>
      </template>
      <!-- 券面额/折扣率 -->
      <el-form-item v-if="form.type !== 2" label="券面值" prop="amount">
        <el-row>
          <el-col :span="12">
            <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.amount" :min="0.1" :max="3000"
              :precision="2" />元，
            <el-col><el-text type="info">每张代金券抵扣的金额</el-text></el-col>
          </el-col>
          <el-col :span="12">
            <el-col style="display: flex;align-items: center;white-space: nowrap;">
              满 <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.floorAmount" :min="form.type === 3 ? 0 : 0.1"
                :max="50000" :precision="2" />元可用
            </el-col>
            <el-col><el-text type="info">请输入券使用门槛</el-text></el-col>
          </el-col>
        </el-row>
      </el-form-item>
      <el-form-item v-if="form.type === 2" label="券折扣率" prop="amount">
        <el-row :gutter="10">
          <el-col :span="8" style="white-space: nowrap;">
            <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.amount" :min="0.1" :max="9.9"
              :precision="1" style="width: 200px" />折
            <el-col><el-text type="info">每张代金券的折扣率，6.5折输入6.5</el-text></el-col>
          </el-col>
          <el-col :span="8" style="white-space: nowrap;">
            <el-col style="display: flex;align-items: center;white-space: nowrap;">
              满 <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.floorAmount" :min="0.1"
                :max="50000" :precision="2" />元可用,
            </el-col>
            <el-col><el-text type="info">请输入券使用门槛</el-text></el-col>
          </el-col>
          <el-col :span="8" style="white-space: nowrap;">
            最高可优惠
            <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.ceilingAmount" :min="0.1"
              :precision="2" :max="50000" style="width: 200px" />元
            <el-col><el-text type="info">请输入单张券最高可优惠金额</el-text></el-col>
          </el-col>
        </el-row>
      </el-form-item>

      <!-- 核销方类型 -->
      <el-form-item label="券适用门店" prop="verification">
        <el-col >
          <el-button type="primary" link @click="handleSelectMerchant">选择适用门店</el-button>
          <el-button type="default" link  >
            已选择{{ form.shopList.length }}家商户
          </el-button>
        </el-col>
      </el-form-item>
      <!-- 券库存 -->
      <el-form-item label="券投放库存量" prop="quantity">
        <el-input-number :disabled="!canEdit" controls-position="right" v-model="form.quantity" :min="1" :precision="0"
          style="width: 200px" />
        张
      </el-form-item>

      <!-- 每人领取限制 -->
      <el-form-item label="券单人领取限制" prop="qtyLimitPerUser">
        <el-input-number :disabled="!canEdit && form.qtyLimitPerUser == 0" controls-position="right"
          v-model="form.qtyLimitPerUser" :precision="0" :min="canEdit ? 0 : form.qtyLimitPerUser"
          style="width: 200px" />
        张
        <el-col><el-text type="info">不填写或填入0，表示没有领取限制
          </el-text></el-col>
      </el-form-item>
      <el-form-item label="展码方式" prop="displayType">
        <el-radio-group v-model="form.displayType" :disabled="!canEdit">
          <el-radio :value="1">支付宝卡包</el-radio>
          <el-radio :value="2">支付宝小程序</el-radio>
        </el-radio-group>
        <el-col style="margin-left: 120px;"> <el-text size="small" type="info">用户需要跳转至支付小程序注册登录后方可展码，可用于会员拉新，但链路较长</el-text>
        </el-col>
      </el-form-item>

      <!-- 客服电话 -->
      <el-form-item label="客服电话" prop="serviceMobile">
        <el-input v-model="form.serviceMobile" placeholder="请输入客服电话,不填默认显示项目客服电话" style="width: 400px" clearable />
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="handleSubmit('submit')" :loading="loading">保存并上线</el-button>
        <el-button v-if="form?.state != 20" @click="handleSubmit('draft')">暂存</el-button>
      </el-form-item>
    </el-form>
  </el-card>
  <aliSelectShop ref="selectShopRef" :disabled="false" @selectShop="selectShopCallback" />

  <!-- </div> -->
</template>

<script setup lang="ts">
import aliUpload from '../components/aliUpload/index.vue'
import store from '@/store'
import aliSelectShop from '../components/aliShopSelect/index.vue'
const selectShopRef = ref<InstanceType<typeof SelectShop> | null>(null)
const route = useRoute()

const router = useRouter()
const formRef = ref<FormInstance>()
const selectMerchantRef = ref()
const loading = ref(false)
const canEdit = ref(true)
// 日期范围
const dateRange = ref<[string, string]>(['', ''])
const validTimeRange = ref<[string, string]>(['', ''])
const pagetype = ref<any>(route.query.type || 'see')
// 禁用日期范围
const disabledDateRange = (time: Date) => {
  if (dateRange.value[0]) {
    const startDate = new Date(dateRange.value[0])
    const maxEndDate = new Date(startDate)
    maxEndDate.setDate(maxEndDate.getDate() + 180)
    if (time > maxEndDate) {
      return true
    }
  }
  return false
}

// 图片列表
const shopLogoList = ref<UploadUserFile[]>([])
const coverPhotoList = ref<UploadUserFile[]>([])
const photoList = ref<UploadUserFile[]>([])
const defaultTime = ref<[Date, Date]>([
  new Date(2000, 1, 1, 0, 0, 0),
  new Date(2000, 2, 1, 23, 59, 59),
])
// 表单数据
const form = ref<ActivityCreateRequest>({
  mallId: Number(router.currentRoute.value.query.mallID) || 0,
  activityName: '',
  shopName: '',
  type: 1,
  amount: '',
  desc: '',
  startTime: '',
  endTime: '',
  quantity: 1,
  state: 1,
  verification: 2,
  useTimeType: 1,
  shopList: [],
  waitDaysAfterReceive: 0,
  waitDaysAfterReceiveType: 0,
  floorAmount: '',
  ceilingAmount: '',
  productName: '',
  ruleNo: route.query.ruleNo || '',
  displayType: 1,
})

// 商户选择
const handleSelectMerchant = () => {
  if (selectShopRef.value) {
    // const tablist = form.value.shopList?.map((item: any) => {
    //   // 先过滤出来每个项目的商户集合
    //   const mallShopList = form.value.shopList?.filter((jtem: any) => {
    //     return jtem.mallId === item.mallId
    //   })?.map((jtem: any) => {
    //     return jtem.shopId
    //   })
    //   return mallShopList 
    // })
    // const tablist = []
    selectShopRef.value?.handleOpen([{ id: store.getters.mallInfo.id, name: store.getters.mallInfo.name, checkList: form.value.shopList.map((items: any) => { return items.shopId }) }])

  }
}



// 表单验证规则
const rules = reactive({
  activityName: [
    { required: true, message: '请输入活动名称', trigger: 'blur' }
  ],
  shopName: [
    { required: true, message: '请输入商户品牌名称', trigger: 'blur' }
  ],
  type: [
    { required: true, message: '请选择券类型', trigger: 'change' }
  ],
  desc: [
    { required: true, message: '请输入券详情说明', trigger: 'blur' }
  ],
  amount: [
    { required: true, message: '请输入券面额/折扣率', trigger: 'blur' }
  ],
  quantity: [
    { required: true, message: '请输入券库存', trigger: 'blur' }
  ],
  verification: [
    { required: true, message: '请选择核销方类型', trigger: 'change' }
  ],
  productName: [{ required: form.value.type === 3, message: '请输入兑换券商品名称', trigger: 'blur' }
  ]
})
// 日期范围变化处理
const handleDateRangeChange = () => {
  if (dateRange.value[0] && dateRange.value[1]) {
    const startDate = new Date(dateRange.value[0])
    const endDate = new Date(dateRange.value[1])
    const diffDays = Math.ceil((endDate.getTime() - startDate.getTime()) / (1000 * 60 * 60 * 24))
    if (diffDays > 180) {
      ElMessage.error('用户领券有效期间隔不能超过180天')
      dateRange.value = ['', '']
    }
  }
}

// 提交表单
const handleSubmit = async (type: string) => {
  if (!formRef.value) return

  // try {
  await formRef.value.validate()
  if (isNullOrEmpty(dateRange) || !dateRange?.value[0] || !dateRange?.value[1]) {
    ElMessage.error('请选择用户领券有效期')
    return
  }

  loading.value = true
  form.value.startTime = dateRange.value[0]
  form.value.endTime = dateRange.value[1]
  if (form.value.useTimeType === 1) {
    if (isNullOrEmpty(validTimeRange) || !validTimeRange.value[0] || !validTimeRange.value[1]) {
      ElMessage.error('请选择券使用有效期时间')
      return
    }
    form.value.validBeginTime = validTimeRange.value[0]
    form.value.validEndTime = validTimeRange.value[1]
  }
  form.value.waitDaysAfterReceive = form.value.waitDaysAfterReceiveType 
  form.value.state = type === 'submit' ? 21 : 1 // 上线中
  let res: any = null
  if (isNullOrEmpty(form.value.ruleNo)) {
    res = await alishopCouponCreateActivity(form.value)
  } else {
    res = await alishopCouponModifyActivity(form.value)
  }
  if (res?.bizCode === 1) {
    ElMessage.success('操作成功')
    router.go(-1)
    // router.push({
    //   name: 'alishopcoupon-couponList',
    //   query: { mallID: form.value.mallId }
    // })
  } else {
    ElMessage.error(res?.msg || '操作失败，请重试')
  }
  loading.value = false

  // } catch (error) {
  //   // ElMessage.error('创建失败')
  // } finally {
  // }
}

const selectShopCallback = (data: any[]) => {
  form.value.shopList = data?.map((item: any) => {
    return { shopId: item.shopId, thirdShopId: item.thirdShopId }
  })
}
onMounted(() => {
  if (!form.value.mallId) {
    ElMessage.warning('缺少项目ID参数')
    return
  }
  if (!isNullOrEmpty(form.value.ruleNo)) {
    getConfigById()
  }
})
const handleUploadImg = (e: any, type: string) => {
  console.log(e, 'handleUploadImg')
  if (type != 'photoList') {
    form.value[type] = e[0]
  } else {
    form.value[type] = e
  }

}
const getConfigById = async () => {
  const res: any = await alishopCouponGetActivity({
    mallId: route.query.mallID,
    ruleNo: form.value.ruleNo
  })
  if (res?.bizCode === 1 && res?.data) {
    res.data.shopList = res.data.shopList.map((items: any) => {
      return { ...items, mallId: route.query.mallID }
    })
    canEdit.value = res.data.state != 20
    form.value.waitDaysAfterReceiveType = res.data.waitDaysAfterReceive
    form.value = { ...form.value, ...res.data }
    dateRange.value = [res.data.startTime, res.data.endTime]
    validTimeRange.value = [res.data.validBeginTime, res.data.validEndTime]
    shopLogoList.value = [res.data.shopLogo]
    coverPhotoList.value = isNullOrEmpty(res.data.coverPhoto) ? [] : [res.data.coverPhoto]
    photoList.value = isNullOrEmpty(res.data.photoList) ? [] : res.data.photoList
  }
}
const radiohandler = (e) => {
  if (form.value.waitDaysAfterReceiveType === 0) {
    form.value.waitDaysAfterReceive = ''
  }
}
</script>

<style lang="scss" scoped></style>