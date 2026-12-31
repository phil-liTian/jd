<!--基础配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-result-box">
        <el-form ref="searchFormRef" label-width="130px" size="large">
          <div class="mgbox">
            <el-form-item class="el-form-item--custom" label="客服默认回复：">
              <el-table :data="defaultReplyList" ref="multipleTable" stripe style="width: 1500px; max-width: 100%">
                <el-table-column label="场景" width="" prop="scene">
                  <template v-slot="scope">
                    {{ scope.row.scene == 1 ? '无接待人员' : '未在接待时间' }}
                  </template>
                </el-table-column>
                <el-table-column label="场景说明" width="" prop="desc"></el-table-column>
                <el-table-column label="回复内容" width="" prop="content"></el-table-column>
                <el-table-column fixed="right" label="操作" width="150">
                  <template v-slot="scope">
                    <el-button link type="primary" size="small" @click="showModel3Fn(scope.row)">编辑</el-button>
                    <el-button link type="primary" size="small" @click="deleteReplyListRow(scope.row)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
          </div>
          <div class="mgbox">
            <el-form-item class="el-form-item--custom" label="聊天工具栏：">
              <div class="addbtn"><el-button plain type="primary" @click="addRule1()" :disabled="isadd1">新增</el-button></div>
              <el-table :data="tableData.basicConfigDtoList" ref="multipleTable" stripe style="width: 1500px; max-width: 100%">
                <el-table-column label="页面名称" width="180" prop="pageName">
                  <template v-slot="scope">
                    {{ scope.row.pageName }}
                  </template>
                </el-table-column>
                <el-table-column label="logo" min-width="100">
                  <template v-slot="scope">
                    <el-image style="width: 50px; height: 50px" :src="scope.row.logonew" :zoom-rate="1.2" :preview-src-list="[scope.row.logonew]" preview-teleported :initial-index="0" :z-index="3000" fit="cover" />
                  </template>
                </el-table-column>
                <el-table-column label="配置内容" width="300" prop="jumpLink">
                  <template v-slot="scope">
                    {{ scope.row.jumpLink }}
                  </template>
                </el-table-column>
                <el-table-column label="备注" width="300" prop="memo">
                  <template v-slot="scope">
                    {{ scope.row.memo }}
                  </template>
                </el-table-column>
                <el-table-column fixed="right" label="操作" min-width="150">
                  <template v-slot="scope">
                    <el-button link type="primary" size="small" @click="opendata1(scope.row)">{{ scope.row.open ? '禁用' : '启用' }}</el-button>
                    <el-button link type="primary" size="small" @click="editData1(scope.row)">编辑</el-button>
                    <el-button link type="primary" size="small" @click="deleteData1(scope.row.id)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
          </div>

          <div class="mgbox">
            <el-form-item class="el-form-item--custom" label="快捷回复：">
              <div class="addbtn"><el-button plain type="primary" @click="addRule2()" :disabled="isadd2">新增</el-button></div>
              <el-table :data="tableData.quickReplyDtoList" ref="multipleTable" stripe style="width: 1500px; max-width: 100%">
                <el-table-column label="快捷回复" width="1100" prop="contentall">
                  <template v-slot="scope">
                    {{ scope.row.contentall }}
                  </template>
                </el-table-column>
                <el-table-column fixed="right" label="操作" min-width="150">
                  <template v-slot="scope">
                    <el-button link type="primary" size="small" @click="editData2(scope.row)">编辑</el-button>
                    <el-button link type="primary" size="small" @click="deleteData2(scope.row.id)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <div class="mg-pagination-box">
                <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
              </div>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>

    <!--常用功能弹框-->
    <el-dialog v-model="showModel1" title="聊天工具栏配置" width="800px" @close="resetForm(searchFormRef)">
      <el-form ref="searchFormRef" :model="searchForm" :rules="searchDataRules" label-width="100px">
        <el-form-item label="标题" prop="pageName">
          <el-input v-model="searchForm.pageName" clearable placeholder="请输入菜单名称，标题不超过64个汉字" :rows="10" maxlength="64" style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item label="logo" prop="logonew">
          <Upload
            :setting="{
              fileList: fileList,
              size: 2,
              fileType: 1,
              listType: 'picture-card',
              accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
              tip: '仅支持上传png/jpg文件，且不可超过2MB',
              autoUpload: true,
              limit: 1,
            }"
            @change="handleUploadImg($event, 'fileList')"
          ></Upload>
        </el-form-item>
        <el-form-item label="链接" prop="jumpLink">
          <el-input v-model="searchForm.jumpLink" clearable placeholder="填写功能对应的链接内容" :rows="10" style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item label="备注" prop="memo">
          <el-input type="textarea" v-model="searchForm.memo" clearable placeholder="备注说明不对外展示，不超过64个汉字" :rows="4" maxlength="64" style="width: 600px; max-width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="showModel1 = !showModel1">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="submitForm(searchFormRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>

    <!--快捷回复弹框-->
    <el-dialog v-model="showModel2" title="快捷回复" width="800px" @close="resetForm(replyFormRef)">
      <el-form ref="replyFormRef" :model="replyForm" :rules="replyFormRules" label-width="100px">
        <el-form-item label="回复内容：" prop="content">
          <el-input type="textarea" v-model="replyForm.content" clearable placeholder="不超过2000个汉字录入" :rows="10" maxlength="2000" show-word-limit style="width: 600px; max-width: 100%" />
        </el-form-item>
        <el-form-item v-if="replyForm.attachments.length == 0">
          <el-button size="default" type="primary" @click="addAttachments">添加附件</el-button>
        </el-form-item>
        <div class="attachment-list">
          <div class="attachment-item" v-for="(item, index) in replyForm.attachments" :key="index">
            <el-form-item label="附件：" prop="">
              <el-radio-group v-model="replyForm.attachments[index].msgType" @change="handleMsgTypeChange($event, item.msgType)">
                <el-radio v-for="(item2, index2) in attachmentsTpl" :key="index2" :label="item2.msgType">{{ item2.name }}</el-radio>
              </el-radio-group>
              <el-link style="margin-left: 30px" size="default" type="primary" @click="deleteAttachments(index)">删除附件</el-link>
            </el-form-item>
            <template v-if="item.msgType === 1">
              <el-form-item label="图片内容：" prop="files">
                <Upload
                  :setting="{
                    fileList: fileList[index],
                    size: 2,
                    accept: '.jpg,.png,.jpeg,.JPG,.JPEG,.gif',
                    fileType: 1,
                    listType: 'picture',
                    tip: '仅支持PNG\\JPEG\\JPG\\GIF格式，图片大小不超过2mb',
                    autoUpload: true,
                    limit: 1,
                  }"
                  @change="handleUploadImg2($event, item.msgType)"
                ></Upload>
              </el-form-item>
            </template>
            <template v-if="item.msgType === 2">
              <el-form-item label="视频内容：" prop="files">
                <Upload
                  :setting="{
                    fileList: fileList[index],
                    size: 10,
                    accept: '.mp4,.MP4',
                    fileType: 2,
                    tip: '仅支持MP4格式，视频大小不超过10mb',
                    autoUpload: true,
                    limit: 1,
                  }"
                  @change="handleUploadImg2($event, item.msgType)"
                ></Upload>
              </el-form-item>
            </template>
            <template v-if="item.msgType === 3">
              <el-form-item label="文件内容：" prop="files">
                <Upload
                  :setting="{
                    fileList: fileList[index],
                    size: 20,
                    accept: '.doc,.docx,.ppt,.xls,.xlsx,.zip,.rar,.7z',
                    fileType: 1,
                    tip: '可传入word、ppt、excel、压缩文件格式等，不超过20mb',
                    autoUpload: true,
                    limit: 1,
                  }"
                  @change="handleUploadImg2($event, item.msgType)"
                ></Upload>
              </el-form-item>
            </template>
          </div>
        </div>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="showModel2 = !showModel2">取消</el-button>
          <el-button type="primary" :disabled="isSubmitreply" @click="submitreplyForm(replyFormRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
    <!--客服默认回复弹窗-->
    <el-dialog v-model="showModel3" title="默认回复" width="800px" @close="resetForm(replyFormRef2)">
      <el-form ref="replyFormRef2" :model="defaultForm" :rules="replyFormRules" label-width="100px">
        <el-form-item label="回复内容：" prop="content">
          <el-input type="textarea" v-model="defaultForm.content" clearable placeholder="不超过2000个汉字录入" :rows="10" maxlength="2000" show-word-limit style="width: 600px; max-width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button type="primary" plain @click="showModel3 = false">取消</el-button>
          <el-button type="primary" @click="saveDefault(replyFormRef2)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { useRouter, useRoute } from 'vue-router'
import { onMounted, ref, reactive } from 'vue'
import type { FormInstance, FormRules, UploadUserFile } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { getCurrentInstance } from 'vue'
const route = useRoute()
const mallID = ref(route.query.mallID || '0')
const searchFormRef = ref<FormInstance>()
const replyFormRef = ref<FormInstance>()
const replyFormRef2 = ref<FormInstance>()
let fileList: any = ref([])
let showModel1 = ref(false)
let showModel2 = ref(false)
let isadd1 = ref(false)
const isSubmit = ref(false)
const isSubmitreply = ref(false)
import { formatImgUrl } from '@/utils/index'
let tableData = ref({
  basicConfigDtoList: [],
  quickReplyDtoList: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

let searchForm: any = reactive({
  id: 0,
  mallId: '',
  pageName: '',
  jumpLink: '',
  memo: '',
  logonew: '',
})
const searchDataRules = reactive<FormRules>({
  pageName: [{ required: true, message: '请输入菜单名称', trigger: 'blur' }],
  logonew: [{ required: true, message: '请上传logo', trigger: ['change', 'blur'] }],
  jumpLink: [{ required: true, message: '请输入链接', trigger: 'blur' }],
  memo: [{ required: true, message: '请输入备注说明', trigger: 'blur' }],
})

const replyFormRules = reactive<FormRules>({
  content: [{ required: true, message: '请输入回复内容', trigger: 'blur' }],
  files: [{ required: true, message: '请上传文件', trigger: ['change', 'blur'] }],
})

const copyattachments = ref([])

let replyForm: any = reactive({
  content: '',
  attachments: [],
})

// 模板
let attachmentsTpl = reactive([
  {
    msgType: 1,
    name: '图片',
    data: {
      msgType: 1,
      fileUrl: '',
    },
  },
  {
    msgType: 2,
    name: '视频',
    data: {
      msgType: 2,
      fileUrl: '',
    },
  },
  {
    msgType: 3,
    name: '文件',
    data: {
      msgType: 3,
      fileUrl: '',
    },
  },
])

onMounted(() => {
  getKfAccount()
})

//获取基础配置
const getKfAccount = async () => {
  const res: any = await getInfoApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    const result = res?.data ? res.data : {}

    if (result?.quickReplyDtoList.length > 0) {
      result?.quickReplyDtoList.map((item) => {
        if (item?.attachments.length > 0) {
          // 处理表格中的内容展示
          const alist = item.attachments.filter((citem) => {
            return citem.type == 1
          })
          const blist = item.attachments.filter((citem) => {
            return citem.type == 2
          })
          const clist = item.attachments.filter((citem) => {
            return citem.type == 3
          })

          if (alist.length > 0) {
            const a1 = alist.map((aitem) => aitem.fileUrl).join('，')
            item.afilenames = ' 图片：' + a1 + '；'
          } else {
            item.afilenames = ''
          }

          if (blist.length > 0) {
            const b1 = blist.map((bitem) => bitem.fileUrl).join('，')
            item.bfilenames = ' 视频：' + b1 + '；'
          } else {
            item.bfilenames = ''
          }

          if (clist.length > 0) {
            const c1 = clist.map((citem) => citem.fileUrl).join('，')
            item.cfilenames = ' 文件：' + c1 + '；'
          } else {
            item.cfilenames = ''
          }

          item.contentall = item.content + '；' + item.afilenames + item.bfilenames + item.cfilenames

          let list: any = []
          if (item.fileUrl) {
            list.push({
              name: '文件',
              url: item.fileUrl,
            })
          } else if (item.linkPicUrl) {
            list.push({
              name: '文件',
              url: item.linkPicUrl,
            })
          } else {
            list = []
          }
          fileList.value = list
        } else {
          item.contentall = item.content
        }
      })
    }
    if (result?.basicConfigDtoList.length > 0) {
      result?.basicConfigDtoList.map((item) => {
        item.logonew = formatImgUrl(item.logo, 50, 50)
      })
    }
    isadd1.value = result?.basicConfigDtoList.length >= 8 ? true : false
    tableData.value.totalCount = result?.quickReplyDtoList.length
    Object.assign(tableData.value, result)
  }
}

// 新增常规
const addRule1 = () => {
  if (isadd1.value) return
  showModel1.value = true
  Object.assign(searchForm, {
    id: 0,
    mallId: '',
    pageName: '',
    memo: '',
    jumpLink: '',
    logonew: '',
  })
  fileList.value = []
}

// 编辑常用功能
const editData1 = (row: any) => {
  Object.assign(searchForm, {
    id: row.id,
    mallId: row.mallId,
    pageName: row.pageName,
    memo: row.memo,
    jumpLink: row.jumpLink,
    logonew: row.logonew,
    logobase: row.logo,
  })
  console.log('searchForm', searchForm)
  fileList.value = [
    {
      name: '图片',
      url: row.logonew,
    },
  ]
  showModel1.value = true
}

// 删除常用功能
const deleteData1 = async (id: any) => {
  const res: any = await deleteApi({
    id,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    getKfAccount()
  }
}

// 启用功能
const opendata1 = async (row: any) => {
  let postData = {
    id: row.id,
    mallId: row.mallId,
    pageName: row.pageName,
    memo: row.memo,
    jumpLink: row.jumpLink,
    logo: row.logo,
    open: !row.open,
    configType: 100,
  }
  console.log('postData', postData)
  const res: any = await openApi({
    ...postData,
  })
  if (res.bizCode === 1) {
    if (row.open) {
      ElMessage({
        message: '禁用成功',
        type: 'success',
      })
    } else {
      ElMessage({
        message: '启用成功',
        type: 'success',
      })
    }

    getKfAccount()
  }
}

// 添加附件
const addAttachments = () => {
  replyForm.attachments.push({
    msgType: 1,
    fileUrl: '',
  })
  fileList.value.push([])
}

// 删除附件
const deleteAttachments = (index: number) => {
  fileList.value.splice(index, 1)
  replyForm.attachments.splice(index, 1)
}

// 切换附件选项
const handleMsgTypeChange = (e: any, index: number) => {
  //筛选出上传了值的数据
  const findItem = attachmentsTpl.find((item2) => {
    return item2.type == replyForm.attachments[0].msgType
  })

  if (findItem) {
    replyForm.attachments[0] = JSON.parse(JSON.stringify(findItem.data))
  } else {
    fileList.value = []
    replyForm.attachments[0] = { msgType: index, fileUrl: '' }
  }
}

// 新增快捷回复
const addRule2 = () => {
  showModel2.value = true
  Object.assign(replyForm, {
    content: '',
    attachments: [],
    id: 0,
  })
  fileList.value = []
}

// 编辑快捷回复
const editData2 = (row: any) => {
  Object.assign(replyForm, {
    id: row.id,
    content: row.content,
    attachments: row.attachments,
  })

  row.attachments.forEach((item) => {
    item.msgType = item.type
  })
  let list: any = []
  if (row.attachments?.length) {
    for (let i = 0, length = row.attachments.length; i < length; i++) {
      if (row.attachments[i].fileUrl) {
        list[i] = [
          {
            name: '文件',
            url: row.attachments[i].fileUrl,
          },
        ]
      } else if (row.attachments[i].linkPicUrl) {
        list[i] = [
          {
            name: '文件',
            url: row.attachments[i].linkPicUrl,
          },
        ]
      } else {
        list[i] = []
      }
      fileList.value = list
    }
  } else {
    fileList.value = []
  }
  showModel2.value = true
}

// 删除快捷回复
const deleteData2 = async (id: any) => {
  const res: any = await deleteQuickReplyApi({
    id,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    getKfAccount()
  }
}

// 点击上传图片
const handleUploadImg = (e: any, type: string) => {
  if (e.length) {
    searchForm.logonew = e[0].url
    searchForm.logobase = e[0].filePath
    searchDataRules.logo = e[0].url
  } else {
    fileList.value = []
    searchForm.logonew = ''
  }
}
//快捷回复里的上传图片
const handleUploadImg2 = (e: any, type: number) => {
  const item = replyForm.attachments[0]
  if (e.length) {
    if (item.hasOwnProperty('fileUrl')) {
      item.fileUrl = e[0].url
    } else if (item.hasOwnProperty('linkPicUrl')) {
      item.linkPicUrl = e[0].url
    }
    copyattachments.value = [
      {
        type: type,
        name: e[0].name,
        url: e[0].url,
      },
    ]
    fileList.value[0] = [
      {
        name: '文件',
        url: e[0].url,
      },
    ]
    replyForm.attachments[0] = { msgType: type, fileUrl: e[0].url }
    replyFormRules.files = e[0].url
  } else {
    fileList.value[0] = []
    if (item.hasOwnProperty('fileUrl')) {
      item.fileUrl = ''
    } else if (item.hasOwnProperty('linkPicUrl')) {
      item.linkPicUrl = ''
    }
  }
}

// 确定
const submitForm = async (formEl: any) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

// 提交新增常用功能
const submitFormData = async () => {
  if (isSubmit.value) return
  isSubmit.value = true

  try {
    const param = new FormData()
    param.append('mallId', mallID.value)
    param.append('pageName', searchForm.pageName)
    param.append('jumpLink', searchForm.jumpLink)
    param.append('memo', searchForm.memo)
    param.append('logo', searchForm.logobase)
    if (searchForm.id) {
      // 修改
      param.append('id', searchForm.id)
      console.log('param', param)
      const res: any = await addOrUpdateApi(param)
      if (res.bizCode === 1) {
        showModel1.value = false
        ElMessage({
          message: '修改成功',
          type: 'success',
        })
        getKfAccount()
      }
    } else {
      // 新增
      param.append('type', '2')
      const res: any = await addOrUpdateApi(param)
      if (res.bizCode === 1) {
        showModel1.value = false
        ElMessage({
          message: '新增成功',
          type: 'success',
        })
        getKfAccount()
      }
    }
  } catch (e) {}

  isSubmit.value = false
}

// 提交快捷回复
const submitreplyForm = async (formEl: any) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitreplyFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submitreplyFormData = async () => {
  if (isSubmitreply.value) return
  isSubmitreply.value = true
  let subobj = {
    mallId: mallID.value,
    content: replyForm.content,
  }
  replyForm.attachments.forEach((item) => {
    item.type = item.msgType
  })
  let postData = {}
  try {
    if (replyForm.id) {
      // 修改
      postData = { ...subobj, id: replyForm.id, attachments: replyForm.attachments }
      const res: any = await saveQuickReplyApi(postData)
      if (res.bizCode === 1) {
        showModel2.value = false
        ElMessage({
          message: '修改成功',
          type: 'success',
        })
        getKfAccount()
      }
    } else {
      // 新增
      postData = {
        ...subobj,
        type: 2,
        id: 0,
        attachments: replyForm.attachments,
      }
      const res: any = await saveQuickReplyApi(postData)
      if (res.bizCode === 1) {
        showModel2.value = false
        ElMessage({
          message: '新增成功',
          type: 'success',
        })
        getKfAccount()
      }
    }
  } catch (e) {}

  isSubmitreply.value = false
}

const resetForm = (formEl: any) => {
  if (!formEl) return
  formEl.resetFields()
  getKfAccount()
}

// 翻页
const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getKfAccount()
}
// 客服默认回复
let defaultReplyList = ref([])
let getKfList = async () => {
  const res: any = await getDefaultReplyList({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    defaultReplyList.value = res.data
  }
}
let showModel3 = ref(false)
let defaultForm = ref({
  content: '',
  desc: '',
  scene: 0,
})
let showModel3Fn = (row: any) => {
  showModel3.value = true
  defaultForm.value = {
    content: row.content,
    desc: row.desc,
    scene: row.scene,
  }
}
let deleteReplyListRow = async (row: any) => {
  let data = {
    mallId: mallID.value,
    scene: row.scene,
  }
  let res: any = await deleteKfConfig(data)
  if (res.bizCode == 1) {
    ElMessage({
      message: '删除成功',
      type: 'success',
    })
    getKfList()
  } else {
    ElMessage({
      message: res.msg,
      type: 'error',
    })
  }
}
let saveDefault = async (formEl: any) => {
  if (!formEl) return
  await formEl.validate((valid: any, fields: any) => {
    if (valid) {
      let data = {
        mallId: mallID.value,
        content: defaultForm.value.content,
        desc: defaultForm.value.desc,
        scene: defaultForm.value.scene,
      }
      defaultReplySave(data).then((res) => {
        if (res && res.bizCode == 1) {
          ElMessage.success('保存成功')
          showModel3.value = false
          getKfList()
        } else {
          ElMessage.error('保存失败')
        }
      })
    } else {
      console.log('error submit!', fields)
    }
  })
}
getKfList()
</script>
<style lang="scss" scoped>
.mgsearchtit {
  margin-left: 40px;
  white-space: nowrap;
}

.mgbox {
  margin: 50px 0 50px 20px;

  .addbtn {
    margin-bottom: 20px;
  }
}
</style>
