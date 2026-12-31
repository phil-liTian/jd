<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <!-- <el-col :span="8">
                <el-form-item label="拾捡日期" prop="Time">
                  <el-date-picker
                    v-model="searchData.Time"
                    type="date"
                    placeholder="选择日期"
                    value-format="yyyy-MM-dd"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="物品名称">
                  <el-select v-model="searchData.CategoryId" placeholder="物品名称" clearable>
                    <el-option
                      v-for="item in categories"
                      :key="item.ID"
                      :label="item.Name"
                      :value="item.ID"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="联系人电话">
                  <el-input
                    placeholder="联系人电话"
                    v-model="searchData.Mobile"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="领取状态">
                  <el-select
                    v-model="searchData.RecruitmentStatus"
                    placeholder="领取状态"
                    clearable
                  >
                    <el-option
                      v-for="item in recruitmentStatusEnum"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="订单状态">
                  <el-select v-model="searchData.OrderStatus" placeholder="订单状态" clearable>
                    <el-option
                      v-for="item in orderStatusEnum"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="捡拾日期">
                  <el-date-picker
                    v-model="searchData.datetime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd"
                    @change="dateChangeHandle"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addRecord">登记</el-button>
          <el-button
            size="small"
            type="primary"
            plain
            @click="batchUpdateStatus"
            v-if="isShowBatchOperation"
            >变更招领状态
          </el-button>
          <el-button
            size="small"
            type="primary"
            plain
            @click="closeBatchOperation"
            v-if="isShowBatchOperation"
            >关闭批量操作
          </el-button>
          <el-button size="small" type="primary" plain @click="showBatchOperation" v-else
            >批量操作</el-button
          >
          <el-button
            plain
            size="small"
            @click="exportRecord"
            type="primary"
            v-if="checkPermission('HJServiceLostArticleExport')"
            >导出</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            @selection-change="selectionChange"
          >
            <el-table-column
              type="selection"
              width="55"
              v-if="isShowBatchOperation"
              :selectable="selectAble"
            >
            </el-table-column>
            <el-table-column prop="OrderNo" label="订单编号" width="150"> </el-table-column>
            <el-table-column prop="ProjectType" label="项目类型" width="150">
              <template slot-scope="{ row }">
                {{ row.ProjectType == 1 ? "客服台失物招领" : "" }}
              </template>
            </el-table-column>
            <el-table-column prop="CategoryName" label="物品名称" width="120"> </el-table-column>
            <el-table-column prop="Desc" label="物品描述" width="200">
              <template slot-scope="{ row }">
                <el-tooltip class="item" effect="dark" :content="row.Desc" placement="top">
                  <span style="display: block; width: 100%; overflow: hidden; text-overflow: ellipsis; white-space: nowrap">{{ row.Desc }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="Photos" label="图片">
              <template slot-scope="{ row }">
                <el-image
                  v-for="item in row.photos"
                  style="width: 20px; height: 20px; margin-left: 3px"
                  :key="item"
                  :src="formatImgUrl(item, 0, 0)"
                  :preview-src-list="formatImgUrllist(row.photos)"
                >
                </el-image>
              </template>
            </el-table-column>
            <el-table-column prop="Time" label="捡拾日期" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.Time).format("YYYY-MM-DD") }}
              </template>
            </el-table-column>
            <el-table-column prop="UserName" label="提交人"> </el-table-column>
            <el-table-column prop="Mobile" label="联系人电话" width="180"> </el-table-column>
            <el-table-column prop="Registrant" label="登记人" width="150"> </el-table-column>
            <el-table-column prop="RegistrationStatus" label="登记状态" width="150">
              <template slot-scope="{ row }">
                {{ registrationStatus[row.RegistrationStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="登记时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="RecruitmentStatus" label="招领状态">
              <template slot-scope="{ row }">
                {{ recruitmentStatus[row.RecruitmentStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="OrderStatus" label="订单状态">
              <template slot-scope="{ row }">
                {{ orderStatus[row.OrderStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="最后操作时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="showDetail(row.ID)">查看详情</el-button>
                <el-button type="text" size="small" @click="showLogs(row.ID)">操作记录</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.ID)">变更 </el-button>
                <el-button type="text" size="small" @click="editRecord(row.ID)">编辑 </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="mateRecord(row.ID)"
                  v-if="row.OrderStatus == 1 && row.RecruitmentStatus == 1"
                  >匹配</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="项目类型：" class="wd-700"> 客服台招领登记 </el-form-item>
        <el-form-item
          label="物品名称："
          prop="CategoryId"
          class="wd-700"
          :rules="[{ required: true, message: '请选择物品名称', trigger: 'change' }]"
        >
          <el-select
            v-model="dialogFormData.CategoryId"
            placeholder="请选择物品名称"
            @change="categoryChange"
          >
            <el-option
              v-for="item in categories"
              :key="item.ID"
              :label="item.Name"
              :value="item.ID"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <div v-for="(item, index) in dialogFormData.Parameters" :key="index">
          <el-form-item
            :label="`${item.FieldDesc}：`"
            class="wd-700"
            :prop="'Parameters[' + index + '].FieldValue'"
            :rules="[{ required: true, message: `${item.PlaceHolder}`, trigger: 'blur' }]"
          >
            <el-input v-model="item.FieldValue" v-if="item.FieldType == 2" :placeholder="item.PlaceHolder"></el-input>
            <el-select v-model="item.FieldValue" v-if="item.FieldType == 3" :placeholder="item.PlaceHolder">
              <el-option
                v-for="(option, OptionIndex) in item.FieldOptions"
                :value="option"
                :label="option"
                :key="OptionIndex"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item
            v-if="item.FieldType == 3 && item.FieldValue == '其他'"
            :label="`${item.FieldDesc}备注：`"
            class="wd-700"
            :prop="'Parameters[' + index + '].Remarks'"
          >
            <el-input v-model="item.Remarks"></el-input>
          </el-form-item>
        </div>
        <!-- <el-form-item
          label="物品名称："
          prop="Name"
          class="wd-700"
          :rules="[{ required: true, message: '请填写物品名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Name"></el-input>
        </el-form-item> -->
        <el-form-item
          label="拾物地点："
          prop="Address"
          class="wd-700"
          :rules="[{ required: true, message: '请填写拾物地点', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Address"></el-input>
        </el-form-item>
        <el-form-item
          label="拾捡日期："
          prop="Time"
          class="wd-700"
          :rules="[{ required: true, message: '请填写拾捡日期', trigger: 'change' }]"
        >
          <el-date-picker
            v-model="dialogFormData.Time"
            type="date"
            placeholder="选择日期"
            value-format="yyyy-MM-dd"
          >
          </el-date-picker>
        </el-form-item>
        <el-form-item
          label="物品描述："
          prop="Desc"
          class="wd-700"
          :rules="[{ required: true, message: '请填写物品描述', trigger: 'change' }]"
        >
          <el-input v-model="dialogFormData.Desc" type="textarea" :rows="4"></el-input>
        </el-form-item>
        <el-form-item label="图片：" prop="Desc" class="wd-700">
          <custom-upload
            :batch="true"
            mode="viewlist"
            :bathCount="3"
            :Iconfontsize="20"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            :accpectStr="'.PNG,.JPG,.JPEG'"
            :check="false"
            fKey="photos"
            v-model="dialogFormData"
          >
          </custom-upload>
        </el-form-item>
        <el-form-item label="联系人姓名：" prop="UserName" class="wd-700">
          <el-input v-model="dialogFormData.UserName"></el-input>
        </el-form-item>
        <el-form-item label="联系人手机号：" prop="Mobile" class="wd-700">
          <el-input
            v-model="dialogFormData.Mobile"
            class="wd-400"
            @change="mobileChange"
          ></el-input>
          <el-button size="small" style="margin-left: 20px" type="primary" plain @click="getMember"
            >查询会员</el-button
          >
          <div v-if="isCheckMember">
            <el-link
              type="danger"
              style="display: block; margin-top: 10px"
              v-if="checkFailMessage"
              :underline="false"
            >
              {{ checkFailMessage }}</el-link
            >
            <div v-else-if="checkMember">
              <el-link style="display: block; margin-top: 10px" :underline="false"
                >用户ID：{{ checkMember.UserID }}
              </el-link>
              <el-link style="display: block" :underline="false"
                >会员卡号：{{ checkMember.CardNo }}</el-link
              >
            </div>
          </div>
        </el-form-item>
        <el-form-item
          prop="UserId"
          :rules="[{ validator: validateUserID, message: '请查询会员', trigger: 'change' }]"
        >
        </el-form-item>
        <div v-if="dialogFormData.isEdit">
          <el-form-item
            label="领取人姓名："
            prop="Recipient"
            class="wd-700"
            :rules="[
              { validator: validateRecipient, message: '请填写领取人姓名', trigger: 'change' }
            ]"
          >
            <el-input v-model="dialogFormData.Recipient"></el-input>
          </el-form-item>
          <el-form-item
            label="领取人手机号："
            prop="RecipientMobile"
            class="wd-700"
            :rules="[
              { validator: validateRecipient, message: '请填写领取人手机号', trigger: 'change' }
            ]"
          >
            <el-input
              v-model="dialogFormData.RecipientMobile"
              class="wd-400"
              @change="recipientMobileChange"
            >
            </el-input>
            <el-button
              size="small"
              style="margin-left: 20px"
              type="primary"
              plain
              @click="getRecipientMember"
              >查询会员
            </el-button>
            <div v-if="isRecipientMember">
              <el-link
                type="danger"
                style="display: block; margin-top: 10px"
                v-if="checkRecipientFailMessage"
                :underline="false"
                >{{ checkRecipientFailMessage }}</el-link
              >
              <div v-else-if="checkRecipientMember">
                <el-link style="display: block; margin-top: 10px" :underline="false"
                  >用户ID：{{ checkRecipientMember.UserID }}</el-link
                >
                <el-link style="display: block" :underline="false"
                  >会员卡号：{{ checkRecipientMember.CardNo }}</el-link
                >
              </div>
            </div>
          </el-form-item>
          <el-form-item
            prop="RecipientId"
            :rules="[{ validator: validateRecipientId, message: '请查询会员', trigger: 'change' }]"
          >
          </el-form-item>
          <el-form-item
            label="状态："
            prop="RecruitmentStatus"
            class="wd-700"
            :rules="[{ required: true, message: '请选择状态', trigger: 'change' }]"
          >
            <el-select v-model="dialogFormData.RecruitmentStatus" placeholder="状态">
              <el-option
                v-for="item in recruitmentStatusEnum"
                :key="item.key"
                :label="item.value"
                :value="item.key"
              >
              </el-option>
            </el-select>
          </el-form-item>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveRecord" :loading="saveRecord_loading" :disabled="saveRecord_loading">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="登记详情"
      :visible.sync="isShowDetailDialog"
      width="60%"
      v-if="isShowDetailDialog"
    >
      <el-form :model="dialogFormData" label-width="180px">
        <el-form-item label="项目类型：" class="wd-700"> 客服台招领登记 </el-form-item>
        <el-form-item label="物品名称：" prop="CategoryId" class="wd-700">
          {{ dialogFormData.CategoryName }}
        </el-form-item>
        <el-form-item
          v-for="(item, index) in dialogFormData.Parameters"
          :key="index"
          :label="`${item.FieldDesc}：`"
          class="wd-700"
          :prop="'Parameters[' + index + '].FieldValue'"
        >
        {{ item.FieldValue}}{{ item.FieldValue == "其他" ? (item.Remarks? "："+item.Remarks : ""):"" }}
        </el-form-item>
        <el-form-item label="拾物地点：" prop="Address" class="wd-700">
          {{ dialogFormData.Address }}
        </el-form-item>
        <el-form-item label="拾捡日期：" prop="Time" class="wd-700">
          {{ dialogFormData.Time }}
        </el-form-item>
        <el-form-item label="物品描述：" prop="Desc" class="wd-700">
          {{ dialogFormData.Desc }} </el-form-item
        ><el-form-item label="图片：" prop="Desc" class="wd-700">
          <custom-upload
            :batch="true"
            mode="viewlist"
            :bathCount="3"
            :Iconfontsize="20"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            :accpectStr="'.PNG,.JPG,.JPEG'"
            :check="false"
            fKey="photos"
            v-model="dialogFormData"
          >
          </custom-upload>
        </el-form-item>
        <el-form-item label="联系人姓名：" prop="UserName" class="wd-700">
          {{ dialogFormData.UserName }}
        </el-form-item>
        <el-form-item label="联系人手机号：" prop="Mobile" class="wd-700">
          {{ dialogFormData.Mobile }}
        </el-form-item>
        <div v-if="dialogFormData.RecruitmentStatus == 2">
          <el-form-item label="领取人姓名：" prop="Recipient" class="wd-700">
            {{ dialogFormData.Recipient }}
          </el-form-item>
          <el-form-item label="领取人手机号：" prop="RecipientMobile" class="wd-700">
            {{ dialogFormData.RecipientMobile }}
          </el-form-item>
        </div>
        <el-form-item label="状态：" prop="RecruitmentStatus" class="wd-700">
          {{ recruitmentStatus[dialogFormData.RecruitmentStatus] }}
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDetailDialog = false">关闭</el-button>
      </div>
    </el-dialog>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowUpdateStatusDialog"
      width="60%"
      v-if="isShowUpdateStatusDialog"
    >
      <el-form :model="updateStatusFormData" label-width="180px" ref="updateStatusFormData">
        <el-form-item
          label="招领状态更新成："
          prop="RecruitmentStatus"
          class="wd-700"
          :rules="[{ required: true, message: '请选择状态', trigger: 'change' }]"
        >
          <el-select v-model="updateStatusFormData.RecruitmentStatus" placeholder="状态">
            <el-option
              v-for="item in recruitmentStatusEnum"
              :key="item.key"
              :label="item.value"
              :value="item.key"
            >
            </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowUpdateStatusDialog = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateStatus">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="选择导出字段"
      :visible.sync="isShowSelectFieldDialog"
      width="30%"
      v-if="isShowSelectFieldDialog && checkPermission('HJServiceLostArticleExport')"
    >
      <el-form :model="searchData" label-width="0px">
        <el-form-item>
          <el-checkbox-group v-model="searchData.ExportField">
            <el-checkbox :label="item.key" v-for="item in ExportFieldList" :key="item.key">{{
              item.value
            }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="doExportRecord" v-if="checkPermission('HJServiceLostArticleExport')"
          >确定</el-button
        >
      </div>
    </el-dialog>
    <el-dialog
      title="匹配数据"
      :visible.sync="IsShowMateRecords"
      width="90%"
      v-if="IsShowMateRecords"
    >
      <el-table :data="mateRecords">
        <el-table-column label="详细信息">
          <template slot-scope="scope">
            <span>{{ scope.row.FiledName }}</span>
          </template>
        </el-table-column>
        <el-table-column :label="mateItem.ProjectType" v-for="mateItem in mateOrderNo" :key="mateItem.ProjectType" align="center">
          <el-table-column :label="orderItem" v-for="orderItem in mateItem.OrderNos" :key="orderItem">
            <template slot-scope="scope">
              <div v-if="scope.row.FiledName == '物品图片'">
                <el-image
                  v-for="item in scope.row[orderItem]"
                  style="width: 20px; height: 20px; margin-left: 3px"
                  :key="item"
                  :src="formatImgUrl(item, 0, 0)"
                  :preview-src-list="formatImgUrllist(scope.row[orderItem])"
                >
                </el-image>
              </div>
              <span v-else>{{ scope.row[orderItem] }}</span>
            </template>
          </el-table-column>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import customUpload from "@/components/customUploadV2/batchUpload";
import { formatImgUrl } from "@/utils";
import Pagination from "@/components/Pagination";
import {
  getLostArticleRegistrationRecordPageList,
  lostAndFoundRegistration,
  checkMember,
  getLostArticleRegistrationRecord,
  getServiceRegisterConfig,
  getLostArticleRegistrationRecordLogs,
  updateLostArticleRegistrationStatus,
  exportLostArticleRegistrationRecord,
  exportGetExportFieldList,
  getLostArticleRegistrationRecordByParameterCode
} from "@/api/hj-api";
import { mapGetters } from "vuex";
import moment from "moment";
export default {
  watch: {},
  components: {
    Pagination,
    customUpload
  },
  data() {
    return {
      searchData: {
        ProjectType: 1,
        RecruitmentStatus: null,
        CategoryId: "",
        UserName: "",
        Mobile: "",
        pageIndex: 1,
        pageSize: 10,
        datetime: [moment().subtract(6, 'months').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')],
        Time: "",
        OrderStatus: 1,
        ExportField: []
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      dialogFormData: {
        Parameters: [],
        photos: []
      },
      logsData: [],
      tableData: [],
      dialoglogVisible: false,
      isShowEditDialog: false,
      registrationStatus: {
        0: "",
        1: "已登记"
      },
      recruitmentStatus: {
        "-2": "已销毁",
        "-1": "已移交",
        0: "",
        1: "未领取",
        2: "已领取"
      },
      orderStatus: {
        "-2": "管理员取消",
        "-1": "已取消",
        0: "",
        1: "正常",
        2: "已关闭"
      },
      recruitmentStatusEnum: [
        {
          key: -2,
          value: "已销毁"
        },
        {
          key: -1,
          value: "已移交"
        },
        {
          key: 1,
          value: "未领取"
        },
        {
          key: 2,
          value: "已领取"
        }
      ],
      orderStatusEnum: [
        // { key: -2, value: "管理员取消" },
        // { key: -1, value: "已取消" },
        { key: 1, value: "正常" },
        { key: 2, value: "已关闭" }
      ],
      categories: [],
      dialogTitle: "",
      isCheckMember: false,
      checkFailMessage: "",
      checkMember: null,
      isRecipientMember: false,
      checkRecipientFailMessage: "",
      checkRecipientMember: null,
      isShowDetailDialog: false,
      updateStatusFormData: null,
      isShowUpdateStatusDialog: false,
      isShowBatchOperation: false, //是否打开批量操作
      selectTable: [], //选择的表格数据
      isShowSelectFieldDialog: false,
      ExportFieldList: [
        { key: "orderNo", value: "订单编号" },
        { key: "projectTypeStr", value: "项目类型" },
        { key: "categoryName", value: "物品名称" },
        { key: "desc", value: "物品描述" },
        { key: "timeStr", value: "捡拾日期" },
        { key: "userName", value: "提交人" },
        { key: "mobile", value: "联系人电话" },
        { key: "registrant", value: "登记人" },
        { key: "registrationStatusStr", value: "登记状态" },
        { key: "createTimeStr", value: "登记时间" },
        { key: "recruitmentStatusStr", value: "招领状态" },
        { key: "orderStatusStr", value: "订单状态" },
        { key: "updateTimeStr", value: "最后操作时间" }
      ],
      mateRecords: [],
      mateOrderNo: [],
      IsShowMateRecords: false,
      saveRecord_loading:false,
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.dateChangeHandle(this.searchData.datetime)
    this.getList();
    this.getConfig();
    exportGetExportFieldList({ ServiceType: 10 }).then(res => {
      if (res.d && res.d.data) {
        this.searchData.ExportField = res.d.data;
      }
    });
  },
  methods: {
    mateRecord(id,notShowError) {
      getLostArticleRegistrationRecordByParameterCode({ Id: id, ProjectType: 2 }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            var data = res.d.data;
            // this.mateOrderNo=data.map(item=>item.OrderNo)
            this.mateOrderNo = [
              {
                ProjectType: "客服台失物招领",
                OrderNos: data.filter(item => item.ProjectType == 1).map(item => item.OrderNo)
              },
              {
                ProjectType: "失物登记",
                OrderNos: data.filter(item => item.ProjectType == 2).map(item => item.OrderNo)
              }
            ];
            var mateRecords = [];
            var record = data[0];
            var filedName = ["项目类型", "订单编号", "物品名称"];
            if (record.Parameters) {
              record.Parameters.forEach(item => {
                filedName.push(item.FieldDesc);
                if (item.FieldType == 3) {
                  if (item.FieldValue == "其他") {
                    filedName.push("item.FieldDesc-" + item.FieldDesc + "备注");
                  }
                }
              });
            }
            filedName.push("拾物遗失地址");
            filedName.push("拾物遗失日期");
            filedName.push("物品描述");
            filedName.push("物品图片");
            filedName.push("联系人姓名");
            filedName.push("联系人手机号");
            this.mateFiledName = filedName;
            filedName.forEach(filedItem => {
              var mateRecord = {};
              mateRecord[`FiledName`] = filedItem;
              if (filedItem.indexOf("item.FieldDesc-") > -1) {
                mateRecord[`FiledName`] = filedItem.replace("item.FieldDesc-", "");
              }
              data.forEach(dataItem => {
                if (mateRecord.FiledName == "项目类型") {
                  mateRecord[dataItem.OrderNo] =
                    dataItem.ProjectType == 1 ? "客服台失物招领" : "失物登记";
                } else if (mateRecord.FiledName == "订单编号") {
                  mateRecord[dataItem.OrderNo] = dataItem.OrderNo;
                } else if (mateRecord.FiledName == "物品名称") {
                  mateRecord[dataItem.OrderNo] = dataItem.CategoryName;
                } else if (mateRecord.FiledName == "拾物遗失地址") {
                  mateRecord[dataItem.OrderNo] = dataItem.Address;
                } else if (mateRecord.FiledName == "拾物遗失日期") {
                  mateRecord[dataItem.OrderNo] = dataItem.Time;
                } else if (mateRecord.FiledName == "物品描述") {
                  mateRecord[dataItem.OrderNo] = dataItem.Desc;
                } else if (mateRecord.FiledName == "物品图片") {
                  mateRecord[dataItem.OrderNo] = dataItem.photos;
                } else if (mateRecord.FiledName == "联系人姓名") {
                  mateRecord[dataItem.OrderNo] = dataItem.UserName;
                } else if (mateRecord.FiledName == "联系人手机号") {
                  mateRecord[dataItem.OrderNo] = dataItem.Mobile;
                } else if (filedItem.indexOf("item.FieldDesc-") > -1) {
                  if (dataItem.Parameters) {
                    var parameter = dataItem.Parameters.find(
                      x => x.FieldDesc + "备注" == mateRecord.FiledName
                    );
                    if (parameter != null) {
                      mateRecord[dataItem.OrderNo] = parameter.Remarks;
                    }
                  }
                } else {
                  if (dataItem.Parameters) {
                    var parameter = dataItem.Parameters.find(
                      x => x.FieldDesc == mateRecord.FiledName
                    );
                    if (parameter != null) {
                      mateRecord[dataItem.OrderNo] = parameter.FieldValue;
                    }
                  }
                }
              });
              mateRecords.push(mateRecord);
            });
            this.mateRecords = mateRecords;
            console.log(this.mateRecords, "       this.mateRecords");
            if ((!this.mateRecords || this.mateRecords.length <= 0)&&!notShowError) {
              this.$message.error("未匹配到数据");
            }
            this.IsShowMateRecords = true;
          } else if(!notShowError){
            this.$message.error(res.d.msg || "未匹配到数据");
          }
        } else if(!notShowError) {
          this.$message.error(res.m);
        }
      });
    },
    categoryChange(e) {
      var category = this.categories.find(x => x.ID == e);
      if (category != null && category.Parameters) {
        this.dialogFormData.Parameters = category.Parameters.map(item => {
          return { ...item, FieldValue: "", Remarks: "" };
        });
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    formatEllipsis(str = "", limitLen = 24) {
      let len = 0,
        reg = /[\x00-\xff]/, //半角字符的正则匹配
        strs = str.split(""),
        inx = strs.findIndex(s => {
          len += reg.test(s) ? 1 : 2;
          if (len > limitLen) return true;
        });
      return inx === -1 ? str : str.substr(0, inx) + "...";
    },
    formatImgUrllist(list) {
      let temp = [];
      for (let item of list) {
        temp.push(formatImgUrl(item));
      }
      return temp;
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.TimeStart = val[0];
        this.searchData.TimeEnd = val[1];
      } else {
        this.searchData.TimeStart = "";
        this.searchData.TimeEnd = "";
      }
    },
    batchUpdateStatus() {
      if (this.selectTable == null || this.selectTable.length == 0) {
        this.$message.error("请选择需要变更的招领订单");
        return;
      }
      this.updateStatusFormData = _.cloneDeep({
        Ids: this.selectTable.map(item => item.ID),
        MallID: this.mallId,
        RecruitmentStatus: ""
      });
      this.isShowUpdateStatusDialog = true;
    },
    selectAble(item) {
      if (item.RecruitmentStatus == 1 || item.RecruitmentStatus == -1) {
        return true;
      } else {
        return false;
      }
    },
    selectionChange(value) {
      this.selectTable = _.cloneDeep(value);
    },
    //打开批量操作
    showBatchOperation() {
      this.isShowBatchOperation = true;
    },
    closeBatchOperation() {
      this.isShowBatchOperation = false;
    },
    validateUserID(rule, value, callback) {
      if (!this.isCheckMember && this.dialogFormData.Mobile) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateRecipientId(rule, value, callback) {
      if (this.dialogFormData.RecruitmentStatus == 2 && !this.isRecipientMember) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateRecipient(rule, value, callback) {
      if (this.dialogFormData.RecruitmentStatus == 2 && !value) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    updateStatus(id) {
      getLostArticleRegistrationRecord({ id: id, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            this.updateStatusFormData = _.cloneDeep({
              ID: data.ID,
              MallID: data.MallID,
              RecruitmentStatus: data.RecruitmentStatus
            });
            this.isShowUpdateStatusDialog = true;
            //this.getMember();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    doUpdateStatus() {
      this.$refs.updateStatusFormData.validate(valid => {
        if (valid) {
          updateLostArticleRegistrationStatus(this.updateStatusFormData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.isShowUpdateStatusDialog = false;
                this.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    recipientMobileChange() {
      this.isRecipientMember = false;
      this.checkRecipientFailMessage = "";
      this.checkRecipientMember = null;
      this.dialogFormData.RecipientId = "";
    },
    mobileChange() {
      this.isCheckMember = false;
      this.checkFailMessage = "";
      this.checkMember = null;
      this.dialogFormData.UserId = "";
    },
    showDetail(id) {
      getLostArticleRegistrationRecord({ id: id, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            data.isEdit = true;
            this.dialogFormData = _.cloneDeep(data);
            this.dialogTitle = "编辑登记";
            this.isShowDetailDialog = true;
            //this.getMember();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    showLogs(id) {
      getLostArticleRegistrationRecordLogs({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    editRecord(id) {
      this.mobileChange();
      this.recipientMobileChange();
      getLostArticleRegistrationRecord({ id: id, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            data.isEdit = true;
            this.dialogFormData = _.cloneDeep(data);
            this.dialogTitle = "编辑登记";
            this.isShowEditDialog = true;
            this.saveRecord_loading=false;
            if (this.dialogFormData.UserId) {
              this.getMember();
            }
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    addRecord() {
      this.mobileChange();
      this.recipientMobileChange();
      this.dialogFormData = _.cloneDeep({
        ID: 0,
        CategoryId: "",
        Name: "",
        Address: "",
        Time: "",
        Desc: "",
        Mobile: "",
        UserId: "",
        UserName: "",
        isEdit: false,
        photos: [],
        Parameters: []
      });
      this.dialogTitle = "登记详情";
      this.saveRecord_loading=false;
      this.isShowEditDialog = true;
    },
    saveRecord() {
      this.saveRecord_loading=true
      this.$refs.dialogFormData.validate(valid => {
        if (valid) {
          lostAndFoundRegistration(this.dialogFormData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                if(this.dialogFormData.ID==0||this.dialogFormData.RecruitmentStatus==1){
                  this.mateRecord(res.d.data,true)
                }
                this.isShowEditDialog = false;
                this.getList();
              } else {
                this.saveRecord_loading=false
                this.$message.error(res.d.msg);
              }
            } else {
              this.saveRecord_loading=false
              this.$message.error(res.m);
            }
          });
        }else{
          this.saveRecord_loading=false
        }
      }).catch(res=>{
        this.saveRecord_loading=false
      });
    },
    getRecipientMember() {
      this.isRecipientMember = false;
      this.checkRecipientFailMessage = "";
      this.checkRecipientMember = null;
      if (this.dialogFormData.RecipientMobile) {
        checkMember({ MallID: this.mallId, Mobile: this.dialogFormData.RecipientMobile }).then(
          res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                if (res.d.data) {
                  this.isRecipientMember = true;
                  this.checkRecipientMember = _.cloneDeep(res.d.data);
                  this.dialogFormData.RecipientId = res.d.data.UserID;
                } else {
                  this.isRecipientMember = true;
                  this.checkRecipientFailMessage = "系统异常";
                }
              } else {
                this.isRecipientMember = true;
                this.checkRecipientFailMessage = res.d.msg;
              }
            } else {
              this.isRecipientMember = true;
              this.checkRecipientFailMessage = res.m;
            }
          }
        );
      } else {
        this.isRecipientMember = true;
        this.checkRecipientFailMessage = "请填写领取人手机号";
      }
    },
    getMember() {
      this.isCheckMember = false;
      this.checkFailMessage = "";
      this.checkMember = null;
      if (this.dialogFormData.Mobile) {
        checkMember({ MallID: this.mallId, Mobile: this.dialogFormData.Mobile }).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              if (res.d.data) {
                this.isCheckMember = true;
                this.checkMember = _.cloneDeep(res.d.data);
                console.log(this.dialogFormData);
                this.dialogFormData.UserId = res.d.data.UserID;
                console.log(this.dialogFormData);
              } else {
                this.isCheckMember = true;
                this.checkFailMessage = "系统异常";
              }
            } else {
              this.isCheckMember = true;
              this.checkFailMessage = res.d.msg;
            }
          } else {
            this.isCheckMember = true;
            this.checkFailMessage = res.m;
          }
        });
      } else {
        this.isCheckMember = true;
        this.checkFailMessage = "请填写联系人手机号";
      }
    },
    getConfig() {
      this.loading = true;
      getServiceRegisterConfig({ Type: 4, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.categories = _.cloneDeep(res.d.data.Categories);
            }
            this.loading = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      this.selectTable = [];
      getLostArticleRegistrationRecordPageList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      // this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    exportRecord() {
      this.isShowSelectFieldDialog = true;
    },
    doExportRecord() {
      let data = { ...this.searchData };
      data.mallId = this.mallId;
      if (data.ExportField) {
        const filteredList = data.ExportField.filter(
          item => this.ExportFieldList.findIndex(listItem => listItem.key === item) > -1
        );
        filteredList.sort((a, b) => {
          // 获得a和b在list2中的索引位置，按位置排序
          const aIndex = this.ExportFieldList.findIndex(item => item.key === a);
          const bIndex = this.ExportFieldList.findIndex(item => item.key === b);
          return aIndex - bIndex;
        });
        data.ExportField = filteredList;
      }
      exportLostArticleRegistrationRecord(data).then(response => {
        if (response.m == 1) {
          if (response.d.bizCode == 1) {
            this.$confirm("导出成功是否到下载中心下载?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}&groupID=6`;
                this.isShowSelectFieldDialog = false;
                window.open(gourl);
              })
              .catch(() => {});
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
      // let dataList = Object.entries(data);
      // let _resResult = dataList.map(item => {
      //   if (item[1]) {
      //     return item[0] + "=" + item[1];
      //   } else {
      //     return "";
      //   }
      // });
      // _resResult = _resResult.filter(item => item);
      // let parm = _resResult.join("&");
      // window.open(
      //   `${process.env.VUE_APP_LOCAL}api/customv3/HJ/Export/LostArticleRegistrationRecord?${parm}`
      // );
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}

.max {
  width: 100%;
}

.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}

.upload-demo {
  display: inline-block;
  margin-left: 10px;
}

table thead th div{
  text-align: center;
} 
</style>
