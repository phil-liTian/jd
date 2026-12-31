<template>
  <el-container>
    <el-main>
      <el-form ref="eventFormRef" :model="eventConfigModel" :rules="formRules" label-width="135px" @submit.prevent>
        <div class="stepModule">
          <h3>
            <span>STEP1：基本信息</span>
          </h3>
          <el-form-item label="事件代码：" prop="eventCode">
            <el-input v-model="eventConfigModel.eventCode" placeholder="30字以内" maxlength="30" clearable style="width: 320px" show-word-limit />
          </el-form-item>

          <el-form-item label="事件名称：" prop="eventName">
            <el-input v-model="eventConfigModel.eventName" placeholder="30字以内" maxlength="30" clearable style="width: 320px" show-word-limit />
          </el-form-item>

          <el-form-item label="事件类型：" prop="eventType">
            <el-select v-model="eventConfigModel.eventType" placeholder="请选择事件类型" clearable style="width: 320px">
              <el-option v-for="item in eventList" :label="item.name" :value="item.id" :key="item.id"></el-option>
            </el-select>
          </el-form-item>

          <el-form-item label="事件描述：" prop="eventDesc">
            <el-input
              type="textarea"
              v-model="eventConfigModel.eventDesc"
              placeholder="200字以内"
              maxlength="200"
              rows="10"
              style="width: 320px"
              show-word-limit
            />
          </el-form-item>

          <el-form-item label="适用项目：" prop="supportType">
            <SelectProject
              v-model:supportType="eventConfigModel.supportType"
              v-model:supportProjectIds="eventConfigModel.supportProjectIds"
              @change="handleProjectChange"
            />
          </el-form-item>

          <el-form-item label="显示顺序：" prop="order">
            <el-input v-model.number="eventConfigModel.order" v-input.int placeholder="请输入显示顺序" maxlength="30" clearable style="width: 320px" />
            <el-popover placement="bottom-start" :width="200" content="数字越大越靠前">
              <template #reference>
                <Icon style="display: inline-block; margin-left: 10px" id="icon-info"></Icon>
              </template>
            </el-popover>
          </el-form-item>
        </div>

        <div class="stepModule">
          <h3>
            <span>STEP2：队列配置&事件字段</span>
          </h3>

          <el-form-item label="消息队列：">
            <div style="width: 100%">
              <el-table :data="eventConfigModel.bindingQueues" border style="width: 100%">
                <el-table-column label="数据来源" min-width="60">
                  <template #default="scope">
                    <el-select v-model="scope.row.dataSource" placeholder="请选择数据来源">
                      <el-option v-for="item in eventSourceOptions" :value="item.code" :label="item.name" :key="item.code"> </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="交换机名称(Exchange)">
                  <template #default="scope">
                    <el-form-item :prop="`bindingQueues.${scope.$index}.exchange`" :rules="formRules.exchange">
                      <el-input v-model="scope.row.exchange" maxlength="200" clearable placeholder="请输入交换机名称"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="路由键(RoutingKey)">
                  <template #default="scope">
                    <el-form-item :prop="`bindingQueues.${scope.$index}.routingKey`" :rules="formRules.routingKey">
                      <el-input v-model="scope.row.routingKey" maxlength="200" clearable placeholder="请输入路由键"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="队列名称(Queue)">
                  <template #default="scope">
                    <el-form-item :prop="`bindingQueues.${scope.$index}.queue`" :rules="formRules.queue">
                      <el-input v-model="scope.row.queue" maxlength="200" clearable placeholder="请输入队列名称"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="100">
                  <template #default="scope">
                    <el-button type="primary" link @click="deleteQueue(scope.$index)" v-if="eventConfigModel.id == 0 || eventConfigModel.isSimple">
                      删除
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
              <el-button type="primary" link @click="addQueue()" style="margin-top: 10px">+添加队列</el-button>
            </div>
          </el-form-item>

          <el-form-item label="事件字段：">
            <div style="width: 100%">
              <el-table :data="eventConfigModel.eventProps" border style="width: 100%">
                <el-table-column label="事件订阅字段" min-width="60">
                  <template #default="scope">
                    <el-form-item :prop="`eventProps.${scope.$index}.mappingFieldName`" :rules="formRules.mappingFieldName">
                      <el-input v-model="scope.row.mappingFieldName" maxlength="200" clearable placeholder="请输入字段名"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="IMS字段">
                  <template #default="scope">
                    <el-form-item :prop="`eventProps.${scope.$index}.fieldName`" :rules="formRules.fieldName">
                      <el-input v-model="scope.row.fieldName" maxlength="200" :disabled="scope.$index <= 2" clearable placeholder="请输入IMS字段"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="字段类型">
                  <template #default="scope">
                    <el-select v-model="scope.row.type" :disabled="scope.$index <= 2" clearable placeholder="请选择字段类型">
                      <el-option v-for="item in valTypeOptions" :value="item.code" :label="item.name" :key="item.code"> </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="中文描述">
                  <template #default="scope">
                    <el-input v-model="scope.row.desc" maxlength="200" clearable placeholder="请输入描述"></el-input>
                  </template>
                </el-table-column>
                <el-table-column label="是否转化">
                  <template #default="scope">
                    <el-radio-group v-model="scope.row.needConversion" :disabled="scope.$index <= 2">
                      <el-radio v-for="item in needConversionOptions" :label="item.name" :value="item.code" :key="item.code"></el-radio>
                    </el-radio-group>
                  </template>
                </el-table-column>
                <el-table-column label="是否判重">
                  <template #default="scope">
                    <el-radio-group v-model="scope.row.cantRepeat" :disabled="scope.$index <= 2">
                      <el-radio v-for="item in cantRepeatOptions" :label="item.name" :value="item.code" :key="item.code">{{ item.name }}</el-radio>
                    </el-radio-group>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="140">
                  <template #default="scope">
                    <el-button type="primary" link v-if="scope.$index > 2" @click="getPropDic(scope.row.fieldName)" style="">枚举配置</el-button>
                    <el-button type="primary" link @click="deleteEventProp(scope.$index)" v-if="scope.$index > 2">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <el-button type="primary" link @click="addEventProp()" style="margin-top: 10px">+添加字段</el-button>
            </div>
          </el-form-item>
        </div>

        <div class="stepModule">
          <h3>
            <span>STEP3：营销规则&条件配置</span>
          </h3>

          <el-form-item label="营销规则：">
            <div style="width: 100%">
              <el-table :data="ruleConditions" border style="width: 100%">
                <el-table-column label="规则名称" min-width="60">
                  <template #default="scope">
                    <el-select v-model="scope.row.code" @change="sumTypeChange(scope.row)" placeholder="请选择规则">
                      <el-option v-for="item in ruleConditionSumTypeOptions" :value="item.code" :label="item.name" :key="item.code"> </el-option>
                    </el-select>
                    <el-input
                      v-model="scope.row.displayName"
                      maxlength="30"
                      clearable
                      placeholder="自定义名称"
                      style="width: 134px; margin-top: 2px"
                    ></el-input>
                  </template>
                </el-table-column>
                <el-table-column label="规则代码">
                  <template #default="scope">
                    <el-input v-model="scope.row.code" maxlength="200" :disabled="scope.row.disableCode" clearable placeholder="请输入规则代码"></el-input>
                  </template>
                </el-table-column>
                <el-table-column label="IMS字段">
                  <template #default="scope">
                    <el-input
                      v-model="scope.row.fieldName"
                      maxlength="200"
                      :disabled="scope.row.disableIMSField"
                      @blur="checkField(scope.row, scope.$index)"
                      placeholder="请输入IMS字段"
                    ></el-input>
                  </template>
                </el-table-column>
                <el-table-column label="运算周期">
                  <template #default="scope">
                    <el-select v-model="scope.row.rangeCode" @change="rangeChange(scope.row)" placeholder="请选择运算周期">
                      <el-option v-for="item in ruleConditionRangeOptions" :value="item.code" :label="item.name" :key="item.code"> </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="运算符">
                  <template #default="scope">
                    <el-checkbox-group v-model="scope.row.opCodes">
                      <div v-for="(item, index) in scope.row.opItems" :key="index" style="display: flex; margin-bottom: 5px; margin-top: 5px; margin-left: 5px">
                        <el-checkbox
                          :label="item.opName"
                          :value="item.opCode"
                          :key="item.opCode"
                          @change="(checked) => opValChange(checked, item.opCode, scope.row)"
                        ></el-checkbox>
                        <el-input v-model="item.opDisplayName" v-if="scope.row.opCodes.find((code) => code == item.opCode)" size="small" style="width: 88px" />
                      </div>
                    </el-checkbox-group>
                  </template>
                </el-table-column>
                <el-table-column label="单位" width="70">
                  <template #default="scope">
                    <el-input v-model="scope.row.unit" maxlength="200" placeholder="单位"></el-input>
                  </template>
                </el-table-column>
                <el-table-column label="适用范围" min-width="80">
                  <template #default="scope">
                    <el-checkbox-group v-model="scope.row.sceneCodes">
                      <div v-for="(item, index) in scope.row.sceneOptions" :key="index" style="">
                        <el-checkbox :label="item.name" :value="item.code" :key="item.code"></el-checkbox>
                      </div>
                    </el-checkbox-group>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="80">
                  <template #default="scope">
                    <div><el-button type="primary" link @click="deleteRuleCondition(scope.$index)">删除</el-button></div>
                  </template>
                </el-table-column>
              </el-table>
              <el-button type="primary" link @click="addRuleCondition()" style="margin-top: 10px">+添加营销规则</el-button>
            </div>
          </el-form-item>

          <el-form-item label="营销条件：">
            <div style="width: 100%">
              <el-table :data="eventConfigModel.marketingProps" border style="width: 100%">
                <el-table-column label="IMS字段" min-width="60">
                  <template #default="scope">
                    <el-form-item :prop="`marketingProps.${scope.$index}.code`" :rules="formRules.code">
                      <el-input v-model="scope.row.code" maxlength="200" placeholder="请输入IMS字段"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="中文描述">
                  <template #default="scope">
                    <el-form-item :prop="`marketingProps.${scope.$index}.name`" :rules="formRules.name">
                      <el-input v-model="scope.row.name" maxlength="200" placeholder="请输入中文描述"></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="字段类型">
                  <template #default="scope">
                    <el-select v-model="scope.row.valType" :disabled="scope.$index <= 2" placeholder="请选择字段类型">
                      <el-option v-for="item in valTypeOptions" :label="item.name" :value="item.code" :key="item.code"> </el-option>
                    </el-select>
                  </template>
                </el-table-column>
                <el-table-column label="单项目">
                  <template #default="scope">
                    <el-radio-group v-model="scope.row.showInSingle" :disabled="scope.$index <= 4">
                      <el-radio v-for="item in showInSingleOptions" :label="item.name" :value="item.code" :key="item.code"></el-radio>
                    </el-radio-group>
                  </template>
                </el-table-column>
                <el-table-column label="集团项目">
                  <template #default="scope">
                    <el-radio-group v-model="scope.row.showInGroup" :disabled="scope.$index <= 4">
                      <el-radio v-for="item in showInGroupOptions" :label="item.name" :value="item.code" :key="item.code"></el-radio>
                    </el-radio-group>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="130">
                  <template #default="scope">
                    <el-button type="primary" link v-if="scope.$index > 4" @click="deleteCondition(scope.$index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
              <el-button type="primary" link @click="addCondition()" style="margin-top: 10px">+添加营销条件</el-button>
            </div>
          </el-form-item>
        </div>

        <el-form-item label=" ">
          <el-button round @click="cancel">返回</el-button>
          <el-button type="primary" round @click="save" v-if="eventConfigModel.isSimple && eventConfigModel.status != 1" :loading="isSubmitting">
            {{ isSubmitting ? '保存中...' : '保存' }}
          </el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>

  <!--编辑事件属性选项值 EventPropDict-->
  <el-dialog title="枚举" v-model="eventPropDicAlert" :close-on-click-modal="false" style="max-width: 90%">
    <div>
      <el-table :data="eventPropDic" border style="width: 100%">
        <el-table-column label="枚举值" width="170">
          <template #default="scope">
            <el-input v-model="scope.row.code" maxlength="30" placeholder="请输入枚举值"></el-input>
          </template>
        </el-table-column>
        <el-table-column label="枚举描述">
          <template #default="scope">
            <el-input v-model="scope.row.value" maxlength="30" style="width: 260px" placeholder="请输入枚举描述"></el-input>
          </template>
        </el-table-column>
        <el-table-column label="操作">
          <template #default="scope">
            <div><el-button type="primary" link @click="deleteEventPropDic(scope.$index)">删除</el-button></div>
          </template>
        </el-table-column>
      </el-table>
      <el-button type="primary" link class="addCondition-btn" @click="addEventPropDic" style="margin-top: 10px">+添加枚举</el-button>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button round @click="eventPropDicAlert = false">取 消</el-button>
        <el-button round type="primary" @click="saveEventPropDic" :loading="isSavingDict">
          {{ isSavingDict ? '保存中...' : '确 定' }}
        </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts" name="EventConfigEdit">
import SelectProject from '@/components/SelectProject/index.vue'
import { getEventConfig, saveEventConfig, getEventTypeList, getEventPropDict, saveEventPropDict } from '@/api/marketing'

const route = useRoute()
const router = useRouter()
const eventCode = ref(route.query.eventCode || '')
const isFromCopy = ref(route.query.mode == 'copy')

// 表单引用
const eventFormRef = ref<FormInstance>()

// 加载状态
const isSubmitting = ref(false)
const isSavingDict = ref(false)

// 表单校验规则
const formRules = computed<FormRules>(() => ({
  eventCode: [
    { required: true, message: '', trigger: 'blur' },
    { min: 1, max: 30, message: '事件代码长度应在1-30字符之间', trigger: 'blur' },
  ],
  eventName: [
    { required: true, message: '', trigger: 'blur' },
    { min: 1, max: 30, message: '事件名称长度应在1-30字符之间', trigger: 'blur' },
  ],
  eventType: [{ required: true, message: '', trigger: 'change' }],
  supportProjectIds: [
    {
      required: true,
      message: '请选择项目',
      trigger: ['change', 'blur'],
      validator: (rule: any, value: string, callback: Function) => {
        if (eventConfigModel.supportType === 1 && value?.length === 0) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  order: [{ required: true, message: '', trigger: 'blur' }],
  exchange: [{ required: true, message: '', trigger: 'blur' }],
  routingKey: [{ required: true, message: '', trigger: 'blur' }],
  queue: [{ required: true, message: '', trigger: 'blur' }],
  mappingFieldName: [{ required: true, message: '', trigger: 'blur' }],
  fieldName: [{ required: true, message: '', trigger: 'blur' }],
  code: [{ required: true, message: '', trigger: 'blur' }],
  name: [{ required: true, message: '', trigger: 'blur' }],
}))

let eventConfigModel = reactive({
  id: 0,
  eventCode: '',
  eventName: '',
  eventDesc: '',
  eventType: null as any,
  supportType: 0,
  supportProjectIds: [] as number[],
  order: 1,
  bindingQueues: [
    {
      dataSource: 0,
      exchange: '',
      routingKey: '',
      queue: '',
      arguments: null,
      add: 1,
    },
  ],
  weChatEventProps: [] as any[],
  isSimple: true,
  status: 0,
  eventConfigExtends: {} as any,
  mallIDField: '',
  userIDField: '',
  eventTimeFieldName: '',
  subscribeDataDict: {} as any,
  marketingProps: [] as any[],
})

let eventConfigExtendsModel: any = null
const MALL_ID = ref('mall_id') //事件字段 mallID
const USER_ID = ref('user_id') //事件字段 userID
const REAL_EVENT_TIME = ref('real_event_time') //事件字段 事件发生时间

//事件字段字典枚举
const eventPropDic = ref<any[]>([])
const eventPropCode = ref('')
const eventPropDicAlert = ref(false)
const eventList = ref<any[]>([])
let updateEventPropDic = reactive({
  id: 0,
  inAllEvents: true,
  events: [] as any[],
  propCode: '',
  type: 'enum',
  options: {} as any,
})

//营销条件
const ruleConditionIndex = ref(0)
//营销规则
const ruleConditions = reactive<any[]>([])

//默认事件字段
const setEventData = () => {
  if (eventConfigModel.id == 0) {
    eventConfigModel.eventProps = [
      { mappingFieldName: '', fieldName: MALL_ID.value, desc: '商场ID', type: 'long', needConversion: false, cantRepeat: false },
      { mappingFieldName: '', fieldName: USER_ID.value, desc: '用户ID', type: 'long', needConversion: false, cantRepeat: false },
      { mappingFieldName: '', fieldName: REAL_EVENT_TIME.value, desc: '事件发生时间', type: 'datetime', needConversion: false, cantRepeat: false },
    ]
  }
}

//默认营销条件
const setCondition = () => {
  if (eventConfigModel.id == 0) {
    eventConfigModel.marketingProps = [
      { code: 'eventDateWeek', name: '工作日/周末', valType: 'string', showInSingle: true, showInGroup: true },
      { code: 'eventWeekDay', name: '星期', valType: 'string', showInSingle: true, showInGroup: true },
      { code: 'eventDateHour', name: '小时', valType: 'string', showInSingle: true, showInGroup: true },
      { code: 'eventHoliday', name: '节假日', valType: 'string', showInSingle: true, showInGroup: true },
      { code: 'mallID', name: 'Mall ID', valType: 'string', showInSingle: false, showInGroup: true },
    ]
  }
}

//事件来源
const eventSourceOptions = ref([{ code: 0, name: 'CRM' }])

const standardSumTypeCodes = ref(['value', 'times', 'indays', 'shops', 'integrals', 'custom1', 'custom2', 'custom3', 'custom4', 'custom5']) //标准规则Code
const noNeedIMSFieldCodes = ref(['times', 'indays', 'shops', 'commercialtypes']) //不需要填ims字段，例：按次数就不需要事件数据来做统计

//字段类型
const valTypeOptions = ref([
  { code: 'string', name: 'string' },
  { code: 'datetime', name: 'datetime' },
  { code: 'long', name: 'long' },
  { code: 'double', name: 'double' },
  { code: 'bool', name: 'bool' },
])

//多事件 条件范围
const sceneOptions = ref([
  { code: 1, name: '单事件营销' },
  { code: 2, name: '单日多事件营销' },
  { code: 3, name: '单周多事件营销' },
  { code: 4, name: '单月多事件营销' },
  { code: 5, name: '自定义多事件营销' },
])

//营销条件是否在单商场显示
const showInSingleOptions = ref([
  { code: true, name: '显示' },
  { code: false, name: '不显示' },
])

//营销条件是否在集团商场显示
const showInGroupOptions = ref([
  { code: true, name: '显示' },
  { code: false, name: '不显示' },
])

//需要将名称转换成id，作条件判断
const needConversionOptions = ref([
  { code: true, name: '是' },
  { code: false, name: '否' },
])

//是否判重
const cantRepeatOptions = ref([
  { code: true, name: '是' },
  { code: false, name: '否' },
])

//规则条件 运算周期
const ruleConditionSumTypeOptions = ref([
  { code: 'value', name: '按金额', unit: '元' },
  { code: 'times', name: '按笔数', unit: '笔' },
  { code: 'indays', name: '按天数', unit: '天' },
  { code: 'shops', name: '按店铺数', unit: '家' },
  { code: 'integrals', name: '按积分', unit: '积分' },
  { code: 'custom1', name: '自定义1', unit: '' },
  { code: 'custom2', name: '自定义2', unit: '' },
  { code: 'custom3', name: '自定义3', unit: '' },
  { code: 'custom4', name: '自定义4', unit: '' },
  { code: 'custom5', name: '自定义5', unit: '' },
])

//规则条件 运算符
const ruleConditionRangeOptions = ref([
  { code: 'once', name: '单笔', showIn: [], hint: '' },
  { code: 'day', name: '单日累计', showIn: [], hint: '' },
  { code: 'day_anyTwo', name: '单日任意两笔', showIn: [], hint: '' },
  { code: 'day_anyThree', name: '单日任意三笔', showIn: [], hint: '' },
  { code: 'week', name: '单周累计', showIn: [], hint: '' },
  { code: 'month', name: '单月累计', showIn: [], hint: '' },
  { code: 'all', name: '活动期间累计', showIn: [], hint: '' },
  { code: 'month_anyTwo', name: '单月任意两笔', showIn: [], hint: '' },
  { code: 'month_anyThree', name: '单月任意三笔', showIn: [], hint: '' },
  { code: 'all_anyTwo', name: '活动期间任意两笔', showIn: [], hint: '' },
  { code: 'all_anyThree', name: '活动期间任意三笔', showIn: [], hint: '' },
  { code: 'past_days', name: '过去*天', showIn: [], hint: '' },
])

//规则条件 操作符
const ruleConditionOpOptions = ref([
  { code: 'gte', name: '大于等于', showIn: [], hint: '', checked: false },
  { code: 'gt', name: '大于', showIn: [], hint: '', checked: false },
  { code: 'eq', name: '等于', showIn: [], hint: '', checked: false },
  { code: 'lt', name: '小于', showIn: [], hint: '', checked: false },
  { code: 'lte', name: '小于等于', showIn: [], hint: '', checked: false },
  { code: 'range', name: '在...区间', showIn: [], hint: '', checked: false },
  { code: 'everyEQOnce', name: '每满(单倍)', showIn: [], hint: '', checked: false },
  { code: 'everyEQMulti', name: '每满(多倍)', showIn: [], hint: '', checked: false },
  { code: 'everyEQ', name: '每满', showIn: [], hint: '', checked: false },
])

// 表单校验方法
const validateForm = async (): Promise<boolean> => {
  if (!eventFormRef.value) return false

  try {
    await eventFormRef.value.validate()
    return true
  } catch (error) {
    ElMessage.error('请检查表单填写是否正确')
    return false
  }
}

// 清除表单校验
const clearValidation = () => {
  nextTick(() => {
    eventFormRef.value?.clearValidate(['supportProjectIds'])
  })
}

//添加队列
const addQueue = () => {
  eventConfigModel.bindingQueues.push({
    dataSource: 0,
    exchange: '',
    queue: '',
    routingKey: '',
    arguments: null,
    add: 1,
  })
}

const deleteQueue = (index: number) => {
  eventConfigModel.bindingQueues.splice(index, 1)
}

//事件字段
const addEventProp = () => {
  eventConfigModel.eventProps.push({
    mappingFieldName: '',
    fieldName: '',
    type: 'string',
    needConversion: false,
    cantRepeat: false,
    desc: '',
  })
}

//营销条件
const addCondition = () => {
  eventConfigModel.marketingProps.push({
    code: '',
    name: '',
    valType: 'string',
    showInSingle: true,
    showInGroup: false,
  })
}

const deleteCondition = (index: number) => {
  eventConfigModel.marketingProps.splice(index, 1)
}

const deleteEventProp = (index: number) => {
  eventConfigModel.eventProps.splice(index, 1)
}

//营销条件枚举
const getPropDic = async (code: string) => {
  if (!code || code.trim().length === 0) {
    ElMessage.error('IMS字段为空')
    return false
  }

  try {
    eventPropDic.value = []
    eventPropCode.value = code

    const res: any = await getEventPropDict({ propCode: code })
    if (res.bizCode === 1) {
      const result = res.data
      if (result?.id) {
        const options = result.options || {}
        for (const key in options) {
          eventPropDic.value.push({ code: key, value: options[key] })
        }
        updateEventPropDic = result
      } else {
        updateEventPropDic.id = 0
        updateEventPropDic.inAllEvents = true
        updateEventPropDic.events = []
        updateEventPropDic.type = 'enum'
        updateEventPropDic.propCode = eventPropCode.value
      }
      eventPropDicAlert.value = true
    } else {
      ElMessage.error(res?.msg || '获取枚举配置失败')
    }
  } catch (error) {
    console.error('获取枚举配置失败:', error)
    ElMessage.error('获取枚举配置失败')
  }
}

const addEventPropDic = () => {
  eventPropDic.value.push({ code: '', value: '' })
}

const deleteEventPropDic = (index: number) => {
  eventPropDic.value.splice(index, 1)
}

const saveEventPropDic = async () => {
  // 校验枚举数据
  const hasEmptyData = eventPropDic.value.some((item) => !item.code.trim() || !item.value.trim())
  if (hasEmptyData) {
    ElMessage.error('请填写完整的枚举值和描述')
    return
  }

  try {
    isSavingDict.value = true
    updateEventPropDic.options = {}

    for (const item of eventPropDic.value) {
      updateEventPropDic.options[item.code] = item.value
    }

    const res: any = await saveEventPropDict(updateEventPropDic)
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
      eventPropDicAlert.value = false
    } else {
      ElMessage.error(res?.msg || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    isSavingDict.value = false
  }
}

//营销规则添加
const addRuleCondition = () => {
  const opItemsAdd: any[] = []
  const defaultRuleConditionOpOptions = ruleConditionOpOptions.value.filter((c) => !['everyEQ', 'everyEQOnce'].includes(c.code))

  for (const option of defaultRuleConditionOpOptions) {
    opItemsAdd.push({
      opCode: option.code,
      opName: option.name,
      opDisplayName: option.name,
      opHint: '',
      checked: false,
    })
  }

  ruleConditions.push({
    code: 'value',
    name: '按金额',
    displayName: '按金额',
    unit: '元',
    disableCode: checkStandardSumType('value'),
    disableIMSField: checkNoNeedIMSFieldSumType('value'),
    fieldName: '',
    fieldType: 'double',
    rangeCode: 'once',
    rangeName: '单笔',
    oRangeCode: 'once',
    opCodes: [],
    opData: [],
    opItems: opItemsAdd,
    sceneCodes: [1],
    sceneOptions: sceneOptions,
    index: ruleConditionIndex.value++,
  })
}

const deleteRuleCondition = (index: number) => {
  ruleConditions.splice(index, 1)
}

const checkStandardSumType = (code: string): boolean => {
  return standardSumTypeCodes.value.indexOf(code) > -1
}

const checkNoNeedIMSFieldSumType = (code: string): boolean => {
  const dis = noNeedIMSFieldCodes.value.indexOf(code) > -1
  if (dis) {
    const filtRuleConditions = ruleConditions.filter((e) => e.code == code)
    for (const condition of filtRuleConditions) {
      condition.fieldName = ''
    }
  }
  return dis
}

const checkField = (item: any, index: number) => {
  const filtRuleConditions = ruleConditions.filter((e) => e.code == item.code)
  for (let i = 0; i < filtRuleConditions.length; i++) {
    if (i === index) continue
    filtRuleConditions[i].fieldName = item.fieldName
  }
}

const sumTypeChange = (item: any) => {
  const sumType = ruleConditionSumTypeOptions.value.find((e) => e.code == item.code)
  if (!sumType) return

  item.name = sumType.name
  item.displayName = sumType.name
  item.unit = sumType.unit
  item.disableCode = checkStandardSumType(item.code)
  item.disableIMSField = checkNoNeedIMSFieldSumType(item.code)

  const opItemsAdd: any[] = []
  let chooseOpOptions: any[] = []

  if (['times', 'indays', 'shops', 'commercialtypes'].includes(item.code)) {
    chooseOpOptions = ruleConditionOpOptions.value.filter((e) => !['everyEQOnce', 'everyEQMulti'].includes(e.code))
  } else {
    chooseOpOptions = ruleConditionOpOptions.value.filter((e) => e.code != 'everyEQ')
  }

  for (const option of chooseOpOptions) {
    opItemsAdd.push({
      opCode: option.code,
      opName: option.name,
      opDisplayName: option.name,
      opHint: '',
      checked: false,
    })
  }

  item.opItems = opItemsAdd
  item.opCodes = []
  item.oRangeCode = item.rangeCode
}

const rangeChange = (item: any) => {
  const range = ruleConditionRangeOptions.value.find((e) => e.code == item.rangeCode)
  if (range) {
    item.rangeName = range.name
  }

  const opItemsAdd: any[] = []
  let chooseOpOptions: any[] = []

  if (['times', 'indays', 'shops', 'commercialtypes'].includes(item.code)) {
    if (item.rangeCode == 'once') {
      chooseOpOptions = ruleConditionOpOptions.value.filter((e) => !['everyEQOnce', 'everyEQMulti'].includes(e.code))
    } else {
      chooseOpOptions = ruleConditionOpOptions.value.filter((e) => !['everyEQOnce', 'everyEQMulti', 'range'].includes(e.code))
    }
  } else {
    if (item.rangeCode == 'once') {
      chooseOpOptions = ruleConditionOpOptions.value.filter((e) => !['everyEQ', 'everyEQOnce'].includes(e.code))
    } else {
      chooseOpOptions = ruleConditionOpOptions.value.filter((e) => !['everyEQ', 'range'].includes(e.code))
    }
  }

  for (const option of chooseOpOptions) {
    opItemsAdd.push({
      opCode: option.code,
      opName: option.name,
      opDisplayName: option.name,
      opHint: '',
      checked: false,
    })
  }

  item.opItems = opItemsAdd
  item.opCodes = []
  item.oRangeCode = item.rangeCode
}

const opValChange = (checked: boolean, opCode: string, item: any) => {
  const opDisplay = item.opItems.find((o: any) => o.opCode == opCode)
  if (opDisplay) {
    opDisplay.checked = checked
  }
}

const handleBuildData = (result) => {
  Object.assign(eventConfigModel, result.eventConfig)
  eventConfigExtendsModel = result.eventConfigExtends || {}

  // 处理营销规则数据
  if (eventConfigExtendsModel?.sumUIModel) {
    // 这里保留原有的复杂逻辑处理营销规则
    const opDataV2 = eventConfigExtendsModel.sumUIModel.opDataV2

    for (let i = 0; i < eventConfigExtendsModel.sumUIModel.sumTypeData.length; i++) {
      const sumTypeData = eventConfigExtendsModel.sumUIModel.sumTypeData[i]
      const rangeData = eventConfigExtendsModel.sumUIModel.rangeData.filter((p: any) => {
        return p.showIn.find((o: any) => o == sumTypeData.code)
      })

      for (let j = 0; j < rangeData.length; j++) {
        const opData = eventConfigExtendsModel.sumUIModel.opData.filter((p: any) => {
          const d = p.showIn.find((o: any) => o == sumTypeData.code)
          const r = p.rangeIn == null || p.rangeIn.find((o: any) => o == rangeData[j].code)
          return d && r
        })

        const opItemsAdd: any[] = []
        const chooseOpOptions = ['times', 'indays', 'shops', 'commercialtypes'].includes(sumTypeData.code)
          ? rangeData[j].code == 'once'
            ? ruleConditionOpOptions.value.filter((e) => !['everyEQOnce', 'everyEQMulti'].includes(e.code))
            : ruleConditionOpOptions.value.filter((e) => !['everyEQOnce', 'everyEQMulti', 'range'].includes(e.code))
          : rangeData[j].code == 'once'
          ? ruleConditionOpOptions.value.filter((e) => !['everyEQ', 'everyEQOnce'].includes(e.code))
          : ruleConditionOpOptions.value.filter((e) => !['everyEQ', 'range'].includes(e.code))

        if (opDataV2) {
          const opModel = opDataV2.find((o: any) => o.code == sumTypeData.code && o.rangeCode == rangeData[j].code)
          for (const option of chooseOpOptions) {
            const opItem = opModel ? opModel.opItems.find((o: any) => o.opCode == option.code) : null
            opItemsAdd.push({
              opCode: option.code,
              opName: option.name,
              opDisplayName: opItem ? opItem.opDisplayName : option.name,
              opHint: opItem ? opItem.opHint : '',
              checked: opItem ? true : false,
            })
          }
        } else {
          for (const option of chooseOpOptions) {
            const opItem = opData.find((o: any) => o.code == option.code)
            opItemsAdd.push({
              opCode: option.code,
              opName: option.name,
              opDisplayName: option.name,
              opHint: '',
              checked: opItem ? true : false,
            })
          }
        }

        const opCodes = opItemsAdd.filter((p) => p.checked).map((p) => p.opCode)
        const sceneCodes = [1]

        // 处理适用范围数据
        if (eventConfigExtendsModel.sumUIModel.sceneRangeData) {
          const sceneRangeData = eventConfigExtendsModel.sumUIModel.sceneRangeData

          // 单日多事件
          if (sceneRangeData.OneDayME?.length > 0) {
            const filterDayMe = sceneRangeData.OneDayME.filter((p: any) => {
              return p.code == rangeData[j].code && p.showIn.find((o: any) => o == sumTypeData.code)
            })
            if (filterDayMe.length > 0) sceneCodes.push(2)
          }

          // 单周多事件
          if (sceneRangeData.OneWeekME?.length > 0) {
            const filterWeekMe = sceneRangeData.OneWeekME.filter((p: any) => {
              return p.code == rangeData[j].code && p.showIn.find((o: any) => o == sumTypeData.code)
            })
            if (filterWeekMe.length > 0) sceneCodes.push(3)
          }

          // 单月多事件
          if (sceneRangeData.OneMonthME?.length > 0) {
            const filterMonthMe = sceneRangeData.OneMonthME.filter((p: any) => {
              return p.code == rangeData[j].code && p.showIn.find((o: any) => o == sumTypeData.code)
            })
            if (filterMonthMe.length > 0) sceneCodes.push(4)
          }

          // 自定义多事件
          if (sceneRangeData.DateRangeME?.length > 0) {
            const filterDateRangeMe = sceneRangeData.DateRangeME.filter((p: any) => {
              return p.code == rangeData[j].code && p.showIn.find((o: any) => o == sumTypeData.code)
            })
            if (filterDateRangeMe.length > 0) sceneCodes.push(5)
          }
        }

        ruleConditions.push({
          code: sumTypeData.code,
          name: sumTypeData.name,
          displayName: sumTypeData.displayName,
          disableCode: checkStandardSumType(sumTypeData.code),
          disableIMSField: checkNoNeedIMSFieldSumType(sumTypeData.code),
          unit: sumTypeData.unit,
          fieldName: sumTypeData.sumUpFieldName ?? '',
          fieldType: getValType(sumTypeData.code),
          rangeCode: rangeData[j].code,
          rangeName: rangeData[j].name,
          oRangeCode: rangeData[j].code,
          opCodes: opCodes,
          opData: opData,
          opItems: opItemsAdd,
          sceneCodes: sceneCodes,
          sceneOptions: sceneOptions,
          index: ruleConditionIndex.value++,
        })
      }
    }
  }
}

const buildData = async () => {
  if (!eventCode.value) {
    return
  }

  try {
    const res: any = await getEventConfig({
      eventCode: eventCode.value,
    })

    if (res.bizCode === 1 && res.data) {
      const result = res.data
      handleBuildData(result)
    } else {
      ElMessage.error(res?.msg || '获取事件配置失败')
    }
  } catch (error) {
    console.error('获取事件配置失败:', error)
    ElMessage.error('获取事件配置失败')
  }
}

//保存
const save = async () => {
  // 先进行表单校验
  const isValid = await validateForm()
  if (!isValid) {
    return
  }

  ElMessageBox.confirm('确定保存？', '提示', {
    confirmButtonText: '保 存',
    cancelButtonText: '取 消',
    roundButton: true,
    type: 'warning',
  })
    .then(async () => {
      if (isSubmitting.value) return

      try {
        isSubmitting.value = true

        // 商场ID字段，用户ID字段，事件发生时间字段
        if (eventConfigModel.eventProps.length > 0 && eventConfigModel.eventProps[0].fieldName == MALL_ID.value) {
          eventConfigModel.mallIDField = eventConfigModel.eventProps[0].mappingFieldName
        }
        if (eventConfigModel.eventProps.length > 1 && eventConfigModel.eventProps[1].fieldName == USER_ID.value) {
          eventConfigModel.userIDField = eventConfigModel.eventProps[1].mappingFieldName
        }
        if (eventConfigModel.eventProps.length > 2 && eventConfigModel.eventProps[2].fieldName == REAL_EVENT_TIME.value) {
          eventConfigModel.eventTimeFieldName = eventConfigModel.eventProps[2].mappingFieldName
        }

        eventConfigModel.subscribeDataDict = {
          MallID: eventConfigModel.mallIDField,
          UserID: eventConfigModel.userIDField,
        }
        eventConfigModel.operationCode = eventConfigModel.id == 0 ? 'insert' : 'update'

        // 处理营销规则数据
        if (ruleConditions.length > 0) {
          if (!eventConfigExtendsModel) {
            eventConfigExtendsModel = {}
          }

          let sumUpAmountProp = ''
          let sumUpIntegerProp = ''
          const sumUIModel = {
            sumTypeData: [] as any[],
            rangeData: [] as any[],
            sceneRangeData: {} as any,
            opData: [] as any[],
            smData: [] as any[],
            opDataV2: [] as any[],
          }

          if (eventConfigExtendsModel?.sumUIModel?.smData) {
            sumUIModel.smData = eventConfigExtendsModel.sumUIModel.smData
          }

          for (const cond of ruleConditions) {
            // IMS累计字段
            if (cond.code == 'value' && sumUpAmountProp == '') {
              sumUpAmountProp = cond.fieldName
            } else if (cond.code == 'integrals' && sumUpIntegerProp == '') {
              sumUpIntegerProp = cond.fieldName
            }

            // 规则
            let sumTypeDataItem = sumUIModel.sumTypeData.find((p) => p.code == cond.code)
            if (!sumTypeDataItem) {
              const fieldType = cond.fieldName.length > 0 ? eventConfigModel.eventProps.find((o) => o.fieldName == cond.fieldName)?.type || '' : ''

              sumUIModel.sumTypeData.push({
                code: cond.code,
                name: cond.name,
                displayName: cond.displayName,
                sumUpFieldName: cond.fieldName,
                type: fieldType,
                unit: cond.unit,
              })
            }

            // 运算周期处理
            if (cond.sceneCodes.indexOf(1) >= 0) {
              let rangeDataItem = sumUIModel.rangeData.find((p) => p.code == cond.rangeCode)
              if (!rangeDataItem) {
                sumUIModel.rangeData.push({
                  code: cond.rangeCode,
                  name: cond.rangeName,
                  showIn: [cond.code],
                  hint: '',
                })
              } else {
                const si = rangeDataItem.showIn.filter((i: any) => i == cond.code)
                if (si.length == 0) {
                  rangeDataItem.showIn.push(cond.code)
                }
              }
            }

            // 处理多事件场景
            for (let sceneCode of [2, 3, 4, 5]) {
              if (cond.sceneCodes.indexOf(sceneCode) >= 0) {
                const sceneKeys = ['', '', 'OneDayME', 'OneWeekME', 'OneMonthME', 'DateRangeME']
                const sceneKey = sceneKeys[sceneCode]

                if (!sumUIModel.sceneRangeData[sceneKey]) {
                  sumUIModel.sceneRangeData[sceneKey] = []
                }

                const sceneData = sumUIModel.sceneRangeData[sceneKey]
                let rangeDataItem = sceneData.find((p: any) => p.code == cond.rangeCode)

                if (!rangeDataItem) {
                  sceneData.push({
                    code: cond.rangeCode,
                    name: cond.rangeName,
                    showIn: [cond.code],
                    hint: '',
                  })
                } else {
                  const si = rangeDataItem.showIn.filter((i: any) => i == cond.code)
                  if (si.length == 0) {
                    rangeDataItem.showIn.push(cond.code)
                  }
                }
              }
            }

            // 运算符处理
            const checkedOpItems = cond.opItems.filter((p: any) => p.checked)
            for (const condOpItem of checkedOpItems) {
              let opDataRow = sumUIModel.opData.find((p) => p.code == condOpItem.opCode)
              if (!opDataRow) {
                sumUIModel.opData.push({
                  code: condOpItem.opCode,
                  name: condOpItem.opName,
                  showIn: [cond.code],
                  rangeIn: [cond.rangeCode],
                  hint: '',
                })
              } else {
                const si = opDataRow.showIn.filter((i: any) => i == cond.code)
                if (si.length == 0) {
                  opDataRow.showIn.push(cond.code)
                }

                const ri = opDataRow.rangeIn.filter((i: any) => i == cond.rangeCode)
                if (ri.length == 0) {
                  opDataRow.rangeIn.push(cond.rangeCode)
                }
              }
            }

            // 运算符扩展数据
            sumUIModel.opDataV2.push({
              code: cond.code,
              rangeCode: cond.rangeCode,
              opItems: checkedOpItems,
            })
          }

          eventConfigExtendsModel.eventCode = eventConfigModel.eventCode
          eventConfigExtendsModel.sumUIModel = sumUIModel
          eventConfigExtendsModel.sumUpProp = sumUpAmountProp
          eventConfigExtendsModel.sumUpIntegral = sumUpIntegerProp
          eventConfigExtendsModel.codeStatus = null
        } else {
          eventConfigExtendsModel = null
        }

        eventConfigModel.eventConfigExtends = eventConfigExtendsModel && Object.keys(eventConfigExtendsModel)?.length > 0 ? eventConfigExtendsModel : null

        const res: any = await saveEventConfig(eventConfigModel)
        if (res.bizCode === 1) {
          ElMessageBox.confirm('保存成功', '提示', {
            type: 'success',
            confirmButtonText: '确定',
            showCancelButton: false,
            roundButton: true,
            showClose: false,
            closeOnClickModal: false,
          }).then(() => {
            router.back()
          })
        } else {
          ElMessage.error(res?.msg || '保存失败！')
        }
      } catch (error) {
        ElMessage.error('保存失败！')
      } finally {
        isSubmitting.value = false
      }
    })
    .catch(() => {})
}

// 返回
const cancel = () => {
  router.back()
}

const getValType = (code: string): string => {
  if (['value', 'integrals'].includes(code)) {
    return 'double'
  } else {
    return 'int'
  }
}

const getTypeList = async () => {
  try {
    const res: any = await getEventTypeList()
    if (res.bizCode === 1 && res.data) {
      eventList.value = res.data.map((item: any) => ({
        id: item.id,
        name: item.name,
      }))
    }
  } catch (error) {
    ElMessage.error('获取事件类型列表失败')
  }
}

// 项目选择变化处理
const handleProjectChange = (e: any) => {
  setTimeout(() => {
    clearValidation()
  }, 50)
}

// 获取复制数据
const getCopyData = (copyData: any) => {
  try {
    const result = JSON.parse(copyData)
    handleBuildData(result)
    localStorage.removeItem('MA_COPY_EVENT_DATA')
  } catch (e) {
    ElMessage.error('复制数据格式错误！')
  }
}

onMounted(() => {
  if (isFromCopy.value) {
    const copyData: any = localStorage.getItem('MA_COPY_EVENT_DATA')
    if (copyData) {
      getCopyData(copyData)
      getTypeList()
      return
    }
  }
  setEventData()
  setCondition()
  buildData()
  getTypeList()
})
</script>

<style lang="scss" scoped>
.stepModule {
  margin-bottom: 30px;
  > h3 {
    margin-bottom: 10px;
    border-bottom: 1px solid var(--el-border-color-lighter);
    span {
      display: inline-block;
      height: 30px;
      line-height: 30px;
      font-size: 14px;
      color: #333;
      font-weight: 400;
      padding-right: 30px;
      padding-left: 10px;
      background: url('@/assets/images/stepbg.png') no-repeat;
      background-size: 100% 100%;
    }
  }
}

:deep(.el-form-item__error) {
  position: static;
  margin-top: 2px;
}

:deep(.el-table) {
  .el-form-item {
    margin-bottom: 0;
  }
}
</style>
