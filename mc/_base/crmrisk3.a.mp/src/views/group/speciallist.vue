<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box">
      <page-head name="特殊名单用户"></page-head>
      <div class="pg-search-box">
        <el-form
          ref="form"
          class="memberpool-search-form search-form"
          size="large"
          v-model="formData"
          :model="formData"
          label-width="170px"
        >
          <el-row>
            <el-col :span="8">
              <el-form-item label="手机号" prop="mobile">
                <el-input
                  v-model="formData.mobile"
                  maxlength="30"
                  placeholder="请输入"
                  clearable
                ></el-input>
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="用户ID" prop="userId">
                <el-input
                  v-model="formData.userId"
                  maxlength="30"
                  placeholder="请输入"
                  clearable
                ></el-input>
              </el-form-item>
            </el-col> -->
            <el-col :span="8">
              <el-form-item label="特殊名单类型" prop="blackWhite">
                <el-select
                  v-model="formData.blackWhite"
                  placeholder="请选择"
                  style="width: 100%"
                  clearable
                >
                  <el-option :value="1" label="黑名单">黑名单</el-option>
                  <el-option :value="2" label="白名单">白名单</el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item label="子规则ID" prop="ruleId">
                <el-input
                  v-model="formData.ruleId"
                  maxlength="30"
                  placeholder="请输入"
                  clearable
                ></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="标记状态" prop="markerStatus">
                <el-select
                  v-model="formData.markerStatus"
                  placeholder="请选择"
                  style="width: 100%"
                  clearable
                >
                  <el-option :value="1" label="生效中">生效中</el-option>
                  <el-option :value="2" label="已失效">已失效</el-option>
                  <el-option :value="3" label="待生效">待生效</el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="标记时间" prop="markTime">
                <el-date-picker
                  style="width: 100%"
                  v-model="formData.markTime"
                  clearable
                  type="datetimerange"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  @change="markTimeHandle"
                  :default-time="['00:00:00', '23:59:59']"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label prop>
                <el-button
                  round
                  size="small"
                  icon="el-icon-search"
                  @click="searchTable()"
                  >查询</el-button
                >
                <el-button round icon="el-icon-refresh-right" size="small" @click="resetForm(formDataRef)">重置</el-button>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </div>
      <div class="pg-operation-box">
        <el-button plain size="small" type="primary" @click="addNameHandle" v-if="checkPermission('RiskUserRecordEdit')">添加用户进黑/白名单</el-button>
        <el-button plain size="small" type="primary" @click="showImportDialog" v-if="checkPermission('RiskBlacklistRuleImport')">批量添加</el-button>
        <el-button plain size="small" type="primary" @click="showRemoveDialog" v-if="checkPermission('RiskBlacklistRuleImport')">批量移除</el-button>
        <el-button icon="el-icon-download" @click="exportHandle" plain size="small" type="primary" v-show="table.total > 0" v-if="checkPermission('RiskUserRecordExport')">导出</el-button>
      </div>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            :data="table.data"
            ref="multipleTable"
            stripe
          >
            <!-- <el-table-column prop="userId" label="用户ID"></el-table-column> -->
            <el-table-column prop="mobile" label="手机号"></el-table-column>
            <el-table-column prop="blackWhite" label="类型">
              <template slot-scope="{ row }">
                <span>{{ speciType[row.blackWhite] }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="ruleIds" label="子规则ID">
              <template slot-scope="{ row }">
                <span v-if="row.ruleIds && row.ruleIds.length">{{ row.ruleIds.join('，') }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="markerStatus" label="标记状态">
              <template slot-scope="{ row }">
                <span>{{ row.markerStatus ? {1: '生效中', 2: '已失效', 3:'待生效'}[row.markerStatus] : '' }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="startTime" label="生效时间">
              <template slot-scope="{ row }">
                <span v-if="row.startTime && row.endTime">{{ `${row.startTime} 至 ${row.endTime}` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最后修改时间">
              <template slot-scope="{ row }">
                <span>{{ `${row.updateTime}, ${row.updater}` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="markTime" label="标记时间">
              <template slot-scope="{ row }">
                <span>{{ `${row.markTime}, ${row.creater}` }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160">
              <template slot-scope="{ row, $index }">
                <el-button
                  type="text"
                  size="small"
                  @click="adjustHandle(row, $index)"
                  v-if="checkPermission('RiskUserRecordEdit')"
                  >调整</el-button
                >

                <el-button
                  type="text"
                  size="small"
                  @click="viewHistoryHandle(row)"
                  v-if="checkPermission('RiskUserRecordList')"
                  >查看标记历史</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length"></EmptyArea>
      </div>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="page.pageIndex"
          :limit.sync="page.pageSize"
          @pagination="pagination"
        />
      </div>
    </div>

    <!--添加用户进黑名单-->
    <el-dialog
      title="添加用户进黑名单/白名单"
      :visible.sync="isShowAddDialog"
      width="700px"
      @close="addCloseHandle"
    >
      <el-form
        ref="addform"
        label-width="180px"
        :rules="rules"
        :model="addForm"
        class="add-form"
      >
        <el-form-item label="会员手机号：" prop="mobile">
          <el-input
            v-model.trim="addForm.mobile"
            placeholder="请输入手机号"
            class="wd-300 mg-b-5"
            clearable
            @clear="mobileClearHandle"
            @blur="mobileBlurHandle"
            maxlength="30"
          ></el-input>
          <span class="add-notice mg-l-10" v-if="currentUser.blackWhite"
            >已在{{ speciType[currentUser.blackWhite] }}中</span
          >
          <div class="add-info mg-t-10" v-if="isShowSearch">
            <el-row>
              <el-col :span="12">
                <el-form-item label="用户ID：" label-width="90px">
                  <span>无</span>
                </el-form-item>
              </el-col>
            </el-row>
          </div>
          <div class="add-info mg-t-10" v-if="isShowAddInfo">
            <el-row>
              <el-col :span="12">
                <el-form-item label="手机号：" label-width="90px">
                  {{ currentUser.mobile }}
                  <el-link
                    v-if="currentUser.userId!=null&&currentUser.userId!=0"
                    class="mg-l-10"
                    type="primary"
                    @click="viewUserHandle"
                  >
                    查看用户信息
                  </el-link>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="12">
                <el-form-item label="手机号：" label-width="90px">{{
                  currentUser.mobile
                }}</el-form-item>
              </el-col> -->
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="姓名：" label-width="90px">{{
                  currentUser.userName
                }}</el-form-item>
              </el-col>
            </el-row>
          </div>
        </el-form-item>

        <el-form-item label="操作类型：" prop="operateType">
          <div class="type-line">
            <p>
              <el-radio
                :label="1"
                v-model="addForm.operateType"
                :disabled="Boolean(currentUser.blackWhite)"
                >移入黑名单</el-radio
              >
            </p>
            <p class="type-tip pd-l-25">
              系统会限制黑名单用户使用某些功能的权限，具体请在特殊名单用户管理规则中查看
            </p>
          </div>
          <div class="type-line">
            <el-radio
              :label="2"
              v-model="addForm.operateType"
              :disabled="Boolean(currentUser.blackWhite) || isShowSearch"
              >移入白名单</el-radio
            >
            <p class="type-tip pd-l-25">
              被标记为白名单的用户，不受部分风控限制影响，具体请在特殊名单用户管理规则中查看
            </p>
          </div>
        </el-form-item>
        <el-form-item label="子规则ID：" prop="ruleIds" v-if="addForm.operateType==1">
          <el-select
            v-model="addForm.ruleIds"
            multiple
            placeholder="请选择"
            class="wd400"
          >
            <el-option
              v-for="item in options"
              :key="item.ruleId"
              :label="`${item.ruleId} ${item.ruleName}`"
              :value="item.ruleId">
              <span>{{ item.ruleId }} {{ item.ruleName }}</span>
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="生效时间：" prop="startTime1">
          <el-date-picker
            v-model="addForm.startTime1"
            value-format="yyyy-MM-dd HH:mm:ss"
            type="datetimerange"
            range-separator="至"
            start-placeholder="开始日期"
            end-placeholder="结束日期"
            :default-time="['00:00:00', '23:59:59']"
            @change="formatTime"
            :picker-options="pickerOptions"
            @focus="handleDatePickerFocus"
            :disabled="Boolean(currentUser.blackWhite)"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="操作备注：">
          <el-input
            type="textarea"
            v-model.trim="addForm.remark"
            placeholder="请输入备注"
            maxlength="150"
            rows="3"
            class="wd-400"
          ></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowAddDialog = false" size="medium"
          >取 消</el-button
        >
        <el-button
          type="primary"
          @click="confirmAddHandle"
          size="medium"
          :disabled="Boolean(currentUser.blackWhite) || isAdding"
          >确 定</el-button
        >
      </div>
    </el-dialog>

    <!--批量添加-->
    <el-dialog
      title="批量添加特殊名单用户"
      :visible.sync="importDialog.visible"
      width="700px"
      :before-close="fileCloseHandle1"
    >
      <el-form ref="importform" label-width="130px" :model="importForm">
        <el-form-item label="上传文件：" prop="fileList" class="mg-b-0">
          <el-upload
            :key="Math.random()"
            ref="upload"
            class="upload-format"
            action="#"
            :file-list="importForm.fileList"
            :on-change="fileChangeHandle1"
            :on-remove="fileRemoveHandle1"
            :auto-upload="false"
          >
            <el-button slot="trigger" size="small" type="primary"> 选取文件 </el-button>
          </el-upload>
        </el-form-item>
        <div style="color: red">
          <p class="mg-b-10">注意：</p>
          <p>
            1、上传后点击“确定”即开始自动执行，执行后不支持撤销，请确认数据正确后操作
          </p>
          <p>2、文件大小不超过50M，数据行数不超过1W行。
            <el-link type="primary" @click.prevent.stop="downTemplateHandle1">
              点击这里下载模板
            </el-link>
          </p>
          <p>
            3、使用前请仔细阅读模版中的使用说明，所有添加失败的数据可于操作记录中导出并查看原因。
          </p>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="cancelImportHandle1"> 取 消 </el-button>
        <el-button type="primary" size="medium" @click="confirmImportHandle1"> 确 定 </el-button>
      </div>
    </el-dialog>

    <!--批量移除-->
    <el-dialog
      title="批量移除特殊名单用户"
      :visible.sync="removeDialog.visible"
      width="700px"
      :before-close="fileremoveCloseHandle2"
    >
      <el-form ref="removeform" label-width="130px" :model="removeForm">
        <el-form-item label="上传文件：" prop="fileList" class="mg-b-0">
          <el-upload
            :key="Math.random()"
            ref="upload"
            class="upload-format"
            action="#"
            :file-list="removeForm.fileList"
            :on-change="fileChangeHandle2"
            :on-remove="fileRemoveHandle2"
            :auto-upload="false"
          >
            <el-button slot="trigger" size="small" type="primary"> 选取文件 </el-button>
          </el-upload>
        </el-form-item>
        <div style="color: red">
          <p class="mg-b-10">注意：</p>
          <p>
            1、上传后点击“确定”即开始自动执行，执行后不支持撤销，请确认数据正确后操作
          </p>
          <p>2、文件大小不超过50M，数据行数不超过1W行。
            <el-link type="primary" @click.prevent.stop="downTemplateHandle2">
              点击这里下载模板
            </el-link>
          </p>
          <p>
            3、使用前请仔细阅读模版中的使用说明，所有移除失败的数据可于操作记录中导出并查看原因。
          </p>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="cancelImportHandle2"> 取 消 </el-button>
        <el-button type="primary" size="medium" @click="confirmImportHandle2"> 确 定 </el-button>
      </div>
    </el-dialog>

    <!--用户特殊名单标记历史-->
    <el-dialog
      title="用户特殊名单标记历史"
      :visible.sync="isShowHistoryDialog"
      width="900px"
    >
      <el-table :data="historydata" stripe>
        <el-table-column prop="createTime" label="标记时间"></el-table-column>
        <el-table-column prop="creater" label="标记人"></el-table-column>
        <el-table-column prop="operateType" label="标记类型">
          <template slot-scope="{ row }">
            <span>{{ operateType[row.operateType] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="ruleIds" label="子规则ID">
          <template slot-scope="{ row }">
            <span v-if="row.ruleIds && row.ruleIds.length">{{ row.ruleIds.join('，') }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="time" label="生效时间">
          <template slot-scope="{ row }">
            <span v-if="row.startTime && row.endTime">{{ `${row.startTime} 至 ${row.endTime}` }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="operateRemark" label="操作备注">
          <template slot-scope="{ row }">
            <el-tooltip
              class="item"
              effect="dark"
              :content="row.operateRemark"
              v-if="row.operateRemark.length > 13"
            >
              <span>{{ row.operateRemark.slice(0, 13) + "..." }}</span>
            </el-tooltip>
            <span v-else>{{ row.operateRemark }}</span>
          </template>
        </el-table-column>
      </el-table>
      <div class="pg-pagination-box">
        <pagination
          v-show="historydata.total > 0"
          :total="historydata.total"
          :page.sync="historypage.pageIndex"
          :limit.sync="historypage.pageSize"
          @pagination="historypagination"
        />
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowHistoryDialog = false" size="medium"
          >取 消</el-button
        >
        <el-button
          type="primary"
          @click="isShowHistoryDialog = fade"
          size="medium"
          >确 定</el-button
        >
      </div>
    </el-dialog>

    <!--特殊用户调整-->
    <el-dialog
      title="特殊用户调整"
      :visible.sync="isShowAdjustDialog"
      width="700px"
      @close="adjustCloseHandle"
    >
      <el-form
        ref="adjustform"
        label-width="130px"
        :model="adjustForm"
      >
      <el-form-item label="手机号：">
          {{ currentUser.mobile }}（{{
            speciType[currentUser.blackWhite]
          }}用户）
          <el-link v-if="currentUser.userId!=null&&currentUser.userId!=0" class="mg-l-10" type="primary" @click="viewUserHandle"
            >查看用户信息</el-link>        
        </el-form-item>
        <!-- <el-form-item label="手机号：">{{ currentUser.mobile }}</el-form-item> -->
        <el-form-item label="姓名：">{{ currentUser.userName }}</el-form-item>
        <el-form-item label="标记状态：">
          <el-link type="primary" v-if="currentUser.markerStatus==1">生效中</el-link>
          <span v-else-if="currentUser.markerStatus==2">已失效</span>
          <span v-else>待生效</span>
        </el-form-item>
        <el-form-item
          label="操作类型："
          v-if="currentUser.blackWhite == 2"
          prop="operateType"
        >
          <div class="type-line">
            <p>
              <el-radio :label="4" v-model="adjustForm.operateType"
                >移出白名单</el-radio
              >
            </p>
            <p class="type-tip pd-l-25">
              移出后，用户不在特殊用户名单中显示，不受特殊用户名单规则限制
            </p>
          </div>
          <div class="type-line">
            <el-radio :label="1" v-model="adjustForm.operateType"
              >移入黑名单</el-radio
            >
            <p class="type-tip pd-l-25">
              系统会限制黑名单用户使用某些功能的权限，具体请在特殊名单用户管理规则中查看
            </p>
          </div>
        </el-form-item>
        <el-form-item
          label="操作类型："
          v-if="currentUser.blackWhite == 1"
          prop="operateType"
        >
          <div class="type-line">
            <p>
              <el-radio :label="3" v-model="adjustForm.operateType"
                >移出黑名单</el-radio
              >
            </p>
            <p class="type-tip pd-l-25">
              移出后，用户不在特殊用户名单中显示，不受特殊用户名单规则限制
            </p>
          </div>
          <div class="type-line" v-if="currentUser.userId">
            <el-radio :label="2" v-model="adjustForm.operateType"
              >移入白名单</el-radio
            >
            <p class="type-tip pd-l-25">
              被标记为白名单的用户，不受部分风控限制影响，具体请在特殊名单用户管理规则中查看
            </p>
          </div>
        </el-form-item>
        <el-form-item label="生效时间：" v-if="adjustForm.operateType!=3">
          <template v-if="hasInitialEffectiveTime && isStartTimeBeforeNow">
            <div class="time-picker-container">
              <el-date-picker
                v-model="currentUser.startTime"
                type="datetime"
                placeholder="开始日期"
                style="width: 47%"
                :disabled="true"
                :editable="false"
              ></el-date-picker>
              <span class="time-separator">至</span>
              <el-date-picker
                v-model="currentUser.endTime"
                type="datetime"
                placeholder="结束日期"
                style="width: 47%"
                :picker-options="endTimePickerOptions"
                @change="formatEndTime"
                value-format="yyyy-MM-dd HH:mm:ss"
              ></el-date-picker>
            </div>
          </template>
          <template v-else>
            <el-date-picker
              v-model="currentUser.time"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              @change="formatTime"
              :picker-options="pickerOptions"
              value-format="yyyy-MM-dd HH:mm:ss"
            ></el-date-picker>
          </template>
        </el-form-item>
        <el-form-item label="子规则ID：" prop="ruleIds" v-if="(currentUser.blackWhite == 2 && adjustForm.operateType==1) || (currentUser.blackWhite == 1 && !adjustForm.operateType)">
          <el-select
            v-model="currentUser.ruleIds"
            multiple
            filterable
            remote
            reserve-keyword
            placeholder="请选择子规则ID"
            :remote-method="remoteMethod"
            :loading="loading"
            class="wd400"
          >
            <el-option
              v-for="item in filteredOptions"
              :key="item.ruleId"
              :label="`${item.ruleId} ${item.ruleName}`"
              :value="item.ruleId">
              <span>{{ item.ruleId }} {{ item.ruleName }}</span>
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="操作备注：" prop="remark">
          <el-input
            type="textarea"
            v-model.trim="adjustForm.remark"
            placeholder="请输入备注"
            maxlength="150"
            rows="5"
            class="wd-500"
          ></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowAdjustDialog = false" size="medium"
          >取 消</el-button
        >
        <el-button
          type="primary"
          @click="confirmAdjustHandle"
          size="medium"
          :disabled="isAdjusting"
          >确 定</el-button
        >
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { parseTime } from "@/utils/index";
import { validateMobileGj } from "@/utils/validate";
import { speciType, operateType } from "@/utils/enum";
import {
  getRiskUserRecord,
  updateUserRecord,
  getUserSimple,
  addUserRecord,
  getRiskUserHistory,
  uploadriskrecord,
  removeriskrecord,
  exportRiskRecord,
} from "@/api/group/index";
import {getriskblacklist} from "@/api/riskblack";
import { downTemplate } from "@/api/rules";
import config from "@/utils/config";

export default {
  name: "abUserList",
  components: {
    Pagination,
  },
  data() {
    return {
      formData: {
        blackWhite: "",
        mobile: "",
        userId:'',
        ruleId:'',
        markerStatus:'',
        markTimeEnd:'',
        markTimeStart:'',
      },
      rules: {
        mobile: [{ required: true, message: "请输入手机号", trigger: "blur" }],
        operateType: [
          { required: true, message: "请选择操作类型", trigger: "blur" },
        ],
      },
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      isShowSearch: false,
      historydata: [],
      historypage: { pageIndex: 1, prePageIndex: 1, pageSize: 5 },
      tableUserId: "",
      isShowHistoryDialog: false,
      isShowAddDialog: false,
      isShowAddInfo: false,
      addForm: { mobile: "", remark: "", operateType: "",ruleIds: [] },
      isShowAdjustDialog: false,
      currentUser: {
        // 其他属性保持不变
        startTime: '',
        endTime: '',
        time: [],
      },
      version: "",
      adjustForm: { remark: "", operateType: "" },
      isAdding: false,
      isAdjusting: false,
      speciType,
      operateType,
      importDialog: {
        visible: false
      },
      importForm: {
        fileList: []
      },
      removeDialog: {
        visible: false
      },
      removeForm: {
        fileList: []
      },
      filteredOptions: [],
      allOptions: [],
      loading: false,
      startPickerOptions: {
        disabledDate: (time) => {
          return time.getTime() < Date.now() - 8.64e7; // 禁用今天之前的日期
        }
      },
      hasInitialEffectiveTime: false,
      pickerOptions: {
        disabledDate: (time) => {
          return time.getTime() < Date.now() - 8.64e7; // 禁用今天之前的日期
        },
        shortcuts: [
          {
            text: '今天',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setHours(23, 59, 59);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一周',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 7);
              picker.$emit('pick', [now, end]);
            }
          },
          {
            text: '未来一个月',
            onClick(picker) {
              const now = new Date();
              const end = new Date();
              end.setTime(end.getTime() + 3600 * 1000 * 24 * 30);
              picker.$emit('pick', [now, end]);
            }
          }
        ]
      },
      endTimePickerOptions: {
        disabledDate: (time) => {
          const startTime = new Date(this.currentUser.startTime);
          return time.getTime() < startTime.getTime(); // 禁用早于开始时间的日期
        }
      },
      currentDateTime: new Date(),
      currentViewingMobile: '',
      isStartTimeDisabled: false,
      hadInitialStartTime: false,
    };
  },
  created() {
    this.version = window.MallcooApi.version;
    this.getList();
    this.getsubrules();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "env"]),
    hostname() {
      let host = window.MallcooApi.host;
      host = host
        ? host
        : `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/crm`;
      return host;
    },
    isStartTimeBeforeNow() {
      if (!this.hasInitialEffectiveTime || !this.currentUser.startTime) return false;
      const startTime = new Date(this.currentUser.startTime);
      return startTime <= new Date();
    }
  },
  methods: {
    remoteMethod(query) {
      if (query !== '') {
        this.loading = true;
        setTimeout(() => {
          this.loading = false;
          this.filteredOptions = this.allOptions.filter(item => {
            const ruleId = String(item.ruleId).toLowerCase();
            const ruleName = String(item.ruleName).toLowerCase();
            const lowercaseQuery = query.toLowerCase();
            return ruleId.includes(lowercaseQuery) || ruleName.includes(lowercaseQuery);
          });
        }, 200);
      } else {
        this.filteredOptions = this.allOptions;
      }
    },

    getsubrules() {
      getriskblacklist({
        groupId: this.$store.getters.groupId,
        projectId:this.$store.getters.projectId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.options = res.data.map((m) => {
              return {
                ruleId: m.ruleId,
                ruleName: m.ruleName,
              };
            });
            this.allOptions = res.data.map((m) => ({
              ruleId: String(m.ruleId),
              ruleName: m.ruleName,
            }));
            this.filteredOptions = this.allOptions; // 初始时显示所有选项
          }
        })
        .catch((err) => {});
    },

    markTimeHandle(arr) {
      arr = arr ? arr : [];
      let markTimeStart = arr[0]
        ? parseTime(arr[0], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      let markTimeEnd = arr[1]
        ? parseTime(arr[1], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      this.formData = { ...this.formData, markTimeStart, markTimeEnd };
    },

    addTimeHandle(arr){
      arr = arr ? arr : [];
      let startTime = arr[0]
        ? parseTime(arr[0], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      let endTime = arr[1]
        ? parseTime(arr[1], "{y}-{m}-{d} {h}:{i}:{s}")
        : "";
      this.addForm = { ...this.addForm, startTime, endTime };
    },

    updateCurrentDateTime() {
      this.currentDateTime = new Date();
    },

    handleDatePickerFocus() {
      this.pickerOptions = {
        ...this.pickerOptions,
        disabledDate: (time) => {
          return time.getTime() < Date.now() - 8.64e7; // 禁用今天之前的日期
        }
      };
    },

    formatTime(val) {
      if (val && val.length === 2) {
        const now = new Date();
        let startTime = new Date(val[0]);
        let endTime = new Date(val[1]);

        if (!this.hasInitialEffectiveTime) {
          // 如果没有初始生效时间，允许选择今天之前的日期
          this.currentUser.startTime = this.formatDateTime(startTime);
          this.currentUser.endTime = this.formatDateTime(endTime);
        } else {
          if (startTime < now) {
            startTime = now;
          }
          
          if (endTime < startTime) {
            endTime = new Date(startTime.getTime());
            endTime.setHours(23, 59, 59);
          }
          
          this.currentUser.startTime = this.formatDateTime(startTime);
          this.currentUser.endTime = this.formatDateTime(endTime);
        }
        
        this.addForm.startTime = this.formatDateTime(startTime);
        this.addForm.endTime = this.formatDateTime(endTime);
        
        this.currentUser.time = [this.currentUser.startTime, this.currentUser.endTime];
        this.addForm.time = [this.addForm.startTime, this.addForm.endTime];
      }else{
        this.addForm.startTime = ''
        this.addForm.endTime = ''
        this.addForm.time = []

        this.currentUser.startTime = ''
        this.currentUser.endTime = ''
        this.currentUser.time = []
      }
    },

    formatEndTime(val) {
      if (val) {
        let endTime = new Date(val);
        const startTime = new Date(this.currentUser.startTime);
        
        if (endTime < startTime) {
          endTime = new Date(startTime.getTime());
          endTime.setHours(23, 59, 59);
          this.$message.warning('结束时间不能早于开始时间，已自动调整');
        }
        
        this.currentUser.endTime = this.formatDateTime(endTime);
      }else{
        this.currentUser.endTime = '';
      }
    },
    
    formatDateTime(date) {
      const year = date.getFullYear();
      const month = (date.getMonth() + 1).toString().padStart(2, '0');
      const day = date.getDate().toString().padStart(2, '0');
      const hours = date.getHours().toString().padStart(2, '0');
      const minutes = date.getMinutes().toString().padStart(2, '0');
      const seconds = date.getSeconds().toString().padStart(2, '0');
      
      return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`;
    },

    viewUserHandle() {
      // let { currentUser } = this,
      //   { host } = window.MallcooApi;
      // //3.0 saas 用户详情跳到user.mp的详情页
      // host = `https://user.mp${this.env === "test" ? "-t" : ""}.mallcoo.cn`;
      // let url = `${host}/Member/UserInfoDetail?mobile=${currentUser.mobile}&mallID=${currentUser.projectId}&groupID=5`;

      // window.open(url, "_blank");

      console.log("host");

      let { groupId, projectId, env, currentUser, version } = this,
        { host, memberDetailUrl } = window.MallcooApi;  
         console.log(host);     
      host = host
        ? host
        //: `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/crm3`;  
        : `//${config.mpHost}/a/crm3`;
      let url = `${host}/user/detail?userId=${currentUser.userId}&orgId=${groupId}&projectId=${currentUser.projectId}`;
      window.open(url, "_blank");
    },
    viewHistoryHandle(row) {
      if (row.userId) {
        this.tableUserId = row.userId;
      }
      if (row.mobile) {
        this.currentViewingMobile = row.mobile;
      }

      let userId = row.userId
      let mobile = row.mobile ? row.mobile : this.currentViewingMobile;
      let { groupId } = this;
      let data = { ...this.historypage, userId, groupId, mobile };
      getRiskUserHistory(data).then((res) => {
        let { bizCode, data } = res;
        this.historydata = data.list || [];
        this.historypage.prePageIndex = this.historypage.pageIndex;
        this.historydata.total = data.totalCount;
        this.isShowHistoryDialog = true;
      });
    },
    historypagination(val) {
      this.historypage.pageIndex = val.page;
      this.viewHistoryHandle({userId: this.tableUserId, mobile: this.currentViewingMobile });
    },
    addCloseHandle() {
      this.isShowAddInfo = false;
      this.isShowSearch = false;
      this.$refs.addform.resetFields();
    },
    //添加
    addNameHandle() {
      this.addForm = { mobile: "", operateType: "" };
      this.currentUser = {};
      this.isShowAddDialog = true;
    },
    confirmAddHandle() {
      this.$refs.addform.validate((bool) => {
        if (!bool) {
          return false;
        }

        let { userId } = this.currentUser,
          { groupId } = this;
        userId = userId ? userId:0
        let data = { ...this.addForm, userId, groupId };
        if (this.isAdding) {
          return;
        }
        this.isAdding = true;

        addUserRecord(data).then((res) => {
          let { bizCode, msg } = res;

          if (bizCode == 1) {
            this.$message({
              message: "添加成功",
              duration: 1500,
              type: "success",
              onClose: () => {
                this.isShowAddDialog = false;
                this.isShowAddInfo = false;
                this.currentUser = {};
                this.getList();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
          this.isAdding = false;
        });
      });
    },
    mobileClearHandle() {
      this.isShowAddInfo = false;
      this.isShowSearch = false;
      this.currentUser.blackWhite = 0
    },
    mobileBlurHandle() {
      this.$refs.addform.validateField("mobile", (valid) => {
        if (valid) {
          return false;
        }
        let { groupId } = this,
          { mobile } = this.addForm;

        getUserSimple({ groupId, mobile }).then((res) => {
          let {
            id: userId,
            mobile,
            userName,
            blackWhite,
            memberId,
            groupId,
            projectId,
          } = res.data || {};
          this.currentUser = {
            userId,
            mobile,
            userName,
            blackWhite,
            memberId,
            groupId,
            projectId,
          };
          this.isShowAddInfo = userId ? true : false;
          this.isShowSearch = userId ? false : true;
        });
      });
    },
    adjustCloseHandle() {
      this.$refs.adjustform.resetFields();
    },
    //调整黑白名单
    adjustHandle(user, $index) {
      this.currentUser = JSON.parse(JSON.stringify(user));
      this.adjustForm = {};
      let { mobile } = user,
        { groupId } = this;
      //获取用户信息
      getUserSimple({ groupId, mobile }).then((res) => {
        let { userName, memberId, projectId } = res.data || {};
        this.currentUser.userName = userName;
        this.currentUser.memberId = memberId;
        this.currentUser.projectId = projectId;
        this.hasInitialEffectiveTime = !!(this.currentUser.startTime || this.currentUser.endTime);
        if(this.hasInitialEffectiveTime){
          this.$set(this.currentUser, 'time', [this.currentUser.startTime, this.currentUser.endTime]);
        } else {
          // 如果没有生效时间数据，则设置 time 为空数组
          this.$set(this.currentUser, 'time', []);
        }

        if (this.currentUser.ruleIds && this.currentUser.ruleIds.length > 0) {
          this.currentUser.ruleIds = this.currentUser.ruleIds.map(ruleId => {
            const rule = this.allOptions.find(option => option.ruleId == ruleId);
            return rule ? rule.ruleId : ruleId;
          });
        }
        this.isShowAdjustDialog = true;
        this.filteredOptions = this.allOptions; // 重置过滤选项
      });
    },
    //确定调整黑白名单
    confirmAdjustHandle() {
      if (this.hasInitialEffectiveTime && this.isStartTimeBeforeNow && !this.currentUser.endTime) {
        this.$message.warning('请选择结束时间');
        return;
      }

      if (this.currentUser.startTime && this.currentUser.endTime) {
        if (new Date(this.currentUser.endTime) <= new Date(this.currentUser.startTime)) {
          this.$message.warning('结束时间必须大于开始时间');
          return;
        }
      }
      
      let { id } = this.currentUser
      let data = { 
        ...this.currentUser, 
        id, 
        remark: this.adjustForm.remark,
        operateType: this.adjustForm.operateType,
        ruleIds: this.currentUser.ruleIds // 直接使用 currentUser.ruleIds
      };
      this.$refs.adjustform.validate((bool) => {
        if (!bool) {
          return;
        }

        if (this.isAdjusting) {
          return;
        }

        this.isAdjusting = true;

        updateUserRecord(data).then((res) => {
          let { bizCode, msg } = res;

          if (bizCode == 1) {
            this.$message({
              message: "调整成功",
              duration: 1500,
              type: "success",
              onClose: () => {
                this.isShowAdjustDialog = false;
                this.currentUser = {};
                this.getList();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
          this.isAdjusting = false;
        });
      });
    },
    pagination(val) {
      this.page.pageSize = val.limit;
      this.page.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return;
        }
        this.table.data = [];
        this.page.pageIndex = 1;
        this.page.pageSize = 10;
        this.getList();
      });
    },
    getList() {
      let { formData, page, groupId } = this;
      let data = {
        ...formData,
        ...page,
        groupId,
      };
      this.table.loading = true;
      getRiskUserRecord(data)
        .then((res) => {
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.page.pagePreIndex = this.page.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },

    filters: {
      filterStatus(val) {
        return {
          0: "未设置",
          1: "正常",
          2: "冻结",
          3: "删除",
        }[val];
      },
    },

    // 批量导入
    showImportDialog() {
      this.importDialog.visible = true;
    },
    fileChangeHandle1(data, fileList) {
      const arr = fileList.slice(fileList.length - 1);
      this.importForm = { file: data.raw, fileList: [...arr] };
    },
    fileRemoveHandle1() {
      this.importForm = { fileList: [] };
    },
    fileCloseHandle1() {
      this.importForm = { fileList: [] };
      this.importDialog.visible = false;
    },
    confirmImportHandle1() {
      if (!this.importForm.file) {
        this.$message({
          showClose: true,
          message: "请选择要上传的文件",
          type: "warning"
        });
        return;
      }

      // 检查文件后缀
      const fileName = this.importForm.file.name;
      const fileExtension = fileName.split('.').pop().toLowerCase();
      if (fileExtension !== 'xlsx' && fileExtension !== 'xls') {
        this.$message({
          showClose: true,
          message: "请使用'下载模板'提供的excel文件作为模板导入",
          type: "error"
        });
        this.importForm = { fileList: [] }
        return;
      }
      const formData = new FormData();
      formData.append('file', this.importForm.file);
      formData.append('groupId', this.groupId);
      formData.append('projectId', this.projectId);

      uploadriskrecord(formData).then(res => {
        if (res.m === 1 && res.d.bizCode === 1) {
          this.importDialog.visible = false;
          this.importForm = { fileList: [] };
          this.$message({
            message: "导入成功",
            type: "success",
            duration: 2000,
            onClose: () => {
              this.getList();
            }
          });
        } else {
          this.$message({
            showClose: true,
            message: res.d.msg || res.e || "导入失败",
            type: "warning",
            duration: 2000,
            onClose: () => {
              this.importForm.fileList = [];
            }
          });
        }
      }).catch(error => {
        console.error('Upload error:', error);
        this.$message({
          showClose: true,
          message: error.response && error.response.status === 404 ? "上传接口不存在，请检查API配置" : "上传过程中发生错误",
          type: "error"
        });
      });
    },
    cancelImportHandle1() {
      this.importForm = { fileList: [] };
      this.importDialog.visible = false;
    },
    cancelImportHandle2() {
      this.removeForm = { fileList: [] };
      this.removeDialog.visible = false;
    },
/**
 * 下载黑名单模板
 * @function downTemplateHandle1
 */
    downTemplateHandle1() {
      downTemplate({ type: "blacklist" });
    },

    // 批量导入
    showRemoveDialog() {
      this.removeDialog.visible = true;
    },
    fileChangeHandle2(data, fileList) {
      const arr = fileList.slice(fileList.length - 1);
      this.removeForm = { file: data.raw, fileList: [...arr] };
    },
    fileRemoveHandle2() {
      this.removeForm = { fileList: [] };
    },
    fileCloseHandle2() {
      this.removeForm = { fileList: [] };
      this.importDialog.visible = false;
    },
    confirmImportHandle2() {
      if (!this.removeForm.file) {
        this.$message({
          showClose: true,
          message: "请选择要上传的文件",
          type: "warning"
        });
        return;
      }

      // 检查文件后缀
      const fileName = this.removeForm.file.name;
      const fileExtension = fileName.split('.').pop().toLowerCase();
      if (fileExtension !== 'xlsx' && fileExtension !== 'xls') {
        this.$message({
          showClose: true,
          message: "请使用'下载模板'提供的excel文件作为模板导入",
          type: "error"
        });
        this.removeForm = { fileList: [] }
        return;
      }
      const formData = new FormData();
      formData.append('file', this.removeForm.file);
      formData.append('groupId', this.groupId);
      formData.append('projectId', this.projectId);
      removeriskrecord(formData).then(res => {
        if (res.m === 1 && res.d.bizCode === 1) {
          this.removeDialog.visible = false;
          this.removeForm = { fileList: [] };
          this.$message({
            message: "移除成功",
            type: "success",
            duration: 2000,
            onClose: () => {
              this.getList();
            }
          });
        } else {
          this.$message({
            showClose: true,
            message: res.d.msg || res.e || "导入失败",
            type: "warning",
            duration: 2000,
            onClose: () => {
              this.removeForm.fileList = [];
            }
          });
        }
      }).catch(error => {
        console.error('Upload error:', error);
        this.$message({
          showClose: true,
          message: error.response && error.response.status === 404 ? "上传接口不存在，请检查API配置" : "上传过程中发生错误",
          type: "error"
        });
      });
    },
    cancelImportHandle2() {
      this.removeForm = { fileList: [] };
      this.removeDialog.visible = false;
    },
    downTemplateHandle2() {
      downTemplate({ type: "removeWhitelist" });
    },

    //导出
    exportHandle() {
      this.$showExport
        .show({
          totalNum: this.table.total
        })
        .then(res => {
          if (res.type) {
            this.exportCsTicketBonus(res.type);
          }
        });
    },
    async exportCsTicketBonus(exportCount) {
      const approvedTimeStart =
        this.formData.inputTime && this.formData.inputTime[0]
          ? parseTime(this.formData.inputTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const approvedTimeEnd =
        this.formData.inputTime && this.formData.inputTime[1]
          ? parseTime(this.formData.inputTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeStart =
        this.formData.useTime && this.formData.useTime[0]
          ? parseTime(this.formData.useTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const tradeTimeEnd =
        this.formData.useTime && this.formData.useTime[1]
          ? parseTime(this.formData.useTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      const submitdata = {
        groupId: this.$store.getters.groupId,
        pageIndex: this.page.pageIndex,
        pageSize: exportCount,
        prePageIndex: this.page.pagePreIndex,
        ...this.formData,
      };
      let res = await exportRiskRecord(submitdata),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          let that = this,
            { groupId ,hostname} = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              const downloadUrl = `${hostname}/export/list/?orgId=${groupId}&appId=9`;
              // const downloadUrl = `${process.env.VUE_APP_DOWN_PROJECT}?orgId=${groupId}&appId=9`;
              console.log('Download URL:', downloadUrl); // 添加日志输出
              window.open(downloadUrl, '_blank');
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    },
    //重置
    resetForm(){
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return;
        }
      });
      this.$refs.form.resetFields()
      this.getList()
    },
  },
};
</script>

<style lang="scss" scoped>
.add-notice {
  color: #f56c6c;
}
.add-form {
  .add-info {
    border-radius: 2px;
    padding: 10px;
    border: 1px solid #dcdfe6;
    background: #f5f5f5;
  }
}

.type-line {
  margin-bottom: 10px;
  .type-tip {
    line-height: normal;
    color: #999;
  }
}

.time-picker-container {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
}

.time-separator {
  margin: 0 5px;
}
</style>
