<!--坐席配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="170px" size="large">
          <!--基础配置-->
          <div>
            <el-form-item label="坐席名称：" prop="name">
              <el-input v-model.trim="formData.name" class="wd-515" placeholder="对外展示客服名称" maxlength="15" show-word-limit></el-input>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="坐席头像：" prop="headImg">
              <Upload
                :setting="{
                  fileList: fileList,
                  size: 128 / 1024,
                  accept: '.jpg,.png,.jpeg,.JPG,.JPEG',
                  fileType: 1,
                  listType: 'picture-card',
                  tip: '仅支持上传png/jpg图片，且不可超过128kb',
                  autoUpload: true,
                  limit: 1,
                  isSquare: true,
                  showMain: false,
                }"
                @change="handleUploadImg"
                v-model="formData.headImg"
              ></Upload>
            </el-form-item>
            <el-form-item class="el-form-item--custom" label="关联账号：" prop="receptionIds">
              <el-select class="wd-515" v-model="formData.receptionIds" style="max-width: 100%" clearable filterable placeholder="请选择">
                <el-option v-for="(item, index) in optionsReception" :key="item.id" :value="item.id" :label="item.displayName"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="坐席备注：" prop="memo">
              <el-input class="wd-515" v-model.trim="formData.memo" placeholder="不对外展示，仅用于内部区分客服" maxlength="15" show-word-limit clearable></el-input>
            </el-form-item>
            <el-form-item label="自动结束会话时间：" prop="autoEndChatTime">
              <span class="form-item-tip" style="margin-right: 5px; margin-left: 0">客户 </span
              ><el-input-number v-model="formData.autoEndChatTime" class="wd-200" :min="2" :max="999999" :precision="0" :step="1" :step-strictly="true" placeholder="多少" controls-position="right" />
              <span class="form-item-tip">分钟未回复消息，自动结束聊天</span>
            </el-form-item>
            <el-form-item label="应答超时自动回复：" prop="noReplyTime">
              <span class="form-item-tip" style="margin-right: 5px; margin-left: 0">客服 </span
              ><el-input-number v-model="formData.noReplyTime" class="wd-200" :min="1" :max="999999" :precision="0" :step="1" :step-strictly="true" placeholder="多少" controls-position="right" />
              <span class="form-item-tip">秒未回复消息，自动发送</span>
            </el-form-item>
            <el-form-item label=" " prop="noReplyMessage">
              <el-input v-model.trim="formData.noReplyMessage" type="textarea" :rows="3" placeholder="请输入自动回复内容" maxlength="100" show-word-limit class="wd-515"></el-input>
            </el-form-item>
            <el-form-item label="技能标签：" prop="tags">
              <div class="tags-container">
                <el-tag v-for="(tag, index) in formData.tags" :key="index" closable @close="removeTag(index)" class="tag-item" size="small">
                  {{ tag }}
                </el-tag>
                <el-input
                  v-if="inputVisible"
                  ref="inputRef"
                  v-model="inputValue"
                  class="tag-input"
                  size="small"
                  @keyup.enter="handleInputConfirm"
                  @blur="handleInputConfirm"
                  placeholder="输入标签"
                  maxlength="20"
                />
                <el-button v-else class="button-new-tag" size="small" @click="showInput"> + 添加标签 </el-button>
              </div>
            </el-form-item>
            <!-- <el-form-item label="应用场景：" prop="scenetxt">
              <el-radio-group v-model="formData.scenetxt">
                <el-radio v-for="item in optionsChannels" :key="item.id" :label="item.id">{{ item.name }}</el-radio>
              </el-radio-group>
            </el-form-item> -->
          </div>

          <!--提交-->
          <el-form-item>
            <el-button type="primary" :disabled="isSubmit" @click="submitForm(formDataRef)">提交</el-button>
            <el-button type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, nextTick } from 'vue'
import type { FormInstance, FormRules } from 'element-plus'
import Upload from '@/components/mcUpload/index.vue'
import { dayjs } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import { useDebounce } from '@/utils/common'
import { formatImgUrl } from '@/utils/img'
import { number, string } from 'vue-types'
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const route = useRoute()
const optionsReception = ref([] as any[])
const mallID = ref(route.query.mallID || '0')
const fileList = ref<{ name: string; url: string; uid: number; status: string }[]>([])
const inputVisible = ref(false)
const inputValue = ref('')
const inputRef = ref()

const formDataRules = reactive<FormRules>({
  name: [{ required: true, message: '请输入坐席名称', trigger: 'blur' }],
  headImg: [{ required: true, message: '请上传坐席头像', trigger: ['change', 'blur'] }],
  receptionIds: [{ required: true, message: '请选择关联账号', trigger: 'change' }],
  memo: [{ required: true, message: '请输入备注说明', trigger: 'blur' }],
  scene: [{ required: true, message: '请选择应用场景', trigger: 'change' }],
  autoEndChatTime: [{ required: true, message: '请输入自动结束会话时间', trigger: 'blur' }],
  noReplyTime: [{ required: true, message: '请输入应答超时时间', trigger: 'blur' }],
  noReplyMessage: [{ required: true, message: '请输入自动回复内容', trigger: 'blur' }],
})
const seatid = ref(route.query.id || '')
const formdetail = ref({} as any)
const formData = ref({
  name: '',
  headImg: '',
  headImgbase: '',
  receptionIds: '',
  memo: '',
  tags: [] as string[],
  mpUserId: '',
  autoEndChatTime: 2,
  noReplyTime: 60,
  noReplyMessage: '人工客服正忙，稍后回复您',
})
const optionsChannels = [
  { name: '消费助手', id: 1 },
  { name: '客服助理', id: 2 },
]
const isSubmit = ref(false)

onMounted(() => {
  if (seatid.value) {
    getKfAccount()
  } else {
    getUserListByMid()
  }
})

//获取坐席详情
//获取坐席详情
const getKfAccount = async () => {
  const res: any = await getManualInfoApi({
    id: seatid.value,
  })

  if (res?.d.bizCode === 1) {
    const result = res?.d?.data ? res.d.data : {}
    formdetail.value = result
    fileList.value = [
      {
        name: '图片',
        url: formatImgUrl(result.headImg, 100, 100, 0, 90, '', 1),
        uid: Date.now(),
        status: 'success',
      },
    ]
    formData.value.headImgbase = result.headImg
    formData.value.headImg = result.headImg
    formData.value.name = result.name
    formData.value.tags = result.tags || []
    formData.value.mpUserId = result.mpUserId
    formData.value.memo = result.memo
    formData.value.autoEndChatTime = result.autoEndChatTime
    formData.value.noReplyTime = result.noReplyTime || 60
    formData.value.noReplyMessage = result.noReplyMessage || '人工客服正忙，稍后回复您'
    // Object.assign(formData.value, result)

    getUserListByMid()
  }
}

//获取关联账号/接待员
const getUserListByMid = async () => {
  const res: any = await getUserAccountListByMidApi({
    mallId: mallID.value,
  })
  if (res?.d.bizCode === 1) {
    const result = res?.d?.data ? res.d.data : []
    if (formdetail.value.mpUserId) {
      formData.value.receptionIds = formdetail.value.mpUserId
    }
    optionsReception.value = result
  }
}

// 上传图片
const handleUploadImg = (e: any) => {
  if (e && e.length) {
    fileList.value = e
    formData.value.headImg = e[0].url
    formData.value.headImgbase = e[0].filePath
  } else {
    fileList.value = []
    formData.value.headImg = ''
  }
}

//提交
const submitForm = useDebounce(async (formEl: any) => {
  if (!formEl) return
  await formEl.validate((valid: any, fields: any) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
})

const submitFormData = async () => {
  formData.value.mpUserId = formData.value.receptionIds
  let res
  if (seatid.value) {
    res = await updateManualInfoApi({
      ...formData.value,
      headImg: formData.value.headImgbase,
      mallId: mallID.value,
      id: seatid.value,
      autoEndChatTime: Number(formData.value.autoEndChatTime),
      noReplyTime: Number(formData.value.noReplyTime),
    })
  } else {
    let { autoEndChatTime, memo, mpUserId, name, tags, noReplyTime, noReplyMessage } = formData.value
    res = await addManualInfoApi({
      headImg: formData.value.headImgbase,
      mallId: mallID.value,
      autoEndChatTime: Number(autoEndChatTime),
      memo,
      mpUserId,
      name,
      tags,
      noReplyTime: Number(noReplyTime),
      noReplyMessage,
    })
  }
  if (res?.d?.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    // 返回列表
    goBack()
  } else {
    ElMessage({
      message: res?.d?.msg || res.e,
      type: 'error',
    })
  }
}

// 显示标签输入框
const showInput = () => {
  inputVisible.value = true
  nextTick(() => {
    inputRef.value?.focus()
  })
}

// 确认输入标签
const handleInputConfirm = () => {
  if (inputValue.value && !formData.value?.tags?.includes(inputValue.value.trim())) {
    formData.value.tags.push(inputValue.value.trim())
  }
  inputVisible.value = false
  inputValue.value = ''
}

// 删除标签
const removeTag = (index: number) => {
  formData.value.tags.splice(index, 1)
}

const goBack = () => {
  use_Router.go(-1)
}
</script>
<style lang="scss" scoped>
.wd-500 {
  width: 486px !important;
}
.mgsearchtit {
  margin-left: 40px;
}
.marrlh {
  margin-right: 10px;
}
.disflex {
  display: flex;
  align-items: center;
}
.linebar div {
  white-space: nowrap;
  margin-right: 10px;
}

.tags-container {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 8px;
  max-width: 515px;
}

.tag-item {
  margin-right: 8px;
  margin-bottom: 4px;
}

.tag-input {
  width: 120px;
}

.button-new-tag {
  height: 24px;
  line-height: 22px;
  padding: 0 8px;
  border: 1px dashed #d9d9d9;
  background: #fafafa;
  color: #666;

  &:hover {
    border-color: #409eff;
    color: #409eff;
  }
}

.form-item-tip {
  margin-left: 8px;
  color: #909399;
  font-size: 12px;
}
</style>
