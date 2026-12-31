<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ title }}</div>
      <div class="mg-con-box">
        <el-form :model="formData" ref="ruleFormRef" label-width="156px" :inline="false" class="order-form" v-if="!isLoading">
          <el-form-item label="选择商户：" prop="shopId" style="width: 900px;">
            <el-select v-model="formData.shopId" filterable clearable placeholder="请选择"  @change="shopChange">
              <el-option v-for="item in shopData" :key="item.shopID" :label="item.ShopName" :value="item.ShopID"> </el-option>
            </el-select>
          </el-form-item>
          <template v-if="formData.shopId">
            <el-form-item label="铺位号：">
              {{ formData.shopDoorNo }}
            </el-form-item>
            <el-form-item label="商户Logo：">
              <img :src="formatImgUrl(formData.shopLogo)" v-if="formData.shopLogo" style="height: 60px" />
            </el-form-item>
          </template>
          <el-form-item label="展示标题：" prop="title" :rules="[{ required: true, message: '请输入标题', trigger: 'blur' }]" style="width: 900px;">
            <el-input v-model="formData.title" clearable placeholder="请输入展示标题" />
          </el-form-item>
          <el-form-item label="展示时间：" prop="datetimerange" style="width: 900px;">
            <el-date-picker
              v-model="formData.datetimerange"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              style="width: 60%"
              value-format="YYYY-MM-DD HH:mm:ss"
            >
            </el-date-picker>
          </el-form-item>
          <el-form-item prop="photo" label="展示图片" :rules="[{ required: true, message: '请输入展示图片', trigger: 'blur' }]">
            <el-upload
              class="avatar-uploader"
              action="#"
                :show-file-list="false"
                :http-request="
                  (obj :any)=> {
                    return handleiconSuccess(obj);
                  }
                "
            >
              <img v-if="formData.photo" :src="formatImgUrl(formData.photo)" class="avatar" />
              <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
            </el-upload>
          </el-form-item>
          <el-form-item label="自定义链接地址：" prop="outerLinkUrl">
            <el-input v-model="formData.outerLinkUrl" clearable placeholder="请输入自定义链接地址" style="width: 900px;" />
          </el-form-item>
          <el-form-item label="">
            <el-button type="primary" @click="submitForm(ruleFormRef)" :loading="loadingSubmit">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import customUpload from '@/components/customUpload/index.vue'
import config from '@/utils/config'
import { getLongPicture, updateLongPicture, getShopAllList } from '@/api/longPicture'
import { uploadSuccess } from '@/utils/img'
import store from '@/stores'

let mallId: number = store.getters.mallId
const formatImgUrl=(value:String)=> {
  let $DynamicImagePath = config.pic

  var _imgUrl = ''
  var arr = value.toString().split('/')
  var folders = arr[arr.length - 1].split('.')
  var _folder = folders[folders.length - 1]
  folders.pop()
  arr[arr.length - 1] = folders.join('')

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}.${_folder}`
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}
const ruleFormRef = ref()
const moduleDataRef = ref()
const router = useRouter()
const route = useRoute()
const title = ref(route.meta.title) //edit add
const loadingSubmit = ref(false)
const moduleVisible = ref(false)
const isLoading = ref(true)
const moduleIndex = ref(0)
const isEdit = ref(false)
const editList = ref([])

// const moduleRules = reactive({
//   openContents: [{ required: true, trigger: 'blur', message: '请选择响应类型' }],
// })
const formData: any = reactive({
  id: '',
  bgColor: '',
  bgImage: '',
  rule: '',
  moduleConfigs: [],
  unVerifyIcon: '',
  verifiedIcon: '',
  saveType: 1,
})

const moduleData = reactive({
  desc: '',
  sort: 0,
  subTitle: '',
  title: '',
  openContents: [],
})

const shopData = ref<any>([])
const submitForm = async (ruleFormRef: any) => {
  console.log(formData)
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid: any, fields: any) => {
    if (valid) {
      var paramData = { ...formData }
      if (paramData.datetimerange) {
        paramData.showTimeStart = paramData.datetimerange[0]
        paramData.showTimeEnd = paramData.datetimerange[1]
      }
      const res: any = await updateLongPicture({ ...paramData })
      if (res.m == 1 && res.d.bizCode == 1) {
        ElMessage({
          message: '编辑成功',
          type: 'success',
          onClose: () => {
            router.back()
          },
        })
      } else {
        ElMessage({
          message: '编辑异常：' + (res.d?.msg || res.e),
          type: 'error',
        })
      }

      console.log(res)
    } else {
      console.log('error submit!', fields)
    }
  })
}
const shopChange = () => {
  var data = {
    shopDoorNo: '',
    shopName: '',
    shopLogo: '',
  }
  if (formData.shopId) {
    var shopList = shopData.value
    var shopInfo = shopList.find((x: any) => x.ShopID == formData.shopId)
    if (shopInfo != null) {
      var  shopDoorNo=shopInfo.FloorName?shopInfo.FloorName:""
      if(shopInfo.DoorNo){
        shopDoorNo=shopDoorNo+(shopDoorNo?"-":"")+shopInfo.DoorNo
      }
      data.shopDoorNo =  shopDoorNo
      data.shopName = shopInfo.ShopName
      data.shopLogo = shopInfo.Logo
    }
  }
  Object.assign(formData, data)
}
const handleiconSuccess = async (obj: any) => {
  try {
    ElMessage({
      message: '开始上传图片...',
      type: 'info',
    })
    let res = await uploadSuccess(obj,{size:4})
    Object.assign(formData, { photo:res.path })
    ElMessage({
      message: '图片上传成功',
      type: 'success',
    })
    return true
  } catch (err: any) {
    console.error('上传失败:', err)
    ElMessage({
      message: typeof err === 'string' ? err : '图片上传失败，请重试',
      type: 'error',
    })
    return false
  }
}
onMounted(async () => {
  if (route.query.id) {
    var res: any = await getLongPicture({ id: route.query.id, mallId: mallId })
    if (res.m == 1 && res.d.bizCode == 1) {
      var data = res.d.data
      data.datetimerange = []
      if (data.showTimeStart && data.showTimeEnd) {
        data.datetimerange = [data.showTimeStart, data.showTimeEnd]
      }
      Object.assign(formData, res.d.data)
    } else {
      ElMessage({
        message: '编辑异常：' + (res.d?.msg || res.e),
        type: 'error',
      })
    }
  }
  isLoading.value = false
  var shopRes: any = await getShopAllList({ mallId: mallId })
  shopData.value = shopRes.d?.data || []
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.avatar-uploader .avatar {
  width: 178px;
  height: 178px;
  display: block;
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}
:deep(.avatar-uploader .el-upload) {
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
}

:deep(.avatar-uploader .el-upload:hover) {
  border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
}
.btm_lay {
  display: flex;
  div {
    color: #909399;
  }
}
.module_lay {
  position: relative;
  background: #eee;
  padding: 10px 30px 10px 0;
  margin-bottom: 10px;
  border-radius: 8px;
  .del_bt {
    margin-left: 90%;
  }
  &.hide {
    display: none;
  }
}
.avatar-uploader .el-upload {
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
}

.avatar-uploader .el-upload:hover {
  border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
}
</style>
