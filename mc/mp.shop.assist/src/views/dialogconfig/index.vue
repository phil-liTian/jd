<!--对话技能-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-container-box">
        <el-alert title="注意：需开启下方技能，消费助手小程序才会依据技能能力进行回复" type="warning" show-icon> </el-alert>
        <div class="switchboxes">
          <div class="sitem" :key="item.type" v-for="(item, index) in found">
            <div class="sinner">
              <img :src="item.imgurl" />
              <div class="rcon">
                <h4 class="rtit">{{ item.name }}<el-switch v-model="item.open" @change="handleswitch(index, 0)"
                    data-index="{{ index }}" v-if="item.type != 8"></el-switch></h4>
                <ul v-if="item.type != 8">
                  <li :key="cindex" v-for="(citem, cindex) in item.info">{{ citem }}</li>
                </ul>
                <div class="spcon" v-else>
                  <ul>
                    <li v-for="(sitem, sindex) in cuspointdata" :key="sindex">
                      <div class="stit">
                        <h4>{{ sitem.name }}</h4>
                        <el-switch v-model="sitem.open" @change="handleswitch(sindex, 1)"></el-switch>
                      </div>
                      <div class="sbar">{{ sitem.word }}</div>
                    </li>
                  </ul>
                  <!-- <div class="aitips" v-if="item.type == 4">
                    ai小票积分能力需单独购买才可使用<el-link type="primary"
                      >前往购买<el-icon><ArrowRight /></el-icon
                    ></el-link>
                  </div> -->
                </div>
              </div>
            </div>
            <div class="tipbox" v-if="item.type == 4 || item.type == 7 || item.type == 8">
              <el-link type="primary" @click="showpromt(index)">技能提示语配置></el-link>
              <el-link type="primary" style="margin-left: 10px;" @click="showConect(index)" v-if="item.type == 4">关联交互配置></el-link>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>

  <!--技能提示语配置-->
  <el-dialog v-model="showModel" title="技能提示语配置" width="600px">
    <el-input type="textarea" v-model="jndialog.content" :rows="6" :placeholder="jndialog.defaulttext" maxlength="500"
      show-word-limit></el-input>
    <div class="el-form-item--help">示例：{{ jndialog.exampletxt }}</div>
    <div class="el-form-item--help">注：{{ jndialog.warntxt }}</div>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" plain @click="showModel = !showModel">取消</el-button>
        <el-button type="primary" @click="savetips(jnpopindex)">确定</el-button>
      </div>
    </template>
  </el-dialog>

  <!--配置技能提示语弹框-->
  <el-dialog title="提示" v-model="centerDialogVisible" width="30%" center>
    <span>当前技能尚未配置提示语，请配置完成后再开启技能。</span>
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" @click="centerDialogVisible = false">确 定</el-button>
      </div>
    </template>
  </el-dialog>

  <!--关联交互配置-->
  <el-dialog v-model="connectModel" title="关联交互配置" width="600px">
    <!-- <div style="margin-bottom: 8px;">停车查询营销文案</div>
    <el-input type="textarea" v-model="jndialog.content" :rows="6" :placeholder="jndialog.defaulttext" maxlength="500"
      show-word-limit></el-input>
    <div class="el-form-item--help">注：{{ jndialog.warntxt }}</div> -->
    <el-form-item label="营销按钮">
      <el-radio-group v-model="jndialog.button">
        <el-radio :label="1">去积分</el-radio>
        <el-radio :label="2">积分换券</el-radio>
      </el-radio-group>
    </el-form-item>
    <el-form-item label="打开内容" v-if="jndialog.button == 2">
      <System
        ref="editSysAd"
        :isPianYi="true"
        :sysOption="sysOption"
        :isSelect="false"
        :sysFuncId="jndialog.sysFunctionResId || ''"
        :sysRes="sysRes"
        :mallID="mallID"
        @typeHandle="typeHandle"
        tip="请选择跳转地址"
      ></System>
    </el-form-item>
    
    <template #footer>
      <div class="dialog-footer">
        <el-button type="primary" plain @click="connectModel = !connectModel">取消</el-button>
        <el-button type="primary" @click="saveInteract()" :loading="interactLoading">确定</el-button>
      </div>
    </template>
  </el-dialog>
</template>
<script lang="ts" setup>
import System from '@/components/System/index.vue'
import { ArrowRight } from '@element-plus/icons-vue'
const route = useRoute()
import { ElMessage } from 'element-plus'
const mallID = ref(route.query.mallID || '0')
const taboptions = ref([
  {
    name: '地图导航',
    imgurl: 'https://i1.mallcoo.cn/sp_mall/7bm0m430-0531-4e23-a552-734c296bac69.png',
    info: ['场内店铺查找', '智能导航指引'],
    type: 1,
    open: false,
  },
  // {
  //   name: '活动优惠咨询',
  //   imgurl: 'https://i1.mallcoo.cn/sp_mall/77memc3d-6400-40bd-9bbb-3bef8fcc5ac1.png',
  //   info: ['最新活动、优惠、团购查询', '快捷领取商场、商户优惠'],
  //   type: 2,
  //   open: false,
  // },
  {
    name: '停车缴费',
    imgurl: 'https://i1.mallcoo.cn/sp_mall/7fmcm968-451f-48cb-be75-7bdc02e7dede.png',
    info: ['停车费查询', '自助缴费'],
    type: 4,
    open: false,
  },
  {
    name: '消费积分',
    imgurl: 'https://i1.mallcoo.cn/sp_mall/72m0m81e-d86f-4cc4-8aa0-885476851b04.png',
    info: ['AI票据识别', '支付渠道自动积分'],
    type: 8,
    open: false,
  },
  {
    name: '公共设施',
    imgurl: 'https://i1.mallcoo.cn/sp_mall/7fp6523d-dee3-4b5d-8632-304a3d7acf5d.png',
    info: ['厕所、母婴室等公共设施查询', '客服台位置导航'],
    type: 7,
    open: false,
  },
  {
    name: '人工客服',
    imgurl: 'https://i1.mallcoo.cn/sp_mall/71m1m472-bb87-4db8-ac11-1441c7112b6c.png',
    info: ['人工客服回复', '坐席分配'],
    type: 5,
    open: false,
  },
])

const cuspoint = ref([
  {
    name: 'AI票据识别',
    word: '积分查询、AI小票智能积分',
    open: false,
    type: 3,
  },
  {
    name: '支付渠道自动积分',
    word: '微信、支付宝商圈自动积分',
    open: false,
    type: 6,
  },
])

const jndialog = ref({
  content: '',
  defaulttext: '',
  exampletxt: '',
  warntxt: '',
  button: '',
  sysFunctionResId: ''
})
const showModel = ref(false)
const jnpopindex = ref()
const found = ref([])
const cuspointdata = ref([])
const centerDialogVisible = ref(false)

onMounted(async () => {
  getPluginHoldList()
})

//获取对话配置列表
const getPluginHoldList = async () => {
  const res: any = await getPluginHoldListApi({
    mallId: mallID.value,
  })
  if (res?.bizCode == 1 && res.data) {
    let list = res.data
    // type: 1|地图导航,2|活动优惠咨询,3|ai小票积分,4|停车缴费,5|人工客服,6|支付渠道自动积分
    found.value = []
    cuspointdata.value = []
    list.forEach((item: any) => {
      taboptions.value.find((obj) => {
        if (obj.type == item.type) {
          let c: any = Object.assign({}, obj, { open: item.open, prompt: item.prompt, interactConfig: item.interactConfig })
          found.value.push(c)
        }
      })
      cuspoint.value.find((obj) => {
        if (obj.type == item.type && (obj.type == 3 || obj.type == 6)) {
          let c: any = Object.assign({}, obj, { open: item.open, prompt: item.prompt })
          cuspointdata.value.push(c)
        }
      })
    })
    found.value.splice(2, 0, taboptions.value[2])
  }
}

// 点击开关
const handleswitch = async (index: any, num) => {
  let postData = {}
  if (num == 1) {
    postData = { mallId: mallID.value, open: cuspointdata.value[index].open, prompt: cuspointdata.value[index].prompt, type: cuspointdata.value[index].type }
  } else {
    postData = {
      mallId: mallID.value,
      open: found.value[index].open,
      prompt: found.value[index].prompt,
      type: found.value[index].type,
    }
  }
  const res: any = await openPluginHoldApi(postData)
  if (res?.bizCode == 1) {
  }
}

//保存技能提示语
const savetips = (num: number) => {
  if (num == 2) {
    //消费积分类型时，调用2次保存配置语
    HandleSavetips(3)
    HandleSavetips(6)
  } else {
    let type = found.value[jnpopindex.value].type
    HandleSavetips(type)
  }
}
const HandleSavetips = async (idx: number) => {
  let promp = jndialog.value.content
  let postData = { mallId: mallID.value, open: found.value[jnpopindex.value].open, prompt: promp, type: idx }

  const res: any = await savePromptApi(postData)
  if (res?.bizCode == 1) {
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
      duration: 3 * 1000,
    })
  }
  getPluginHoldList()
  showModel.value = false
}

const interactLoading = ref(false)
const saveInteract = async () => {
  // if(!jndialog.value.content) {
  //   ElMessage.error('请输入停车查询营销文案')
  //   return
  // }
  if(jndialog.value.button == 2) {
    const d: any = await editSysValidate(editSysAd.value)
    if(!d) {
      ElMessage.error('请选择打开内容')
      return
    }
    interactLoading.value = true
    const sys_res: any = await updateSysfunctionResApi({
      updateList: [
        {
          MallID: mallID.value,
          ...d,
        },
      ],
    })
    if (sys_res) {
      let [sysFuncId] = sys_res
      jndialog.value.sysFunctionResId = sysFuncId
      
    }else {
      interactLoading.value = false
    }
  }
  interactLoading.value = true
  let { content, button, sysFunctionResId } = jndialog.value
  if(button == 1) sysFunctionResId = ''
  const res: any = await saveInteractConfig({
    mallId: mallID.value, 
    open: found.value[jnpopindex.value].open, 
    prompt: found.value[jnpopindex.value].prompt, 
    type: 4, 
    interactConfig: {
      button,
      sysFunctionResId,
      content,
    }
  })
  interactLoading.value = false
  if (res?.bizCode == 1) {
    connectModel.value = false
  } else {
    ElMessage({
      message: res?.msg,
      type: 'error',
      duration: 3 * 1000,
    })
  }
  getPluginHoldList()
  connectModel.value = false
}
const editSysValidate = async (type: any) => {
  const formEL: any = type
  return new Promise((resolve) => {
    formEL?.getRefForm().validate((valid, fields) => {
      if (valid) {
        let data = formEL.getData()
        return resolve(data)
      } else {
        return resolve('')
      }
    })
  })
}

//显示技能提示弹框
const showpromt = (index: any) => {
  showModel.value = true
  jnpopindex.value = index
  if (index == 2) {
    jndialog.value.content = cuspointdata.value[1].prompt
  } else {
    jndialog.value.content = found.value[index].prompt
  }

  if (index == 1) {
    jndialog.value.defaulttext = '建议您配置停车场规则，例如计费规则等'
    jndialog.value.exampletxt = '车辆入场15分钟内免收停车费，停车满1小时收费10元，8小时封顶'
    jndialog.value.warntxt = '上方提示语将作为消费助手关于停车缴费类问题的训练材料，AI将基于上方提示语内容回复用户停车缴费问题'
  } else if (index == 2) {
    jndialog.value.defaulttext = '建议您配置消费积分规则，例如消费积分比例等'
    jndialog.value.exampletxt = '金卡银卡会员，每消费1元可积1分，白金卡可享受双倍积分。'
    jndialog.value.warntxt = '上方提示语将作为消费助手关于积分类问题的训练材料，AI将基于上方提示语内容回复用户积分类型问题'
  } else if (index == 4) {
    jndialog.value.defaulttext = '公共设施位置配置，例如1楼有母婴室等'
    jndialog.value.exampletxt = '场内公共设施有：1楼、2楼、B2有母婴室；除一楼外每层楼都有卫生间；1楼与4楼有客服台。'
    jndialog.value.warntxt = '上方提示语将作为消费助手关于公共设施类问题的训练材料，AI将基于上方提示语内容回复用户公共设施问题'
  }
}

const connectModel = ref(false)
const editSysAd = ref('')
const showConect = (index: any) => {
  connectModel.value = true
  jnpopindex.value = index
  const { button, content, sysFunctionResId } = found.value[index].interactConfig
  jndialog.value.button = button
  jndialog.value.content = content
  jndialog.value.sysFunctionResId = sysFunctionResId
  jndialog.value.defaulttext = '请输入停车信息查询后提示文案，例如亲爱的会员，您可以使用积分兑换免费停车券'
  jndialog.value.exampletxt = ''
  jndialog.value.warntxt = '注：上方提示语将作为消费助手关于回答用户查询停车信息问题后展示的回复文案，可用于引导用户缴费支付优惠规则，如使用积分抵扣/使用积分兑换停车券等'
  getSysData(sysFunctionResId)
}
const sysOption: any = reactive([
  { value: 1, text: '系统功能', show: true },
  { value: 2, text: '自定义链接', show: true },
  { value: 3, text: '小程序跳转', show: true },
])
const sysRes = ref(null)
const typeHandle = (CmsType: any) => {
  // console.log(CmsType, 'typeHandle')
}
const getSysData = async (sysFunctionResId: any) => {
  if(!sysFunctionResId) return
  const res1: any = await getSysfunctionResListApi({ resIDList: [sysFunctionResId] })
  if(res1?.length) {
    sysRes.value = res1[0]
  }
}
</script>
<style lang="scss" scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  height: 57px;
  line-height: 57px;
  padding: 0 20px;
  border-bottom: 1px solid #e4e7ed;
  background-color: #fff;

  h1 {
    margin: 0;
    font-size: 18px;
    color: #303133;
    line-height: 57px;
  }
}

.mg-container-box {
  margin: 20px 0 0 20px;
}

.switchboxes {
  display: flex;
  flex-wrap: wrap;
  width: 100%;
  margin-top: 20px;

  .sitem {
    width: 23%;
    margin-right: 30px;
    margin-bottom: 30px;
    background: #fff;
    box-shadow: 0 2px 14px 0 rgba(0, 0, 0, 0.05);
    border-radius: 8px;

    &:nth-child(4n) {
      margin-right: 0;
    }

    .sinner {
      position: relative;
      display: flex;
      padding: 20px;
      height: 210px;

      img {
        width: 80px;
        height: 80px;
      }
    }

    .rcon {
      margin-left: 20px;
      flex: 1;

      .rtit {
        position: relative;
        width: 100%;
        margin: 0;
        font-size: 18px;

        .el-switch {
          position: absolute;
          right: 0;
          top: -5px;
        }
      }

      ul {
        padding-left: 20px;
        list-style-type: none;
        margin: 10px 0;

        li {
          position: relative;
          font-size: 14px;
          color: #909399;

          &:before {
            content: '';
            width: 6px;
            height: 6px;
            background: #8ff300;
            border-radius: 100%;
            position: absolute;
            left: -15px;
            top: 7px;
          }
        }
      }

      .spcon {
        li:before {
          top: 13px;
        }

        h4 {
          margin: 0;
          font-size: 14px;
          color: #303133;
        }

        .stit {
          display: flex;
          align-items: center;
          justify-content: space-between;
        }

        li {
          margin-bottom: 10px;
        }
      }
    }

    .aitips {
      font-size: 14px;

      .el-link {
        margin-left: 10px;
        margin-top: -3px;
      }
    }

    .tipbox {
      border-top: 1px #e8eaef solid;
      text-align: center;
      padding: 15px 0;
    }
  }
}
</style>
