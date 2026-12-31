<template>
  <div class="input-with-icon">
    <div class="input-translate">
      <el-input v-model="inputValue" v-bind="$attrs" v-on="listeners" :maxlength="maxLength(currentLangKey)">
        <template v-for="(_, name) in $slots" #[name]="slotData">
          <slot :name="name" v-bind="slotData || {}"></slot>
        </template>
      </el-input>
      <div class="icon-container" :class="[inputSize]" @click="handleClickLocals">
        <svg
          t="1745377312925"
          class="icon"
          viewBox="0 0 1024 1024"
          version="1.1"
          xmlns="http://www.w3.org/2000/svg"
          p-id="3971"
          :width="iconSize"
          :height="iconSize"
        >
          <path
            d="M512.804319 66.711378c-246.644423 0-446.580035 199.927425-446.580035 446.556498 0 246.62191 199.936635 446.558545 446.580035 446.558546 246.635213 0 446.577988-199.938682 446.577988-446.558546 0.001023-246.62805-199.942775-446.556499-446.577988-446.556498z m209.90773 425.295265H534.072715V303.374472c58.005089 1.408069 114.230648 8.55791 167.861102 20.75879 12.20395 53.632501 19.373233 109.856014 20.778232 167.875428v-0.002047z m-188.639334 42.527583h188.639334c-1.436722 59.245336-8.863878 116.623138-21.544688 171.275875-53.399187 11.497868-109.361757 18.240433-167.094646 19.570731v-190.846606z m383.225101-42.527583H767.746732c-1.242294-53.351092-7.15291-105.281835-17.22736-155.239643 53.609988 15.71696 104.193037 36.585243 150.853753 61.857836a403.905096 403.905096 0 0 1 15.923668 93.383854l0.001023-0.002047z m-39.697117-154.918325c-43.672662-20.349467-90.066295-37.173644-138.626268-49.992601-12.818957-48.550763-29.630854-94.945419-49.978274-138.607848 82.161255 39.753399 148.84705 106.446357 188.604542 188.600449zM627.444289 124.709303c25.275663 46.657646 46.142923 97.237625 61.867046 150.84352-49.956785-10.07138-101.885482-15.969717-155.237597-17.209963V109.243053c0-0.146333-0.007163-0.290619-0.01228-0.434905 32.268938 1.666966 63.541175 7.113001 93.382831 15.901155zM491.549226 108.805078c-0.002047 0.146333-0.011256 0.289596-0.011257 0.435929v149.102876c-54.812373 1.274016-108.126626 7.468089-159.339008 18.049075 14.710027-52.956096 34.198893-102.967116 57.777915-149.172461 32.29145-10.263761 66.334801-16.590863 101.57235-18.415419z m-159.867035 42.110074c-18.922978 43.073005-34.5724 88.783069-46.549175 136.579655-48.012504 12.764722-93.897553 29.451776-137.116891 49.589418 38.956244-80.500429 103.769388-146.159848 183.666066-186.169073zM124.238582 398.621766c46.39875-25.130354 96.6789-45.907563 149.959384-61.594846-9.543354 49.874921-15.144932 101.718683-16.323781 154.980747H108.323101c1.670036-32.274054 7.124258-63.543222 15.916505-93.385901h-0.001024z m-15.916504 135.91246h149.553131c1.211595 54.722322 7.086395 107.944478 17.114796 159.076018-52.618405-14.674211-102.316294-34.07405-148.250462-57.514925-10.264784-32.282241-16.593933-66.326615-18.417465-101.561093z m42.123376 159.851684c42.627866 18.72548 87.817068 34.276664 135.074372 46.200229 11.92561 47.239907 27.442002 92.428086 46.161342 135.038555-78.257342-39.190581-142.045133-102.987582-181.237761-181.24083l0.002047 0.002046z m341.091492 223.349881c-35.232432-1.824555-69.272713-8.151657-101.561094-18.413372-23.444968-45.937239-42.843784-95.633081-57.520041-148.242275 51.132564 10.027377 104.357789 15.892969 159.081135 17.105586v149.550061z m0-192.354959c-58.977229-1.360997-116.106368-8.364505-170.542164-20.321838-11.958356-54.42454-18.961864-111.552655-20.322862-170.526815h190.862979v190.845583l0.002047 0.00307zM300.672944 492.006643c1.332345-57.733912 8.088212-113.692389 19.587104-167.088505 54.654784-12.676717 112.033609-20.10285 171.274851-21.544689v188.632171H300.67192l0.001024 0.001023z m233.399771 425.729148V768.186753c53.253878-1.179872 105.104803-6.746658 154.977677-16.293081-15.690354 53.270251-36.471656 103.541191-61.60815 149.937894-29.833469 8.789177-61.101613 14.235213-93.369527 15.901155v0.00307z m154.922418-39.680744c20.135596-43.210128 36.805254-89.089038 49.574069-137.089262 47.812959-11.977799 93.522-27.655873 136.611378-46.584991-40.017412 79.894631-105.675808 144.716986-186.1834 183.672206v0.002047h-0.002047z m209.887265-241.965867c-46.213531 23.580045-96.223528 43.067888-149.184741 57.773821 10.583033-51.210335 16.774035-104.517425 18.050098-159.329799h149.550061c-1.822508 35.231409-8.15268 69.27169-18.416442 101.558024v-0.002046h0.001024z"
            p-id="3972"
            fill="#1e1e1e"
          ></path>
        </svg>
        <span class="item-count">{{ filledItemCount }}</span>
      </div>
    </div>
    <el-dialog class="i18n-dialog" v-model="dialogVisible" :title="getLocales('title')" :append-to-body="true">
      <el-form :key="currentLangKey" :model="localValue" :rules="rules" ref="formRef" label-width="auto">
        <el-form-item
          v-for="(item, index) in translateFormItem"
          :key="index"
          :label="getLocales(item.label)"
          :prop="item.prop"
          :style="index !== translateFormItem.length - 1 ? 'margin-bottom: 20px' : ''"
        >
          <el-input
            :type="inputType"
            v-model="localValue[item.prop]"
            :rows="inputRows"
            :disabled="isDisabled"
            :readonly="isReadonly"
            :maxlength="maxLength(item.prop)"
            :show-word-limit="showWordLimit"
            clearable
          />
          <el-button
            :disabled="isDisabled || isReadonly"
            v-if="index > 0"
            type="primary"
            link
            @click="translateText(translateFormItem[0].prop, item.prop)"
            style="margin-left: 10px"
          >
            {{ getLocales('translate') }}
          </el-button>
        </el-form-item>
      </el-form>
      <template #footer v-if="!isDisabled && !isReadonly">
        <el-button round @click="handleCancel">{{ getLocales('cancel') }}</el-button>
        <el-button round type="primary" @click="handleSubmit">{{ getLocales('confirm') }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import axios from 'axios'
import { ref, computed, reactive, watch, shallowRef, onMounted, useAttrs, getCurrentInstance } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElLoading } from 'element-plus'

// 类型定义
type Lang = 'zh_CN' | 'zh_HK' | 'en_US'

interface I18nValue {
  zh_CN: string
  zh_HK: string
  en_US: string
}

defineOptions({
  inheritAttrs: false,
})

const props = defineProps<{
  modelValue: I18nValue
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: I18nValue): void
}>()

// 使用 shallowRef 优化性能
const dialogVisible = shallowRef(false)
const formRef = ref()
const route = useRoute()
const attrs = useAttrs()
const instance = getCurrentInstance()

// 从 attrs 中提取常用属性
const inputType = computed(() => attrs.type || 'text')
const inputRows = computed(() => attrs.rows || 2)
const isDisabled = computed(() => attrs.disabled || attrs.disabled === '' || false)
const isReadonly = computed(() => attrs.readonly || attrs.readonly === '' || false)
const isRequired = computed(() => attrs.required || attrs.required === '' || false)

const maxLength = (lang) => {
  if (attrs.maxlength) {
    const typeofName = typeof attrs.maxlength
    if (['string', 'number'].includes(typeofName)) {
      return attrs.maxlength
    } else if (['object'].includes(typeofName)) {
      return attrs.maxlength[lang]
    } else {
      return -1
    }
  } else {
    return -1
  }
}

const showWordLimit = computed(
  () => attrs['show-word-limit'] || attrs['show-word-limit'] === '' || attrs['showWordLimit'] || attrs['showWordLimit'] === '' || false
)

// 获取输入框尺寸
const inputSize = computed(() => attrs.size || 'default')

// 使用 reactive 创建本地响应式对象
const localValue = reactive<I18nValue>({
  zh_CN: props.modelValue?.zh_CN || '',
  zh_HK: props.modelValue?.zh_HK || '',
  en_US: props.modelValue?.en_US || '',
})

const translateTemp: any = {
  'zh-CN': {
    title: '多语言编辑器',
    confirm: '确定',
    cancel: '取消',
    cnLabel: '简体中文',
    hkLabel: '繁体中文',
    enLabel: 'English',
    translate: '翻译',
    loading: '正在翻译...',
    loadingDone: '翻译完成',
    loadingFail: '翻译失败，请稍后重试',
    validZhCNMessage: '请填写简体中文',
    validZhHKMessage: '请填写繁体中文',
    validEnUSMessage: '请填写英文',
  },
  'zh-HK': {
    title: '多語言編輯器',
    confirm: '確定',
    cancel: '取消',
    cnLabel: '簡體中文',
    hkLabel: '繁體中文',
    enLabel: 'English',
    translate: '翻譯',
    loading: '正在翻譯...',
    loadingDone: '翻譯完成',
    loadingFail: '翻譯失敗，請稍後再試',
    validZhCNMessage: '請輸入簡體中文',
    validZhHKMessage: '請輸入繁體中文',
    validEnUSMessage: '請輸入英文',
  },
  'en-US': {
    title: 'Multi-language Editor',
    confirm: 'confirm',
    cancel: 'cancel',
    cnLabel: 'Simplified Chinese',
    hkLabel: 'Hong Kong Traditional Chinese',
    enLabel: 'English',
    translate: 'Translate',
    loading: 'Translating...',
    loadingDone: 'Translation completed',
    loadingFail: 'Translation failed, please try again later',
    validZhCNMessage: 'Please enter Simplified Chinese',
    validZhHKMessage: 'Please enter Traditional Chinese',
    validEnUSMessage: 'Please enter English',
  },
}

const translateFormItemTemp = [
  {
    prop: 'zh_CN',
    label: 'cnLabel',
  },
  {
    prop: 'zh_HK',
    label: 'hkLabel',
  },
  {
    prop: 'en_US',
    label: 'enLabel',
  },
]

const translateFormItem = reactive(translateFormItemTemp)

const getLocales = (name: string) => {
  const lang = (route.query.lang as string) || 'zh-CN'
  return translateTemp[lang][name]
}

// 分离事件监听器和其他属性
const listeners = computed(() => {
  const result: Record<string, any> = {}
  for (const key in attrs) {
    if (key.startsWith('on')) {
      result[key] = attrs[key]
    }
  }
  return result
})

// 根据尺寸计算图标大小
const iconSize = computed(() => {
  switch (inputSize.value) {
    case 'large':
      return '24'
    case 'small':
      return '18'
    default:
      return '22'
  }
})

// 输入框显示的值
const inputValue = ref('')

// 获取当前语言键名
const currentLangKey = computed(() => {
  const lang = (route.query.lang as string) || 'zh-CN'
  return getLangKey(lang)
})

// 获取语言对应的键名
const getLangKey = (lang: string): Lang => {
  switch (lang) {
    case 'zh-CN':
      return 'zh_CN'
    case 'zh-HK':
      return 'zh_HK'
    case 'en-US':
      return 'en_US'
    default:
      return 'zh_CN'
  }
}

// 翻译文本的方法
const translateText = async (fromLang: Lang, toLang: Lang) => {
  if (!localValue[fromLang] || isDisabled.value || isReadonly.value) {
    return
  }

  const loadingInstance = ElLoading?.service({
    target: '.i18n-dialog',
    text: getLocales('loading'),
  })

  try {
    const sourceText = localValue[fromLang]
    const langMap: Record<Lang, string> = {
      zh_CN: 'zh-Hans',
      zh_HK: 'zh-Hant-HK',
      en_US: 'en',
    }
    const fromLangCode = langMap[fromLang]
    const toLangCode = langMap[toLang]
    const endpoint = `${import.meta.env.VITE_local}/api/docs/translate`
    const params = {
      'api-version': '3.0',
      from: fromLangCode,
      to: toLangCode,
      // textType: "html" // 如果需要翻译 HTML，取消注释此行
    }
    const headers = {
      'Ocp-Apim-Subscription-Key': 'CsRJnKh6bXBHzIdUvgh3DZKfo0J94FUvTdu55NcvmFblHEmCvVvaJQQJ99BFACULyCpXJ3w3AAAbACOGhVXX',
      'Ocp-Apim-Subscription-Region': 'global',
      'Content-Type': 'application/json',
    }
    const body = [
      {
        Text: sourceText,
      },
    ]
    const response = await axios.post(endpoint, body, { params, headers })
    if (response.status === 200 && response.data?.[0]?.translations[0]?.text) {
      localValue[toLang] = response.data[0].translations[0].text
    }
    ElMessage.success({
      message: getLocales('loadingDone'),
      duration: 1000,
    })
  } catch (error) {
    ElMessage.error({
      message: getLocales('loadingFail'),
      duration: 1000,
    })
  } finally {
    loadingInstance?.close()
  }
}

const updateLocalValue = (value) => {
  localValue.zh_CN = value?.zh_CN || ''
  localValue.zh_HK = value?.zh_HK || ''
  localValue.en_US = value?.en_US || ''
  inputValue.value = value?.[currentLangKey.value] || ''
}

// 监听 props.modelValue 变化，更新本地值
watch(
  () => props.modelValue,
  (newValue) => {
    updateLocalValue(newValue)
    inputValue.value = newValue?.[currentLangKey.value] || ''
  },
  { immediate: true, deep: true }
)

// 监听输入框值变化，更新对应语言的值
watch(inputValue, (newValue) => {
  localValue[currentLangKey.value] = newValue
  emit('update:modelValue', { ...localValue })
})

// 监听对话框状态
watch(dialogVisible, (newValue) => {
  if (newValue) {
    handleSortLocals()
    formRef.value?.clearValidate()
  }
  if (props.modelValue) {
    updateLocalValue(props.modelValue)
  }
})

const isValidMaxlenth = computed(() => {
  const obj = ['zh_CN', 'zh_HK', 'en_US']
  const isva = obj.some((item: any) => maxLength(item) !== -1 && localValue?.[item]?.length > maxLength(item))
  return isva
})

// 表单验证规则
const rules = computed(() => {
  if (maxLength('zh_CN') == -1) {
    return {
      zh_CN: [{ required: isRequired.value || isValidMaxlenth.value, message: getLocales('validZhCNMessage'), trigger: ['blur', 'change'] }],
      zh_HK: [{ required: isRequired.value || isValidMaxlenth.value, message: getLocales('validZhHKMessage'), trigger: ['blur', 'change'] }],
      en_US: [{ required: isRequired.value || isValidMaxlenth.value, message: getLocales('validEnUSMessage'), trigger: ['blur', 'change'] }],
    }
  } else {
    return {
      zh_CN: [
        { required: isRequired.value || isValidMaxlenth.value, message: getLocales('validZhCNMessage'), trigger: ['blur', 'change'] },
        { max: maxLength('zh_CN'), message: ``, trigger: ['blur', 'change'] },
      ],
      zh_HK: [
        { required: isRequired.value || isValidMaxlenth.value, message: getLocales('validZhHKMessage'), trigger: ['blur', 'change'] },
        { max: maxLength('zh_HK'), message: ``, trigger: ['blur', 'change'] },
      ],
      en_US: [
        { required: isRequired.value || isValidMaxlenth.value, message: getLocales('validEnUSMessage'), trigger: ['blur', 'change'] },
        { max: maxLength('en_US'), message: ``, trigger: ['blur', 'change'] },
      ],
    }
  }
})

// 已填写的语言数量
const filledItemCount = computed(() => {
  return Object.values(localValue).filter((value) => value && value.trim() !== '').length
})

// 处理提交
const handleSubmit = () => {
  if (isRequired.value || isValidMaxlenth.value) {
    formRef.value?.validate((valid: boolean) => {
      if (valid) {
        emit('update:modelValue', { ...localValue })
        clearValidation()
        dialogVisible.value = false
      }
    })
  } else {
    emit('update:modelValue', { ...localValue })
    clearValidation()
    dialogVisible.value = false
  }
}

// 处理取消
const handleCancel = () => {
  formRef.value?.clearValidate()
  dialogVisible.value = false
}

// 处理点击多语言图标
const handleClickLocals = () => {
  dialogVisible.value = true
}

// 根据语言初始化Local数据顺序，匹配的放在数组第一个
const handleSortLocals = () => {
  const index = translateFormItem.findIndex((item) => item.prop === currentLangKey.value)
  if (index > 0) {
    // 将当前语言项移到数组第一位
    const currentItem = translateFormItem.splice(index, 1)[0]
    translateFormItem.unshift(currentItem)
  }
}

// 清除校验逻辑
const clearValidation = () => {
  let parent = instance?.parent

  // 向上查找 ElFormItem 组件
  while (parent) {
    if (parent.type?.name === 'ElFormItem') {
      parent.exposed?.clearValidate?.() // 调用 ElFormItem 的 clearValidate
      break
    }
    parent = parent.parent
  }
}

// 组件挂载时初始化
onMounted(() => {
  inputValue.value = props.modelValue?.[currentLangKey.value] || ''
})
</script>

<style lang="scss">
.el-dialog {
  &.i18n-dialog {
    max-width: 90vw !important;
  }
}
</style>

<style scoped lang="scss">
.input-with-icon {
  position: relative;
}

.input-translate {
  display: flex;
  align-items: flex-start;
}

.icon-container {
  position: relative;
  display: flex;
  align-items: center;
  align-self: flex-start;
  cursor: pointer;

  // 大尺寸
  &.large {
    padding: 8px 14px 8px 12px;

    .item-count {
      right: 5px;
      bottom: 6px;
      font-size: 14px;
    }
  }

  // 默认尺寸
  &.default {
    padding: 5px 12px 5px 10px;

    .item-count {
      right: 4px;
      bottom: 5px;
      font-size: 12px;
    }
  }

  // 小尺寸
  &.small {
    padding: 3px 10px 3px 8px;

    .item-count {
      right: 3px;
      bottom: 3px;
      font-size: 10px;
    }
  }
}

.item-count {
  position: absolute;
  font-size: 12px;
  right: 4px;
  bottom: 5px;
  line-height: 1;
  transform: scale(0.8);
}

.input-with-translate {
  display: flex;
  align-items: center;
  gap: 8px;

  .el-input,
  .el-textarea {
    flex: 1;
    min-width: 0;
  }
}

.el-input {
  min-width: 200px;
  width: 100%;
  max-width: 100%;
}
.el-textarea {
  min-width: 500px;
  width: 100%;
  max-width: 100%;
}

@media (max-width: 1350px) {
  .el-input {
    min-width: unset;
    width: 100%;
  }
  .el-textarea {
    min-width: unset;
    width: 100%;
  }
}
</style>
