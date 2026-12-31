<template>
  <el-card style="margin: 0 12px">
    <h3>基本信息</h3>
    <el-divider />
    <el-form label-width="150" ref="ruleFormRef" :model="formData" :rules="rules">
      <el-form-item label="活动名称：" prop="Name">
        <el-input :maxlength="50" style="width: 400px" placeholder="请输入活动名称" v-model="formData.Name" clearable></el-input>
        <el-col><el-text type="info"> 不超过50个字 </el-text></el-col>
      </el-form-item>
      <el-form-item label="活动链接：" prop="DetailUrl" required>
        <el-input style="width: 400px" v-model="formData.DetailUrl" readonly>
          <template #append>
            <el-button type="primary" @click="handleCopy(formData.DetailUrl)">复制链接</el-button>
          </template>
        </el-input>
      </el-form-item>
      <el-form-item label="活动图片" prop="PictureOne" required>
        <!-- <mcCropper :options="acImage.iconOptions" @submit="cropimageSubmit" :key="acImage.iconOptions.initImgUrl" /> -->
      </el-form-item>
      <el-form-item label="活动时间：" prop="EnableBeginTime">
        <el-date-picker
          value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss"
          v-model="dateRange.activeDate"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
          style="max-width: 400px"
        />
      </el-form-item>
      <el-form-item label="活动展示时间：" prop="ShowBeginTime">
        <el-date-picker
          style="max-width: 400px"
          value-format="YYYY-MM-DD HH:mm:ss"
          format="YYYY-MM-DD HH:mm:ss"
          v-model="dateRange.showDate"
          type="datetimerange"
          range-separator="至"
          start-placeholder="开始时间"
          end-placeholder="结束时间"
        />
      </el-form-item>
      <el-form-item label="活动说明：" prop="Explain">
        <mcEditor class="wd-800" v-model="formData.Explain" :init="{ images_upload_url: imgUrl }" />
      </el-form-item>
      <el-form-item label="排序权重：" prop="Sort">
        <el-input-number
          :precision="0"
          :min="0"
          :max="10000"
          style="width: 200px"
          controls-position="right"
          v-model="formData.Sort"
          placeholder="填写排序权重"
        ></el-input-number>
        <el-col>
          <el-text type="info">数字越大，在C端列表页展示越靠前，不填则默认为0 </el-text>
        </el-col>
      </el-form-item>
      <h3>规则设置</h3>
      <el-divider />
      <el-form-item label="计算规则：" required prop="guize">
        <el-radio-group v-model="formData.guize">
          <el-radio :value="1">活动期间累计消费 </el-radio>
          <el-radio :value="2">每日累计消费 </el-radio>
          <el-radio :value="3">单笔消费</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="参与时段：">
        <el-checkbox-group v-model="formData.weekListID">
          <el-checkbox v-for="item in weekList" :key="item.value" :value="item.value">
            {{ item.label }}
          </el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label-width="150px">
        <el-checkbox :value="formData.IsSetDPTList">设置每日参与时段 </el-checkbox>
        <el-col>
          <el-text style="margin-left: 20px" type="info">
            指的是这段时间发生的消费或者积分才可参与活动，若不设置每日参与时段，则默认每日参与时段为00:00:00-23:59:59
          </el-text>
        </el-col>
      </el-form-item>
      <template v-if="formData.IsSetDPTList">
        <el-form-item label-width="170px" v-for="(item, index) in formDataShow.timeList" :key="index">
          <el-time-picker
            v-model="item.time"
            is-range
            range-separator="至"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            style="max-width: 400px"
            format="HH:mm:ss"
          />
          <el-button type="primary" @click="timeBtnsHandler('deletetime', index)">删除</el-button>
        </el-form-item>
        <el-form-item label-width="170px">
          <el-button type="primary" @click="timeBtnsHandler('addtime', 0)">新增</el-button>
        </el-form-item>
      </template>
      <el-form-item label="计算方式：">
        <el-checkbox-group v-model="formDataShow.jisuanTypes">
          <div>
            <el-checkbox :value="1"> 按消费额度</el-checkbox>
            <div v-if="formDataShow.jisuanTypes.includes(1)">
              <el-radio-group v-model="formDataShow.xiaofeie">
                <el-radio :value="1">消费金额</el-radio>
                <el-radio :value="2">消费积分</el-radio>
              </el-radio-group>
            </div>
          </div>
          <div>
            <el-checkbox :value="2"> 按消费笔数</el-checkbox>
          </div>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="支持额外参与机会：">
        <el-switch v-model="formData.IsExtraChance" />
        <el-col>
          <el-text type="info">开关打开后，支持其它功能给用户增加本满赠活动的额外参与次数。 </el-text>
        </el-col>
      </el-form-item>
      <el-form-item label="额外机会获得说明：">
        <el-input
          :value="formData.ExtraChanceExplain"
          type="textarea"
          maxlength="300"
          style="width: 400px"
          rows="3"
          placeholder="请输入额外参与机会获得的方式，该文案会在用户端显示。"
        />
      </el-form-item>
      <template v-if="!isGroupModel">
        <el-form-item label="规划层级:" prop="RuleLevel">
          <el-select style="width: 400px" v-model="formData.RuleLevel">
            <el-option v-for="item in guizelevelObj" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
        </el-form-item>
        <el-form-item label-width="150px">
          <el-transfer v-model="cengjivalue" filterable :filter-method="filterMethod" filter-placeholder="请选择" :data="cengjidata" />
        </el-form-item>
      </template>
      <template v-else>
        <h3>参与商场与商户</h3>
        <el-divider />
        <el-form-item label="参与商场:">
          <el-button type="primary" link @click="mallSelectObj.show = true"
            >已选择<el-text type="primary">{{ mallSelectObj.checkList?.length }}</el-text
            >家商场，点击修改 <el-icon><ArrowRight /></el-icon>
          </el-button>
          <el-col><el-text type="danger"> 请确保选择的商场已订购满赠应用 </el-text></el-col>
        </el-form-item>
        <el-form-item label="参与商户：">
          <el-space :size="10">
            <el-select style="width: 200px" v-model="formData.RuleLevel">
              <el-option v-for="item in joinShopsObj" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
            <el-button v-if="[2, 3].includes(formData.RuleLevel)" type="primary" link @click="handleSelectShop"
              >已选择 0 个{{ formData.RuleLevel === 2 ? '商户' : '液态' }}，点击修改 <el-icon><ArrowRight /></el-icon>
            </el-button>
          </el-space>
        </el-form-item>
        <h3>奖励规则及礼品设置</h3>
        <el-divider />
      </template>
      <el-form-item label="规则内容:" prop="RuleLevel">
        <el-space :size="40">
          <el-button type="primary" @click="showAddDia = true">新增</el-button>
          <el-checkbox :value="formData.IsExtraChance"> 按权重排序</el-checkbox>
        </el-space>
      </el-form-item>
      <el-form-item label-width="150px">
        <el-table center style="width: 800px" :data="guizeObj.data" stripe highlight-current-row>
          <el-table-column width="180" label="规则名称" property="id" />
          <el-table-column width="180" label="满赠要求" property="name" />
          <el-table-column width="180" label="状态" property="id" />
          <el-table-column width="180" label="权重" property="name" />
          <el-table-column width="200" label="操作" property="msg">
            <template v-slot="scope">
              <el-button type="primary" icon="Eidt">编辑</el-button>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
    </el-form>
  </el-card>
  <SelectShop ref="selectShopRef" :disabled="false" @selectShop="selectShopCallback" />

  <mallSelect v-model:show="mallSelectObj.show" v-model:checkList="mallSelectObj.checkList"></mallSelect>
  <addDia ref="addDiaRef" v-model:show="showAddDia" v-model:formData="diaFormData" />
</template>
<script lang="ts" setup>
import SelectShop from '@/components/ShopSelect/index.vue'
import mallSelect from '@/components/mallSelect.vue'
import addDia from './addDia.vue'
import clipboard3 from 'vue-clipboard3'
const { toClipboard } = clipboard3()
// import { mcCropper } from 'mc_cropper_v3'
import { mcEditor } from 'mc_editor_v3'
const selectShopRef = ref<InstanceType<typeof SelectShop> | null>(null)
const imgUrl = ref(config.upload)
const route = useRoute()
const router = useRouter()
const ruleFormRef = ref<FormInstance>()
const pgtype = ref<any>(route.query.pgtype || '') //see copy edit
const showAddDia = ref(false)
const isGroupModel = ref(true)
const diaFormData = ref()
const mallSelectObj = ref({
  show: false,
  checkList: [],
})
const weekList = ref([
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' },
])
const joinShopsObj = ref([
  { value: 1, label: '全部商户' },
  { value: 2, label: '部分商户' },
  { value: 3, label: '部分液态' },
])
const dateRange = ref<any>({
  activeDate: [],
  showDate: [],
})
const acImage = ref<any>({
  iconOptions: {
    uploadType: 'topBottom',
    content: '建议尺寸：为750*340px,1MB以内，jpg/png格式。最多可上传1张',
    maxSize: 1,
    autoCrop: true,
    autoCropWidth: 750,
    autoCropHeight: 340,
    fixedNumber: [750, 430],
    initImgUrl: '',
  },
})
const formDataShow = ref<any>({
  timeList: [],
  jisuanTypes: [],
  xiaofeie: 1,
})
const guizelevelObj = ref<any>([
  { label: '商场层', value: 1 },
  { label: '商户层', value: 2 },
  { label: '液态层', value: 3 },
  { label: '街区层', value: 4 },
])
const guizeObj = ref<any>({
  data: [],
})
const formData = ref<any>({
  mallId: route.query.mallID,
  Name: '',
  DetailUrl: '', //编辑时候有且不可修改
  PictureOne: '',
  EnableBeginTime: '',
  EnableEndTime: '',
  ShowBeginTime: '',
  ShowEndTime: '',
  Explain: '',
  Sort: 0,
  guize: 1, //1:IsActivityHeapConsume,2:IsEverydayHeapConsume,3:IsSingleConsume
  weekListID: [],
  IsSetDPTList: false,
  IsConsumeQuota: false, //按照消费额度
  IsConsumeNumber: false, //按照消费笔数
  IsConsumeMoney: false, //消费金额
  IsConsumeScore: false, //消费积分
  ExtraChanceExplain: '',
  IsExtraChance: false, //额外机会
  RuleLevel: '', //规划层级（商场） 集团层
})
onMounted(() => {})
watch(dateRange.value, (newvalue) => {
  if (newvalue.activeDate.length) {
    //库存释放时间
    formData.value.EnableBeginTime = newvalue.activeDate[0]
    formData.value.EnableEndTime = newvalue.activeDate[1]
  } else {
    formData.value.EnableBeginTime = ''
    formData.value.EnableEndTime = ''
  }
  if (newvalue.showDate.length) {
    //代金券使用有效期
    formData.value.ShowBeginTime = newvalue.showDate[0]
    formData.value.ShowEndTime = newvalue.showDate[1]
  } else {
    formData.value.ShowBeginTime = ''
    formData.value.ShowEndTime = ''
  }
})
const rules = reactive<FormRules>({
  EnableBeginTime: [{ required: true, trigger: 'change', message: '请选择活动时间' }],
  ShowBeginTime: [{ required: true, trigger: 'change', message: '请选择活动展示时间' }],
  Name: [{ required: true, trigger: 'blur', message: '请输入活动名称' }],
  Explain: [{ required: true, trigger: 'blur', message: '请输入活动说明' }],
  Sort: [{ required: true, trigger: 'blur', message: '请输入权重' }],
})
async function handleCopy(params: string) {
  try {
    await toClipboard(params)
    ElMessage.success('复制成功')
  } catch {
    ElMessage.error('复制失败')
  }
}
//图片裁剪组件确定
const cropimageSubmit = (e: any) => {
  // acImage.value.diaform.image = e.fullPath
  acImage.value.iconOptions.initImgUrl = e.fullPath
}
const timeBtnsHandler = (type: string, index: number) => {
  if (type === 'addtime') {
    if (formDataShow.value.timeList.length > 1) {
      ElMessage.error('最多只能添加2个时段')
    } else {
      formDataShow.value.timeList.push({
        time: [],
      })
    }
  } else if (type === 'deletetime') {
    formDataShow.value.timeList.splice(index, 1)
  }
}
// 穿梭框内容
interface Option {
  key: number
  label: string
  initial: string
}

const generateData = () => {
  const data: Option[] = []
  const states = ['California', 'Illinois', 'Maryland', 'Texas', 'Florida', 'Colorado', 'Connecticut ']
  const initials = ['CA', 'IL', 'MD', 'TX', 'FL', 'CO', 'CT']
  states.forEach((city, index) => {
    data.push({
      label: city,
      key: index,
      initial: initials[index],
    })
  })
  return data
}

const cengjidata = ref<Option[]>(generateData())
const cengjivalue = ref([])

const filterMethod = (query: any, item: any) => {
  return item.initial.toLowerCase().includes(query.toLowerCase())
}
// 选择商户回调
const handleSelectShop = () => {
  if (formData.value.RuleLevel === 2) {
    //部分商户
    if (selectShopRef.value) {
      selectShopRef.value.tabList = formData.value.joinMalls?.map((item: any) => {
        // 先过滤出来每个商场的商户集合
        const mallShopList = formData.value.joinShops?.filter((jtem: any) => {
          return jtem.mallId === item.id
        })
        return {
          id: item.id,
          name: item.name,
          checkList: mallShopList?.map((jtem: any) => {
            return jtem.id
          }),
        }
      })
      selectShopRef.value.handleOpen(isGroupModel.value)
    }
  } else {
    //部分业态
  }
}
const selectShopCallback = (data: any[]) => {
  formData.value.joinShops = data?.map((item: any) => {
    return { id: item.id, mallId: item.mallId, name: item.name }
  })
}
</script>
<style lang="scss" scoped></style>
