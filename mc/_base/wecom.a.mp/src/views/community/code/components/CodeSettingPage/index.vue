<template>
  <h3>扫码页面配置：</h3>
  <el-row :gutter="20">
    <el-col :span="12">
      <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
        <el-form-item class="el-form-item--custom" label="交互样式：" prop="scene">
          <el-radio-group v-model="formData.scene" @change="handleSceneChange">
            <el-radio :label="2">二维码添加</el-radio>
            <el-radio :label="1" v-if="qrCodeEnv === 2">按钮添加</el-radio>
          </el-radio-group>
          <div class="el-form-item--help" v-if="formData.scene === 1">{{ buttonSelectTip }}</div>
          <div class="el-form-item--help" v-if="formData.scene === 2">{{ codeSelectTip }}</div>
        </el-form-item>
        <template v-if="formData.scene">
          <el-form-item label="活码标题：" prop="qrCodeTitle">
            <el-input class="wd-515" v-model="formData.qrCodeTitle" maxlength="20" show-word-limit clearable placeholder="请输入" />
          </el-form-item>
          <el-form-item label="引导话术配置：" prop="guidingScript">
            <el-input
              type="textarea"
              class="wd-515"
              v-model="formData.guidingScript"
              :rows="3"
              maxlength="50"
              show-word-limit
              clearable
              placeholder="请输入"
              :autosize="false"
            />
          </el-form-item>
          <el-form-item class="el-form-item--custom" label="卡片背景图：" prop="backgroundImageUrl">
            <el-radio-group v-model="bgType" @change="handlebgTypeChange" style="width: 100%">
              <el-radio :label="item.type" v-for="(item, index) in bgList" :key="item.type">{{ item.name }}</el-radio>
            </el-radio-group>
            <template v-if="bgType === 4">
              <div class="upload-box-item">
                <div class="cropper-bg">
                  <mc-cropper
                    :options="{
                      uploadType: 'leftRight',
                      uploadUrl: `${uploadApi}/UpLoad/UpLoadBase64`,
                      maxSize: '2',
                      bgTypesLimit: ['jpg', 'jpeg', 'png'],
                      initImgUrl: bgList[3].url ? `${i1Api}/sp_mall/${bgList[3].url.replace('sp_mall', '').replace(/\//g, '')}` : '',
                      autoCropWidth: cropperSetting.width,
                      autoCropHeight: cropperSetting.height,
                      fixedNumber: [cropperSetting.width, cropperSetting.height],
                      centerBox: true,
                    }"
                    :key="bgList[3].url"
                    :style="{ width: '120px', height: '120px' }"
                    @submit="handleUploadImg"
                  ></mc-cropper>
                </div>
              </div>
              <div class="el-form-item--help" style="margin-top: 20px">
                注：图片建议尺寸{{ cropperSetting.width }}px*{{ cropperSetting.height }}px，支持jpg/jpeg/png格式，大小不超过2M
              </div>
            </template>
          </el-form-item>
        </template>
      </el-form>
    </el-col>
    <el-col :span="12">
      <div class="iphone-preview">
        <div class="iphone-preview-navbar">
          <span v-if="props.type == 1">添加企微客户经理</span>
          <span v-if="props.type == 2">添加企微群</span>
        </div>
        <div class="iphone-preview-body">
          <div class="erCode-modal erCode-modal--1" v-show="formData.scene">
            <div class="erCode-box-con">
              <div
                class="erCode-box-header"
                :style="{ 'background-image': 'url(' + formatImgUrl(formData.backgroundImageUrl, 'undefined', 'undefined', 1, 100, '_raw') + ')' }"
              >
                <div class="erCode-box-title">
                  <span v-html="formData.qrCodeTitle"></span>
                </div>
                <div class="erCode-box-desc">
                  <span v-html="formData.guidingScript"></span>
                </div>
              </div>
              <div class="erCode-box-body" :class="{ 'erCode-box-body--code': formData.scene == 2 }">
                <div class="erCode-box-img-wrap">
                  <div class="chat-cell-btn" v-if="formData.scene === 1">添加企微群</div>
                  <div class="erCode-box-img" v-if="formData.scene === 2">
                    <vue-qr v-if="qrCodeUrl" :text="qrCodeUrl" :size="162" :margin="0"></vue-qr>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </el-col>
  </el-row>
</template>

<script lang="ts" setup>
import { reactive, ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { mcCropper } from 'mc_cropper_v3'
import vueQr from 'vue-qr/src/packages/vue-qr.vue'
import type { FormInstance, FormRules } from 'element-plus'
import { formatImgUrl } from '@/utils/index'
import { configGetByMallId } from '@/api/wecom/account'

interface Props {
  type: number | string
  modelValue: any
}

const emit = defineEmits<{
  (e: 'update:modelValue', value: any): void
}>()

const route = useRoute()
// const id = ref(route.query.id || 0)
const mallID = ref(route.query.mallID || 0)
const qrCodeEnv = ref(0)
const qrCodeUrl = ref('占位文案')
const formDataRef = ref<FormInstance>()
const props = withDefaults(defineProps<Props>(), {
  type: '',
  modelValue: {},
})

// 图片配置
const cropperSetting = reactive({
  width: 640,
  height: 340,
})

// 背景类型
const bgType: any = ref('')
const uploadApi = ref(`${process.env.VUE_APP_UPLOAD_API}`)
const i1Api = ref(`${process.env.VUE_APP_PIC_ROOT}`)
const bgList = reactive([
  {
    type: 1,
    url: 'sp_mall/7d/h3/ba/7b-6f68-425a-a1bc-eb1def75271b.png',
    name: '样式一',
  },
  {
    type: 2,
    url: 'sp_mall/70/h9/b6/06-62b8-4ea1-8e86-316516feeedd.png',
    name: '样式二',
  },
  {
    type: 3,
    url: 'sp_mall/73/hf/b3/7d-b1b8-4d1e-874c-2ac2cbf94797.png',
    name: '样式三',
  },
  {
    type: 4,
    url: '',
    name: '图片上传',
  },
])

// 默认提示文案
const defaultTip = reactive({
  1: {
    1: {
      title: '添加好友 享受专属服务',
      subTitle: '点击下方按钮\n添加专属企微客户经理',
    },
    2: {
      title: '添加好友 享受专属服务',
      subTitle: '长按识别下方二维码\n添加专属企微客户经理',
    },
  },
  2: {
    1: {
      title: '添加企微群 享专属服务',
      subTitle: '点击下方按钮\n添加企微客户群',
    },
    2: {
      title: '添加企微群 享专属服务',
      subTitle: '长按保存下方二维码，识别二维码\n添加企微客户群',
    },
  },
})

const formData = computed({
  get() {
    if (props.modelValue.backgroundImageUrl) {
      const type = bgList.find((item: any) => item.url === props.modelValue.backgroundImageUrl)?.type
      if (!type) {
        bgType.value = 4
        bgList[3].url = props.modelValue.backgroundImageUrl
      } else {
        bgType.value = type
      }
    } else {
      // 没选择背景默认选中背景1
      if (!props.modelValue.scene) {
        bgType.value = 1
        setBgData(props.modelValue, 1)
      }
    }

    // 没选择交互样式默认选中样式2
    if (!props.modelValue.scene) {
      props.modelValue.scene = 2
      setTitleData(props.modelValue, 2)
    }

    return props.modelValue
  },
  set(value: any) {
    emit('update:modelValue', value)
  },
})

// 切换交互样式提示文案
const codeSelectTip = computed(() => {
  if (props.type == 1) {
    return '小程序环境长按识别二维码，跳转联系人添加页'
  } else if (props.type == 2) {
    return '小程序环境长按识别二维码，跳转企微群添加页'
  }
})

const buttonSelectTip = computed(() => {
  if (props.type == 1) {
    return '点击按钮跳转客户联系人添加页'
  } else if (props.type == 2) {
    return '点击按钮跳转企微群添加页'
  }
})

const formDataRules = reactive<FormRules>({
  scene: [{ required: true, message: '请选择交互样式', trigger: 'change' }],
  qrCodeTitle: [{ required: true, message: '请输入活码标题', trigger: 'blur' }],
  guidingScript: [{ required: true, message: '请输入引导话术配置', trigger: 'blur' }],
  backgroundImageUrl: [{ required: true, message: '请选择卡片背景图', trigger: ['change', 'blur'] }],
})

const submitForm = async (formEl: FormInstance | undefined, cb?: any) => {
  if (!formEl) return
  const res: any = await formEl.validate((valid, fields) => {
    if (valid) {
      return true
    } else {
      return false
    }
  })
  cb && cb(res)
}

const validateFormData = () => {
  return new Promise((resolve) => {
    submitForm(formDataRef.value, (isCheck: boolean) => {
      resolve(isCheck)
    })
  })
}

const handleUploadImg = (e: any) => {
  if (e) {
    formData.value.backgroundImageUrl = `sp_mall/${e.filePath}`
    bgList[3].url = `sp_mall/${e.filePath}`
  } else {
    formData.value.backgroundImageUrl = ''
    bgList[3].url = ''
  }
  // 校验图片
  formDataRef.value?.validateField('backgroundImageUrl')
}

// 设置标题
const setTitleData = (target: any, data: number) => {
  const tipItem = defaultTip[props.type][data]
  target['qrCodeTitle'] = tipItem.title
  target['guidingScript'] = tipItem.subTitle
}

// 设置背景
const setBgData = (target: any, data: number) => {
  target['backgroundImageUrl'] = bgList.find((item: any) => item.type === data)?.url
}

const handlebgTypeChange = (data: any) => {
  // 设置背景
  setBgData(formData.value, data)
  // 校验图片
  formDataRef.value?.validateField('backgroundImageUrl')
}

const handleSceneChange = (data: any) => {
  // 设置标题
  setTitleData(formData.value, data)
  // 校验标题
  formDataRef.value?.validateField('qrCodeTitle')
  formDataRef.value?.validateField('guidingScript')
}

const getConfigGetByMallId = async () => {
  const res: any = await configGetByMallId({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    qrCodeEnv.value = res.data.qrCodeEnv
  }
}

onMounted(() => {
  getConfigGetByMallId()
})

defineExpose({
  validateFormData,
})
</script>

<style lang="scss" scoped>
.iphone-preview {
  position: relative;
  display: inline-block;
  vertical-align: top;
  padding: 46px 17px 92px;
  background: #fff;
  border: 1px solid rgba(221, 221, 221, 1);
  border-radius: 15px;
  transform: scale(0.8);
  margin-top: -85px;
  &::before {
    content: '';
    position: absolute;
    top: 20px;
    left: 50%;
    transform: translateX(-50%);
    width: 90px;
    height: 9px;
    border-radius: 10px;
    background: #f8f8f8;
  }
  &::after {
    content: '';
    position: absolute;
    bottom: 25px;
    left: 50%;
    transform: translateX(-50%);
    width: 44px;
    height: 44px;
    border-radius: 50%;
    border: 1px solid rgba(221, 221, 221, 1);
  }
  .iphone-preview-navbar {
    position: relative;
    width: 375px;
    height: 67px;
    background: url('/@pic/sp_mall/76hab5f6-8348-45ee-9144-4bdda6004ac7.jpg') center / 100% no-repeat;
    span {
      position: absolute;
      top: 33px;
      font-size: 18px;
      font-weight: 600;
      left: 50%;
      transform: translateX(-50%);
    }
  }
  .iphone-preview-body {
    background: #f8f8f8;
    width: 375px;
    height: 600px;
    user-select: none;
  }
  img {
    pointer-events: none;
    user-select: none;
    -webkit-user-drag: none;
    vertical-align: middle;
  }
}
.upload-box {
  .upload-box-item {
    width: 120px;
    height: 120px;
    position: relative;
    display: inline-block;
    vertical-align: top;
    margin-right: 20px;
  }
}
.cropper-bg {
  :deep(.cropper) {
    .cropper-l,
    .show-img {
      width: 120px;
      height: 120px;
    }
  }
}

.erCode-modal {
  &--1 {
    width: 320px;
    padding-top: 25px;
    margin: 0 auto;
    .erCode-box-con {
      .erCode-box-header {
        min-height: 170px;
        padding-top: 45.5px;
        padding-left: 30px;
        padding-right: 30px;
        .erCode-box-title {
          font-size: 20px;
          font-weight: 600;
          &::before {
            content: '“';
            position: absolute;
            left: -18px;
            top: -18px;
            font-size: 32px;
            color: #cbcbcb;
            font-weight: 400;
          }
        }
        .erCode-box-desc {
          font-size: 12px;
          margin-top: 16px;
          line-height: 20px;
        }
      }
      .erCode-box-body {
        .erCode-box-img-wrap {
          .erCode-box-img {
            width: 195px;
            height: 195px;
          }
        }
      }
    }
  }
  .erCode-box-con {
    background: #ffffff;
    border-radius: 4px;
    box-shadow: 0px 0px 16px 0px rgba(0, 0, 0, 0.08);
    overflow: hidden;
    .erCode-box-header {
      border-bottom: 1px solid #e7e7e7;
      background-origin: inherit;
      background-repeat: no-repeat;
      background-size: cover;
      .erCode-box-title {
        position: relative;
        color: #3a3c40;
        white-space: pre-line;
        word-wrap: break-word;
        word-break: break-all;
      }
      .erCode-box-desc {
        color: #676767;
        letter-spacing: 0;
        font-weight: 400;
        white-space: pre-line;
        word-wrap: break-word;
        word-break: break-all;
      }
    }
    .erCode-box-body {
      &.erCode-box-body--code {
        padding-top: 28px;
        padding-bottom: 28px;
        min-height: 328px;
      }
      .erCode-box-img-wrap {
        position: relative;
        .erCode-box-img {
          display: block;
          position: relative;
          width: 162px;
          height: 162px;
          margin: 0 auto;
        }

        .chat-cell-btn {
          width: 155px;
          margin: 14px auto;
          height: 48px;
          line-height: 48px;
          color: #fff;
          font-size: 18px;
          border-radius: 24px;
          text-align: center;
          background: linear-gradient(135deg, #409eff 0%, #095cff 100%);
        }
      }
    }
  }
}
</style>
