<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>编辑菜单</h1></div>
      <div class="mg-con-box">
        <div class="content_box">
          <div class="cb_item l">
            <div class="cb_t">
              <span>菜单管理</span>
              <el-icon @click="showAdd(-1, 1)" v-if="form.buttonList.length < 3"><Plus /></el-icon>
            </div>
            <div class="cb_body">
              <div class="cb_m_list">
                <VueDraggableNext v-model="form.buttonList">
                  <div class="cb_m_item" v-for="(item, index) in form.buttonList" :key="index">
                    <div class="cbm_main" @click="onSelectItem(item)">
                      <el-link :underline="false" v-if="item.sub_button.length == 0"
                        ><span :style="{ color: context.currentItem == item ? 'blue' : '' }">{{ item.name }}</span></el-link
                      >
                      <span v-else>{{ item.name }}</span>
                      <span class="flex_item">
                        <el-icon @click.stop="showAdd(index, 2)" v-if="item.sub_button.length < 5"><Plus /></el-icon>
                        <el-icon><Edit @click.stop="showEdit(item, 1)" /></el-icon>
                        <el-icon><Delete @click.stop="onDelItem(index)" /></el-icon>
                        <el-switch v-model="item.open" @click.stop :active-value="true" :inactive-value="false"></el-switch>
                      </span>
                    </div>
                    <div class="cbm_child">
                      <VueDraggableNext v-model="form.buttonList[index].sub_button">
                        <div class="cbm_main" @click="onSelectItem(c)" v-for="(c, i) in item.sub_button" :key="i">
                          <el-link :underline="false"
                            ><span :style="{ color: context.currentItem == c ? 'blue' : '' }">{{ c.name }}</span></el-link
                          >
                          <span class="flex_item">
                            <el-icon><Edit @click.stop="showEdit(c, 2)" /></el-icon>
                            <el-icon><Delete @click.stop="onDelSubItem(index, i)" /></el-icon>
                            <el-switch v-model="c.open" @click.stop :active-value="true" :inactive-value="false"></el-switch>
                          </span>
                        </div>
                      </VueDraggableNext>
                    </div>
                  </div>
                </VueDraggableNext>
              </div>
            </div>
          </div>

          <div class="cb_item r">
            <div class="cb_t">
              <span>设置动作</span>
            </div>
            <el-form :model="form" label-width="120px" style="width: 50%; margin-top: 20px" v-show="context.currentItem">
              <Mpsys :mallId="mallId" ref="mpsysRef" :overwx="true" v-if="renderMpsys" />
            </el-form>
          </div>
        </div>

        <div class="content_tip"><span>编辑中的菜单需要进行发布才能更新到用户手机上</span></div>
        <div class="content_btn">
          <el-button type="primary" size="default" @click="onSave">保存</el-button>
          <el-button type="primary" plain size="default" @click="previewVisible = true">预览</el-button>
        </div>
      </div>
    </div>
  </div>

  <el-dialog v-model="dialogVisible" title="输入提示框" width="600px">
    <el-form :model="formAdd" ref="formAddRef" :rules="rules" label-position="top">
      <el-form-item label="一级菜单字数最多8个字（其中中文最多4个字）" prop="name" v-if="formAdd.level === 1">
        <el-input v-model="formAdd.name" @keydown.enter.prevent></el-input>
      </el-form-item>
      <el-form-item label="二级菜单名称名字不多于8个汉字或16个字母" prop="name" v-else>
        <el-input v-model="formAdd.name" @keydown.enter.prevent></el-input>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleMenuName"> 确认 </el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="previewVisible" title="预览" width="1000px" top="50px">
    <div class="p_main">
      <div class="p_view">
        <img :src="bgImage" width="327" height="674" alt="" />
        <div class="p_menus">
          <div class="pm" v-for="(item, index) in form.buttonList" :key="index">
            <span>{{ item.name }}</span>
            <div class="pm_c">
              <span v-for="(c, i) in item.sub_button" :key="i">{{ c.name }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
    <template #footer></template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, nextTick, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import type, { ElMessage, ElMessageBox, ElLoading, UploadProps } from 'element-plus'
import { Search, Plus, Edit, Delete, Refresh } from '@element-plus/icons-vue'
import Mpsys from '@/components/mpsys/index.vue'
import bgImage from '@/assets/images/bg_mobile.png'
import { get, save, publish } from '@/api/weixin/menu'
import { VueDraggableNext } from 'vue-draggable-next'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const form: any = ref({ mallId: mallId, buttonList: [] })
const id: any = route.query.id || 0
const copyId = route.query.copyId
const context: any = ref({
  // 当前item，用于右侧主编辑区
  currentItem: null,
})
const formAdd: any = reactive({
  name: '',
  addAtIndex: -1,
  level: 1,
  isEdit: false,
  // 正在修改名称的item，用于改名对话框
  nameEditingItem: { name: '' },
})
const rules = {
  name: [{ required: true, message: '请输入正确的菜单', trigger: 'blur' }],
}
const dialogVisible = ref(false)
const showAdd = (addAtIndex: any, level: any) => {
  dialogVisible.value = true
  formAdd.isEdit = false
  formAdd.addAtIndex = addAtIndex
  formAdd.level = level
  formAdd.name = ''
  const newItem = {
    name: '',
    open: true,
    menuStatus: 1,
    sub_button: [],
  }
  formAdd.nameEditingItem = newItem
}
const showEdit = (item: any, level: any) => {
  dialogVisible.value = true
  formAdd.isEdit = true
  formAdd.level = level
  formAdd.name = item.name
  formAdd.nameEditingItem = item
}
const handleMenuName = () => {
  formAdd.nameEditingItem.name = formAdd.name
  if (!formAdd.isEdit) {
    // 新item
    if (formAdd.addAtIndex !== -1) {
      form.value.buttonList[formAdd.addAtIndex].sub_button.push(formAdd.nameEditingItem)
    } else {
      form.value.buttonList.push(formAdd.nameEditingItem)
    }
    formAdd.addAtIndex = -1
    onSelectItem(formAdd.nameEditingItem)
  }
  dialogVisible.value = false
  formAdd.name = ''
  formAdd.nameEditingItem = null
}
const previewVisible = ref(false)
const mpsysRef: any = ref('')
const setFormData = (data: any) => {
  mpsysRef.value.setFormData(data)
}
const tempActiveData = ref(null)
const cloneComponent = (item: any) => {
  tempActiveData.value = item
}
const onEnd = (obj: any) => {
  console.log(obj)
  if (obj.from != obj.to) {
    form.value.buttonList.splice(obj.newIndex, 0, tempActiveData)
  }
}
async function init() {
  let res: any = {}
  if (id > 0) {
    res = await get(mallId, id)
  } else if (copyId) {
    const copiedRes: any = await get(mallId, copyId)
    res.data = { id: 0, mallId: mallId, buttonList: copiedRes.data.buttonList }
  } else {
    return
  }

  form.value = res.data || { id: 0, mallId: mallId, buttonList: [] }
  form.value.buttonList.forEach((t: any) => {
    t.open = t.menuStatus == 1
    if (t.sub_button) {
      t.sub_button.forEach((s: any) => {
        s.open = s.menuStatus == 1
      })
    }
  })
}
init()

const renderMpsys = ref(true)
const onSelectItem = (item: any) => {
  console.log(item)
  if (item.sub_button && item.sub_button.length > 0) {
    return
  }
  if (item == context.value.currentItem) {
    return
  }
  refreshFormItemByMpsys()
  renderMpsys.value = false
  context.value.currentItem = item
  let data = parseItemToMpsysData(item)
  setTimeout(() => {
    renderMpsys.value = true
    nextTick(() => mpsysRef.value.setFormData(data))
  })
}

const onDelItem = (i: any) => {
  ElMessageBox.confirm('删除后该菜单下设置的消息将不会被保存，确认删除吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(() => {
      doDelItem(i)
    })
    .catch(() => {})
}
const doDelItem = (i: any) => {
  const deletedItems = form.value.buttonList.splice(i, 1)
  if (deletedItems.length > 0 && deletedItems[0] == context.value.currentItem) {
    context.value.currentItem = null
  }
}

const onDelSubItem = (i: any, subIndex: any) => {
  ElMessageBox.confirm('删除后该菜单下设置的消息将不会被保存，确认删除吗吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(() => {
      doDelSubItem(i, subIndex)
    })
    .catch(() => {})
}
const doDelSubItem = (i: any, subIndex: any) => {
  const deletedItems = form.value.buttonList[i].sub_button.splice(subIndex, 1)
  if (deletedItems.length > 0 && deletedItems[0] == context.value.currentItem) {
    context.value.currentItem = null
  }
}

const setFormMenuStatuses = () => {
  form.value.buttonList.forEach((t: any) => {
    t.menuStatus = t.open ? 1 : 0
    if (t.sub_button) {
      t.sub_button.forEach((s: any) => {
        s.menuStatus = s.open ? 1 : 0
      })
    }
  })
}

// 从mpsys取值更新到item。变更当前item时更新当前item，保存时更新当前item
const refreshFormItemByMpsys = () => {
  if (context.value.currentItem) {
    const mpsysFormData = mpsysRef.value.getFormData()
    parseMpsysDataToItem(mpsysFormData, context.value.currentItem)
  }
}
const validCurrentFromItem = () => {
  return true
}
const onSave = async () => {
  console.log(mpsysRef.value.getFormData())
  setFormMenuStatuses()
  refreshFormItemByMpsys()
  if (!validCurrentFromItem()) {
    return
  }

  const loading = ElLoading.service({ fullscreen: true })
  try {
    // save
    const res: any = await save(form.value)
    if (res.bizCode != 1 && !res.data?.id) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }

    // publish
    let pubError = false
    ElMessageBox.confirm('保存成功。是否发布到微信公众账号？', '提示', {
      confirmButtonText: '确定',
      showCancelButton: true,
      type: 'warning',
    })
      .then(async () => {
        const publishResult: any = await publish(mallId, res.data.id)
        if (publishResult.bizCode == 1) {
          ElMessage.success('发布成功')
        } else {
          pubError = true
          ElMessage.error('发布失败，详情：' + publishResult.msg)
        }
      })
      .catch(() => {
        console.log('cancled.')
      })
      .finally(() => {
        if (!pubError) {
          setTimeout(() => {
            router.push({
              name: 'menu',
              query: { mallID: mallId },
            })
          }, 1000)
        }
      })
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}

//#region data map
const cmsTypeMap: any = {
  list: '1',
  detail: '1',
  url: '3',
  sysfunc: '4',
  text: '5',
  article: '6',
  image: '7',
  miniprogram: '8',
  custom: '9',
}
const listTypeMap: any = { 1: 'Activity', 2: 'Promotion', 3: 'MallGroupon', 7: 'Shop' }
const listType2ToActivityTypeMap: any = {
  ActivityList: { activityType: 1, cmsType: 'list' },
  ActivityCategory: { activityType: 1, cmsType: 'list' },
  ActivityDetail: { activityType: 1, cmsType: 'detail' },
  PromotionList: { activityType: 2, cmsType: 'list' },
  PromotionCategory: { activityType: 2, cmsType: 'list' },
  PromotionDetail: { activityType: 2, cmsType: 'detail' },
  MallGrouponList: { activityType: 3, cmsType: 'list' },
  MallGrouponCategory: { activityType: 3, cmsType: 'list' },
  MallGrouponDetail: { activityType: 3, cmsType: 'detail' },
  ShopList: { activityType: 7, cmsType: 'list' },
  ShopDetail: { activityType: 7, cmsType: 'detail' },
}

const parseItemToMpsysData = (item: any) => {
  let data: any = {}
  data.type = cmsTypeMap[item.cmsType]
  data.listType = item.cmsType == 'list' || item.cmsType == 'detail' ? listTypeMap[item.activityType] : ''
  data.listType3 = ''

  const refObj = item.refID ? { ID: item.refID } : null
  switch (item.cmsType) {
    case 'list':
      data.listType2 = item.categoryID ? `${data.listType}Category` : `${data.listType}List`
      data.listType4 = (item.cmsType == 'list' ? item.categoryID?.toString() : '') || ''
      data.listType5 = (item.cmsType == 'list' && item.categoryID ? item.subCategoryID?.toString() : '') || ''
      break

    case 'detail':
      data.listType2 = `${data.listType}Detail`
      data.listType3Val = item.refID ? { ID: item.refID } : null
      break

    case 'url':
      data.link = item.url
      break

    case 'sysfunc':
      data.sysyFunc = item.activityType?.toString()
      break

    case 'text':
      data.text = item.text
      break

    case 'article':
      data.article = refObj
      break

    case 'image':
      data.image = refObj
      break

    case 'miniprogram':
      data.miniFunc = item.miniprogram.activityType?.toString()
      data.miniLinkValue = item.miniprogram.innerUrl
      data.miniprogram = item.miniprogram.isThird ? '-100' : item.appid
      data.thirdAppId = item.miniprogram.isThird ? item.appid : ''
      data.miniLink = item.miniprogram.linkType

      item.appid = !item.miniprogram.isThird ? data.miniprogram : data.thirdAppId
      data.thirdPath = item.pagepath
      data.thirdHref = item.url
      break

    case 'custom':
      data.custom = item.type
      break

    default:
      break
  }

  return data
}
const parseMpsysDataToItem = (mpsysData: any, item: any) => {
  let data = mpsysData
  // 列表详情
  if (data.type == 1) {
    if (!data.listType2) {
      item.cmsType = 'list'
      return
    }
    const obj = listType2ToActivityTypeMap[data.listType2]
    item.activityType = obj.activityType
    item.cmsType = obj.cmsType
    item.categoryID = data.listType4 || null
    item.subCategoryID = data.listType5 || null
    item.refID = item.cmsType == 'detail' ? data.listType3Val?.ID : null
    return
  }

  // 非列表详情
  // cmsType
  for (let i in cmsTypeMap) {
    if (data.type == cmsTypeMap[i]) {
      item.cmsType = i
      break
    }
  }

  switch (item.cmsType) {
    case 'url':
      item.url = data.link
      break

    case 'sysfunc':
      item.activityType = data.sysyFunc
      break

    case 'text':
      item.text = data.text
      break

    case 'article':
      item.refID = data.article?.id
      break

    case 'image':
      item.refID = data.image?.id
      break

    case 'miniprogram':
      item.miniprogram = {
        activityType: data.miniFunc,
        innerUrl: data.miniLinkValue,
        isThird: data.miniprogram == '-100',
        linkType: data.miniLink,
      }
      item.appid = !item.miniprogram.isThird ? data.miniprogram : data.thirdAppId
      item.pagepath = data.thirdPath
      item.url = data.thirdHref
      break

    case 'custom':
      item.type = data.custom
      break

    default:
      break
  }
}
//#endregion
</script>

<style lang="scss">
.content_box {
  display: flex;
  border: 1px solid #e7e7eb;
  .cb_item {
    min-height: 500px;
    flex: 1;
    &.l {
      width: 400px;
      border-right: 1px solid #e7e7eb;
      flex: none;
    }
    .cb_t {
      height: 40px;
      line-height: 40px;
      padding: 0 10px;
      color: #666;
      background-color: #f4f5f9;
      border-bottom: 1px solid #e7e7eb;
      display: flex;
      justify-content: space-between;
      align-items: center;
      .el-icon {
        cursor: pointer;
        &:hover {
          color: #000;
        }
      }
    }
  }
  .cb_body {
    .flex_item {
      display: flex;
      align-items: center;
    }
    .cb_m_item {
      position: relative;
      border-bottom: 1px solid #e7e7eb;
      .cbm_main {
        display: flex;
        justify-content: space-between;
        align-items: center;
        height: 36px;
        padding: 0 10px;
        color: #666;
        font-size: 14px;
        .el-icon {
          font-size: 18px;
          cursor: pointer;
          margin-right: 5px;
          &:hover {
            color: #000;
          }
          display: none;
        }
        &:hover {
          background-color: #eee;
          .el-icon {
            display: block;
          }
        }
      }
      .cbm_child {
        padding-left: 20px;
        position: relative;
        .cbm_main {
          position: relative;
          &::before {
            content: '';
            display: block;
            width: 4px;
            height: 4px;
            border-radius: 4px;
            background-color: #ccc;
            position: absolute;
            left: 0px;
            top: 16px;
          }
        }
      }
    }
  }
}
.content_tip {
  line-height: 60px;
  text-align: center;
  background-color: #f4f5f9;
  border: 1px solid #e7e7eb;
  border-top: 0px;
  font-size: 14px;
  color: #666;
}
.content_btn {
  margin: 40px auto;
  text-align: center;
}
.p_main {
  .p_view {
    position: relative;
    margin: 0 auto;
    width: 374px;
    height: 674px;
    .p_menus {
      position: absolute;
      z-index: 1;
      width: 234px;
      height: 37px;
      bottom: 93px;
      left: 65px;
      display: flex;
      align-items: center;
      .pm {
        flex: 1;
        line-height: 36px;
        height: 36px;
        position: relative;
        border-left: 1px solid #ccc;
        text-align: center;
        &:hover {
          .pm_c {
            display: block;
          }
        }
      }
      .pm_c {
        display: none;
        position: absolute;
        width: 100%;
        bottom: 36px;
        left: 50%;
        transform: translateX(-50%);
        span {
          display: inline-block;
          text-align: center;
          width: 100%;
          height: 36px;
          line-height: 36px;
          border-bottom: 1px solid #ccc;
          background-color: #fff;
          &:last-child {
            border-bottom: 0px;
          }
        }
      }
    }
  }
}
</style>
