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
                <el-form-item label="遗失日期" prop="Time">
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
                <el-form-item label="失物状态">
                  <el-select
                    v-model="searchData.LostArticleStatus"
                    placeholder="失物状态"
                    clearable
                  >
                    <el-option
                      v-for="item in lostArticleStatusEnum"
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
                <el-form-item label="登记时间">
                  <el-date-picker
                    v-model="searchData.datetime"
                    type="datetimerange"
                    range-separator="至"
                    style="width: 100%"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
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
          <el-button
            size="small"
            type="primary"
            plain
            @click="batchUpdateStatus"
            v-if="isShowBatchOperation"
            >取消订单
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
                {{ row.ProjectType == 2 ? "失物登记" : "" }}
              </template>
            </el-table-column>
            <el-table-column prop="CategoryName" label="物品名称" width="120"> </el-table-column>
            <el-table-column prop="Time" label="遗失日期" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.Time).format("YYYY-MM-DD") }}
              </template>
            </el-table-column>
            <el-table-column prop="Desc" label="物品描述" width="200">
              <template slot-scope="{ row }">
                <el-tooltip class="item" effect="dark" :content="row.Desc" placement="top">
                  <span style="display: block; width: 100%; overflow: hidden; text-overflow: ellipsis; white-space: nowrap">{{ row.Desc }}</span>
                </el-tooltip>
              </template>
            </el-table-column>
            <el-table-column prop="photos" label="图片">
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
            <el-table-column prop="CreateTime" label="登记时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="UserName" label="联系人姓名" width="180"> </el-table-column>
            <el-table-column prop="Mobile" label="联系人电话" width="180"> </el-table-column>
            <el-table-column prop="LostArticleStatus" label="失物状态">
              <template slot-scope="{ row }">
                {{ lostArticleStatus[row.LostArticleStatus] }}
              </template>
            </el-table-column>
            <el-table-column prop="OrderStatus" label="订单状态" width="120">
              <template slot-scope="{ row }">
                {{ orderStatus[row.OrderStatus] }}
              </template>
            </el-table-column>

            <el-table-column prop="UpdateTime" label="最后操作时间" width="180">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="Registrant" label="登记人" width="150"> </el-table-column>

            <el-table-column prop="RegistrationStatus" label="登记状态" width="150">
              <template slot-scope="{ row }">
                {{ registrationStatus[row.RegistrationStatus] }}
              </template>
            </el-table-column>

            <el-table-column label="操作" width="220" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="showDetail(row.ID)">查看详情</el-button>
                <el-button type="text" size="small" @click="showLogs(row.ID)">操作记录</el-button>
                <el-button type="text" size="small" @click="updateStatus(row.ID)">变更 </el-button>
                <el-button type="text" size="small" @click="mateRecord(row.ID)" v-if="row.OrderStatus==1&&row.LostArticleStatus==-1">匹配</el-button>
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
      title="登记详情"
      :visible.sync="isShowDetailDialog"
      width="60%"
      v-if="isShowDetailDialog"
    >
      <el-form :model="dialogFormData" label-width="180px">
        <el-form-item label="订单号：" class="wd-700"> {{ dialogFormData.OrderNo }} </el-form-item>
        <el-form-item label="下单时间：" class="wd-700">
          {{ $moment(dialogFormData.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
        </el-form-item>
        <el-form-item label="项目类型：" class="wd-700"> 失物登记 </el-form-item>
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
        <el-form-item label="遗失地址：" prop="Address" class="wd-700">
          {{ dialogFormData.Address }}
        </el-form-item>
        <el-form-item label="遗失日期：" prop="Time" class="wd-700">
          {{ dialogFormData.Time }}
        </el-form-item>
        <el-form-item label="物品描述：" prop="Desc" class="wd-700">
          {{ dialogFormData.Desc }}
        </el-form-item>
        <el-form-item label="物品图片：" prop="photos" class="wd-700">
          <el-image
            v-for="(item, index) in dialogFormData.photos"
            :key="index"
            style="height: 100px; margin-right: 10px"
            :src="item"
            :preview-src-list="dialogFormData.photos"
            :initial-index="index"
            fit="contain"
            :append-to-body="true"
          />
        </el-form-item>
        <el-form-item label="联系人姓名：" prop="UserName" class="wd-700">
          {{ dialogFormData.UserName }}
        </el-form-item>
        <el-form-item label="联系人手机号：" prop="Mobile" class="wd-700">
          {{ dialogFormData.Mobile }}
        </el-form-item>
        <el-form-item label="下单状态：" prop="OrderStatus" class="wd-700">
          {{ orderStatus[dialogFormData.OrderStatus] }}
        </el-form-item>
        <el-form-item label="失物状态：" prop="LostArticleStatus" class="wd-700">
          {{ lostArticleStatus[dialogFormData.LostArticleStatus] }}
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDetailDialog = false">关闭</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="变更状态"
      :visible.sync="isShowUpdateStatusDialog"
      width="30%"
      v-if="isShowUpdateStatusDialog"
    >
      <span>失物状态更新成：</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="doUpdateStatus(-1)">未找到</el-button>
        <el-button type="primary" @click="doUpdateStatus(1)">已找到</el-button>
      </span>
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
            <el-checkbox
              :label="item.key"
              v-for="item in ExportFieldList"
              :key="item.key"
              >{{ item.value }}</el-checkbox
            >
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
import Pagination from "@/components/Pagination";
import { formatImgUrl, uploadSuccess } from "@/utils";
import {
  getLostArticleRegistrationRecordPageList,
  lostAndFoundRegistration,
  checkMember,
  getLostArticleRegistrationRecord,
  getServiceRegisterConfig,
  getLostArticleRegistrationRecordLogs,
  updateLostArticleStatus,
  batchCancelLostArticle,
  exportLostArticleRegistrationRecord,
  exportGetExportFieldList,
  getLostArticleRegistrationRecordByParameterCode
} from "@/api/hj-api";
import { mapGetters } from "vuex";
import moment from "moment";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        ProjectType: 2,
        RecruitmentStatus: "",
        CategoryId: "",
        UserName: "",
        Mobile: "",
        pageIndex: 1,
        pageSize: 10,
        Time: "",
        datetime: [moment().subtract(6, 'months').format('YYYY-MM-DD 00:00:00'),moment().add(1, 'day').format('YYYY-MM-DD 00:00:00')],
        LostArticleStatus: -1,
        ExportField: []
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      dialogFormData: {},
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
      lostArticleStatus: {
        "-1": "未找到",
        0: "",
        1: "已找到"
      },
      lostArticleStatusEnum: [
        {
          key: -1,
          value: "未找到"
        },
        {
          key: 1,
          value: "已找到"
        }
      ],
      orderStatusEnum: [
        { key: -2, value: "管理员取消" },
        { key: -1, value: "已取消" },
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
        { key: "timeStr", value: "遗失日期" },
        { key: "userName", value: "联系人姓名" },
        { key: "mobile", value: "联系人电话" },
        { key: "registrant", value: "登记人" },
        { key: "registrationStatusStr", value: "登记状态" },
        { key: "createTimeStr", value: "登记时间" },
        { key: "lostArticleStatusStr", value: "失物状态" },
        { key: "orderStatusStr", value: "订单状态" },
        { key: "updateTimeStr", value: "最后操作时间" }
      ],
      mateRecords: [],
      mateOrderNo: [],
      IsShowMateRecords: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.dateChangeHandle(this.searchData.datetime)
    this.getList();
    this.getConfig();
    exportGetExportFieldList({ ServiceType: 4 }).then(res => {
      if (res.d && res.d.data) {
        this.searchData.ExportField = res.d.data;
      }
    });
  },
  methods: {
    mateRecord(id) {
      getLostArticleRegistrationRecordByParameterCode({ Id: id, ProjectType: 1 }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            var data = res.d.data;
            // this.mateOrderNo=data.map(item=>item.OrderNo)
            this.mateOrderNo = [
             {
                ProjectType: "失物登记",
                OrderNos: data.filter(item => item.ProjectType == 2).map(item => item.OrderNo)
              },
              {
                ProjectType: "客服台失物招领",
                OrderNos: data.filter(item => item.ProjectType == 1).map(item => item.OrderNo)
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
            if (!this.mateRecords || this.mateRecords.length <= 0) {
              this.$message.error("未匹配到数据");
            }
            this.IsShowMateRecords = true;
          } else {
            this.$message.error(res.d.msg || "未匹配到数据");
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.CreateTimeStart = val[0];
        this.searchData.CreateTimeEnd = val[1];
      } else {
        this.searchData.CreateTimeStart = "";
        this.searchData.CreateTimeEnd = "";
      }
    },
    batchUpdateStatus() {
      if (this.selectTable == null || this.selectTable.length == 0) {
        this.$message.error("请选择需要变更的失物订单");
        return;
      }
      this.$confirm("此操作为批量修改选中的订单的状态为管理员取消?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          batchCancelLostArticle({
            Ids: this.selectTable.map(item => item.ID),
            MallID: this.mallId
          }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        })
        .catch(() => {});
    },
    selectAble(item) {
      if (item.LostArticleStatus == -1 && item.OrderStatus == 1) {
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
    updateStatus(id) {
      getLostArticleRegistrationRecord({ id: id, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            this.updateStatusFormData = _.cloneDeep({
              ID: data.ID,
              MallID: data.MallID,
              LostArticleStatus: data.LostArticleStatus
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
    doUpdateStatus(status) {
      this.updateStatusFormData.LostArticleStatus = status;
      updateLostArticleStatus(this.updateStatusFormData).then(res => {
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
            if (data.photos) {
              data.photos = data.photos.map(x => formatImgUrl(x));
            }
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
      getLostArticleRegistrationRecord({ id: id, MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            var data = res.d.data;
            data.isEdit = true;
            this.dialogFormData = _.cloneDeep(data);
            this.dialogTitle = "编辑登记";
            this.isShowEditDialog = true;
            this.getMember();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    saveRecord() {
      this.$refs.dialogFormData.validate(valid => {
        if (valid) {
          lostAndFoundRegistration(this.dialogFormData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.isShowEditDialog = false;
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
    getRecipientMember() {
      this.isRecipientMember = false;
      this.checkRecipientFailMessage = "";
      this.checkRecipientMember = null;
      if (this.dialogFormData.RecipientMobile) {
        checkMember({ MallID: this.mallId, Mobile: this.dialogFormData.Mobile }).then(res => {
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
        });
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
        const filteredList = data.ExportField.filter(item => this.ExportFieldList.findIndex(listItem => listItem.key === item)>-1)
        filteredList.sort((a, b) => {
          // 获得a和b在list2中的索引位置，按位置排序
          const aIndex = this.ExportFieldList.findIndex(item => item.key === a);
          const bIndex = this.ExportFieldList.findIndex(item => item.key === b);
          return aIndex - bIndex;
        });
        data.ExportField=filteredList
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
</style>
