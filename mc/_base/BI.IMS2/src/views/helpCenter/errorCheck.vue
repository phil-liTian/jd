<template>
  <el-main>
    <div class="errorCheck">
      <div class="errorCheckMain">
        <span>自动化营销计划发生异常，如用户未触达，可通过以下方法进行排查：</span>
        <div class="step">
          <h3><span>STEP 1：检查项目日志</span></h3>
          <div class="stepmain">
            <h4>1、查看营销计划日志是否正常?</h4>
            <ul>
              <li><label>排查路径：</label><span>营销计划列表_操作栏_更多_营销日志</span></li>
              <li>
                <label>排查方法：</label
                ><span>进入营销日志页面，输入用户ID 或手机号，排查营销失败的原因。营销计划日志中若未查到用户营销信息，可通过以下方式继续排查。<br /></span>
              </li>
              <li><label></label><span>营销计划日志中若未查到用户营销日志信息，可通过以下方式继续排查。</span></li>
            </ul>
          </div>
          <div class="stepmain">
            <h4>2、检查营销计划是否被修改?</h4>
            <ul>
              <li><label>排查路径：</label><el-link type="primary" target="_blank" :href="operationLogsUrl">查询操作日志</el-link></li>
              <li><label>排查方法：</label><span>查看营销计划最近是否被修改，如营销计划状态、有效期、营销对象、营销规则、营销资源等信息。</span></li>
            </ul>
          </div>
          <div class="stepmain">
            <h4>3、检查营销计划是否“禁用” 或 "已过期"?</h4>
            <ul>
              <li><label>排查路径：</label><span>IMS后台_营销计划列表 / 消费满赠列表等</span></li>
              <li><label>排查方法：</label><span>若营销计划状态为“禁用”或有效期未开始或已过期，则该营销计划不会触发。</span></li>
            </ul>
          </div>
        </div>
        <div class="step">
          <h3><span>STEP 2：检查用户/会员状态</span></h3>
          <div class="stepmain">
            <h4>4、用户状态、会员状态是否冻结？</h4>
            <ul>
              <li><label>排查路径：</label><el-link type="primary" :href="userListUrl" target="_blank">MP后台_会员积分_会员管理_用户列表</el-link></li>
              <li><label></label><el-link type="primary" :href="mallMemberListUrl" target="_blank">MP后台_会员积分_会员管理_会员列表</el-link></li>
              <li><label>排查方法：</label><span>用户状态或会员状态为“冻结”，则该用户不会被触发营销资源</span></li>
            </ul>
          </div>
        </div>
        <div class="step">
          <h3><span>STEP 3：检查营销资源配置</span></h3>
          <div class="stepmain">
            <h4>5、券库存是否不足?</h4>
            <ul>
              <li><label>排查路径：</label><span>MS后台_营销计划列表_操作栏_编辑</span></li>
              <li><label>排查方法：</label><span>营销计划编辑页，检查营销计划配置的券剩余库存是否大于0，则营销计划不会触发。</span></li>
            </ul>
          </div>
          <div class="stepmain">
            <h4>6、营销资源_微信消息模板是否被微信禁用?</h4>
            <ul>
              <li><label>排查路径：</label><el-link type="primary" target="_blank" href="https://mp.weixin.qq.com/">微信公众号平台_模板消息_我的模板列表</el-link></li>
              <li>
                <label>排查方法：</label
                ><span>登录微信公众号平台_我的模板列表，检查模板消息是否被微信删除，微信模板消息若违规使用引起用户投诉，则会被微信官方删除。</span>
              </li>
            </ul>
          </div>
          <div class="stepmain">
            <h4>7、短信通道是否畅通?</h4>
            <ul>
              <li><label>登录</label><el-link type="primary" target="_blank" :href="mp3rdapiUrl"> 3RD平台接口监控与配置平台</el-link></li>
              <li><label>排查方法：</label>1）检查短信内容是否合规（是否填写退订回复TD等）</li>
              <li><label></label><span>2）向短信服务商确认短信是否欠费？</span></li>
              <li><label></label><span>3）手机用户是否在短信服务商黑名单内？</span></li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  </el-main>
</template>

<script lang="ts" setup>
import useGlobalStore from '@/stores/global'
import { storeToRefs } from 'pinia'
import config from '@/utils/config'

const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)
const route = useRoute()
const projectID = ref(route.query.projectID)

const mp3rdapiUrl = ref(`${config.mp3rdapi}/SmsSetting/SmsRecord/`)
const userListUrl = ref(`${config.user}/Member/UserList?mallID=${mallID.value}&groupid=1`)
const mallMemberListUrl = ref(`${config.user}/Member/MallMemberList?mallID=${mallID.value}&groupid=1`)

// 操作日志
const operationLogsUrl = ref(`${config.appBase}/v2/operationLogs/index?projectID=${projectID.value}`)
</script>

<style lang="scss" scoped>
.errorCheck .errorCheckMain {
  font-size: 14px;
}

.errorCheck .errorCheckMain > span {
  display: block;
  margin-bottom: 20px;
  font-weight: 700;
}

.errorCheck .errorCheckMain .step {
  margin-bottom: 30px;
}

.errorCheck .errorCheckMain .step > h3 {
  margin-bottom: 10px;
  border-bottom: 1px solid #ededed;
}

.errorCheck .errorCheckMain .step > h3 span {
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

.errorCheck .errorCheckMain .step > h3 span b {
  font-weight: 400;
}

.errorCheck .errorCheckMain .step .stepmain {
  margin-left: 70px;
}

.errorCheck .errorCheckMain .step .stepmain h4 {
  margin: 30px 0 10px;
}

.errorCheck .errorCheckMain .step .stepmain ul li {
  margin: 10px 0;
}

.errorCheck .errorCheckMain .step .stepmain ul li label {
  width: 70px;
  display: inline-block;
}
</style>
