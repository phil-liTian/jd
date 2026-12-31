<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">

        <div class="mg-edit-box">

          <el-form ref="form" :model="formData" label-width="170px" :rules="rules">
            <div class="portlet-title">活动管理</div>

            <el-form-item label="活动标题：" prop="title" label-width="170px" style="width: 800px;">
              <el-input v-model="formData.title" placeholder="提示：多条文案请使用&符号分割" type="text" maxlength="50"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="活动图：" prop="image" label-width="170px">
              <custom-upload :height="200" :width="200" :check="false" :ShowSty="{
                width: 200,
                height: 200
              }" fKey="image" v-model="formData"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽高尺寸为200*200PX的图片</span>
            </el-form-item>

            <el-form-item label="活动介绍：" prop="description" label-width="170px">
              <quill-editor id="ydg01" ref="text" v-model="formData.description" class="myQuillEditor wd-800 hg-300" />
            </el-form-item>


            <el-form-item label="活动规则：" prop="activityRule" label-width="170px">
              <quill-editor id="ydg02" ref="text" v-model="formData.activityRule" class="myQuillEditor wd-800 hg-300" />
            </el-form-item>


            <el-form-item label="活动时间：" prop="type" label-width="170px">
              <el-radio-group v-model="formData.type">
                <el-radio :label="1">周期活动</el-radio>
                <el-radio :label="2">自定义时段</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item label="活动时间设置：" v-if="formData.type == 1" prop="cycleTypeStr" label-width="170px">
              <el-checkbox-group v-model="formData.cycleTypeStr" @change="cycleTypesCheckboxChange">
                <el-checkbox label="工作日"></el-checkbox>
                <el-checkbox label="节假日"></el-checkbox>
              </el-checkbox-group>
            </el-form-item>

            <el-form-item label="自定义时段名称：" v-if="formData.type == 2" prop="dateTypeName" label-width="170px"
              style="width: 800px">
              <el-input v-model="formData.dateTypeName" placeholder="自定义时段展示名称" type="text" maxlength="50"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="活动有效期：" v-if="formData.type == 2" prop="startDate" label-width="170px"
              style="width: 700px">
              <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startDate" endKey="endDate"
                style="width: 100%"></custom-date-time>
            </el-form-item>

            <el-form-item label="每日活动入场：" prop="dailyStartTime" label-width="170px">
              <el-time-select placeholder="起始时间" v-model="formData.dailyStartTime" :picker-options="{
                start: '00:00',
                step: '00:10',
                end: '23:50'
              }">
              </el-time-select>
              至
              <el-time-select placeholder="结束时间" v-model="formData.dailyEndTime" :picker-options="{
                start: '00:00',
                step: '00:10',
                end: '23:50',
                minTime: formData.dailyStartTime
              }">
              </el-time-select>
              <!-- 活动最晚入场时间
              <el-time-select placeholder="结束时间" v-model="formData.latestEntryTime" :picker-options="{
                  start: '09:00',
                step: '00:10',
                end: '23:00',
                minTime: formData.dailyStartTime,
                maxTime: formData.dailyEndTime
              }">
              </el-time-select> -->
            </el-form-item>

            <el-form-item label="适用商家：" label-width="170px">
              <el-link @click="selectShop.dialogVisible = true" type="primary">已选择{{
                selectShop.SelectShop.length
              }}家商户，点击修改
              </el-link>
            </el-form-item>

            <!-- entryMethodType   * 入场方式   * 0: 排队入场 + 预约入场  * 1: 排队入场  * 2: 预约入场 -->
            <el-form-item label="活动入场方式：" prop="entryMethodType" label-width="170px">
              <el-checkbox-group v-model="options" @change="handleCheckboxChange">
                <el-checkbox :label="1" v-model="formData.entryMethodType" :true-label="1" :false-label="1"
                  checked>排队入场</el-checkbox>
                <!-- <el-checkbox :label="2" :true-label="2" >预约入场</el-checkbox> -->
              </el-checkbox-group>
            </el-form-item>

            <!-- 活动场次设置 -->
            <div>
              <div class="mg-tit-bar">
                <h3>活动场次设置</h3>
              </div>

              <el-form-item label="活动场次设置：" prop="activitySessions" label-width="170px" style="padding-top: 25px;">
                <el-tabs v-model="activeTab">

                  <el-tab-pane label="工作日" name="workday"
                    v-if="formData.type == 1 && formData.cycleTypeStr && formData.cycleTypeStr.includes('工作日')">
                    <div class="session-table">
                      <el-table :data="formData.workdaySessions" border style="width: 800px;">
                        <el-table-column prop="sessionTime" label="场次时间" width="180"></el-table-column>
                        <el-table-column prop="totalQuota" label="场次名额" width="180"></el-table-column>
                        <el-table-column prop="remainingQuota" label="剩余名额" width="180">
                          <template slot-scope="{ row }">
                            <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
                            editSessionQuota = row;">{{ row.remainingQuota }}</el-link>
                          </template>
                        </el-table-column>
                        <el-table-column label="操作">
                          <template slot-scope="scope">
                            <el-button type="text" size="small"
                              @click="editSession(scope.row, 'workday')">编辑</el-button>
                            <el-button type="text" size="small"
                              @click="deleteSession(scope.$index, 'workday')">删除</el-button>
                          </template>
                        </el-table-column>
                      </el-table>
                      <div class="add-session">
                        <el-button type="primary" plain size="small" @click="showAddSessionForm(1)">+添加场次</el-button>
                      </div>
                    </div>
                  </el-tab-pane>
                  <el-tab-pane label="节假日" name="holiday"
                    v-if="formData.type == 1 && formData.cycleTypeStr && formData.cycleTypeStr.includes('节假日')">
                    <div class="session-table">
                      <el-table :data="formData.holidaySessions" border style="width: 800px;">
                        <el-table-column prop="sessionTime" label="场次时间" width="180"></el-table-column>
                        <el-table-column prop="totalQuota" label="场次名额" width="180"></el-table-column>
                        <el-table-column prop="remainingQuota" label="剩余名额" width="180">
                          <template slot-scope="{ row }">
                            <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
                            editSessionQuota = row;">{{ row.remainingQuota }}</el-link>
                          </template>
                        </el-table-column>
                        <el-table-column label="操作">
                          <template slot-scope="scope">
                            <el-button type="text" size="small"
                              @click="editSession(scope.row, 'holiday')">编辑</el-button>
                            <el-button type="text" size="small"
                              @click="deleteSession(scope.$index, 'holiday')">删除</el-button>
                          </template>
                        </el-table-column>
                      </el-table>
                      <div class="add-session">
                        <el-button type="primary" plain size="small" @click="showAddSessionForm(2)">+添加场次</el-button>
                      </div>
                    </div>
                  </el-tab-pane>
                  <el-tab-pane label="自定义时段" name="customDay" v-if="formData.type == 2">
                    <div class="session-table">
                      <el-table :data="formData.customDaySessions" border style="width: 800px;">
                        <el-table-column prop="sessionTime" label="场次时间" width="180"></el-table-column>
                        <el-table-column prop="totalQuota" label="场次名额" width="180"></el-table-column>
                        <el-table-column prop="remainingQuota" label="剩余名额" width="180">
                          <template slot-scope="{ row }">
                            <el-link type="primary" icon="el-icon-edit-outline" @click="dialogEditRankVisible = true;
                            editSessionQuota = row;">{{ row.remainingQuota }}</el-link>
                          </template>
                        </el-table-column>
                        <el-table-column label="操作">
                          <template slot-scope="scope">
                            <el-button type="text" size="small"
                              @click="editSession(scope.row, 'customDay')">编辑</el-button>
                            <el-button type="text" size="small"
                              @click="deleteSession(scope.$index, 'customDay')">删除</el-button>
                          </template>
                        </el-table-column>
                      </el-table>
                      <div class="add-session">
                        <el-button type="primary" plain size="small" @click="showAddSessionForm(3)">+添加场次</el-button>
                      </div>
                    </div>
                  </el-tab-pane>
                </el-tabs>
              </el-form-item>
            </div>

            <div
              v-if="formData.queueSetting != null && (formData.entryMethodType == 0 || formData.entryMethodType == 1)">
              <div class="mg-tit-bar">
                <h3>排队设置</h3>
              </div>

              <el-form-item label="设置排队须知：" prop="queueDes" label-width="170px" style="padding-top: 25px;">
                <quill-editor id="ydg02" ref="text" v-model="formData.queueSetting.queueDes"
                  class="myQuillEditor wd-800 hg-300" />
              </el-form-item>

              <el-form-item label="叫号后等待时长：" prop="callAheadTime" label-width="170px" style="width: 800px">
                <span style="width: 120px;color: #606266;">叫号后等待活动人 </span>
                <el-input type="number" min="0" minlength="1" v-model="formData.queueSetting.callAheadTime"
                  style="width: 100px;" placeholder="请输入"></el-input>
                <span style="width: 120px;color: #606266;"> 分钟内到场，超时后会提示员工已超时</span>
              </el-form-item>

              <el-form-item label="超前排号通知：" prop="advanceCall" label-width="170px" style="width: 800px">
                <span style="width: 120px;color: #606266;">剩余 </span>
                <el-input type="number" min="0" minlength="1" v-model="formData.queueSetting.advanceCall"
                  style="width: 100px;" placeholder="请输入"></el-input>
                <span style="width: 120px;color: #606266;"> 号，提前发送排队进度通知</span>
              </el-form-item>

              <el-form-item label="超前叫号倒计时：" prop="allowAdvance" label-width="170px">
                <el-checkbox v-model="formData.queueSetting.allowAdvance" :label="true">是否开启超前叫号倒计时</el-checkbox>
              </el-form-item>

              <el-form-item label="线下取号：" prop="allowOffline" label-width="170px">
                <el-checkbox v-model="formData.queueSetting.allowOffline" :label="true">允许员工线下代取号</el-checkbox>
              </el-form-item>

              <el-form-item label="排队备注：" prop="remark" label-width="170px" style="padding-top: 25px;">
                <quill-editor id="ydg03" ref="text" v-model="formData.queueSetting.remark"
                  class="myQuillEditor wd-800 hg-300" />
              </el-form-item>


              <!-- <el-form-item label="排队未入场惩罚：" prop="enableNoShowPenalty" label-width="170px">
              <el-checkbox v-model="formData.queueSetting.enableNoShowPenalty" :label="true">频繁预约未到场禁止取号</el-checkbox>
            </el-form-item>

            <el-form-item v-if="formData.queueSetting.enableNoShowPenalty == true" label-width="170px" style="display: flex; align-items: center;">
              <el-input type="number" min="0" minlength="1" v-model="formData.queueSetting.noShowPenaltyMoths" style="width: 100px;"
                placeholder=""></el-input>
              <span style="width: 120px;"> 个月，预约未到场 </span>

              <el-input type="number" min="0" minlength="1" v-model="formData.queueSetting.noShowLimit" style="width: 100px;"
                placeholder=""></el-input>
              <span style="width: 120px;"> 次，取消预约资格 </span>

              <el-input type="number" min="0" minlength="1" v-model="formData.queueSetting.noShowPenaltyDurationMonths" style="width: 100px;"
                placeholder=""></el-input>
              <span> 个月</span>

            </el-form-item> -->

            </div>


            <!-- <div class="mg-tit-bar">
            <h3>预约设置</h3>
          </div>

          <div class="portlet-title">预约设置</div> -->


            <div v-if="formData.feeSetting != null">

              <div class="mg-tit-bar">
                <h3>排号费用设置</h3>
              </div>

              <el-form-item label="排号支付积分：" prop="enablePayBonus" label-width="170px" style="padding-top: 25px;">
                <el-switch v-model="formData.feeSetting.enablePayBonus"></el-switch>
              </el-form-item>

              <el-form-item v-if="formData.feeSetting.enablePayBonus" label="排号所需积分：" prop="bonus" label-width="170px"
                style="width: 800px">
                <el-input type="number" min="0" v-model="formData.feeSetting.bonus" style="width: 300px;"
                  placeholder="请输入排号所需积分值"></el-input>
              </el-form-item>

              <el-form-item v-if="formData.feeSetting.enablePayBonus" label="联名会员当月首次优惠：" prop="enableMonthlyJointDiscount" 
                label-width="170px">
                <el-switch v-model="formData.feeSetting.enableMonthlyJointDiscount"></el-switch>
              </el-form-item>

              <el-form-item v-if="formData.feeSetting.enablePayBonus" label="按会员卡级设置：" prop="enableMemberCard"
                label-width="170px">
                <el-checkbox v-model="formData.feeSetting.enableMemberCard" :label="true"
                  @change="handleEnableMemberCardChange">按会员卡级设置</el-checkbox>
              </el-form-item>

              <template v-if="formData.feeSetting.enablePayBonus && formData.feeSetting.enableMemberCard">
                <div v-if="formData.type == 1 && formData.cycleTypeStr && formData.cycleTypeStr.includes('工作日')">
                  <!-- <div style="border-top: 1px solid #eee; margin-top: 10px; margin-left: 80px;">
                    <h4>工作日</h4>
                  </div>
                  <el-form-item label="金卡会员：" prop="workdayGoldCardPoints" label-width="170px" style="width: 800px">
                    <el-input type="number" min="0" v-model="formData.feeSetting.workdayGoldCardPoints" style="width: 300px;" placeholder="请输入排号所需积分值"></el-input>
                  </el-form-item>
                  <el-form-item label="银卡会员：" prop="workdaySilverCardPoints" label-width="170px" style="width: 800px">
                    <el-input type="number" min="0" v-model="formData.feeSetting.workdaySilverCardPoints" style="width: 300px;" placeholder="请输入排号所需积分值"></el-input>
                  </el-form-item> -->

                  <el-form-item label="工作日：" v-show="formData.feeSetting.workdayBonusConfig.length > 0">
                    <el-row v-for="(item, index) in formData.feeSetting.workdayBonusConfig" :key="index"
                      style="padding-left: 10px;padding-bottom: 15px;">
                      <el-col :span="3">
                        <span style="color: #f56c6c;">*</span><span style="margin-left: 5px;">{{ item.title }}</span>
                      </el-col>
                      <el-col :span="2">
                        <el-input type="number" min="0" v-model="item.bonus"></el-input>
                      </el-col>
                      <el-col :span="5" style="padding-left: 20px;"> *如不收取费用 请将设置为0 </el-col>
                    </el-row>
                  </el-form-item>

                </div>

                <div v-if="formData.type == 1 && formData.cycleTypeStr && formData.cycleTypeStr.includes('节假日')">

                  <el-form-item label="节假日：" v-show="formData.feeSetting.holidayBonusConfig.length > 0">
                    <el-row v-for="(item, index) in formData.feeSetting.holidayBonusConfig" :key="index"
                      style="padding-left: 10px;padding-bottom: 15px;">
                      <el-col :span="3">
                        <span style="color: #f56c6c;">*</span><span style="margin-left: 5px;">{{ item.title }}</span>
                      </el-col>
                      <el-col :span="2">
                        <el-input type="number" min="0" v-model="item.bonus"></el-input>
                      </el-col>
                      <el-col :span="5" style="padding-left: 20px;"> *如不收取费用 请将设置为0 </el-col>
                    </el-row>
                  </el-form-item>

                </div>

                <div v-if="formData.type == 2">

                  <el-form-item label="自定义时段：" v-show="formData.feeSetting.customTimeBonusConfig.length > 0">
                    <el-row v-for="(item, index) in formData.feeSetting.customTimeBonusConfig" :key="index"
                      style="padding-left: 10px;padding-bottom: 15px;">
                      <el-col :span="3">
                        <span style="color: #f56c6c;">*</span><span style="margin-left: 5px;">{{ item.title }}</span>
                      </el-col>
                      <el-col :span="2">
                        <el-input type="number" min="0" v-model="item.bonus"></el-input>
                      </el-col>
                      <el-col :span="5" style="padding-left: 20px;"> *如不收取费用 请将设置为0 </el-col>
                    </el-row>
                  </el-form-item>

                </div>
              </template>

              <!-- <el-form-item label="支付页广告：" prop="image">
                <custom-upload :height="editItemModel.height" :width="editItemModel.width" :check="false" :ShowSty="{
                  width: editItemModel.width,
                  height: editItemModel.height
                }" fKey="adImage" v-model="formData"></custom-upload>
                <span class="el-upload__tip"
                  style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽高尺寸为{{
                    editItemModel.width }}*{{ editItemModel.height }}PX的图片</span>
              </el-form-item>

              <el-form-item label="打开内容：" prop="sysID">
                <custom-system ref="editSys" :sysId="formData.sysID" v-model="formData.sysID"></custom-system>
              </el-form-item> -->


            </div>



            <div v-if="formData.applicantSetting != null">

              <div class="mg-tit-bar">
                <h3>申请人设置</h3>
              </div>

              <el-form-item label="同一申请人次数限制：" prop="enableLimitFrequency" label-width="170px"
                style="padding-top: 25px;">
                <el-checkbox v-model="formData.applicantSetting.enableLimitFrequency"
                  :label="true">限制同一申请人最大申请次数</el-checkbox>
              </el-form-item>

              <el-form-item v-if="formData.applicantSetting.enableLimitFrequency == true" label-width="170px"
                prop="applicantSetting.limitFrequency" style="display: flex; align-items: center;"
                :rules="[{ required: true, validator: validateFrequencyNumber, trigger: 'blur' }]">
                <span style="width: 120px;color: #606266;"> 每日最多申请 </span>
                <el-input type="number" min="1" minlength="1" v-model="formData.applicantSetting.limitFrequency"
                  style="width: 100px;" placeholder=""></el-input>
                <span style="width: 120px;color: #606266;"> 次 </span>
              </el-form-item>

              <el-form-item label="限制单次最大申请人数：" prop="enableLimitNumber" label-width="170px">
                <el-checkbox v-model="formData.applicantSetting.enableLimitNumber" checked
                  disabled>每次申请最大活动人数</el-checkbox>
              </el-form-item>
              <el-form-item v-if="formData.applicantSetting.enableLimitNumber == true"
                prop="applicantSetting.limitNumber" label-width="170px" style="display: flex; align-items: center;"
                :rules="[{ required: true, validator: validateNumber, trigger: 'blur' }]">
                <span style="width: 120px;color: #606266;"> 单次活动最多可以申请 </span>
                <el-input type="number" min="1" minlength="1" v-model="formData.applicantSetting.limitNumber"
                  style="width: 100px;" placeholder=""></el-input>
                <span style="width: 120px;color: #606266;"> 个活动人 </span>
              </el-form-item>

            </div>


            <div class="top20">
              <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
              <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
            </div>

          </el-form>




        </div>



      </div>
    </div>


    <!-- 新增场次表单 -->
    <el-dialog :visible.sync="sessionFormVisible" title="编辑场次" style="width:85%;">
      <div class="new-session-form">
        <div class="session-form-item">
          <span>场次时间：</span>
          <div class="time-range">
            <el-time-select v-model="sessionForm.startTime" placeholder="开始时间" format="HH:mm" :picker-options="{
              start: '08:30',
              step: '00:15',
              end: '22:30'
            }" value-format="HH:mm"></el-time-select>
            <span class="time-separator">至</span>
            <el-time-select v-model="sessionForm.endTime" placeholder="结束时间" format="HH:mm" :picker-options="{
              start: '08:30',
              step: '00:15',
              end: '22:30'
            }" value-format="HH:mm"></el-time-select>
          </div>
        </div>
        <div class="session-form-item">
          <span>场次名额：</span>
          <el-input v-model="sessionForm.totalQuota" placeholder="场次名额" type="number" style="width: 540px;"
            :disabled="sessionForm.sessionNo !== ''"></el-input>
        </div>
        <div class="form-actions">
          <el-button type="primary" @click="saveSession">保存</el-button>
          <el-button @click="sessionFormVisible = false">取消</el-button>
        </div>
      </div>
    </el-dialog>



    <!-- 修改权重弹框 -->
    <el-dialog :visible.sync="dialogEditRankVisible" title="修改库存">
      <el-form :model="editSessionQuota" label-position="right" label-width="180px" ref="editSessionQuota">
        <el-form-item label="场次：" prop="sessionTime">
          <span>{{ editSessionQuota.sessionTime }}</span>
        </el-form-item>

        <el-form-item label="增减库存：" prop="updateQuota" style="width: 85%">
          <el-input-number v-model="editSessionQuota.updateQuota" controls-position="right" :step="1"
            placeholder="正数增加库存，负数减少库存"
            :step-strictly="true" :controls="false" style="width: 210px;"></el-input-number>
          <!-- <el-input v-if="editCouponInfo.putID == '' || editCouponInfo.putID <= 0" v-model="editCouponInfo.putInCount" type="number"></el-input> -->
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click=" updateSessionQuota()">保存</el-button>
          <el-button @click=" dialogEditRankVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>


    <select-shop @OK="SelectShopOk" v-model="selectShop"></select-shop>

  </div>
</template>

<script>
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import customSystem from "@/components/custom-system";
import selectShop from "@/components/selectShop";
import customDateTime from "@/components/customDateTimeV2";

import { GetQueueActivityDetail, UpdateQueueActivity, DeleteSessionInfo, UpdateSessionQuota } from "@/api/hjactivity-api";
import {
  GetMemberCardConfig
} from "@/api/hj-api";

export default {
  components: {
    QuillEditor,
    customUpload,
    customSystem,
    customDateTime,
    selectShop
  },
  data() {
    return {
      tab: 1,
      selectShop: {
        dialogVisible: false,
        SelectShop: []
      },
      activeTab: 'workday',
      sessionFormVisible: false,
      dialogEditRankVisible: false,
      editSessionQuota: {
        id: 0,
        totalQuota: 0,
        remainingQuota: 0,
        updateQuota: 0
      },
      sessionForm: {
        sessionNo: '',
        startTime: '',
        endTime: '',
        sessionTime: '',
        totalQuota: '',
        remainingQuota: '',
        type: 'workday' // 'workday' 或 'holiday' 'customDay'
      },
      editingSessionIndex: -1,
      formData: {
        id: 0,
        title: '',
        image: '',
        shopInfo: null,
        description: '',
        activityRule: '',
        type: null,
        dateTypeName: null,
        startDate: null,
        endDate: null,
        dailyStartTime: null,
        dailyEndTime: null,
        latestEntryTime: null,
        entryMethodType: null,
        queueSetting: null,
        reserveSetting: null,
        feeSetting: null,
        memberCardList: [],
        applicantSetting: null,
        cycleTypeStr: [], // 确保初始化为空数组，用于存储数字类型的值
        workdaySessions: [],
        holidaySessions: [],
        customDaySessions: [],
        adImage: "",
        url: "",
        sysID: "",
        sysDesc: ""
      },
      rules: {
        title: [{ required: true, message: "请输入标题", trigger: "blur" }],
        image: [{ required: true, message: "请选择图标", trigger: "blur" }],
        description: [{ required: true, message: "请输入活动介绍", trigger: "blur" }],
        activityRule: [{ required: true, message: "请输入活动规则", trigger: "blur" }],
        type: [{ required: true, message: "请选择活动类型", trigger: "blur" }],
        startDate: [{ required: true, message: "请选择活动时间", trigger: "blur" }],
        dailyStartTime: [{ required: true, message: "请选择每日活动开始时间", trigger: "blur" }],
        dailyEndTime: [{ required: true, message: "请选择每日活动结束时间", trigger: "blur" }],
        latestEntryTime: [{ required: true, message: "请选择每日活动最晚入场时间", trigger: "blur" }],
        entryMethodType: [{ required: true, message: "请选择入场方式", trigger: "blur" }]
        // limitFrequency: [{required: true, validator: validateNumber, message: "请输入每日最多申请次数", trigger: "blur" }],
        // limitNumber: [{required: true, validator: validateNumber, message: "请输入单次最多活动人数", trigger: "blur" }]
      },
      options: []
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.selectShop = {
      dialogVisible: false,
      SelectShop: []
    };
    this.getConfig();
  },

  watch: {
    'formData.type': {
      handler(newVal) {
        this.updateActiveTab();
      }
    },
    'formData.cycleTypeStr': {
      handler(newVal) {
        this.updateActiveTab();
      }
    }
  },

  methods: {
    updateActiveTab() {
      // 根据当前的formData.type和formData.cycleTypeStr设置activeTab
      if (this.formData.type === 2) {
        // 如果是自定义时段，直接设置为customDay
        this.activeTab = 'customDay';
      } else if (this.formData.type === 1 && this.formData.cycleTypeStr && this.formData.cycleTypeStr.length > 0) {
        // 如果是周期活动，根据cycleTypeStr设置
        if (this.formData.cycleTypeStr.includes('工作日')) {
          this.activeTab = 'workday';
        } else if (this.formData.cycleTypeStr.includes('节假日')) {
          this.activeTab = 'holiday';
        }
      }
    },
    validateFrequencyNumber(rule, value, callback) {
      if (value < 1) {
        return callback(new Error('单日申请次数限制不能小于1'));
      }
      callback();
    },
    validateNumber(rule, value, callback) {
      if (value < 1) {
        return callback(new Error('单次活动人数不能小于1'));
      }
      callback();
    },
    nextStep() {
      console.log(this.formData);
      this.$refs.baseFormData.validate(valid => {
        if (valid) {
          this.tab++;
        }
      });
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    cycleTypesCheckboxChange(value) {
      console.log('选中的值：', value);
    },
    handleCheckboxChange(value) {
      console.log('选中的值：', value);
    },
    handleEnableMemberCardChange(value) {
      // 当选中"按会员卡级设置"时，清空"排号所需积分值"
      if (value === true) {
        this.formData.feeSetting.bonus = '';
      }
    },
    saveConfig() {
      this.formData.entryMethodType = 1;

      // 验证费用设置
      if (this.formData.feeSetting && this.formData.feeSetting.enablePayBonus && this.formData.feeSetting.enableMemberCard) {
        // 验证工作日费用
        if (this.formData.type == 1 && this.formData.cycleTypeStr && this.formData.cycleTypeStr.includes('工作日')) {
          if (this.formData.feeSetting.workdayBonusConfig && this.formData.feeSetting.workdayBonusConfig.length > 0) {
            for (let item of this.formData.feeSetting.workdayBonusConfig) {
              if (item.bonus === null || item.bonus === undefined || item.bonus === '') {
                this.$message.error(`请填写${item.title}的费用`);
                return;
              }
            }
          }
        }

        // 验证节假日费用
        if (this.formData.type == 1 && this.formData.cycleTypeStr && this.formData.cycleTypeStr.includes('节假日')) {
          if (this.formData.feeSetting.holidayBonusConfig && this.formData.feeSetting.holidayBonusConfig.length > 0) {
            for (let item of this.formData.feeSetting.holidayBonusConfig) {
              if (item.bonus === null || item.bonus === undefined || item.bonus === '') {
                this.$message.error(`请填写${item.title}的费用`);
                return;
              }
            }
          }
        }

        // 验证自定义时段费用
        if (this.formData.type == 2) {
          if (this.formData.feeSetting.customTimeBonusConfig && this.formData.feeSetting.customTimeBonusConfig.length > 0) {
            for (let item of this.formData.feeSetting.customTimeBonusConfig) {
              if (item.bonus === null || item.bonus === undefined || item.bonus === '') {
                this.$message.error(`请填写${item.title}的费用`);
                return;
              }
            }
          }
        }
      }

      this.$refs.form.validate(valid => {
        if (valid) {
          this.formData.MallID = this.mallId;
          if (this.formData.entryMethodType == null) {
            this.$message.error("请选择入场方式");
            return;
          }

          // 检查场次数量限制
          let sessions = [];
          if (this.formData.type === 1) { // 工作日
            sessions = this.formData.workdaySessions;
          } else if (this.formData.type === 2) { // 节假日
            sessions = this.formData.holidaySessions;
          } else if (this.formData.type === 3) { // 自定义时段
            sessions = this.formData.customDaySessions;
          }
          if (sessions.length > 5) {
            this.$message.error('单日最多可配置5个场次');
            return;
          }

          UpdateQueueActivity(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getConfig();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    getConfig() {
      var self = this;
      GetQueueActivityDetail({}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            res.d.data.entryMethodType = 1;

            self.formData = {
              ..._.cloneDeep(res.d.data),
            };

            if (self.formData.shopInfo != null) {
              self.selectShop = {
                dialogVisible: false,
                SelectShop: self.createSelectShopId(self.formData.shopInfo)
              };
            }
            // 在数据加载完成后调用updateActiveTab方法设置默认选中的tab
            self.$nextTick(() => {
              self.updateActiveTab();
            });
          }
        } else {
          self.$message.error(res.e);
        }
      });
    },
    //商户 相关
    createSelectShopId(shopInfo) {
      let temp = [];
      temp.push({ ID: shopInfo.Id });
      return temp;
    },
    SelectShopOk() {
      if (this.selectShop.SelectShop.length === 0) {
        this.$message.warning("未选择商户");
        return;
      } else if (this.selectShop.SelectShop.length > 1) {
        this.$message.warning("请选择一个商户");
        return;
      }
      var shopInfo = this.selectShop.SelectShop[0];
      this.formData.shopInfo = { Id: shopInfo.id, Name: shopInfo.name };
    },

    // 显示添加场次表单
    showAddSessionForm(type) {
      // 检查场次数量限制
      let sessions = [];
      if (type === 1) { // 工作日
        sessions = this.formData.workdaySessions;
      } else if (type === 2) { // 节假日
        sessions = this.formData.holidaySessions;
      } else if (type === 3) { // 自定义时段
        sessions = this.formData.customDaySessions;
      }

      if (sessions.length >= 5) {
        this.$message.error('单日最多可配置5个场次');
        return;
      }

      this.sessionForm = {
        sessionNo: '',
        sessionTime: '',
        startTime: '',
        endTime: '',
        totalQuota: '',
        remainingQuota: '',
        type: type
      };
      this.editingSessionIndex = -1;
      this.sessionFormVisible = true;
    },

    // 编辑场次
    editSession(session, type) {
      debugger;
      let sessions = [];
      let typeEnum = 0;
      if (type === 'workday') {
        sessions = this.formData.workdaySessions;
        typeEnum = 1;
      } else if (type === 'holiday') {
        sessions = this.formData.holidaySessions;
        typeEnum = 2;
      } else if (type === 'customDay') {
        sessions = this.formData.customDaySessions;
        typeEnum = 3;
      }

      const index = sessions.findIndex(s => s === session);
      if (index !== -1) {
        const [startTime, endTime] = session.sessionTime.split('-');
        this.sessionForm = {
          sessionNo: session.sessionNo,
          sessionTime: session.sessionTime,
          startTime: startTime,
          endTime: endTime,
          totalQuota: session.totalQuota,
          remainingQuota: session.remainingQuota,
          type: typeEnum
        };
        this.editingSessionIndex = index;
        this.sessionFormVisible = true;
      }
    },
    updateSessionQuota() {
      UpdateSessionQuota({
        id: this.editSessionQuota.id,
        updateQuota: this.editSessionQuota.updateQuota
      }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            // 更新页面显示的库存值
            this.editSessionQuota.remainingQuota = parseInt(this.editSessionQuota.remainingQuota) + parseInt(this.editSessionQuota.updateQuota);
            this.editSessionQuota.totalQuota = parseInt(this.editSessionQuota.totalQuota) + parseInt(this.editSessionQuota.updateQuota);
            // 关闭对话框
            this.dialogEditRankVisible = false;

            this.$message({
              message: "保存成功",
              type: "success"
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    // 删除场次
    deleteSession(index, type) {
      let session;
      if (type === 'workday') {
        session = this.formData.workdaySessions[index];
      } else if (type === "holiday") {
        session = this.formData.holidaySessions[index];
      } else if (type === "customDay") {
        session = this.formData.customDaySessions[index];
      }

      if (session && session.sessionNo) {
        this.$confirm("已保存场次信息删除操作为直接删除，请确认?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {

            DeleteSessionInfo ({
              id: session.id
            }).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1 && res.d.data) {
                  this.$message({
                    message: "操作成功",
                    type: "success",
                    onClose: () => {
                    }
                  });
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });

            if (type === 'workday') {
              this.formData.workdaySessions.splice(index, 1);
            } else if (type === "holiday") {
              this.formData.holidaySessions.splice(index, 1);
            } else if (type === "customDay") {
              this.formData.customDaySessions.splice(index, 1);
            }
          })
          .catch(() => { });
      } else {
        if (type === 'workday') {
          this.formData.workdaySessions.splice(index, 1);
        } else if (type === "holiday") {
          this.formData.holidaySessions.splice(index, 1);
        } else if (type === "customDay") {
          this.formData.customDaySessions.splice(index, 1);
        }
      }
    },

    // 保存场次
    saveSession() {
      if (!this.sessionForm.startTime || !this.sessionForm.endTime || !this.sessionForm.totalQuota) {
        this.$message.error('请填写完整的场次信息');
        return;
      }

      // 校验1：结束时间必须大于开始时间
      const startTime = this.sessionForm.startTime;
      const endTime = this.sessionForm.endTime;

      if (startTime >= endTime) {
        this.$message.error('结束时间必须大于开始时间');
        return;
      }

      const sessionTime = `${startTime}-${endTime}`;
      const newSession = {
        sessionNo: this.sessionForm.sessionNo,
        startTime: startTime,
        endTime: endTime,
        sessionTime: sessionTime,
        totalQuota: this.sessionForm.totalQuota,
        remainingQuota: this.sessionForm.totalQuota,
        type: this.sessionForm.type
      };

      // 校验2：不能与已有场次时间产生交集
      let existingSessions = [];
      if (this.formData.type === 1) {
        if (this.sessionForm.type === 1) { //'workday'
          existingSessions = this.formData.workdaySessions;
        } else if (this.sessionForm.type === 2) { //'holiday'
          existingSessions = this.formData.holidaySessions;
        }
      } else if (this.formData.type === 2) {
        existingSessions = this.formData.customDaySessions;
      }

      // 如果是编辑模式，排除当前编辑的场次
      if (this.editingSessionIndex !== -1) {
        existingSessions = existingSessions.filter((_, index) => index !== this.editingSessionIndex);
      }

      // 检查时间交集
      const hasOverlap = existingSessions.some(session => {
        const [existingStart, existingEnd] = session.sessionTime.split('-');
        // 检查是否有交集：
        // 如果新场次的开始时间小于已有场次的结束时间 且 新场次的结束时间大于已有场次的开始时间，则存在交集
        return (startTime < existingEnd && endTime > existingStart);
      });

      if (hasOverlap) {
        this.$message.error('场次时间不能与已有场次时间产生交集');
        return;
      }
      if (this.formData.type === 1) {
        if (this.sessionForm.type === 1) {
          if (this.editingSessionIndex === -1) {
            this.formData.workdaySessions.push(newSession);
          } else {
            this.formData.workdaySessions.splice(this.editingSessionIndex, 1, newSession);
          }
        } else if (this.sessionForm.type === 2) {
          if (this.editingSessionIndex === -1) {
            this.formData.holidaySessions.push(newSession);
          } else {
            this.formData.holidaySessions.splice(this.editingSessionIndex, 1, newSession);
          }
        }
      } else if (this.formData.type === 2) {
        if (this.editingSessionIndex === -1) {
          this.formData.customDaySessions.push(newSession);
        } else {
          this.formData.customDaySessions.splice(this.editingSessionIndex, 1, newSession);
        }
      }

      this.sessionFormVisible = false;
    }
  },
  created() {
    // this.getConfig()
  }
};
</script>

<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.status {
  font-size: 28px;
  position: relative;
  top: 5px;
}

.status2 {
  color: rgb(255, 0, 0);
}

.status1 {
  color: rgb(132, 135, 138);
}

.status1 {
  color: #00fb00;
}

.statusfalse {
  color: red;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}
</style>

<style>
.session-table {
  margin-bottom: 20px;
}

.add-session {
  margin-top: 10px;
  text-align: left;
}

.new-session-form {
  padding: 0 20px;
}

.session-form-item {
  display: flex;
  align-items: center;
  margin-bottom: 20px;
}

.session-form-item span {
  text-align: right;
  padding-right: 12px;
}

.time-range {
  display: flex;
  align-items: center;
}

.time-separator {
  margin: 0 10px;
}

.form-actions {
  text-align: right;
  margin-top: 30px;
}
</style>