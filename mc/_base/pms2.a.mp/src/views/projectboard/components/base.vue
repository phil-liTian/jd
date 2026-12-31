<template>
  <div>
    <div class="tit-bar">
      <h1>[{{ optInfo.data.mallId }}]{{ optInfo.data.mallName }}</h1>
      <div class="tips" v-if="optInfo.data.lossStatus === 2">
        <span class="txt">已流失 (流失时长{{ optInfo.data.lossDays }}天)</span>
        <el-tooltip placement="top-start">
          <template #content>流失原因分类：{{ optInfo.data.lossTypeStr }}<br />流失原因：{{ optInfo.data.lossReason }}</template>
          <el-icon color="#F56C6C" class="no-inherit"><WarningFilled /></el-icon>
        </el-tooltip>
      </div>
    </div>
    <div class="tit-info">
      <div>
        <el-button type="primary" plain @click="gotoContract()" v-if="checkPermission('CheckMallContractList')">查看项目关联合同信息</el-button>
        <div class="lmar">
          <el-icon color="#606266" class="no-inherit"><OfficeBuilding /></el-icon
          ><span class="ltxt">所属集团：[{{ optInfo.data.groupId }}] {{ optInfo.data.groupName }}</span>
        </div>
        <div class="lmar">
          <el-icon color="#606266" class="no-inherit"><DataLine /></el-icon
          ><span class="ltxt">关联BI项目组：[{{ optInfo.data.projectId }}] {{ optInfo.data.projectName }}</span>
        </div>
      </div>
      <div class="right">
        <div class="ritem">
          <div class="tit">项目状态</div>
          <div class="cont red" v-if="optInfo.data.mallStatus === 0">冻结</div>
          <div class="cont" v-if="optInfo.data.mallStatus === 1">正常</div>
          <div class="line"></div>
        </div>
        <div class="ritem">
          <div class="tit">使用环境</div>
          <div class="cont" v-if="optInfo.data.mallEntType === 1">正式</div>
          <div class="cont" v-if="optInfo.data.mallEntType === 2">测试</div>
          <div class="line"></div>
        </div>
        <div class="ritem">
          <div class="tit">项目分级</div>
          <div class="cont">{{ optInfo.data.projectType }}</div>
          <div class="line"></div>
        </div>
        <div class="ritem">
          <div class="tit">本年度会员增量</div>
          <div class="cont blue">{{ toThousands(optInfo.data.memberCountYear) }}</div>
          <div class="line"></div>
        </div>
        <div class="ritem end">
          <div class="tit end">会员总量</div>
          <div class="cont">{{ toThousands(optInfo.data.memberCountTotal) }}</div>
        </div>
      </div>
    </div>
    <div class="operation2-box">
      <div class="box">
        <span class="title">项目运营信息</span>
        <el-button type="primary" @click="gotoProjectHome()">管理项目</el-button>
        <el-container>
          <div class="citem">
            <span class="txt"
              >客户主责区域：<span class="txt cont">{{ optInfo.data.signArea }}</span></span
            >
          </div>
          <div class="citem">
            <span class="txt"
              >运营区域：<span class="txt cont">{{ optInfo.data.optArea }}</span></span
            >
          </div>
          <div class="citem">
            <span class="txt"
              >运营经理：<span class="txt cont">[{{ optInfo.data.custManager }}]{{ optInfo.data.custManagerName }}</span></span
            >
            <!-- <el-tooltip placement="top-start" :content="opManager" raw-content>
              <el-icon class="icon"><Warning /></el-icon>
            </el-tooltip> -->
          </div>
          <div class="citem">
            <span class="txt"
              >项目经理：<span class="txt cont">[{{ optInfo.data.projectManager }}]{{ optInfo.data.projectManagerName }}</span></span
            >
          </div>
          <div class="citem">
            <span class="txt"
              >商务经理：<span class="txt cont">[{{ optInfo.data.bizManager }}]{{ optInfo.data.bizManagerName }}</span></span
            >
          </div>
        </el-container>
        <el-row>
          <el-col :span="3"
            ><div class="bitem">
              <div class="tit">
                当前实施节点<el-tooltip placement="top-start" content="项目运营平台实施节点">
                  <el-icon class="icon"><Warning /></el-icon>
                </el-tooltip>
              </div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 0">未进入实施节点</div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 11">待开通确认</div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 12">待上线确认</div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 13">待终验确认</div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 14">完成终验确认</div>
              <div class="cont orange" v-if="optInfo.data.putStatus === 99">无需实施</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">
                首签时间<el-tooltip placement="top-start" content="项目运营平台对应首签订单合同系统归档时间">
                  <el-icon class="icon"><Warning /></el-icon>
                </el-tooltip>
              </div>
              <div class="cont">{{ optInfo.data.signTime }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">
                首次上线确认时间<el-tooltip placement="top-start" content="项目运营平台的上线确认时间">
                  <el-icon class="icon"><Warning /></el-icon>
                </el-tooltip>
              </div>
              <div class="cont">{{ optInfo.data.firstTime }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="3"
            ><div class="bitem">
              <div class="tit">维保状态</div>
              <div class="cont" v-if="optInfo.data.maintStatus === 0">未开始</div>
              <div class="cont" v-if="optInfo.data.maintStatus === 1">正常</div>
              <div class="cont" v-if="optInfo.data.maintStatus === 2">即将过期</div>
              <div class="cont" v-if="optInfo.data.maintStatus === 3">已延期</div>
              <div class="cont red" v-if="optInfo.data.maintStatus === 4">已过期</div>
              <div class="cont red" v-if="optInfo.data.maintStatus === 5">已停用</div>
              <div class="cont" v-if="optInfo.data.maintStatus === 99">待上线维保确认</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">运营平台到期时间</div>
              <div class="cont red">{{ optInfo.data.mallEndTime }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="2"
            ><div class="bitem">
              <div class="tit">
                合作时长<el-tooltip placement="top-start" content="项目首签时间到流失日期的时长，若未流失则为首签时间至今时长">
                  <el-icon class="icon"><Warning /></el-icon>
                </el-tooltip>
              </div>
              <div class="cont">{{ toThousands(optInfo.data.cooperateDays) }}天</div>
            </div>
          </el-col>
        </el-row>
        <el-row class="bitem-mar">
          <el-col :span="3"
            ><div class="bitem">
              <div class="tit">短信供应商</div>
              <div class="cont">{{ optInfo.data.smsSupplier }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">车场供应商</div>
              <div class="cont">{{ optInfo.data.parkSupplier }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">CRM类型</div>
              <div class="cont">{{ optInfo.data.crmType }}</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="3"
            ><div class="bitem">
              <div class="tit">公众号授权状态</div>
              <div class="cont" v-if="optInfo.data.wechatPlatAuth === 0">未授权</div>
              <div class="cont" v-if="optInfo.data.wechatPlatAuth === 1">正常</div>
              <div class="line"></div>
            </div>
          </el-col>
          <el-col :span="5"
            ><div class="bitem">
              <div class="tit">
                微信小程序授权状态<span class="tit blue">{{ optInfo.data.wechatAppAuthTypeStr }}</span>
              </div>
              <div class="cont" v-if="optInfo.data.wechatAppAuth === 0">未授权</div>
              <div class="cont" v-if="optInfo.data.wechatAppAuth === 1">正常</div>
            </div>
          </el-col>
        </el-row>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { getOperateScanInfo } from '@/api/operate'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { toThousands } from '@/utils/index'
const use_Router = useRouter()
const router = useRoute()
let optInfo = reactive({
  data: {
    mallId: '',
    mallName: '',
    lossStatus: 0,
    lossDays: '',
    lossTypeStr: '',
    lossReason: '',
    groupId: '',
    groupName: '',
    projectId: '',
    projectName: '',
    mallStatus: 0,
    mallEntType: 0,
    projectType: '',
    memberCountYear: '',
    memberCountTotal: '',
    signArea: '',
    optArea: '',
    custManager: '',
    custManagerName: '',
    projectManager: '',
    projectManagerName: '',
    bizManager: '',
    bizManagerName: '',
    putStatus: 0,
    signTime: '',
    firstTime: '',
    maintStatus: 0,
    mallEndTime: '',
    cooperateDays: '',
    smsSupplier: '',
    parkSupplier: '',
    crmType: '',
    wechatPlatAuth: 0,
    wechatAppAuth: 0,
    wechatAppAuthTypeStr: '',
  },
})

const getInfo = async () => {
  const res: any = await getOperateScanInfo({
    mallId: router.query.mallId,
  })
  if (res.d.bizCode === 1) {
    optInfo.data = res.d.data
    optInfo.data.lossTypeStr = ''
    optInfo.data.wechatAppAuthTypeStr = ''
    switch (res.d.data.wechatAppAuthType) {
      case 1:
        optInfo.data.wechatAppAuthTypeStr = '(标准)'
        break
      case 2:
        optInfo.data.wechatAppAuthTypeStr = '(定制)'
        break
      case 3:
        optInfo.data.wechatAppAuthTypeStr = '(标+定)'
        break
    }
    switch (res.d.data.lossTypeId) {
      case 0:
        optInfo.data.lossTypeStr = res.d.data.lossType
        break
      case 1:
        optInfo.data.lossTypeStr = '被收购'
        break
      case 2:
        optInfo.data.lossTypeStr = '倒闭'
        break
      case 3:
        optInfo.data.lossTypeStr = '更换供应商'
        break
      case 4:
        optInfo.data.lossTypeStr = '经营问题'
        break
      case 5:
        optInfo.data.lossTypeStr = '未知原因'
        break
      case 6:
        optInfo.data.lossTypeStr = '项目夭折'
        break
      case 8:
        optInfo.data.lossTypeStr = '资金锻炼'
        break
      case 9:
        optInfo.data.lossTypeStr = '自建平台'
        break
    }
  } else {
    ElMessage.error(res.d.msg)
  }
}

const gotoContract = () => {
  use_Router.push({
    path: '/a/pms2/projectboard/contract',
    query: {
      mallId: router.query.mallId,
    },
  })
}
const gotoProjectHome = () => {
  window.open(`${process.env.VUE_APP_LOCAL}a/home/mall/index?mallID=${router.query.mallId}`)
}

onMounted(() => {
  // 初始进入后加载数据
  getInfo()
})
</script>
<style scoped lang="scss">
.tit-bar {
  display: flex;
  height: 57px;
  padding: 0px 20px;
  background-color: #fff;
  align-items: center;
  h1 {
    margin: 0px;
    font-size: 24px;
    color: #303133;
  }
  .tips {
    height: 20px;
    background: rgba(245, 108, 108, 0.1);
    border: 0.5px solid rgba(245, 108, 108, 0.3);
    border-radius: 10px;
    padding: 4px 10px;
    display: flex;
    margin-left: 10px;
    align-items: center;
    .txt {
      font-size: 12px;
      color: #f56c6c;
      line-height: 12px;
      font-weight: 600;
      margin-right: 5px;
    }
  }
}
.tit-info {
  display: flex;
  padding: 0px 20px;
  background-color: #fff;
  justify-content: space-between;
  .lmar {
    margin-top: 13px;
    display: flex;
  }
  .ltxt {
    font-size: 14px;
    color: #606266;
    line-height: 14px;
    font-weight: 400;
    margin-left: 6px;
  }
  .right {
    display: flex;
    .ritem {
      position: relative;
      padding: 0 25px;
      &.end {
        padding: 0 0 0 25px;
      }
      .tit {
        font-size: 14px;
        color: #606266;
        font-weight: 400;
        &.end {
          text-align: end;
        }
      }
      .cont {
        font-size: 20px;
        margin-top: 10px;
        color: #303133;
        text-align: center;
        font-weight: 500;
        &.red {
          color: #f56c6c;
        }
        &.blue {
          color: #409eff;
        }
      }
      .line {
        position: absolute;
        top: 15px;
        right: 0;
        width: 1px;
        height: 32px;
        background: #e9e9e9;
      }
    }
  }
}
.box {
  background: #f4f9ff;
  border-radius: 4px;
  width: 100%;
  padding: 24px 20px;
  .title {
    font-size: 20px;
    color: #3c4b66;
    font-weight: 600;
    margin-right: 16px;
  }
  .citem {
    background: #e7eff8;
    padding: 5px 15px;
    margin: 12px 10px 24px 0;
    .txt {
      font-size: 14px;
      color: #747b86;
      font-weight: 400;
      &.cont {
        color: #3c4b66;
        margin-left: 5px;
        font-weight: 500;
      }
    }
  }
  .bitem-mar {
    margin-top: 40px;
  }
  .bitem {
    position: relative;
    .tit {
      font-size: 14px;
      color: #747b86;
      font-weight: 400;
      text-align: center;
      &.blue {
        color: #409eff;
      }
    }
    .cont {
      font-size: 16px;
      margin-top: 10px;
      color: #3c4b66;
      text-align: center;
      font-weight: 500;
      &.orange {
        color: #fa6400;
      }
      &.red {
        color: #f56c6c;
      }
    }
    .line {
      position: absolute;
      top: 15px;
      right: 0;
      width: 1px;
      height: 32px;
      background: #e9e9e9;
    }
  }
  .icon {
    position: relative;
    top: 2px;
    margin: 0 2px;
  }
}
.operation2-box {
  margin: 20px 20px 0px 20px;
}
</style>
