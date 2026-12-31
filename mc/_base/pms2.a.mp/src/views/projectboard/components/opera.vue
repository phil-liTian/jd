<template>
  <div class="mg-operation2-box">
    <div class="box">
      <span class="title">项目运营信息</span>
      <el-button type="primary">管理项目</el-button>
      <el-container>
        <div class="citem">
          <span class="txt">客户主责区域：<span class="txt cont">华东</span></span>
        </div>
        <div class="citem">
          <span class="txt">运营区域：<span class="txt cont">华东</span></span>
        </div>
        <div class="citem">
          <span class="txt"
            >运营经理<el-tooltip placement="top-start" :content="opManager" raw-content>
              <el-icon class="icon"><Warning /></el-icon> </el-tooltip
            >：<span class="txt cont">[mc_lx]理想</span></span
          >
        </div>
        <div class="citem">
          <span class="txt"
            >项目经理<el-tooltip placement="top-start" :content="opManager" raw-content>
              <el-icon class="icon"><Warning /></el-icon> </el-tooltip
            >：<span class="txt cont">[mc_wangxinqiang]王新强</span></span
          >
        </div>
        <div class="citem">
          <span class="txt"
            >商务经理<el-tooltip placement="top-start" :content="opManager" raw-content>
              <el-icon class="icon"><Warning /></el-icon> </el-tooltip
            >：<span class="txt cont">[mc_wangxinqiang]王新强</span></span
          >
        </div>
      </el-container>
      <el-row>
        <el-col :span="3"
          ><div class="bitem">
            <div class="tit">当前实施节点</div>
            <div class="cont orange">待上线确认</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">
              首签时间<el-tooltip placement="top-start">
                <template #content>流失原因分类：分类<br />流失原因：原因内容</template>
                <el-icon class="icon"><Warning /></el-icon>
              </el-tooltip>
            </div>
            <div class="cont">2023-04-10 16:52:17</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">首次上线确认时间</div>
            <div class="cont">2023-04-10 16:52:17</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="3"
          ><div class="bitem">
            <div class="tit">维保状态</div>
            <div class="cont">正常</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">运营平台到期时间</div>
            <div class="cont red">2023-04-10 16:52:17</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="2"
          ><div class="bitem">
            <div class="tit">
              合作时长<el-tooltip placement="top-start">
                <template #content>流失原因分类：分类<br />流失原因：原因内容</template>
                <el-icon class="icon"><Warning /></el-icon>
              </el-tooltip>
            </div>
            <div class="cont">1,277天</div>
          </div>
        </el-col>
      </el-row>
      <el-row class="bitem-mar">
        <el-col :span="3"
          ><div class="bitem">
            <div class="tit">短信供应商</div>
            <div class="cont">海客信使</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">车场供应商</div>
            <div class="cont">任我行</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">CRM类型</div>
            <div class="cont">第三方CRM-泛微</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="3"
          ><div class="bitem">
            <div class="tit">公众号授权状态</div>
            <div class="cont">正常</div>
            <div class="line"></div>
          </div>
        </el-col>
        <el-col :span="5"
          ><div class="bitem">
            <div class="tit">微信小程序授权状态<span class="tit blue">(标准)</span></div>
            <div class="cont">正常</div>
          </div>
        </el-col>
      </el-row>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRoute } from 'vue-router'
const router = useRoute()
let opManager = ref('')

onMounted(() => {
  // 初始进入后加载数据
  let style = 'style="display: flex; justify-content: space-between;"'
  let rstyle = 'style="margin-left:25px"'
  opManager.value = '<div>历史运营经理</div>'
  opManager.value += `<div ${style}><span>[mc_zdq]赵大强</span><span ${rstyle}>2022-03-10</span></div>`
  opManager.value += `<div ${style}><span>[mc_wangbin]王斌</span><span ${rstyle}>2022-02-10</span></div>`
  opManager.value += `<div ${style}><span>[mc_lixiaodao]李小刀</span><span ${rstyle}>2022-01-10</span></div>`
})
</script>
<style scoped lang="scss">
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
</style>
