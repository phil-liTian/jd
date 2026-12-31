<template>
    <el-row :gutter="20">
      <!-- 左侧分类树 -->
      <el-col :span="9">
        <el-card class="category-tree-card">
          <template #header>
            <div class="card-header">
              <span>聚合分类</span>
              <el-button link :icon="Refresh" @click="refreshTree" />
            </div>
          </template>

          <!-- 操作按钮 -->
          <el-space wrap style="margin-bottom: 8px;">
            <el-button v-if="checkEditPermission" type="primary" size="small" :icon="Plus" @click="addCategory">
              分类
            </el-button>
            <el-button v-if="checkEditPermission" type="primary" size="small" :icon="Plus" @click="addItem">
              商品
            </el-button>
            <el-button type="success" size="small" :icon="ArrowUp" @click="moveUpNode">
              上移
            </el-button>
            <el-button type="success" size="small" :icon="ArrowDown" @click="moveDownNode">
              下移
            </el-button>
            <el-button v-if="!isPcl" type="danger" size="small" :icon="Delete" @click="deleteNode">
              删除
            </el-button>
          </el-space>

          <!-- 分类树 -->
          <el-tree ref="treeRef" :data="categoryTree" :props="treeProps" node-key="id" highlight-current
            :expand-on-click-node="false" :default-expand-all="false" @node-click="handleNodeClick">
            <template #default="{ node, data }">
              <span class="tree-node-label">
                <el-checkbox v-if="data.level === 2 && !data.nocheck" :model-value="data.checked"
                  @change="(val: any) => handleNodeCheck(data, val as boolean)" @click.stop />
                <span :title="node.label">{{ node.label }}</span>
              </span>
            </template>
          </el-tree>
        </el-card>
      </el-col>

      <!-- 右侧编辑区域 -->
      <el-col :span="15">
        <el-card v-if="showEditHeader" class="edit-card">
          <template #header>
            <span>{{ editTitle }}</span>
          </template>

          <!-- 分类编辑表单 -->
          <div v-if="editType === 'category'">
            <el-form ref="categoryFormRef" :model="categoryForm" :rules="categoryRules" label-width="120px">
              <el-form-item label="标题" prop="Name">
                <el-input v-model="categoryForm.Name" placeholder="请输入标题" maxlength="15" show-word-limit
                  style="width: 400px" />
              </el-form-item>

              <el-form-item label="内容类型" prop="ContentType">
                <el-select v-model="categoryForm.ContentType" placeholder="请选择内容类型" style="width: 400px"
                  :disabled="categoryForm.ID > 0" @change="handleContentTypeChange">
                  <el-option label="请选择" :value="0" />
                  <el-option v-for="item in contentTypeOptions" :key="item.value" :label="item.label"
                    :value="item.value" />
                </el-select>
              </el-form-item>

              <el-form-item v-if="showLinkAddress" label="链接地址">
                <el-input v-model="linkAddress" readonly style="width: 400px">
                  <template #append>
                    <el-button :icon="CopyDocument" @click="copyLink">复制</el-button>
                  </template>
                </el-input>
              </el-form-item>

              <el-form-item v-if="categoryForm.ContentType === 1" label="首页展示">
                <el-switch v-model="categoryForm.IsDisplayOnIndex" @change="handleIndexDisplayChange" />
              </el-form-item>

              <el-form-item v-if="categoryForm.IsDisplayOnIndex && categoryForm.ContentType === 1" label="展示数量">
                <el-input-number v-model="categoryForm.DisplayOnIndexCount" :min="2" :max="64" />
                <el-text type="danger" size="small" style="margin-left: 10px">开启后会直接展示在首页，建议精选商品全部配置好后再开启。</el-text>
              </el-form-item>

              <el-form-item v-if="categoryForm.ContentType === 1" label="显示方式" prop="DisplayType">
                <el-select v-model="categoryForm.DisplayType" placeholder="请选择显示方式" style="width: 400px"
                  @change="handleDisplayTypeChange">
                  <el-option label="请选择" :value="0" />
                  <el-option v-for="item in displayTypeOptions" :key="item.value" :label="item.label"
                    :value="item.value" />
                </el-select>
              </el-form-item>

              <el-form-item v-if="categoryForm.DisplayType && categoryForm.ContentType === 1">
                <el-image v-if="getDisplayTypeImage(categoryForm.DisplayType)"
                  :src="getDisplayTypeImage(categoryForm.DisplayType)"
                  style="categoryForm.DisplayType === 2 ? 'width: 400px; height: 100px' : ' width: 200px; height: 200px"
                  :preview-src-list="[getDisplayTypeImage(categoryForm.DisplayType)]" />
              </el-form-item>

              <el-form-item v-if="categoryForm.ContentType === 1" label="上传装饰图">
                <mcCropper :options="decorateImageOptions" @submit="handleDecorateImageSubmit"
                  :key="decorateImageOptions.initImgUrl" />
                <!-- <el-text type="danger" size="small">图片尺寸限制：640*640；图片格式支持：PNG、GIF；最大支持1M</el-text> -->
              </el-form-item>

              <el-form-item>
                <el-button v-if="checkEditPermission && !isMallClickPCL" type="primary"
                  @click="saveCategory">保存</el-button>
                <el-button v-if="checkDeletePermission && categoryForm.ID > 0 && !isMallClickPCL" type="danger"
                  @click="deleteCategory">删除</el-button>
              </el-form-item>
            </el-form>
          </div>

          <!-- 商品编辑表单 -->
          <div v-if="editType === 'product'">
            <el-form ref="productFormRef" :model="productForm" :rules="productRules" label-width="120px">
              <el-form-item v-if="productForm.ID === 0">
                <el-button type="primary" size="large" @click="openProductSelectModal">导入商品</el-button>
              </el-form-item>

              <el-form-item label="商品编码">
                <el-text>{{ productForm.Code }}</el-text>
              </el-form-item>

              <el-form-item label="商品名称">
                <el-text>{{ productForm.Name }}</el-text>
              </el-form-item>

              <el-form-item v-if="productForm.ContentType === 1" label="市场价">
                <el-text>{{ productForm.MarketPrice }}</el-text>
              </el-form-item>

              <el-form-item v-if="productForm.ContentType === 1" label="价格">
                <el-text>{{ productForm.Price }}</el-text>
              </el-form-item>

              <el-form-item v-if="productForm.ContentType === 1" label="积分">
                <el-text>{{ productForm.Point }}</el-text>
              </el-form-item>

              <el-form-item label="首页展示">
                <el-switch v-model="productForm.IsDisplayOnIndex" @change="handleProductIndexDisplayChange" />
              </el-form-item>

              <el-form-item label="标题" prop="Title">
                <el-input v-model="productForm.Title" maxlength="20" placeholder="请输入标题" style="width: 400px" />
              </el-form-item>

              <el-form-item label="图片" prop="Photo">
                <mcCropper :options="productImageOptions" @submit="handleProductImageSubmit"
                  :key="productImageOptions.initImgUrl" />
                <!-- <el-text type="danger" size="small">图片格式支持：PNG、JPG、GIF、JPEG、BMP；最大支持1M</el-text> -->
              </el-form-item>

              <el-form-item v-if="showSysFunction && productForm.Type === 2" label="跳转链接">
                <System @select="handleSysFunctionSelect" />
              </el-form-item>

              <el-form-item>
                <el-button v-if="checkEditPermission && !isMallClickPCL" type="primary"
                  @click="saveProduct">保存</el-button>
                <el-button v-if="checkDeletePermission && productForm.ID > 0 && !isMallClickPCL" type="danger"
                  @click="deleteProduct">删除</el-button>
              </el-form-item>
            </el-form>
          </div>
        </el-card>
      </el-col>
    </el-row>
    <!-- 商品选择弹窗组件 -->
    <ChosenProductSelect
      v-model="productSelectVisible"
      :mall-id="store.getters.mallId"
      :is-pcl="isPcl"
      :content-type="categoryForm.ContentType"
      :category-id="productForm.CategoryID"
      :category-name="productForm.CategoryName"
      @confirm="handleProductSelectConfirm"
    />
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  Search, Refresh, RefreshLeft, Edit, Download, Delete,
  View, Plus, CopyDocument, Setting, Upload, ArrowUp, ArrowDown
} from '@element-plus/icons-vue'
import * as API from './api'
import type {
  CategoryTreeNode,
  CategoryForm,
  ProductForm,
} from './etypes'
import { ContentType, DisplayType, ItemType } from './etypes'
import System from '@/components/System/index.vue'
import ChosenProductSelect from './components/ChosenProductSelect.vue'
import store from '@/store'
import checkPermission from '@/utils/permission'
import { formatImgUrl } from '@/utils/img'
import { mcCropper } from 'mc_cropper_v3'

// 获取路由参数判断是否为PCL模式
const route = useRoute()
const isPcl = computed(() => route.query.ispcl === '1')

// 权限检查
const checkEditPermission = computed(() => {
  return checkPermission(isPcl.value ? 'PCL_ProductChosenCategoryList' : 'ProductChosenCategoryEdit')
})
const checkDeletePermission = computed(() => {
  return checkPermission(isPcl.value ? 'PCL_CustomerCategoryChosenEdit' : 'ProductChosenCategoryDelete')
})
const isSelfCreated = computed(() => !isPcl.value)

// 最大分类层级
const maxNodeLevel = 1
// 是否为商场层选中公共库分类/商品
const isMallClickPCLCategory = ref(false)
const isMallClickPCL = ref(false)

// 分类树相关
const treeRef = ref()
const categoryTree = ref<CategoryTreeNode[]>([])
const treeProps = {
  children: 'children',
  label: 'name'
}
const selectedNode = ref<CategoryTreeNode | null>(null)
const nodeLevel = ref(0)

// 编辑区域相关
const showEditHeader = ref(false)
const editTitle = ref('')
const editType = ref<'category' | 'product'>('category')

// 分类表单
const categoryFormRef = ref()
const categoryForm = reactive<CategoryForm>({
  ID: 0,
  Name: '',
  ContentType: 0 as ContentType | number,
  ParentID: 0,
  IsDisplayOnIndex: false,
  DisplayOnIndexCount: 8,
  DisplayType: 0 as DisplayType | number,
  Photo_Decorate: '',
  ProductSource: isPcl.value ? 1 : 0,
  MallID: store.getters.mallId,
  oldDisplayType: 0
})

const categoryRules = {
  Name: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
  ContentType: [{ required: true, message: '请选择内容类型', trigger: 'change' }],
  DisplayType: [{ required: true, message: '请选择显示方式', trigger: 'change' }]
}

// 商品表单
const productFormRef = ref()
const productForm = reactive<ProductForm>({
  ID: 0,
  ItemID: 0,
  CategoryID: 0,
  Code: '',
  Name: '',
  Price: 0,
  MarketPrice: 0,
  Point: 0,
  Photo: '',
  Title: '',
  IsDisplayOnIndex: false,
  CategoryName: '',
  ProductSource: isPcl.value ? 1 : 0,
  ContentType: 0 as ContentType | number,
  Type: 0 as ItemType | number,
  MallID: store.getters.mallId
})

const productRules = {
  Title: [{ required: true, message: '请输入标题', trigger: 'blur' }],
  Photo: [{ required: true, message: '请上传图片', trigger: 'change' }]
}

// 选项相关
const contentTypeOptions = ref<{ label: string; value: number }[]>([
  { label: '商品', value: 1 },
  { label: '品牌', value: 2 }
])
const displayTypeOptions = ref<{ label: string; value: number; photo?: string }[]>([
  { label: '矩阵风格', value: 1, photo: `${config.pic}/mc/74b4263b-cc7c-4b68-af5a-159011390fba_133x1_3_0_0.png` },
  { label: '图文风格', value: 2, photo: `${config.pic}/mc/fbae277f-a452-474f-94e2-4d312b9256af_248x1_3_0_0.png` },
  // { label: '大图', value: 3, photo: `${config.pic}/mc/dd4f3aec-bacd-4b68-b8b9-92b3e355406a_248x1_3_0_0.jpg}` },
])
const displayTypePhotoDict = ref<Record<number, string>>({})

// 链接地址
const showLinkAddress = ref(false)
const linkAddress = ref('')

// 跳转内容配置
const showSysFunction = ref(false)
const sysfunctionData = ref<any>(null)

// 商品选择弹窗
const productSelectVisible = ref(false)

// 内容类型字典
const contentTypeDict: Record<number, string> = {
  1: '商品',
  2: '品牌'
}

// mcCropper 配置 - 装饰图
const decorateImageOptions = ref({
  uploadType: 'topBottom',
  content: '建议尺寸：640*640px，1MB以内，PNG/GIF格式',
  maxSize: 1,
  autoCrop: true,
  autoCropWidth: 640,
  autoCropHeight: 640,
  fixedNumber: [640, 640],
  initImgUrl: '',
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`

})

// mcCropper 配置 - 商品图片
const productImageOptions = ref({
  uploadType: 'topBottom',
  content: '图片格式支持：PNG、JPG、GIF、JPEG、BMP；最大支持1M',
  maxSize: 1,
  autoCrop: false,
  initImgUrl: '',
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`
})

// 装饰图裁剪回调
const handleDecorateImageSubmit = (e: any) => {
  categoryForm.Photo_Decorate = e.fullPath
  decorateImageOptions.value.initImgUrl = e.fullPath
}

// 商品图片裁剪回调
const handleProductImageSubmit = (e: any) => {
  productForm.Photo = e.fullPath
  productImageOptions.value.initImgUrl = e.fullPath
}

// 获取分类树
// 用于刷新后恢复展开状态的临时变量
let restoreNodeId = ''
let expandedCategoryIds: string[] = []

const getCategoryTree = async () => {
  try {
    // 并行调用两个API
    const [categoryRes, productRes]: any = await Promise.all([
      isPcl.value
        ? API.GetCategoryListPCLAPI(store.getters.mallId)
        : API.GetCategoryListAPI(store.getters.mallId),
      isPcl.value
        ? API.GetProductListPCLAPI(store.getters.mallId)
        : API.GetProductListAPI(store.getters.mallId)
    ])

    if (categoryRes.Code !== 1) {
      ElMessage.error(categoryRes.Message || '获取分类列表失败')
      return
    }

    const categoryList = categoryRes.Data || []
    const productList = productRes.Code === 1 ? (productRes.Data || []) : []

    // 构建树结构 - 对照Controller逻辑
    const treeNodes: CategoryTreeNode[] = []

    // 1. 添加根节点
    treeNodes.push({
      id: '0',
      pareId: -1,
      name: '聚合分类',
      open: true,
      isParent: true,
      nocheck: true,
      level: 0,
      children: []
    })

    // 2. 处理分类节点 - 对照Controller: ContentType == Item 且 ParentID == 0
    const categoryNodes: CategoryTreeNode[] = categoryList
      .filter((item: any) => item.ContentType === 1 && item.ParentID === 0)
      .sort((a: any, b: any) => (a.Rank || 0) - (b.Rank || 0))
      .map((item: any) => ({
        id: item.ID.toString(),
        pareId: 0,
        name: `（${contentTypeDict[item.ContentType] || '商品'}） ${item.Name}`,
        open: false,
        isParent: true,
        isPcl: item.LinkedID > 0,
        nocheck: item.LinkedID > 0,
        level: 1,
        ContentType: item.ContentType,
        checked: false,
        children: []
      }))

    // 3. 处理商品节点 - 对照Controller: CategoryID匹配分类ID
    const productNodes: CategoryTreeNode[] = []
    categoryNodes.forEach((category: CategoryTreeNode) => {
      const categoryId = parseInt(category.id)
      const items = productList
        .filter((item: any) => item.CategoryID === categoryId)
        .sort((a: any, b: any) => (a.Rank || 0) - (b.Rank || 0))
        .map((item: any) => ({
          id: `item${item.ID}`,
          pareId: categoryId,
          // 商品类型显示"编码 名称"，广告位类型显示Title
          name: item.Type === 1 ? `${item.Code || ''} ${item.Name || ''}` : (item.Title || ''),
          open: false,
          isParent: false,
          isPcl: item.LinkedID > 0,
          nocheck: item.LinkedID > 0,
          level: 2,
          checked: false,
          children: []
        }))

      // 将商品节点添加到对应分类的children中
      category.children = items
      productNodes.push(...items)
    })

    // 4. 构建最终树结构
    treeNodes[0].children = categoryNodes
    categoryTree.value = treeNodes

    // 恢复展开状态和选中节点，或默认展开根节点
    setTimeout(() => {
      if (restoreNodeId) {
        // 恢复之前展开的分类节点
        expandedCategoryIds.forEach(id => {
          const node = treeRef.value?.getNode(id)
          if (node) node.expanded = true
        })
        // 恢复根节点展开
        const rootNode = treeRef.value?.getNode('0')
        if (rootNode) rootNode.expanded = true
        // 恢复选中节点
        treeRef.value?.setCurrentKey(restoreNodeId)
        const targetNode = treeRef.value?.getNode(restoreNodeId)
        if (targetNode?.data) {
          handleNodeClick(targetNode.data)
        }
        restoreNodeId = ''
        expandedCategoryIds = []
      } else {
        treeRef.value?.setCurrentKey('0')
        const rootNode = treeRef.value?.getNode('0')
        if (rootNode) rootNode.expanded = true
        handleNodeClick(treeNodes[0])
      }
    }, 100)

  } catch (error: any) {
    ElMessage.error(error.message || '获取分类树失败')
  }
}

// 刷新分类树
const refreshTree = () => {
  getCategoryTree()
  // 重置编辑区域
  showEditHeader.value = false
  selectedNode.value = null
  nodeLevel.value = 0
}

// 刷新分类树并保持当前展开/选中状态
const refreshTreeKeepState = () => {
  // 记录当前展开的分类节点（level 1）
  if (treeRef.value) {
    expandedCategoryIds = categoryTree.value
      .flatMap(n => n.children || [])
      .filter(n => treeRef.value.getNode(n.id)?.expanded)
      .map(n => n.id)
  }
  // 记录当前选中节点
  restoreNodeId = selectedNode.value?.id || ''
  getCategoryTree()
}

// 节点点击
const handleNodeClick = (node: CategoryTreeNode) => {
  selectedNode.value = node
  nodeLevel.value = node.level || 0
  showEditHeader.value = true

  // 重置isMallClickPCL状态
  isMallClickPCL.value = false
  isMallClickPCLCategory.value = false

  if (node.level === 0) {
    // 点击根节点 - 新增分类模式
    editType.value = 'category'
    editTitle.value = '新增分类'
    resetCategoryForm()
    categoryForm.ParentID = 0
    showLinkAddress.value = false
  } else if (node.level === 1) {
    // 点击一级节点 - 编辑分类
    editType.value = 'category'
    editTitle.value = '编辑分类'
    getCategoryDetail(parseInt(node.id.toString()))
  } else if (node.level === 2) {
    // 点击二级节点 - 编辑商品
    editType.value = 'product'
    editTitle.value = node.name
    // 商品节点id格式为"item123"，需要去掉"item"前缀
    const itemId = node.id.toString().replace('item', '')
    getProductDetail(parseInt(itemId))
  }
}

// 重置分类表单
const resetCategoryForm = () => {
  categoryForm.ID = 0
  categoryForm.Name = ''
  categoryForm.ContentType = 0
  categoryForm.ParentID = 0
  categoryForm.IsDisplayOnIndex = false
  categoryForm.DisplayOnIndexCount = 8
  categoryForm.DisplayType = 0
  categoryForm.Photo_Decorate = ''
}

// 获取分类详情
const getCategoryDetail = async (id: number) => {
  try {
    const res: any = isPcl.value
      ? await API.GetCategoryPCLAPI(id)
      : await API.GetCategoryAPI({ id, mallId: store.getters.mallId })
    if (res.Code === 1) {

      Object.assign(categoryForm, {
        ID: res.Data.ID,
        Name: res.Data.Name,
        ContentType: res.Data.ContentType,
        ParentID: res.Data.ParentID,
        IsDisplayOnIndex: res.Data.IsDisplayOnIndex,
        DisplayOnIndexCount: res.Data.DisplayOnIndexCount || 8,
        DisplayType: res.Data.DisplayType,
        Photo_Decorate: res.Data.Photo_Decorate || '',
        ProductSource: res.Data.ProductSource,
        MallID: res.Data.MallID,
        oldDisplayType: res.Data.DisplayType
      })

      // 设置装饰图初始值
      if (res.Data.Photo_Decorate) {
        decorateImageOptions.value.initImgUrl = formatImgUrl(res.Data.Photo_Decorate, 200, 200, 0, 90, '', 1)
      }

      // 生成链接地址
      showLinkAddress.value = true
      linkAddress.value = `${config.mdomain}${res.Data.MallID}/chosen/list?cid=${res.Data.ID}`

      // 判断是否为商场层选中公共库分类
      isMallClickPCLCategory.value = res.Data.MallID > 0 && res.Data.LinkedID > 0
      isMallClickPCL.value = isMallClickPCLCategory.value

      // 设置商品编辑用的分类ID和名称
      productForm.CategoryID = res.Data.ID
      productForm.CategoryName = res.Data.Name

      // 控制链接地址和显示方式图片（不调用 handleContentTypeChange/handleDisplayTypeChange，避免覆盖已回填数据）
      showLinkAddress.value = res.Data.ContentType === 1
    } else {
      ElMessage.error(res.msg || '获取分类详情失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取分类详情失败')
  }
}

// 获取商品详情
const getProductDetail = async (id: number) => {
  try {
    const res: any = isPcl.value
      ? await API.GetProductPCLAPI(id)
      : await API.GetProductAPI({ id, mallId: store.getters.mallId })
    if (res.Code === 1 && res?.Data) {
      const model = res.Data
      Object.assign(productForm, {
        ID: model.ID,
        ItemID: model.ItemID,
        CategoryID: model.CategoryID,
        CategoryName: model.CategoryName,
        Code: model.Code,
        Name: model.Name,
        Price: model.Price?.toFixed(2),
        MarketPrice: model.MarketPrice?.toFixed(2),
        Point: model.Point?.toFixed(0),
        Photo: formatImgUrl(model.Photo || '', 200, 200, 0, 90, '', 1),
        Title: model.Title || '',
        IsDisplayOnIndex: model.IsDisplayOnIndex,
        ProductSource: model.ProductSource,
        ContentType: model.ContentType,
        Type: model.Type,
        MallID: model.MallID
      })

      // 设置商品图片初始值
      if (model.Photo) {
        productImageOptions.value.initImgUrl = formatImgUrl(model.Photo, 200, 200, 0, 90, '', 1)
      }

      // 处理跳转链接数据
      if (res.sysfunctionData) {
        sysfunctionData.value = JSON.parse(res.sysfunctionData)
        showSysFunction.value = true
      } else {
        showSysFunction.value = model.Type === 2
      }

      // 判断是否为商场层选中公共库商品
      isMallClickPCL.value = model.MallID > 0 && model.LinkedID > 0
    } else {
      ElMessage.error(res.msg || '获取商品详情失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '获取商品详情失败')
  }
}

// 新增分类
const addCategory = () => {
  if (nodeLevel.value >= maxNodeLevel) {
    ElMessage.warning(`所选的分类下不允许添加子类。（分类层级不能超过${maxNodeLevel}级）`)
    return
  }

  resetCategoryForm()
  categoryForm.ParentID = selectedNode.value?.level === 0 ? 0 : (selectedNode.value?.pareId || 0)

  editType.value = 'category'
  editTitle.value = '新增分类'
  showEditHeader.value = true
  showLinkAddress.value = false
  isMallClickPCL.value = false
}

// 新增商品
const addItem = () => {
  if (!selectedNode.value || selectedNode.value.level !== 1) {
    ElMessage.warning(`必须选中一个${maxNodeLevel}级分类，才允许新增子分类！`)
    return
  }

  if (isMallClickPCLCategory.value) {
    ElMessage.warning('当前分类禁止添加精选商品')
    return
  }

  // 重置商品表单
  productForm.ID = 0
  productForm.ItemID = 0
  productForm.Code = ''
  productForm.Name = ''
  productForm.Price = 0
  productForm.MarketPrice = 0
  productForm.Point = 0
  productForm.Photo = ''
  productForm.Title = ''
  productForm.IsDisplayOnIndex = true // 默认开启首页展示
  productForm.Type = categoryForm.ContentType === 1 ? 1 : 2 // 商品类型：1=纯商品展示，2=广告位展示

  editType.value = 'product'
  editTitle.value = `新增${categoryForm.ContentType === 1 ? '商品' : '品牌'} - ${categoryForm.Name}`
  showEditHeader.value = true
  showSysFunction.value = categoryForm.ContentType !== 1
  sysfunctionData.value = null
}

// 上移节点
const moveUpNode = async () => {
  if (!selectedNode.value) {
    ElMessage.warning('请先选择一个节点')
    return
  }

  if (nodeLevel.value === 0) {
    ElMessage.warning('当前选中的是根节点')
    return
  }

  try {
    if (nodeLevel.value === 1) {
      // 分类节点上移 - 对照原始js: ChangeCategorySort(prenode, node, "up")
      const node = treeRef.value.getNode(selectedNode.value)
      const prevNode = node.previousSibling
      if (!prevNode) {
        ElMessage.warning('不能上移')
        return
      }
      const res: any = isPcl.value
        ? await API.ChangeCategorySortPCLAPI({
          SourceID: parseInt(prevNode.data.id),
          TargetID: parseInt(selectedNode.value.id),
          MallID: store.getters.mallId
        })
        : await API.ChangeCategorySortAPI({
          SourceID: parseInt(prevNode.data.id),
          TargetID: parseInt(selectedNode.value.id),
          MallID: store.getters.mallId
        })
      if (res.Code===1) {
        ElMessage.success('上移成功')
        refreshTreeKeepState()
      } else {
        ElMessage.error(res.msg || '上移失败')
      }
    } else if (nodeLevel.value === 2) {
      // 商品节点上移 - 对照原始js: ChangeItemSort(node, prenode)
      const node = treeRef.value.getNode(selectedNode.value)
      const prevNode = node.previousSibling
      if (!prevNode) {
        ElMessage.warning('不能上移')
        return
      }
      const res: any = await API.ChangeItemSortAPI({
        SourceID: parseInt(selectedNode.value.id.toString().replace('item', '')),
        TargetID: parseInt(prevNode.data.id.toString().replace('item', '')),
        MallID: store.getters.mallId
      })
      if (res.Code === 1) {
        ElMessage.success('上移成功')
        refreshTreeKeepState()
      } else {
        ElMessage.error(res.msg || '上移失败')
      }
    }
  } catch (error: any) {
    ElMessage.error(error.message || '上移失败')
  }
}

// 下移节点
const moveDownNode = async () => {
  if (!selectedNode.value) {
    ElMessage.warning('请先选择一个节点')
    return
  }

  if (nodeLevel.value === 0) {
    ElMessage.warning('当前选中的是根节点')
    return
  }

  try {
    if (nodeLevel.value === 1) {
      // 分类节点下移 - 对照原始js: ChangeCategorySort(nextnode, node, "down")
      const node = treeRef.value.getNode(selectedNode.value)
      const nextNode = node.nextSibling
      if (!nextNode) {
        ElMessage.warning('不能下移')
        return
      }
      const res: any = isPcl.value
        ? await API.ChangeCategorySortPCLAPI({
          SourceID: parseInt(nextNode.data.id),
          TargetID: parseInt(selectedNode.value.id),
          MallID: store.getters.mallId
        })
        : await API.ChangeCategorySortAPI({
          SourceID: parseInt(nextNode.data.id),
          TargetID: parseInt(selectedNode.value.id),
          MallID: store.getters.mallId
        })
      if (res.Code === 1) {
        ElMessage.success('下移成功')
        refreshTreeKeepState()
      } else {
        ElMessage.error(res.msg || '下移失败')
      }
    } else if (nodeLevel.value === 2) {
      // 商品节点下移 - 对照原始js: ChangeItemSort(nextnode, node)
      const node = treeRef.value.getNode(selectedNode.value)
      const nextNode = node.nextSibling
      if (!nextNode) {
        ElMessage.warning('不能下移')
        return
      }
      const res: any = await API.ChangeItemSortAPI({
        SourceID: parseInt(nextNode.data.id.toString().replace('item', '')),
        TargetID: parseInt(selectedNode.value.id.toString().replace('item', '')),
        MallID: store.getters.mallId
      })
      if (res.Code === 1) {
        ElMessage.success('下移成功')
        refreshTreeKeepState()
      } else {
        ElMessage.error(res.msg || '下移失败')
      }
    }
  } catch (error: any) {
    ElMessage.error(error.message || '下移失败')
  }
}

// 删除节点（批量删除商品）
const deleteNode = async () => {
  // 获取选中的商品节点
  const checkedNodes = categoryTree.value
    .flatMap(node => node.children || [])
    .flatMap(node => node.children || [])
    .filter((node: any) => node.checked)

  if (checkedNodes.length === 0) {
    ElMessage.warning('请选择需要删除的商品')
    return
  }

  try {
    await ElMessageBox.confirm('确认删除选择的商品', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const itemIds = checkedNodes.map((node: any) => parseInt(node.id.toString().replace('item', '')))
    const res: any = isPcl.value
      ? await API.DeleteBatchPCLAPI({ MallID: store.getters.mallId, ItemIds: itemIds })
      : await API.DeleteBatchAPI({ MallID: store.getters.mallId, ItemIds: itemIds })

    if (res.Code === 1) {
      ElMessage.success('删除成功')
      refreshTreeKeepState()
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 节点勾选处理
const handleNodeCheck = (node: CategoryTreeNode, checked: boolean) => {
  // 递归更新树中对应节点的checked状态，确保响应式更新
  const updateNodeChecked = (nodes: CategoryTreeNode[]) => {
    for (const n of nodes) {
      if (n.id === node.id) {
        n.checked = checked
        return true
      }
      if (n.children && n.children.length > 0) {
        if (updateNodeChecked(n.children)) {
          return true
        }
      }
    }
    return false
  }
  updateNodeChecked(categoryTree.value)
}

// 保存分类
const saveCategory = async () => {
  await categoryFormRef.value?.validate()

  // 校验首页展示数量
  if (categoryForm.IsDisplayOnIndex && categoryForm.ContentType === 1) {
    if (!categoryForm.DisplayOnIndexCount || categoryForm.DisplayOnIndexCount < 2 || categoryForm.DisplayOnIndexCount > 64) {
      ElMessage.warning('首页展示数量请设置在2-64之间！')
      return
    }
  }

  try {
    let res: any
    if (categoryForm.ID === 0) {
      // 新增分类
      res = isPcl.value
        ? await API.AddCategoryPCLAPI(categoryForm)
        : await API.AddCategoryAPI(categoryForm)
    } else {
      // 更新分类
      res = isPcl.value
        ? await API.UpdateCategoryPCLAPI(categoryForm)
        : await API.UpdateCategoryAPI(categoryForm)
    }

    if (res.success || res.Code === 1) {
      ElMessage.success('保存成功')
      refreshTreeKeepState()
      if (categoryForm.ID === 0) {
        // 新增后重置表单
        resetCategoryForm()
      }
    } else {
      ElMessage.error(res.err || res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 删除分类
const deleteCategory = async () => {
  try {
    await ElMessageBox.confirm('确认删除该分类', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = isPcl.value
      ? await API.DeleteCategoryPCLAPI(categoryForm.ID)
      : await API.DeleteCategoryAPI({ id: categoryForm.ID, mallId: store.getters.mallId })

    if (res.Code === 1) {
      ElMessage.success('删除成功')
      getCategoryTree()
      showEditHeader.value = false
      selectedNode.value = null
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 内容类型变化
const handleContentTypeChange = () => {
  showLinkAddress.value = categoryForm.ID > 0 && categoryForm.ContentType === 1
  if (categoryForm.ContentType !== 1) {
    // 非商品类型时清空显示方式
    categoryForm.DisplayType = 0
    categoryForm.IsDisplayOnIndex = false
  }
  categoryForm.oldDisplayType = categoryForm.DisplayType as number
}

// 复制链接
const copyLink = async () => {
  try {
    await navigator.clipboard.writeText(linkAddress.value)
    ElMessage.success('复制成功')
  } catch (error) {
    ElMessage.error('复制失败，请手动复制')
  }
}

// 显示方式变化
const handleDisplayTypeChange = () => {
  // 编辑时修改显示方式进行提示
  if (categoryForm.ID > 0 && categoryForm.DisplayType !== categoryForm.oldDisplayType) {
    ElMessageBox.confirm('修改显示方式，会导致此分类下商品显示用图片丢失。是否继续？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    }).then(() => {
      categoryForm.oldDisplayType = categoryForm.DisplayType as number
    }).catch(() => {
      categoryForm.DisplayType = categoryForm.oldDisplayType || 0
    })
  }
}

// 获取显示方式图片
const getDisplayTypeImage = (displayType: number): string => {
  return displayTypeOptions.value.find((item: any) => item.value === displayType)?.photo || ''
}

// 首页展示变化
const handleIndexDisplayChange = () => {
  // 切换时无需特殊处理
}

// 商品首页展示变化
const handleProductIndexDisplayChange = () => {
  // 切换时无需特殊处理
}

// 删除商品
const deleteProduct = async () => {
  try {
    await ElMessageBox.confirm('确认删除该商品', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning'
    })

    const res: any = isPcl.value
      ? await API.DeleteItemPCLAPI(productForm.ID)
      : await API.DeleteItemAPI({ id: productForm.ID, mallID: store.getters.mallId })

    if (res.Code === 1) {
      ElMessage.success('删除成功')
      // 保持父分类展开，清空商品选中
      expandedCategoryIds = categoryTree.value
        .flatMap(n => n.children || [])
        .filter(n => treeRef.value?.getNode(n.id)?.expanded)
        .map(n => n.id)
      restoreNodeId = productForm.CategoryID.toString()
      getCategoryTree()
      showEditHeader.value = false
      selectedNode.value = null
    } else {
      ElMessage.error(res.Message || '删除失败')
    }
  } catch (error: any) {
    if (error !== 'cancel') {
      ElMessage.error(error.message || '删除失败')
    }
  }
}

// 保存商品
const saveProduct = async () => {
  await productFormRef.value?.validate()

  if (productForm.ID === 0 && nodeLevel.value !== 1) {
    ElMessage.warning(`必须选中一个${maxNodeLevel}级分类，才允许新增商品！`)
    return
  }

  try {
    let res: any
    if (productForm.ID === 0) {
      // 新增商品
      res = isPcl.value
        ? await API.AddProductAPI(productForm)
        : await API.AddProductAPI(productForm)
    } else {
      // 更新商品
      res = isPcl.value
        ? await API.UpdateProductPCLAPI(productForm)
        : await API.UpdateProductAPI(productForm)
    }

    if (res.success || res.Code === 1) {
      ElMessage.success('保存成功')
      getCategoryTree()
    } else {
      ElMessage.error(res.err || res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 打开商品选择弹窗
const openProductSelectModal = () => {
  productSelectVisible.value = true
}

// 处理商品选择确认
const handleProductSelectConfirm = async (postDataList: any[]) => {
  try {
    const res: any = isPcl.value
      ? await API.AddBatchProductPCLAPI(postDataList)
      : await API.AddBatchProductAPI(postDataList)

    if (res.Code === 1 || res.Data?.length > 0) {
      ElMessage.success(res.Message || '保存成功')
      getCategoryTree()
    } else {
      ElMessage.warning(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

// 跳转内容选择
const handleSysFunctionSelect = (data: any) => {
  sysfunctionData.value = data
}

// 初始化
onMounted(() => {
  getCategoryTree()
})
</script>

<style scoped lang="scss">
.product-chosen-category-list {
  padding: 20px;
}

.category-tree-card {
  min-height: 600px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.tree-actions {
  margin-bottom: 15px;
  display: flex;
  gap: 12px;
  flex-wrap: wrap;
}

.edit-card {
  min-height: 600px;
}

.tree-node-label {
  display: flex;
  align-items: center;
  gap: 8px;

  span {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    max-width: 200px;
  }
}
</style>