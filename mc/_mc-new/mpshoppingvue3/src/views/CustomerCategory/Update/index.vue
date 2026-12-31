<template>
  <el-card  >
    <template #header>
      <span class="card-title">{{ actionDesc }}商品分类</span>
    </template>

    <el-form ref="formRef" :model="form" :rules="rules" label-width="140px" style="max-width: 800px">
      <el-form-item :label="isParent ? '分类名称：' : '二级分类名称：'" prop="name">
        <el-input v-model="form.name" :maxlength="nameMaxLength" show-word-limit placeholder="请输入名称" clearable style="width: 400px" />
        <span class="required-star">*</span>
      </el-form-item>

      <el-form-item label="排序：">
        <el-input-number v-model="form.rank" :min="0" :precision="0"   style="width: 400px" />
        <el-col :span="24">
          <el-text type="danger">*必须为正整数，数字越大，显示越靠前</el-text>
        </el-col>
      </el-form-item>

      <!-- 一级分类且开启抖音权限时显示销售渠道 -->
      <template v-if="isParent && hasTiktokPermission && !isPCL">
        <el-form-item label="销售：">
          <el-switch v-model="form.openDeliveryChannel" />
        </el-form-item>

        <el-form-item v-if="form.openDeliveryChannel" label="">
          <el-checkbox v-model="deliveryChannelChecked" :true-value="24" :false-value="0">抖音小程序</el-checkbox>
        </el-form-item>
      </template>

      <el-form-item label="描述：">
        <el-input v-model="form.description" placeholder="请输入描述" clearable style="width: 400px" />
      </el-form-item>

      <el-form-item :label="isParent ? '推荐位：' : '图片：'" :required="!isParent">
        <mcCropper :options="acImageOptions" @submit="cropimageSubmit" :key="acImageInitUrl" />
        <!-- <el-col :span="24">
          <el-text type="danger">注意！图片尺寸限制：{{ photoWidth }}*{{ photoHeight }}；图片格式支持：PNG、JPG、JPEG；最大支持1M</el-text>
        </el-col> -->
      </el-form-item>

      <!-- 二级分类支持跳转其他链接 -->
      <template v-if="!isParent">
        <el-form-item label="支持跳转其他链接：">
          <el-switch v-model="form.isSupportJumpOtherUrl" />
        </el-form-item>

        <el-form-item v-if="form.isSupportJumpOtherUrl" label="打开内容：">
          <System
            ref="editSysRef"
            :isPianYi="true"
            :sysOption="sysOption"
            :isSelect="false"
            :sysFuncId="form.sysfunctionResID || ''"
            :sysRes="sysRes"
            :mallID="mallId"
            @typeHandle="typeHandle"
          />
        </el-form-item>
      </template>

      <!-- 一级分类显示跳转链接配置 -->
      <template v-if="isParent">
        <el-form-item label="打开内容：">
          <System
            ref="editSysRef"
            :isPianYi="true"
            :sysOption="sysOption"
            :isSelect="false"
            :sysFuncId="form.sysfunctionResID || ''"
            :sysRes="sysRes"
            :mallID="mallId"
            @typeHandle="typeHandle"
          />
        </el-form-item>
      </template>

      <el-form-item v-if="form.linkedID === 0" label-width="140px">
        <el-button type="primary" @click="handleSave">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { mcCropper } from 'mc_cropper_v3'
import * as API from './api'
import type { CategoryForm } from './etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
import { getPhotoSize, getNameMaxLength } from './etypes'
import System from '@/components/System/index.vue'

defineOptions({
  name: 'CustomerCategoryUpdate',
})

const router = useRouter()
const route = useRoute()

const formRef = ref()

// 路由参数
const categoryId = computed(() => Number(route.query.id) || 0)
const cType = computed(() => Number(route.query.ctype) || 1)
const parentId = computed(() => Number(route.query.parentid) || 0)
const mallId = computed(() => store.getters.mallId)
const groupId = computed(() => store.getters.groupId)
const shopId = ref(store.getters.shopId || 0)
const isPCL = computed(() => route.query.ispcl === '1' || store.getters.mallConfig?.IsPCL === 1)
const isParent = computed(() => cType.value === 1)
const actionDesc = computed(() => (categoryId.value > 0 ? '修改' : '新增'))
const nameMaxLength = computed(() => getNameMaxLength(cType.value))
const photoSize = computed(() => getPhotoSize(cType.value))
const photoWidth = computed(() => photoSize.value.width)
const photoHeight = computed(() => photoSize.value.height)

// 权限
const hasTiktokPermission = computed(() => checkPermission('TiktokProduct'))

// 图片裁剪组件配置
const acImageInitUrl = ref('')
const acImageOptions = computed(() => ({
  uploadType: 'topBottom',
  content: `建议尺寸：${photoWidth.value}*${photoHeight.value}px,1MB以内，jpg/png格式。最多可上传1张`,
  maxSize: 1,
  autoCrop: true,
  autoCropWidth: photoWidth.value,
  autoCropHeight: photoHeight.value,
  fixedNumber: [photoWidth.value, photoHeight.value],
  initImgUrl: acImageInitUrl.value,
}))

// 系统功能跳转
const editSysRef = ref<InstanceType<typeof System> | null>(null)
const sysOption = reactive([
  { value: 0, text: '无', show: true },
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
])
const sysRes = ref(null)
const deliveryChannelChecked = ref(0)

const form = reactive<CategoryForm>({
  id: 0,
  mallId: mallId.value,
  groupId: groupId.value,
  shopId: shopId.value,
  name: '',
  description: '',
  picture: '',
  rank: 0,
  status: 1,
  cType: cType.value,
  isParent: isParent.value,
  parentId: parentId.value,
  productSource: isPCL.value ? 4 : 1,
  openDeliveryChannel: false,
  deliveryChannels: [],
  isSupportJumpOtherUrl: false,
  linkedID: 0,
  sysfunctionResID: '',
})

const rules = {
  name: [
    { required: true, message: '请输入名称', trigger: 'blur' },
    { min: 1, max: nameMaxLength.value, message: `名称长度不能超过${nameMaxLength.value}个字符`, trigger: 'blur' },
  ],
}
watch(()=>form.openDeliveryChannel,(val)=>{
  if(val){
    deliveryChannelChecked.value = 24
  }else{
    deliveryChannelChecked.value = 0
  }
})
// 获取分类详情
const getCategoryDetail = async () => {
  if (!categoryId.value) return

  try {
    let res: any
    if (groupId.value > 0) {
      res = await API.CustomerCategoryGetGroupAPI(categoryId.value, groupId.value)
    } else if (isPCL.value) {
      res = await API.CustomerCategoryGetPCLAPI(categoryId.value)
    } else {
      res = await API.CustomerCategoryGetAPI(categoryId.value, mallId.value)
    }

    if (res.Code === 1 && res.Data) {
      const data = res.Data
      Object.assign(form, {
        id: data.ID || data.id,
        mallId: data.MallID || data.mallId,
        shopId:data.ShopID || null ,
        groupId: data.GroupID || data.groupId,
        name: data.Name || data.name,
        description: data.Description || data.description,
        picture: formatImgUrl(data.Picture || data.picture,524,360),
        rank: data.Rank || data.rank || 0,
        status: data.Status ?? data.status ?? 1,
        cType: cType.value,
        isParent: isParent.value,
        parentId: data.ParentID || data.parentId || parentId.value,
        openDeliveryChannel: data.OpenDeliveryChannel ?? data.openDeliveryChannel ?? false,
        deliveryChannels: data.DeliveryChannels || data.deliveryChannels || [],
        isSupportJumpOtherUrl: data.IsSupportJumpOtherUrl ?? data.isSupportJumpOtherUrl ?? false,
        linkedID: data.LinkedID ?? data.linkedID ?? 0,
      })

      // 设置抖音渠道选中状态
      if (form.deliveryChannels && form.deliveryChannels.includes(24)) {
        deliveryChannelChecked.value = 24
      }

      // 设置跳转链接
      if (data.SysfunctionResID > 0) {
        form.sysfunctionResID = data.SysfunctionResID
        // 获取系统功能数据
        getSysData(data.SysfunctionResID)
      }
      
      // 设置图片裁剪组件初始图片
      acImageInitUrl.value = form.picture || ''
    } else {
      ElMessage.error(res.Message || '获取分类详情失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类详情失败')
  }
}

// 图片裁剪组件确定
const cropimageSubmit = (e: any) => {
  acImageInitUrl.value = e.fullPath
  form.picture = 'sp_mall/' + e.filePath
}

// System 组件相关方法
const typeHandle = (CmsType: number) => {
  console.log('typeHandle', CmsType)
}

// 获取系统功能数据
const getSysData = async (sysFuncId: number | string) => {
  try {
    const res: any = await getSysfunctionResListApi({ resIDList: [sysFuncId] })
    if (res.m === 1 && res.d) {
      sysRes.value = res.d[0] || null
    }
  } catch (e) {
    console.error('获取系统功能数据失败', e)
  }
}

// 编辑系统功能验证
const editSysValidate = async (sysRef: any) => {
  return new Promise((resolve) => {
    sysRef?.getRefForm().validate((valid: boolean) => {
      if (valid) {
        const data = sysRef.getData()
        resolve(data)
      } else {
        resolve('')
      }
    })
  })
}

// 处理系统功能保存
const handleEditSys = async (sysRef: any) => {
  const data: any = await editSysValidate(sysRef)
  if (data) {
    try {
      const res: any = await updateSysfunctionResApi({
        updateList: [
          {
            MallID: mallId.value,
            ...data,
          },
        ],
      })
      if (res.m === 1 && res.d) {
        const [sysFuncId] = res.d || []
        return sysFuncId
      }
    } catch (e) {
      console.error('保存系统功能失败', e)
    }
  }
  return ''
}

// 保存
const handleSave = async () => {
  try {
    await formRef.value.validate()

    // 二级分类图片必传验证
    if (!isParent.value && !form.picture) {
      ElMessage.error('请上传二级分类图片')
      return
    }

    // 处理系统功能
    if (editSysRef.value) {
      const sysFuncId = await handleEditSys(editSysRef.value)
      form.sysfunctionResID = sysFuncId || ''
    }

    // 处理配送渠道
    if (form.openDeliveryChannel && deliveryChannelChecked.value === 24) {
      form.deliveryChannels = [24]
    } else {
      form.deliveryChannels = []
    }

    let res: any
    if (groupId.value > 0) {
      res = await API.CustomerCategoryAddUpdateGroupAPI(form)
    } else if (isPCL.value) {
      res = await API.CustomerCategoryAddUpdatePCLAPI(form)
    } else {
      res = await API.CustomerCategoryAddUpdateAPI(form)
    }

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.back()
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

onMounted(() => {
  if (categoryId.value) {
    getCategoryDetail()
  } else {
    // 新增时设置默认父级ID
    form.parentId = parentId.value
    // 新增时初始化图片裁剪组件初始URL
    acImageInitUrl.value = ''
    // 新增时，默认打开内容选择"无"（CmsType=0）
    sysRes.value = { CmsType: 0 }
  }
})
</script>

<style scoped lang="scss">
.cardStyle {
  min-height: calc(100vh - 120px);
}

.card-title {
  font-size: 16px;
  font-weight: 500;
}

.required-star {
  color: #f56c6c;
  margin-left: 4px;
}

.sysfunction-container {
  width: 400px;
}


</style>