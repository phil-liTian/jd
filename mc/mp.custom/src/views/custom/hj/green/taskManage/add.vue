<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form
          :model="formData"
          ref="formDataRef"
          :rules="rules"
          label-width="170px"
          :inline="false"
          size="large"
          class="order-form"
        >
          <el-form-item label="任务分类" prop="taskClassification">
            <el-select
              v-model="formData.taskClassification"
              style="width: 50%"
              disabled
              placeholder="请选择任务分类"
            >
              <el-option :value="1" label="拉新"></el-option>
              <el-option :value="2" label="邀请"></el-option>
              <el-option :value="3" label="绿色出行"></el-option>
              <el-option :value="4" label="绿色消费"></el-option>
              <el-option :value="5" label="绿色生活"></el-option>
              <el-option :value="6" label="宜家家居"></el-option>
              <el-option :value="9" label="荟聚办公"></el-option>
            </el-select>
          </el-form-item>
          <template v-if="formData.taskClassification">
            <el-form-item label="任务名称" prop="taskName">
              <el-input
                v-model="formData.taskName"
                style="width: 50%"
                placeholder="请填写任务名称"
                :disabled="isDisable"
              />
            </el-form-item>
            <el-form-item label="任务图标" prop="taskIcon">
              <div style="display: flex;">
                <custom-upload
                  :height="80"
                  :width="80"
                  :check="false"
                  :disabled="isDisable"
                  :showCheckTip="false"
                  :ShowSty="{
                    width: 80,
                    height: 80
                  }"
                  fKey="taskIcon"
                  v-model="formData"
                ></custom-upload>
                <div style="height: 80px;width: 1px; background: #eee;margin: 0 10px;"></div>
                <span class="el-upload__tip" style="width: 300px;"
                  >建议上传80PX * 80PX ，大小在2M以内的图片。<br />仅支持上传png/jpeg/jpg格式</span
                >
              </div>
            </el-form-item>
            <el-form-item label="标题" prop="taskTitle">
              <el-input
                v-model="formData.taskTitle"
                style="width: 50%"
                placeholder="请填写标题"
                :disabled="isDisable"
              />
            </el-form-item>
            <el-form-item label="副标题" prop="taskSubTitle">
              <el-input
                v-model="formData.taskSubTitle"
                style="width: 50%"
                placeholder="请填写副标题"
                :disabled="isDisable"
              />
            </el-form-item>
            <el-form-item label="规则标题" prop="ruleTitle">
              <el-input
                v-model="formData.ruleTitle"
                style="width: 50%"
                placeholder="请填写规则标题"
                :disabled="isDisable"
              />
            </el-form-item>
            <el-form-item label="规则描述" prop="ruleDes">
              <quill-editor
                id="ruleDes"
                ref="ruleDes"
                v-model="formData.ruleDes"
                :disabled="isDisable"
                class="myQuillEditor wd-750"
                :height="220"
              >
              </quill-editor>
            </el-form-item>
            <el-form-item label="" style="margin: -30px 0 10px;">
              <span class="el-upload__tip" style="color: #999;"
                >若要上传图片，请上传大小在5MB以内的图片。</span
              >
            </el-form-item>
            <el-form-item label="权重" prop="rank">
              <el-input
                v-model="formData.rank"
                style="width: 50%"
                placeholder="请填写权重"
                maxlength="6"
                :disabled="isDisable"
                @input="numberCheck($event, 'rank')"
              />
            </el-form-item>
            <el-form-item label="任务形式" prop="taskForm">
              <el-select
                v-model="formData.taskForm"
                style="width: 50%"
                :disabled="optionDisable || isEdit || isDisable"
                @change="taskFormChange"
              >
                <el-option
                  v-for="item in options"
                  :key="item.value"
                  :value="item.value"
                  :label="item.label"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item
              label="任务列表提示文案"
              prop="listPromptText"
              style="width: 40%;"
              v-if="formData.taskForm == 10"
            >
              <el-input
                v-model="formData.listPromptText"
                placeholder="请输入提示文案"
                type="textarea"
                :rows="4"
                :disabled="isDisable"
              ></el-input>
            </el-form-item>
            <template
              v-if="formData.taskForm == 6 || formData.taskForm == 7 || formData.taskForm == 9"
            >
              <el-form-item :label="tableData.formTitle" :prop="tableData.formProp">
                <el-button type="text" @click="tableAdd" :disabled="isDisable">{{
                  tableData.formBt
                }}</el-button>
              </el-form-item>
              <el-form-item>
                <el-form-item label="" v-if="tableData.list.length">
                  <el-table :data="tableData.list" style="width: 50%;">
                    <el-table-column
                      :prop="tableData.tableIDValue"
                      :label="tableData.tableID"
                      width="280"
                    />
                    <el-table-column
                      :prop="tableData.tableNameValue"
                      :label="tableData.tableName"
                      width="200"
                      v-if="formData.taskForm != 9"
                    />
                    <el-table-column
                      width="120"
                      :label="tableData.tableName"
                      v-if="formData.taskForm == 9"
                    >
                      <template v-slot="scope">
                        <el-input
                          v-model="scope.row.pointName"
                          style="width: 100%"
                          :disabled="isDisable"
                        />
                      </template>
                    </el-table-column>
                    <el-table-column width="150" label="备注" v-if="formData.taskForm == 9">
                      <template v-slot="scope">
                        <el-input
                          v-model="scope.row.remark"
                          style="width: 100%"
                          :disabled="isDisable"
                        />
                      </template>
                    </el-table-column>
                    <el-table-column width="90" label="排序">
                      <template v-slot="scope">
                        <el-button
                          circle
                          icon="el-icon-arrow-up"
                          :disabled="scope.$index == 0 || isDisable"
                          size="mini"
                          style="border-radius: 25%;"
                          @click="swapArrayEle(tableData.list, scope.$index, scope.$index - 1)"
                        ></el-button>
                        <el-button
                          circle
                          icon="el-icon-arrow-down"
                          :disabled="scope.$index == tableData.list.length - 1 || isDisable"
                          size="mini"
                          style="border-radius: 25%;"
                          @click="swapArrayEle(tableData.list, scope.$index, scope.$index + 1)"
                        ></el-button>
                      </template>
                    </el-table-column>
                    <el-table-column fixed="right" label="操作" width="100">
                      <template slot-scope="scope">
                        <el-button
                          type="text"
                          size="small"
                          :disabled="isDisable"
                          v-if="scope.row.status == 1 || scope.row.pointStatus == 1"
                          @click="changeStatus(2, scope.$index, tableData.list)"
                          >禁用</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          :disabled="isDisable"
                          v-if="scope.row.status == 2 || scope.row.pointStatus == 2"
                          @click="changeStatus(1, scope.$index, tableData.list)"
                          >启用</el-button
                        >
                        <el-button
                          type="text"
                          size="small"
                          :disabled="isDisable"
                          @click="dele(scope.$index, tableData.list)"
                          >删除</el-button
                        >
                      </template>
                    </el-table-column>
                  </el-table>
                </el-form-item>
              </el-form-item>
            </template>
            <el-form-item
              label="开启场内定位验证"
              prop="hasGPS"
              v-if="
                formData.taskForm == 3 ||
                  formData.taskForm == 8 ||
                  formData.taskForm == 9 ||
                  formData.taskForm == 12
              "
            >
              <el-switch v-model="formData.hasGPS" :disabled="isDisable"></el-switch>
            </el-form-item>
            <el-form-item
              :label="`${formData.taskForm == 9 ? '扫码' : '拍照'}区文案`"
              prop="photoPromptText"
              v-if="
                formData.taskForm == 8 ||
                  formData.taskForm == 9 ||
                  formData.taskForm == 10 ||
                  formData.taskForm == 12
              "
            >
              <el-input
                v-model="formData.photoPromptText"
                style="width: 50%"
                placeholder="请填写文案"
                :disabled="isDisable"
              />
            </el-form-item>
            <el-form-item
              label="按钮文案"
              prop="buttonPromptText"
              v-if="formData.taskForm == 8 || formData.taskForm == 10 || formData.taskForm == 12"
            >
              <el-input
                v-model="formData.buttonPromptText"
                style="width: 50%"
                placeholder="请填写文案"
                :disabled="isDisable"
              />
            </el-form-item>
            <div
              v-if="
                formData.taskForm == 8 ||
                  formData.taskForm == 9 ||
                  formData.taskForm == 10 ||
                  formData.taskForm == 12
              "
            >
              <el-form-item label="参考照片" prop="referencePhotoList">
                <custom-upload
                  :width="622"
                  :check="false"
                  :disabled="isDisable"
                  :showCheckTip="false"
                  :ShowSty="{
                    width: 125,
                    height: 169
                  }"
                  fKey="referencePhotoList"
                  multiple
                  v-model="formData"
                ></custom-upload>
                <span class="el-upload__tip" style="color: #999;"
                  >建议上传622PX *842PX ，大小在2M以内的图片；<br />仅支持上传png/jpeg/jpg格式</span
                >
              </el-form-item>
              <el-form-item
                label="背景照片"
                prop="referenceBackground"
                v-if="formData.taskForm != 9"
              >
                <custom-upload
                  :height="480"
                  :width="480"
                  :check="false"
                  :disabled="isDisable"
                  :showCheckTip="false"
                  :ShowSty="{
                    width: 100,
                    height: 100
                  }"
                  fKey="referenceBackground"
                  v-model="formData"
                ></custom-upload>
                <span class="el-upload__tip" style="color: #999;"
                  >建议上传480PX *480PX ，大小在4M以内的图片；<br />仅支持上传png/jpeg/jpg格式</span
                >
              </el-form-item>
            </div>
            <el-form-item label="任务类型" prop="taskType">
              <el-radio-group v-model="formData.taskType" :disabled="isDisable">
                <el-radio :label="1" v-if="formData.taskForm != 1">周期任务</el-radio>
                <el-radio
                  :label="2"
                  v-if="
                    formData.taskForm != 3 && formData.taskForm != 10 && formData.taskForm != 11
                  "
                  >单次任务</el-radio
                >
              </el-radio-group>
            </el-form-item>
            <el-form-item label="邀请人奖励" v-if="formData.taskForm == 2" required>
              <div style="display: flex;">
                <span class="marr">每次成功邀请，可获得</span>
                <el-form-item prop="taskEnergy">
                  <el-input
                    v-model="formData.taskEnergy"
                    class="marr"
                    @input="numberCheck($event, 'taskEnergy')"
                    style="width: 95%;"
                    :disabled="isDisable"
                  ></el-input>
                </el-form-item>
                <span class="marr"
                  >能量值，{{ formData.taskType == 1 ? "每日" : "" }}最多可获得</span
                >
                <el-form-item prop="taskLimit">
                  <el-input
                    v-model="formData.taskLimit"
                    class="marr"
                    @input="numberCheck($event, 'taskLimit')"
                    style="width: 95%;"
                    :disabled="isDisable"
                  ></el-input>
                </el-form-item>
                <span class="marr">次</span>
              </div>
            </el-form-item>
            <el-form-item label="助力人奖励" v-if="formData.taskForm == 2" required>
              <div style="display: flex;">
                <span class="marr">每次成功助力，可获得</span>
                <el-form-item prop="beInviteEnergy">
                  <el-input
                    v-model="formData.beInviteEnergy"
                    class="marr"
                    @input="numberCheck($event, 'beInviteEnergy')"
                    style="width: 95%;"
                    :disabled="isDisable"
                  ></el-input>
                </el-form-item>
                <span class="marr"
                  >能量值，{{ formData.taskType == 1 ? "每日" : "" }}最多可获得</span
                >
                <el-form-item prop="beInviteLimit">
                  <el-input
                    v-model="formData.beInviteLimit"
                    class="marr"
                    @input="numberCheck($event, 'beInviteLimit')"
                    style="width: 95%;"
                    :disabled="isDisable"
                  ></el-input>
                </el-form-item>
                <span class="marr">次</span>
              </div>
            </el-form-item>
            <el-form-item label="任务描述" v-if="formData.taskForm == 3" required>
              <div style="display: flex;">
                <el-form-item prop="taskDes" style="width:20%">
                  <el-input
                    v-model="formData.taskDes"
                    class="marr"
                    placeholder="方式一：商场内步数达"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <el-form-item prop="taskConditions" style="width:8%">
                  <el-input
                    v-model="formData.taskConditions"
                    class="marr"
                    @input="numberCheck($event, 'taskConditions')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">步</span>
                <el-form-item prop="taskEnergy" style="width:8%">
                  <el-input
                    v-model="formData.taskEnergy"
                    class="marr"
                    @input="numberCheck($event, 'taskEnergy')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">能量值</span>
              </div>
            </el-form-item>
            <el-form-item
              label="任务描述"
              v-if="formData.taskForm != 2 && formData.taskForm != 3"
              required
            >
              <div style="display: flex;">
                <el-form-item prop="taskDes" v-if="formData.taskForm != 10" style="width:20%">
                  <el-input
                    v-model="formData.taskDes"
                    class="marr"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <el-form-item prop="taskEnergy" style="width:8%" v-if="formData.taskForm != 10">
                  <el-input
                    v-model="formData.taskEnergy"
                    class="marr"
                    @input="numberCheck($event, 'taskEnergy')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <!-- <span class="marr">能量值{{formData.taskType==2?'':'，每日最多可获得1次'}}</span> -->
                <span class="marr" v-if="formData.taskForm != 10"
                  >{{ formData.taskType == 2 ? "能量值" : "能量值，每日最多可获得"
                  }}{{ formData.taskForm == 11 ? "1次" : "" }}</span
                >
                <span class="marr" v-if="formData.taskForm == 10">每人每日参与次数上限</span>
                <el-form-item
                  prop="taskLimit"
                  style="width:8%"
                  v-if="formData.taskForm != 11 && formData.taskType != 2"
                >
                  <el-input
                    v-model="formData.taskLimit"
                    class="marr"
                    @input="numberCheck($event, 'taskLimit')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr" v-if="formData.taskType != 2 && formData.taskForm != 11"
                  >次</span
                >
                <template v-if="formData.taskForm == 10">
                  <span class="marr">每人每日奖励绿能值上限</span>
                  <el-form-item prop="taskEnergy" style="width:8%">
                    <el-input
                      v-model="formData.taskEnergy"
                      class="marr"
                      @input="numberCheck($event, 'taskEnergy')"
                      :disabled="isDisable"
                      style="width: 95%;"
                    ></el-input>
                  </el-form-item>
                  <span class="marr">绿能</span>
                </template>
              </div>
              <div style="display: flex;margin-top: 30px;" v-if="formData.taskForm == 10">
                <span class="marr">每人每日单店参与次数上限</span>
                <el-form-item prop="shopLimit" style="width:8%">
                  <el-input
                    v-model="formData.shopLimit"
                    class="marr"
                    @input="numberCheck($event, 'shopLimit')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">次</span>
              </div>
            </el-form-item>
            <el-form-item label="" v-if="formData.taskForm == 10">
              <div style="display: flex;margin-bottom: 30px;">
                <span class="marr">不可积分商户 根据消费金额给予</span>
                <el-form-item prop="amountRatios" style="width:8%">
                  <el-input-number
                    v-model="formData.amountRatios"
                    class="marr"
                    :precision="1"
                    :controls="false"
                    :min="0.1"
                    :max="99999999.9"
                    :disabled="isDisable"
                    style="width: 95%;"
                  />
                </el-form-item>
                <span class="marr">倍绿能奖励，单次最多可获得</span>
                <el-form-item prop="energyLimit" style="width:9%">
                  <el-input
                    v-model="formData.energyLimit"
                    class="marr"
                    @input="numberCheck($event, 'energyLimit')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">绿能</span>
              </div>
              <div style="display: flex;">
                <span class="marr">积分商户 根据消费积分数值给予</span>
                <el-form-item prop="shopAmountRatios" style="width:8%">
                  <el-input-number
                    v-model="formData.shopAmountRatios"
                    class="marr"
                    :precision="1"
                    :controls="false"
                    :min="0.1"
                    :max="99999999.9"
                    :disabled="isDisable"
                    style="width: 95%;"
                  />
                </el-form-item>
                <span class="marr">倍绿能奖励，单次最多可获得</span>
                <el-form-item prop="shopEnergyLimit" style="width:9%">
                  <el-input
                    v-model="formData.shopEnergyLimit"
                    class="marr"
                    @input="numberCheck($event, 'shopEnergyLimit')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">绿能</span>
              </div>
            </el-form-item>
            <el-form-item label="" v-if="formData.taskForm == 11">
              <div style="display: flex;">
                <span class="marr">连续签到满</span>
                <el-form-item prop="continuousSignIn" style="width:6%">
                  <el-input
                    v-model="formData.continuousSignIn"
                    class="marr"
                    @input="numberCheck($event, 'continuousSignIn')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">天，可额外获得</span>
                <el-form-item prop="extraEnergy" style="width:9.5%">
                  <el-input
                    v-model="formData.extraEnergy"
                    class="marr"
                    @input="numberCheck($event, 'extraEnergy')"
                    :disabled="isDisable"
                    style="width: 95%;"
                  ></el-input>
                </el-form-item>
                <span class="marr">能量值</span>
              </div>
            </el-form-item>
            <el-form-item
              label="任务跳转"
              v-if="formData.taskClassification == 9 && formData.taskForm == 13"
              prop="sysID"
            >
              <custom-system
                ref="editSys"
                :sysId="formData.sysID"
                v-model="formData.sysID"
              ></custom-system>
            </el-form-item>
            <el-form-item label="每人每周任务次数上限" prop="weekLimit">
              <el-input
                v-model="formData.weekLimit"
                @input="numberCheck($event, 'weekLimit')"
                :disabled="isDisable"
                style="width: 9%;margin-right: 10px;"
              ></el-input>
              <span class="marr">填0代表不限制</span>
            </el-form-item>
            <template v-if="formData.taskForm != 1">
              <div class="title-line">分享信息</div>
              <el-form-item label="支持分享" prop="hasShare">
                <el-switch v-model="formData.hasShare" :disabled="isDisable"></el-switch>
              </el-form-item>
              <el-form-item label="图片" prop="shareImage">
                <div style="display: flex;">
                  <custom-upload
                    :height="400"
                    :width="500"
                    :check="false"
                    :disabled="isDisable"
                    :showCheckTip="false"
                    :ShowSty="{
                      width: 125,
                      height: 100
                    }"
                    fKey="shareImage"
                    v-model="formData"
                  ></custom-upload>
                  <div style="height: 100px;width: 1px; background: #eee;margin: 0 10px;"></div>
                  <span class="el-upload__tip" style="color: #999;"
                    >建议上传500PX *400 PX ，大小在4M以内的图片；<br />仅支持上传png/jpeg/jpg格式</span
                  >
                </div>
              </el-form-item>
              <el-form-item label="转发标题" prop="shareTitle" style="width: 40%;">
                <el-input
                  v-model="formData.shareTitle"
                  :disabled="isDisable"
                  placeholder="请输入转发标题"
                ></el-input>
              </el-form-item>
              <el-form-item label="转发内容" prop="shareContent" style="width: 40%;">
                <el-input
                  v-model="formData.shareContent"
                  :disabled="isDisable"
                  placeholder="请输入转发内容"
                  type="textarea"
                  :rows="3"
                ></el-input>
              </el-form-item>
            </template>
          </template>
          <el-form-item>
            <el-button type="primary" class="wd-80" :disabled="isDisable" @click="save"
              >保存</el-button
            >
          </el-form-item>
        </el-form>
      </div>
    </div>
    <select-green-act
      :visible="showSelectActivity"
      v-if="showSelectActivity"
      @SelectData="doSelectActivity"
      @Close="showSelectActivity = false"
    ></select-green-act>
    <select-custom-page
      :visible="showSelectCustomPage"
      v-if="showSelectCustomPage"
      @SelectData="doSelectCustomPage"
      @Close="showSelectCustomPage = false"
    ></select-custom-page>
  </div>
</template>

<script>
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import selectGreenAct from "@/components/selectGreenAct";
import selectCustomPage from "@/components/selectCustomPage";
import customSystem from "@/components/custom-system";
import { GetTaskDetail, UpdateTaskDetail } from "@/api/hj-energy-api";
import { mapGetters } from "vuex";
export default {
  components: { customUpload, QuillEditor, selectGreenAct, selectCustomPage, customSystem },
  computed: { ...mapGetters(["mallId"]) },
  data() {
    return {
      isDisable: false,
      isEdit: false,
      formData: {
        id: 0,
        taskClassification: "",
        taskClassificationDes: "",
        taskName: "",
        taskIcon: "",
        taskTitle: "",
        taskSubTitle: "",
        ruleTitle: "",
        ruleDes: "",
        taskForm: "",
        taskFormDes: "",
        listPromptText: "",
        checkInPointList: [],
        pageInfoList: [],
        activityInfoList: [],
        hasGPS: false,
        photoPromptText: "",
        buttonPromptText: "",
        referencePhoto: "",
        referencePhotoList: [],
        referenceBackground: "",
        taskType: "",
        taskLimit: "",
        shopLimit: "",
        beInviteEnergy: "",
        beInviteLimit: "",
        taskDes: "",
        taskConditions: "",
        taskEnergy: "",
        energyLimit: "",
        amountRatios: "",
        continuousSignIn: "",
        extraEnergy: "",
        hasShare: false,
        shareImage: "",
        shareTitle: "",
        shareContent: "",
        shopAmountRatios: "",
        shopEnergyLimit: "",
        weekLimit: "",
        rank: "",
        sysID: "",
        sysDesc: "",
        url: ""
      },
      rules: {
        taskName: [{ required: true, trigger: "blur", message: "请填写任务名称" }],
        taskIcon: [{ required: true, trigger: "blur", message: "请选择任务图标" }],
        taskTitle: [{ required: true, trigger: "blur", message: "请填写任务标题" }],
        taskForm: [{ required: true, trigger: "blur", message: "请选择任务形式" }],
        taskType: [{ required: true, trigger: "blur", message: "请选择任务类型" }],
        taskEnergy: [{ required: true, trigger: "blur", message: "请填写奖励能量值" }],
        taskLimit: [{ required: true, trigger: "blur", message: "请填写次数" }],
        shopLimit: [{ required: true, trigger: "blur", message: "请填写次数" }],
        beInviteEnergy: [{ required: true, trigger: "blur", message: "请填写奖励能量值" }],
        beInviteLimit: [{ required: true, trigger: "blur", message: "请填写奖励次数" }],
        taskDes: [{ required: true, trigger: "blur", message: "请填写任务描述" }],
        taskConditions: [{ required: true, trigger: "blur", message: "请填写任务步数" }],
        amountRatios: [{ required: true, trigger: "blur", message: "请填写倍数" }],
        energyLimit: [{ required: true, trigger: "blur", message: "请填写绿能值" }],
        shopAmountRatios: [{ required: true, trigger: "blur", message: "请填写倍数" }],
        shopEnergyLimit: [{ required: true, trigger: "blur", message: "请填写绿能值" }],
        continuousSignIn: [{ required: true, trigger: "blur", message: "请填写签到天数" }],
        extraEnergy: [{ required: true, trigger: "blur", message: "请填写能量值" }],
        buttonPromptText: [{ required: true, trigger: "blur", message: "请填写按钮文案" }],
        checkInPointList: [{ required: true, trigger: "blur", message: "请设置打卡点" }],
        pageInfoList: [{ required: true, trigger: "blur", message: "请添加页面" }],
        activityInfoList: [{ required: true, trigger: "blur", message: "请添加活动" }],
        weekLimit: [{ required: true, trigger: "blur", message: "请填写任务次数上限" }],
        sysID: [{ required: true, trigger: "blur", message: "请配置任务跳转" }]
      },
      tableData: {
        formTitle: "",
        formBt: "",
        formProp: "",
        tableID: "",
        tableIDValue: "id",
        tableName: "",
        tableNameValue: "name",
        list: []
      },
      options: [],
      optionDisable: false,
      showSelectActivity: false,
      showSelectCustomPage: false
    };
  },
  methods: {
    initOptions() {
      switch (this.formData.taskClassification) {
        case 1:
          this.optionDisable = true;
          this.options = [
            {
              value: 1,
              label: "升级联名会员"
            }
          ];
          this.formData.taskType = 2;
          this.formData.taskForm = 1;
          break;
        case 2:
          this.optionDisable = true;
          this.options = [
            {
              value: 2,
              label: "邀请"
            }
          ];
          this.formData.taskForm = 2;
          break;
        case 3:
          this.options = [
            {
              value: 3,
              label: "步行"
            },
            {
              value: 4,
              label: "绑定新能源车牌"
            },
            {
              value: 5,
              label: "新能源车缴费"
            },
            {
              value: 6,
              label: "计时阅读"
            },
            {
              value: 7,
              label: "参与活动"
            },
            {
              value: 8,
              label: "拍照上传"
            },
            {
              value: 9,
              label: "扫码打卡"
            }
          ];
          break;
        case 4:
          this.optionDisable = true;
          this.options = [
            {
              value: 10,
              label: "绿色消费"
            }
          ];
          this.formData.taskForm = 10;
          break;
        case 5:
          this.options = [
            {
              value: 6,
              label: "计时阅读"
            },
            {
              value: 7,
              label: "参与活动"
            },
            {
              value: 8,
              label: "拍照上传"
            },
            {
              value: 9,
              label: "扫码打卡"
            },
            {
              value: 11,
              label: "签到"
            },
            {
              value: 12,
              label: "自带杯"
            },
            {
              value: 13,
              label: "循环使用"
            }
          ];
          break;
        case 6:
          this.options = [
            {
              value: 6,
              label: "计时阅读"
            },
            {
              value: 7,
              label: "参与活动"
            },
            {
              value: 8,
              label: "拍照上传"
            },
            {
              value: 9,
              label: "扫码打卡"
            }
          ];
          break;
        case 9:
          this.options = [
            {
              value: 6,
              label: "计时阅读"
            },
            {
              value: 8,
              label: "拍照上传"
            },
            {
              value: 9,
              label: "扫码打卡"
            },
            {
              value: 13,
              label: "循环使用"
            }
          ];
          break;
      }
    },
    tableAdd() {
      switch (this.formData.taskForm) {
        case 6:
          this.showSelectCustomPage = true;
          break;
        case 7:
          this.showSelectActivity = true;
          break;
        case 9:
          this.tableData.list.push({
            pointId: "",
            pointName: "",
            remark: "",
            pointStatus: 2
          });
          break;
      }
    },
    numberCheck(e, v) {
      this.formData[v] = e.replace(/\D/g, "");
    },
    swapArrayEle(list, index1, index2) {
      const temp = list[index1];
      list.splice(index1, 1, list[index2]);
      list.splice(index2, 1, temp);
    },
    dele(index, list) {
      list.splice(index, 1);
    },
    changeStatus(status, index, list) {
      this.formData.taskForm == 9
        ? (list[index].pointStatus = status)
        : (list[index].status = status);
    },
    taskFormChange(val) {
      switch (val) {
        case 3:
        case 11:
          this.formData.taskLimit = 1;
        case 10:
          this.formData.taskType = 1;
          break;
        case 6:
          this.tableData.formTitle = "管理页面";
          this.tableData.formBt = "添加";
          this.tableData.tableID = "页面ID";
          this.tableData.tableIDValue = "id";
          this.tableData.tableName = "页面名称";
          this.tableData.tableNameValue = "name";
          this.tableData.formProp = "pageInfoList";
          this.tableData.list = this.formData.pageInfoList;
          break;
        case 7:
          this.tableData.formTitle = "管理活动";
          this.tableData.formBt = "添加";
          this.tableData.tableID = "活动ID";
          this.tableData.tableIDValue = "id";
          this.tableData.tableName = "活动名称";
          this.tableData.tableNameValue = "name";
          this.tableData.formProp = "activityInfoList";
          this.tableData.list = this.formData.activityInfoList;
          break;
        case 9:
          this.tableData.formTitle = "设置打卡点";
          this.tableData.formBt = "新增";
          this.tableData.tableID = "扫码点ID";
          this.tableData.tableIDValue = "pointId";
          this.tableData.tableName = "扫码点名称";
          this.tableData.tableNameValue = "pointName";
          this.tableData.formProp = "checkInPointList";
          this.tableData.list = this.formData.checkInPointList;
          break;
      }
    },
    doSelectActivity(data) {
      let isHave = false;
      data.forEach(element => {
        if (this.formData.activityInfoList.findIndex(f => f.id == element.ActID) > -1) {
          isHave = true;
        }
      });
      if (isHave) {
        this.$message.error("请勿重复选择");
        return;
      }
      data.forEach(ele => {
        this.formData.activityInfoList.push({ id: ele.ActID, name: ele.Name, status: 2 });
      });
      this.showSelectActivity = false;
    },
    doSelectCustomPage(data) {
      let isHave = false;
      data.forEach(element => {
        if (this.formData.pageInfoList.findIndex(f => f.id == element.DraftPgaeID) > -1) {
          isHave = true;
        }
      });
      if (isHave) {
        this.$message.error("请勿重复选择");
        return;
      }
      data.forEach(ele => {
        this.formData.pageInfoList.push({ id: ele.DraftPgaeID, name: ele.Name, status: 2 });
      });
      this.showSelectCustomPage = false;
    },
    getTaskDetail() {
      GetTaskDetail({ id: this.formData.id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.formData = res.d.data;
            if (!this.formData.referencePhotoList) {
              this.formData.referencePhotoList = [];
            }
            this.initOptions();
            this.taskFormChange(this.formData.taskForm);
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    async save() {
      if (this.formData.taskClassification == 9 && this.formData.taskForm == 13) {
        var sysData = await this.$refs.editSys.getSysfunctionData();
        this.formData.url = sysData.Url;
        this.formData.sysID = sysData.SysId;
        this.formData.sysDesc = sysData.ResDesc;
      }
      this.$refs.formDataRef.validate(async valid => {
        if (valid) {
          UpdateTaskDetail(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1 && res.d.data) {
                this.$message.success("保存成功");
                this.isDisable = true;
                this.$router.push(`index?mallid=${this.mallId}`);
              }
            } else {
              this.$message.error(res.e);
            }
          });
        }
      });
    }
  },
  mounted() {
    this.formData.taskClassification = this.$route.query.cate ? Number(this.$route.query.cate) : "";
    this.formData.id = this.$route.query.id || 0;
    this.isEdit = this.$route.query.edit == 1;
    this.isDisable = this.$route.query.disable == 1;
    if (this.isEdit) {
      this.$route.meta.title = "编辑任务";
      this.getTaskDetail();
      return;
    }
    if (this.isDisable) {
      this.$route.meta.title = "查看任务";
      this.getTaskDetail();
      return;
    }
    this.initOptions();
    if (this.formData.taskClassification == 4) {
      this.formData.taskType = 1;
    }
  }
};
</script>
<style scoped>
.marr {
  margin-right: 10px;
  color: #999;
}
.title-line {
  border-top: 1px solid #eee;
  padding: 20px 0 10px 20px;
  font-size: 18px;
}
</style>
