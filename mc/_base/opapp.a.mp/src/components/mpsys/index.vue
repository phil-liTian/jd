<template>
  <el-form-item label="类别" prop="type">
    <el-select v-model="formData.type" @change="selectType" style="width: 100%">
      <el-option v-for="item in typeOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
    </el-select>
  </el-form-item>
  <el-form-item label="列表详情" prop="" v-if="formData.type === '1'">
    <el-select v-model="formData.listType" @change="selectListType" style="width: 100%">
      <el-option v-for="item in listOptions" :key="item.Code" :label="item.Name" :value="item.Code"> </el-option>
    </el-select>
    <el-select v-model="formData.listType2" @change="selectListType2" v-if="listOptions2.length" style="width: 100%">
      <el-option v-for="item in listOptions2" :key="item.Code" :label="item.Name" :value="item.Code"> </el-option>
    </el-select>
    <el-input placeholder="请选择" :suffix-icon="ArrowDown" v-model="formData.listType3" @click="selectListType3" v-if="listOptions3"> </el-input>
    <el-select v-model="formData.listType4" filterable @change="selectListType4" v-if="detailOptions.length" style="width: 100%">
      <el-option v-for="item in detailOptions" :key="item.ID" :label="item.Name" :value="item.ID"></el-option>
    </el-select>
    <el-select v-model="formData.listType5" filterable v-if="detailOptions2.length" style="width: 100%">
      <el-option v-for="item in detailOptions2" :key="item.ID" :label="item.Name" :value="item.ID"></el-option>
    </el-select>
    <div style="margin-top: 20px" v-if="formData.listType3ImgPreview">
      <img :src="formData.listType3ImgPreview" alt="" />
    </div>
  </el-form-item>
  <el-form-item label="链接" prop="link" v-if="formData.type === '3'">
    <el-input v-model="formData.link" clearable></el-input>
  </el-form-item>
  <el-form-item label="系统功能" prop="" v-if="formData.type === '4'">
    <el-select v-model="formData.sysyFunc" style="width: 100%">
      <el-option v-for="item in filteredSysOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
    </el-select>
  </el-form-item>
  <el-form-item label="文本消息" prop="text" v-if="formData.type === '5'">
    <el-input v-model="formData.text" clearable type="textarea"></el-input>
  </el-form-item>
  <el-form-item label="素材" prop="article" v-if="formData.type === '6'">
    <Item :item="formData.article" :isview="true" v-if="formData.article && showSyncData" />
    <el-button type="primary" size="default" @click="selectArticle">选择素材</el-button>
  </el-form-item>
  <el-form-item label="素材" prop="image" v-if="formData.type === '7'">
    <ItemImage :item="formData.image" :isview="true" v-if="formData.image && showSyncData" />
    <el-button type="primary" size="default" @click="selectArticle">选择素材</el-button>
  </el-form-item>
  <template v-if="formData.type === '8'">
    <el-form-item label="选择小程序" prop="">
      <el-select v-model="formData.miniprogram" style="width: 100%" @change="changeMini">
        <el-option v-for="(item, index) in miniprogramOptions" :key="index" :label="item.name" :value="item.appId"> </el-option>
      </el-select>
    </el-form-item>
    <template v-if="formData.miniprogram === '-100'">
      <el-form-item label="appid" prop="thirdAppId">
        <el-input v-model="formData.thirdAppId" clearable></el-input>
        <p class="_tip">appid可从小程序后台获取。</p>
      </el-form-item>
      <el-form-item label="小程序路径" prop="thirdPath">
        <el-input v-model="formData.thirdPath" clearable></el-input>
        <p class="_tip">填写小程序内部的页面路径，填写前请先在微信后台关联小程序。</p>
      </el-form-item>
      <el-form-item label="备用网址" prop="thirdHref">
        <el-input v-model="formData.thirdHref" clearable></el-input>
        <p class="_tip">旧版微信客户端无法支持小程序，用户点击菜单时将会打开备用网址。</p>
      </el-form-item>
    </template>
    <template v-else>
      <el-form-item label="详情链接" prop="">
        <el-radio-group v-model="formData.miniLink">
          <el-radio :label="1">系统功能</el-radio>
          <el-radio :label="2">自定义链接</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="功能" prop="" v-if="formData.miniLink === 1">
        <el-select v-model="formData.miniFunc" style="width: 100%">
          <el-option v-for="item in filteredSysOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="URL" prop="" v-if="formData.miniLink === 2">
        <el-input v-model="formData.miniLinkValue" clearable></el-input>
        <p class="_tip">注：仅支持非第三方小程序的路径（仅支持https），输入H5环境下的页面路径即可。</p>
      </el-form-item>
    </template>
  </template>
  <el-form-item label="事件类型" prop="" v-if="formData.type === '9'">
    <el-select v-model="formData.custom" style="width: 100%">
      <el-option v-for="item in customOptions" :key="item.value" :label="item.label" :value="item.value"> </el-option>
    </el-select>
  </el-form-item>
  <el-dialog v-model="dialogVisible" :title="list3title" width="1000px">
    <Details :mallId="mallId" :systype="listOptions3" @getSelectData="getSelectData" v-if="dialogVisible" />
    <template #footer></template>
  </el-dialog>
  <el-dialog v-model="dialogVisibleArt" title="选择图文消息" width="1200px">
    <ItemList :ismask="true" :isview="true" ref="itemListRef" />
    <template #footer>
      <el-button type="primary" size="default" @click="confirmItemList">确认</el-button>
    </template>
  </el-dialog>
  <el-dialog v-model="dialogVisibleImage" title="选择图片素材" width="1200px">
    <ImageList :ismask="true" :isview="true" ref="itemListImageRef" />
    <template #footer>
      <el-button type="primary" size="default" @click="confirmItemList">确认</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { onMounted, defineProps, ref, reactive, nextTick, defineExpose, defineEmits, watch, computed } from 'vue'
import { Sysfunction, GetSysfuncCategoryList, get } from '@/api/weixin/articleTemplate'
import { get as getImage } from '@/api/weixin/material'
import Details from './details'
import { ArrowDown } from '@element-plus/icons-vue'
import ItemList from '@/views/weixin/articleTemplate/index.vue'
import Item from '@/views/weixin/articleTemplate/item.vue'
import ImageList from '@/views/weixin/material/index.vue'
import ItemImage from '@/views/weixin/material/item.vue'
import { getSysRefPhoto, getMallMiniPrograms } from '@/api/weixin/menu'
import { formatImgUrl } from '@/utils/img'

const props = defineProps(['mallId', 'overwx', 'sysData'])
const emit = defineEmits(['update:sysData', 'change'])
const mallId = ref(props.mallId)
const overwx = ref(props.overwx)

const typeOptions = ref([
  { label: '列表详情', value: '1' },
  { label: '链接', value: '3' },
  { label: '系统功能', value: '4' },
])
if (overwx.value) {
  typeOptions.value = [
    ...typeOptions.value,
    ...[
      { label: '文字内容', value: '5' },
      { label: '图文消息', value: '6' },
      { label: '图片素材', value: '7' },
      { label: '小程序', value: '8' },
      { label: '高级(自定义)', value: '9' },
    ],
  ]
}
const sysOptions = [
  { value: '94', label: '我的' },
  { value: '150', label: '积分查询' },
  { value: '151', label: '会员权益' },
  { value: '13', label: '签到' },
  { value: '152', label: '消息' },
  { value: '16', label: '停车场' },
  { value: '96', label: '自助积分' },
  { value: '95', label: '敬请期待' },
]
// 过滤后的系统选项，当showPark为false时过滤掉停车场选项（value为'16'）
const filteredSysOptions = computed(() => {
  if (showPark.value === false) {
    return sysOptions.filter((item) => item.value !== '16')
  }
  return sysOptions
})
const showPark = ref(true)
const showSyncData = ref(true)
const formData = reactive({
  type: '',
  link: '',
  sysyFunc: '',
  listType: '', //选择业务
  listType2: '', //选择列表、详情
  listType3: '', //选中详情
  listType3Val: null, //选中详情对象
  listType3Img: null, //选中详情图片
  listType3ImgPreview: null, //选中详情图片
  listType4: '', //选中分类
  listType5: '', //选中二级分类
  text: '',
  article: '',
  image: '',
  miniprogram: '',
  custom: '',
  miniLink: '',
  miniFunc: '',
  miniLinkValue: '',
  thirdAppId: '',
  thirdPath: '',
  thirdHref: '',
})
const formDataStr = JSON.stringify(formData)
const filterList = ['Activity', 'Promotion', 'MallGroupon', 'Shop']
const dialogVisible = ref(false)
const listOptions = ref([])
const isNeedSetFormData = ref(null)
const getSys = async () => {
  const res = await Sysfunction({ mallId: mallId.value })
  adjustFuncList(res)
  listOptions.value = res.filter((f) => filterList.findIndex((_f) => _f === f.Code) > -1)
  // 特定排序及改名
  let orderlistOptions = []
  filterList.forEach((code) => orderlistOptions.push(listOptions.value.find((s) => s.Code == code)).value)
  listOptions.value = orderlistOptions
  if (isNeedSetFormData.value) {
    setFormData(isNeedSetFormData.value)
  }
  if (!res.some((t) => t.Code == 'Park')) {
    showPark.value = false
  }
}
const adjustFuncList = (list) => {
  let activity = list.find((t) => t.Code == 'Activity') || { ChildrenList: [] }
  const i = activity.ChildrenList.findIndex((t) => t.Code == 'SignUpRecord')
  if (i >= 0) {
    activity.ChildrenList.splice(i, 1)
  }

  let mallGroupon = list.find((t) => t.Code == 'MallGroupon') || { ChildrenList: [] }
  const j = mallGroupon.ChildrenList.findIndex((t) => t.Code == 'MallGrouponOrderList')
  if (j >= 0) {
    mallGroupon.ChildrenList.splice(j, 1)
  }
}
const listOptions2 = ref([])
const selectListType = (val) => {
  formData.listType2 = ''
  formData.listType3 = ''
  formData.listType3Val = ''
  formData.listType3Img = ''
  formData.listType3ImgPreview = ''
  listOptions3.value = ''
  list3title.value = ''
  detailOptions.value = []
  formData.listType4 = ''
  detailOptions2.value = []
  formData.listType5 = ''
  const obj = listOptions.value.find((f) => f.Code === val)
  if (obj) {
    listOptions2.value = obj.ChildrenList
  }
}
const listOptions3 = ref('')
const list3title = ref('')
const detailOptions = ref([])
const selectListType2 = async (val) => {
  listOptions3.value = ''
  list3title.value = ''
  detailOptions.value = []
  formData.listType4 = ''
  detailOptions2.value = []
  formData.listType5 = ''
  formData.listType3 = ''
  formData.listType3Val = ''
  formData.listType3Img = ''
  formData.listType3ImgPreview = ''
  const obj = listOptions2.value.find((f) => f.Code === val)
  if (obj?.OptionType === 6) {
    listOptions3.value = obj.MSysfunction
    list3title.value = obj.Name
  }
  if (obj?.OptionType === 4) {
    const res = await GetSysfuncCategoryList({
      mallID: mallId.value,
      mSysfunction: obj.MSysfunction,
    })
    if (res) {
      const list = res.filter((f) => f.Level === 1)
      list.forEach((f) => {
        const c = res.filter((i) => i.ParentID === f.ID)
        f.children = c
      })
      detailOptions.value = list
    }
  }
}
const selectListType3 = () => {
  dialogVisible.value = true
}
const detailOptions2 = ref([]) //二级分类
const selectListType4 = (val) => {
  const item = detailOptions.value.find((f) => f.ID === val)
  detailOptions2.value = item?.children || []
}
const getSelectData = async (row) => {
  formData.listType3 = row.Name
  formData.listType3Val = row
  nextTick(() => {
    dialogVisible.value = false
  })
  const res = await getSysRefPhoto(mallId.value, row.ID, listOptions3.value)
  if (res?.data) {
    const { id, name, photo } = res.data
    formData.listType3ImgPreview = formatImgUrl(photo, 287, 0, 3)
    formData.listType3Img = photo
  }
}

const itemListRef = ref('')
const itemListImageRef = ref('')
const dialogVisibleArt = ref(false)
const dialogVisibleImage = ref(false)
const selectArticle = () => {
  if (formData.type === '6') dialogVisibleArt.value = true
  if (formData.type === '7') dialogVisibleImage.value = true
}
const confirmItemList = () => {
  formData.article = null
  formData.image = null
  dialogVisibleArt.value = false
  dialogVisibleImage.value = false
  if (formData.type === '6') nextTick(() => (formData.article = itemListRef.value.getSelectedItem()))
  if (formData.type === '7') nextTick(() => (formData.image = itemListImageRef.value.getSelectedItem()))
}
const miniprogramOptions = ref([])
const customOptions = ref([
  { label: '点击事件（传回服务器）', value: 'click' },
  { label: '弹出地理位置选择器', value: 'location_select' },
  { label: '弹出拍照或者相册发图', value: 'pic_photo_or_album' },
  { label: '弹出系统拍照发图', value: 'pic_sysphoto' },
  { label: '弹出微信相册发图器', value: 'pic_weixin' },
  { label: '扫码推事件', value: 'scancode_push' },
  { label: '扫码推事件且弹出“消息接收中”提示框', value: 'scancode_waitmsg' },
])
const getMinis = async () => {
  const res = await getMallMiniPrograms(mallId.value)
  if (res?.data) {
    // 去重
    let uniqueMinis = []
    res.data.forEach((t) => {
      if (!uniqueMinis.some((s) => s.appId == t.appId)) {
        uniqueMinis.push(t)
      }
    })
    miniprogramOptions.value = uniqueMinis.concat({
      name: '第三小程序',
      appId: '-100',
    })
  }
}
const changeMini = (val) => {
  clearMini()
}
const clearMini = () => {
  formData.miniLink = ''
  formData.miniFunc = ''
  formData.miniLinkValue = ''
  formData.thirdAppId = ''
  formData.thirdPath = ''
  formData.thirdHref = ''
}

const getFormData = () => {
  emit('update:sysData', formData)
  emit('change', formData)
  return formData
}
watch(
  formData,
  (val) => {
    getFormData()
  },
  { deep: true }
)
const setFormData = async (data) => {
  isNeedSetFormData.value = data
  if (!listOptions.value.length) return
  console.log(data)
  Object.assign(formData, data)
  if (data.listType) {
    const obj = listOptions.value.find((f) => f.Code === data.listType)
    if (obj) {
      listOptions2.value = obj.ChildrenList
    }
  }
  if (data.listType2) {
    const obj = listOptions2.value.find((f) => f.Code === data.listType2)
    if (obj?.OptionType === 6) {
      listOptions3.value = obj.MSysfunction
      list3title.value = obj.Name
      if (data.listType3Val?.ID) {
        const res = await getSysRefPhoto(mallId.value, data.listType3Val.ID, obj.MSysfunction)
        if (res?.data) {
          const { id, name, photo } = res.data
          formData.listType3 = name
          formData.listType3Img = photo
          formData.listType3ImgPreview = formatImgUrl(photo, 287, 0, 3)
        }
      }
    }
    if (obj?.OptionType === 4) {
      const res = await GetSysfuncCategoryList({
        mallID: mallId.value,
        mSysfunction: obj.MSysfunction,
      })
      if (res) {
        const list = res.filter((f) => f.Level === 1)
        list.forEach((f) => {
          const c = res.filter((i) => i.ParentID === f.ID)
          f.children = c
        })
        detailOptions.value = list
        if (data.listType4) {
          const item = detailOptions.value.find((f) => f.ID === data.listType4)
          detailOptions2.value = item?.children || []
        }
      }
    }
  }
  if (data.type == '6' && data.article?.ID) {
    showSyncData.value = false
    const res = await get(mallId.value, data.article.ID)
    if (res?.data) {
      formData.article = res.data
      formData.article.ID = formData.article.ID || formData.article.id
    }
    showSyncData.value = true
  }
  if (data.type == '7' && data.image?.ID) {
    showSyncData.value = false
    const res = await getImage(mallId.value, data.image.ID)
    if (res?.data) {
      formData.image = res.data
      formData.image.ID = formData.image.ID || formData.image.id
    }
    showSyncData.value = true
  }
}
defineExpose({ getFormData, setFormData })
onMounted(() => {
  getSys()
  getMinis()
})

const selectType = () => {
  listOptions2.value = []
  listOptions3.value = ''
  list3title.value = ''
  detailOptions.value = []
  detailOptions2.value = []
  const data = JSON.parse(formDataStr)
  delete data.type
  Object.assign(formData, data)
}
</script>

<style lang="scss">
._tip {
  color: #999;
  font-size: 12px;
  line-height: 1;
}
</style>
