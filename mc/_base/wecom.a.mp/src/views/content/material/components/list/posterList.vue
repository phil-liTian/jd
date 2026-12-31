<template>
  <div>
    <!-- 查询条件 -->
    <div class="mg-search-box">
      <el-form ref="searchFormRef" label-width="120px" size="large" :model="form" class="search-form">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="素材名称" prop="name">
              <el-input v-model="form.name" placeholder="" clearable></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="图片分类" prop="category">
              <el-select v-model="form.category" style="width: 100%" clearable>
                <el-option v-for="(item, index) in categorys" :key="index" :value="item.value" :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="default" plain type="primary" @click="handleSearch()" :icon="Search">查询</el-button>
          <el-button size="default" plain type="default" @click="resetForm(searchFormRef)">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <!-- 操作按钮 -->
    <div class="mg-operation-box">
      <el-dropdown placement="bottom-start" v-if="checkPermission(qyPermisstion.MaterialEdit)">
        <el-button plain type="primary">添加素材</el-button>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item @click="handleAdd"><el-icon><Upload /></el-icon>从本地上传</el-dropdown-item>
            <el-dropdown-item @click="handleSelectTpl"><el-icon><Operation /></el-icon>使用模板设计</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
    <!-- 数据表格 -->
    <div class="mg-result-box" v-loading="table.listLoading">
      <div v-if="table.pageData.length" class="list">
        <div v-for="(item, index) in table.pageData" :key="index" class="list-item">
          <div class="item-pic">
            <el-image :src="formatImgUrl(item.content, 'undefined', 'undefined', 1, 50, '_raw')" fit="contain" />
          </div>
          <span class="item-text ellipsis">{{ item.name }}</span>
          <span class="item-brage">{{ categorys.find(categoryItem => categoryItem.value === item.category)?.label }}</span>
          <div class="item-mask">
            <div class="mask-main">
              <div class="main-title ellipsis">{{ item.name }}</div>
              <div class="main-btn">
                <el-button v-if="checkPermission(qyPermisstion.MaterialEdit)" type="primary" class="btn-confirm" @click="handleEdit(item)">编辑</el-button>
                <el-button class="btn-cancel" @click="handleDownload(item)">下载</el-button>
              </div>
            </div>
            <span v-if="checkPermission(qyPermisstion.MaterialEdit)" class="mask-del" @click="handleDel(item)">
              <el-icon><DeleteFilled /></el-icon>
            </span>
          </div>
        </div>
      </div>
      <el-empty v-else description="暂无素材" />
    </div>

    <!-- 选择模板组件 -->
    <selectTpl ref="selectTplRef" :mallId="mallId" :type="props.type" @ok="handleSearch()" />

    <!-- 本地上传组件 -->
    <localUpload ref="localUploadRef" :mallId="mallId" :type="props.type" @ok="handleSearch()" />
  </div>
</template>

<script lang="ts" setup>
import { reactive, onMounted, ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage, ElMessageBox, FormInstance } from 'element-plus'
import { Search, Upload, Operation, DeleteFilled } from '@element-plus/icons-vue'
import { getMaterialListApi, delMaterialApi, updateMaterialApi, authorizedCodeApi, useCertApi } from '@/api/wecom/content'
import { categorys } from '../../util/index'
import selectTpl from '../selectTpl.vue'
import localUpload from '../localUpload.vue'
import { formatImgUrl, uploadSuccess } from '@/utils/index'
import { createTemplateEditor } from '@gaoding/editor-sdk';

interface Props {
  type: number
}
const props = withDefaults(defineProps<Props>(), {})

const router = useRouter()
const route = useRoute()
const store = useStore()

// 项目ID
const mallId = route.query.mallID ? parseInt(route.query.mallID as string) : undefined
const searchFormRef = ref<FormInstance>()
// 查询条件
const form = reactive({
  name: '',
  category: '',
})
// 表格对象
const table = reactive({
  pageIndex: 1,
  pageSize: 10,
  total: 0,
  pageData: [],
  listLoading: false,
})
// 选择模板弹窗组件ref
const selectTplRef = ref<InstanceType<typeof selectTpl>>()
// 本地上传弹窗组件ref
const localUploadRef = ref<InstanceType<typeof localUpload>>()
// 记录当前编辑的数据
let currEditData: any = null

// 初始化稿定SDK
const initGaoding = () => {
  const editor = createTemplateEditor({
    appId: 'ERQZKK683882',
    async authorize() {
      const res: any = await authorizedCodeApi({ mallId })
      return res.data.code
    },
    async getUseRightCert(info: { appId: string; abilityCode: string; workId: string; }) {
      const para: any = {}
      para.mallId = mallId
      para.abilityCode = info.abilityCode
      para.worksId = info.workId
      const res: any = await useCertApi(para)
      return res.data.use_cert
    }
  });

  /**
   * 无稿定ID的编辑时，监听画布渲染好后渲染手动上传的图片
   */
  editor.onTemplateLoad(() => {
    if (!currEditData.gdid) {
      const { url, width, height } = currEditData.picOpts
      editor.canva?.addImage(
        url,
        {
          width,
          height
        }
      )
    }
  })

  // 监听稿定点击保存按钮
  editor.onSave(async ({ files, workId, type, title }) => {
    // 关闭稿定编辑器
    editor.close();
    // 将文件存储到自己的文件服务器上
    const blob = files[0];
    const file = new File([blob], `${title}.${type}`, {
      type: blob.type,
      lastModified: Date.now()
    });
    const uploadRes = await uploadSuccess({ file }, { size: 10 })

    // 修改
    const para: any = {}
    para.mallId = mallId
    para.type = props.type
    para.id = currEditData.id
    para.name = currEditData.name
    para.category = currEditData.category
    para.gdid = workId
    para.content = uploadRes.path
    const updateRes: any = await updateMaterialApi(para)
    if (updateRes.bizCode === 1) {
      handleSearch()
      ElMessage({
        type: 'success',
        message: '修改成功',
      })
    } else {
      ElMessage({
        type: 'error',
        message: updateRes.msg,
      })
    }
  })

  return editor
}

/**
 * 查询列表数据
 */
const handleSearch = async (pageIndex = 1) => {
  table.listLoading = true

  const para: any = {}
  para.mallId = mallId
  para.type = props.type
  para.pageIndex = table.pageIndex = pageIndex
  para.pageSize = 999 // 暂时写死最大值，全量查询不分页
  // 查询表单数据
  const { name, category } = form
  para.name = name
  para.category = category
  const res: any = await getMaterialListApi(para)

  table.listLoading = false
  if (res.bizCode === 1) {
    table.pageData = res.data?.data || []
    table.total = res.data?.totalCount || 0
  }
}

/**
 * 重置
 */
const resetForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  handleSearch()
}

/**
 * 新增
 */
const handleAdd = () => {
  if (localUploadRef.value) {
    localUploadRef.value.handleOpen()
  }
}

/**
 * 选择模板
 */
const handleSelectTpl = () => {
  if (selectTplRef.value) {
    selectTplRef.value.handleOpen()
  }
}

/**
 * 编辑
 */
const handleEdit = (row: any) => {
  // 记录正在编辑的数据
  currEditData = { ...row }
  const { gdid, content } = row
  if (gdid) { // 存在稿定ID说明是通过稿定创建的素材，那么直接打开稿定修改设计
    initGaoding().editDesign({
      // 作品id
      id: gdid,
    })
  } else { // 无稿定ID说明是手动上传的图片，通过稿定创建画布进行编辑
    const url = formatImgUrl(content, 'undefined', 'undefined', 1, 100, '_raw')
    const image = new Image()
    image.onload = function () {
      const width = image.width
      const height = image.height
      currEditData.picOpts = {
        url,
        width,
        height,
      }
      initGaoding().createDesign({
        size: {
          width,
          height,
        },
        fileTypes: ['jpg', 'png', 'gif']
      })
    }
    image.src = url
  }
}

/**
 * 删除
 */
const handleDel = (row: any) => {
  const { id } = row
  ElMessageBox.confirm(`删除该素材后不可恢复`, '提示', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(async () => {
    const para: any = {}
    para.mallId = mallId
    para.id = id
    para.status = 0
    const res: any = await delMaterialApi(para)
    if (res.bizCode === 1) {
      handleSearch()
      ElMessage({
        type: 'success',
        message: '删除成功',
      })
    } else {
      ElMessage({
        type: 'error',
        message: res.msg,
      })
    }
  })
}

/**
 * 下载
 */
const handleDownload = (row: any) => {
  const { content, name } = row
  const image = new Image()
  // 解决跨域 Canvas 污染问题
  // crossorigin 是HTML5中新增的<img>标签属性
  // crossorigin属性有两个值可选：
  // anonymous:如果使用这个值的话就会在请求中的header中的带上origin属性，但请求不会带上cookie和其他的一些认证信息。
  // use-credentials:这个同时会在跨域请求中带上cookie和其他的一些认证信息。在使用这两个值时都需要server端在response的header中带上Access-Control-Allow-Credentials属性。可以通过server的配置文件来开启这个属性：server开启Access-Control-Allow-Credentials
  image.setAttribute('crossOrigin', 'anonymous')
  image.onload = function () {
    const canvas = document.createElement('canvas')
    canvas.width = image.width
    canvas.height = image.height
    const context = canvas.getContext('2d')
    context?.drawImage(image, 0, 0, image.width, image.height)
    const url = canvas.toDataURL('image/png')
    // 生成一个a元素
    const a = document.createElement('a')
    // 创建一个单击事件
    const event = new MouseEvent('click')
    // 将a的download属性设置为我们想要下载的图片名称，若name不存在则使用‘下载图片名称’作为默认名称
    a.download = name
    // 将生成的URL设置为a.href属性
    a.href = url
    // 触发a的单击事件
    a.dispatchEvent(event);
  }
  image.src = formatImgUrl(content, 'undefined', 'undefined', 1, 100, '_raw')
}

onMounted(() => {
  handleSearch()
})
</script>
<style scoped lang="scss">
.list {
  overflow: hidden;
  .list-item {
    box-sizing: border-box;
    width: 256px;
    padding: 12px 12px 18px;
    margin: 0 16px 16px 0;
    float: left;
    position: relative;
    background: #FFFFFF;
    border: 1px solid rgba(220,223,230,0.50);
    border-radius: 4px;
    overflow: hidden;
    &:hover {
      .item-mask {
        display: block;
      }
    }
    .item-pic {
      box-sizing: border-box;
      display: flex;
      height: 144px;
      padding: 12px;
      justify-content: center;
      align-items: center;
      background: #F5F5F5;
      border-radius: 3px;
      margin-bottom: 12px;
      .el-image {
        display: block;
        width: 100%;
        height: 100%;
      }
    }
    .item-text {
      display: block;
      text-align: center;
      line-height: 18px;
      font-size: 14px;
      color: #303133;
    }
    .item-brage {
      padding: 4px;
      font-size: 12px;
      color: #606266;
      background: #FFFFFF;
      border: 1px solid rgba(151,151,151,0.08);
      border-radius: 3px;
      position: absolute;
      left: 20px;
      top: 20px;
    }
    .item-mask {
      display: none;
      width: 100%;
      height: 100%;
      position: absolute;
      left: 0;
      top: 0;
      .mask-main {
        box-sizing: border-box;
        width: 100%;
        padding: 12px;
        background: #FFFFFF;
        box-shadow: 0 -4px 4px 0 rgba(0,0,0,0.04);
        position: absolute;
        left: 0;
        bottom: 0;
        .main-title {
          text-align: center;
          line-height: 18px;
          font-size: 14px;
          color: #303133;
          margin-bottom: 12px;
        }
        .main-btn {
          display: flex;
          justify-content: space-between;
          align-items: center;
          .btn-confirm {
            width: 142px;
          }
          .btn-cancel {
            width: 80px;
          }
        }
      }
      .mask-del {
        display: flex;
        width: 16px;
        height: 16px;
        justify-content: center;
        align-items: center;
        background: rgba(0,0,0,0.60);
        cursor: pointer;
        position: absolute;
        right: 0;
        top: 0;
        .el-icon {
          font-size: 10px;
          color: #FFFFFF;
        }
      }
    }
  }
}
</style>
