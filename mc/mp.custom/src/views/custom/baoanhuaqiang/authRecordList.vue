<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <customTable ref="customTab" v-model="searchData" :SearchFun="getAuthRecordList" :hasSearchBtn="true"
          :PageSize="30">
          <template #SearchContent>
            <el-form ref="form" label-width="120px" size="large">
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item label="申请人姓名：">
                    <el-input v-model="searchData.UserName" placeholder="请输入申请人姓名" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="手机号：">
                    <el-input v-model="searchData.Mobile" placeholder="请输入手机号" clearable></el-input>
                  </el-form-item>
                </el-col>

                <el-col :span="8">
                  <el-form-item label="小区名称：">
                    <el-input v-model="searchData.CommunityName" placeholder="请输入小区名称" clearable></el-input>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="20">
                <el-col :span="8">
                  <el-form-item label="楼栋号：">
                    <el-input v-model="searchData.BuildingNo" placeholder="请输入楼栋号" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="房间号：">
                    <el-input v-model="searchData.RoomNo" placeholder="请输入房号" clearable></el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="审核状态：">
                    <el-select v-model="searchData.Status" placeholder="请选择审核状态" clearable style="width: 100%">
                      <el-option label="全部" value=""></el-option>
                      <el-option label="待审核" value="0"></el-option>
                      <el-option label="审核不通过" value="1"></el-option>
                      <el-option label="审核通过" value="2"></el-option>
                      <el-option label="已删除" value="3"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="申请时间：">
                    <el-date-picker v-model="searchData.CreateTimeRange" type="daterange" range-separator="至"
                      start-placeholder="开始日期" end-placeholder="结束日期" format="yyyy-MM-dd" value-format="yyyy-MM-dd"
                      :picker-options="datePickerOptions" style="width: 100%">
                    </el-date-picker>
                  </el-form-item>
                </el-col>
              </el-row>
            </el-form>
          </template>
          <template #ActionBtn>
            <el-button type="primary" icon="el-icon-download" @click="exportData">
              下载
            </el-button>
          </template>
          <template #TableContent>
            <el-table-column prop="UserName" label="申请人姓名" width="120"></el-table-column>
            <el-table-column prop="ownerPhone" label="手机号" width="120"></el-table-column>
            <el-table-column prop="IdCard" label="身份证号码" width="180"></el-table-column>
            <el-table-column prop="CommunityName" label="小区名称" width="150"></el-table-column>
            <el-table-column prop="BuildingNo" label="楼栋" width="80"></el-table-column>
            <el-table-column prop="FloorNo" label="楼层" width="80"></el-table-column>
            <el-table-column prop="RoomNo" label="房间号" width="100"></el-table-column>
            <el-table-column prop="CreateTime" label="申请时间" width="180"></el-table-column>
            <el-table-column prop="StatusName" label="审核状态" width="100">
              <template slot-scope="{ row }">
                <el-tag :type="getStatusType(row.Status)">{{ row.StatusName }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="AuditTime" label="审核时间" width="180"></el-table-column>
            <el-table-column label="操作" width="260" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="viewDetail(row)"> 详情 </el-button>
                <el-button type="primary" size="small" @click="openAuditDialog(row)" v-if="row.Status == 0">
                  审核
                </el-button>
                <el-button v-if="row.Status === 2" type="danger" size="small" @click="deleteRecord(row)">
                  删除
                </el-button>
              </template>
            </el-table-column>
          </template>

          <template #ButtonContent>
            <el-button type="primary" @click="exportData">导出数据</el-button>
          </template>
        </customTable>
      </div>

      <!-- 审核对话框 -->
      <el-dialog title="审核申请" :visible.sync="auditDialogVisible" width="40%">
        <el-form label-width="100px" :model="auditForm" ref="auditForm">
          <el-form-item label="审核结果：" prop="Status" :rules="[{ required: true, message: '请选择审核结果' }]">
            <el-select v-model="auditForm.Status" placeholder="请选择审核结果" style="width: 100%">
              <el-option label="通过" :value="1"></el-option>
              <el-option label="拒绝" :value="2"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="审核备注：" prop="AuditRemark"
            :rules="auditForm.Status == 2 ? [{ required: true, message: '拒绝原因不能为空' }] : []">
            <el-input v-model="auditForm.AuditRemark" type="textarea" :rows="4" :placeholder="auditForm.Status == 1
              ? '请输入通过原因（可选）'
              : auditForm.Status == 2
                ? '请输入拒绝原因'
                : '请先选择审核结果'
              ">
            </el-input>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button @click="auditDialogVisible = false">取消</el-button>
          <el-button type="primary" @click="submitAudit">确定</el-button>
        </div>
      </el-dialog>

      <!-- 图片查看对话框 -->
      <el-dialog title="房产证明图片" :visible.sync="imageDialogVisible" width="60%">
        <div class="image-container" v-if="currentImages.length > 0">
          <img v-for="(image, index) in currentImages" :key="index" :src="image" alt="房产证明" class="property-image"
            @click="previewImage(image)" />
        </div>
        <div v-else class="no-image">暂无图片</div>
      </el-dialog>

      <!-- 详情对话框 -->
      <el-dialog title="认证申请详情" :visible.sync="detailDialogVisible" width="50%">
        <el-descriptions :column="2" border v-if="currentRecord">
          <el-descriptions-item label="申请人姓名">{{ currentRecord.UserName }}</el-descriptions-item>
          <el-descriptions-item label="身份证号">{{ currentRecord.IdCard }}</el-descriptions-item>
          <el-descriptions-item label="小区名称">{{
            currentRecord.CommunityName
          }}</el-descriptions-item>
          <el-descriptions-item label="楼栋">{{ currentRecord.BuildingNo }}</el-descriptions-item>
          <el-descriptions-item label="楼层">{{ currentRecord.FloorNo }}</el-descriptions-item>
          <el-descriptions-item label="房间号">{{ currentRecord.RoomNo }}</el-descriptions-item>
          <el-descriptions-item label="申请时间">{{ currentRecord.CreateTime }}</el-descriptions-item>
          <el-descriptions-item label="审核状态">
            <el-tag :type="getStatusType(currentRecord.Status)">{{
              currentRecord.StatusName
            }}</el-tag>
          </el-descriptions-item>
          <el-descriptions-item label="审核时间" v-if="currentRecord.AuditTime">
            {{ currentRecord.AuditTime }}</el-descriptions-item>
          <el-descriptions-item label="删除人ID" v-if="currentRecord.removerId">{{ currentRecord.AuditTime
            }}</el-descriptions-item>
          {{ currentRecord }}
          <el-descriptions-item label="删除人" v-if="currentRecord.remover">{{ currentRecord.AuditTime
            }}</el-descriptions-item>
          <el-descriptions-item label="删除时间" v-if="currentRecord.removeTime">{{ currentRecord.removeTime
            }}</el-descriptions-item>
          <el-descriptions-item label="审核备注" v-if="currentRecord.AuditRemark" :span="2">{{
            currentRecord.AuditRemark
          }}</el-descriptions-item>
          <el-descriptions-item label="房产证明图片" v-if="currentRecord.PropertyImages" :span="2">
            <div class="image-container">
              <img v-for="(image, index) in parseImages(currentRecord.PropertyImages)" :key="index" :src="image"
                alt="房产证明" class="property-image-small" @click="previewImage(image)" />
            </div>
            <div v-if="!parseImages(currentRecord.PropertyImages).length" class="no-image-text">
              暂无图片
            </div>
          </el-descriptions-item>
        </el-descriptions>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import {
  queryOwnerVerifyRecord,
  approvalOwnerVerifyRecord,
  rejectOwnerVerifyRecord,
  exportOwnerVerifyRecord,
  delOwnerVerifyRecord
} from "@/api/baoanhuaqiang-api";
import { formatImgUrl } from "@/utils";

export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        Mobile: "",
        UserName: "",
        Status: "",
        CommunityName: "",
        BuildingNo: "",
        RoomNo: "",
        CreateTimeRange: this.getDefaultDateRange() // 默认选择最近一个月
      },
      auditDialogVisible: false,
      imageDialogVisible: false,
      detailDialogVisible: false,
      auditForm: {
        Id: 0,
        Status: "",
        AuditRemark: ""
      },
      currentImages: [],
      currentRecord: null,
      pickedDate: null // 用于日期选择器范围限制
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    tableConfig() {
      return {
        showSelection: true,
        showIndex: true,
        showPagination: true,
        pageSize: 20
      };
    },
    // 日期选择器配置，限制选择范围最多2个月
    datePickerOptions() {
      return {
        onPick: ({ maxDate, minDate }) => {
          this.pickedDate = minDate.getTime()
          if (maxDate) {
            this.pickedDate = null
          }
        },
        disabledDate: (time) => {
          if (this.pickedDate) {
            const one = 30 * 24 * 60 * 1000 // 一天的毫秒数
            const twoMonths = 60 * one // 约2个月的毫秒数
            const minTime = this.pickedDate - twoMonths
            const maxTime = this.pickedDate + twoMonths
            return time.getTime() < minTime || time.getTime() > maxTime
          }
          return false
        }
      }
    }
  },
  methods: {
    // 获取默认日期范围（最近一个月）
    getDefaultDateRange() {
      const end = new Date();
      const start = new Date();
      start.setMonth(start.getMonth() - 1); // 一个月前
      return [this.formatDate(start), this.formatDate(end)];
    },
    
    // 格式化日期为yyyy-MM-dd格式
    formatDate(date) {
      const year = date.getFullYear();
      const month = String(date.getMonth() + 1).padStart(2, '0');
      const day = String(date.getDate()).padStart(2, '0');
      return `${year}-${month}-${day}`;
    },
    
    // 构建请求参数的共用方法
    buildRequestParams(extraParams = {}) {
      const requestData = {
        MallID: this.mallId,
        ...extraParams
      };

      // 添加搜索条件
      if (this.searchData.UserName) {
        requestData.ownerName = this.searchData.UserName;
      }
      if (this.searchData.Mobile) {
        requestData.ownerPhone = this.searchData.Mobile;
      }
      if (this.searchData.CommunityName) {
        requestData.communityName = this.searchData.CommunityName;
      }
      if (this.searchData.BuildingNo) {
        requestData.buildingName = this.searchData.BuildingNo;
      }
      if (this.searchData.RoomNo) {
        requestData.roomNo = this.searchData.RoomNo;
      }
      if (this.searchData.Status !== "") {
        requestData.reviewStatus = parseInt(this.searchData.Status);
      }
      if (this.searchData.CreateTimeRange && this.searchData.CreateTimeRange.length === 2) {
        requestData.createTimeStart = this.searchData.CreateTimeRange[0] + " 00:00:00";
        requestData.createTimeEnd = this.searchData.CreateTimeRange[1] + " 23:59:59";
      }

      return requestData;
    },

    // 获取认证申请记录列表
    async getAuthRecordList(params) {
      try {
        // 使用共用方法构建请求参数
        const requestData = this.buildRequestParams({
          pageIndex: params.pageIndex || 1,
          pageSize: params.pageSize || 30,
          prePageIndex: params.prePageIndex || params.pageIndex || 1,
          needPage: true,
          lastId: params.lastId || 0,
          queryType: 1
        });

        const response = await queryOwnerVerifyRecord(requestData);

        if (response.d && response.d.bizCode === 1) {
          // 数据转换，将API字段映射到页面字段
          const records = response.d.data.data.map(item => ({
            Id: item.id,
            UserName: item.ownerName,
            IdCard: item.ownerIDNumber,
            CommunityName: item.communityName,
            BuildingNo: item.buildingName,
            FloorNo: item.floor,
            RoomNo: item.roomNo,
            CreateTime: item.createTime,
            Status: item.reviewStatus,
            StatusName: item.reviewStatusStr,
            PropertyImages: item.affixes ? item.affixes.join(",") : "",
            AuditTime: item.reviewTime || "",
            AuditRemark: item.reviewDesc || "",
            ...item
          }));

          return {
            m: 1,
            d: {
              data: {
                data: records,
                totalCount: response.d.data.totalCount,
                pageIndex: response.d.data.pageIndex,
                pageSize: response.d.data.pageSize
              }
            }
          };
        } else {
          this.$message.error(response.d?.msg || "获取数据失败");
          return {
            m: 0,
            d: { data: { data: [], totalCount: 0 } }
          };
        }
      } catch (error) {
        console.error("获取认证记录列表失败:", error);
        this.$message.error("获取数据失败，请稍后重试");
        return {
          m: 0,
          d: { data: { data: [], totalCount: 0 } }
        };
      }
    },

    // 打开审核对话框
    openAuditDialog(row) {
      this.auditForm = {
        Id: row.Id,
        Status: "",
        AuditRemark: ""
      };
      this.auditDialogVisible = true;
    },

    // 提交审核
    async submitAudit() {
      this.$refs.auditForm.validate(async valid => {
        if (!valid) {
          return false;
        }
        if (this.auditForm.Status == 2 && !this.auditForm.AuditRemark) {
          this.$message.error("拒绝原因不能为空");
          return;
        }

        // 调用审核接口
        try {
          const apiCall =
            this.auditForm.Status == 1 ? approvalOwnerVerifyRecord : rejectOwnerVerifyRecord;
          const requestData = {
            id: this.auditForm.Id,
            reviewDesc: this.auditForm.AuditRemark || ""
          };

          const response = await apiCall(requestData);

          if (response.d && response.d.bizCode === 1) {
            this.auditDialogVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(response.d?.msg || "审核失败");
          }
        } catch (error) {
          console.error("审核失败:", error);
          this.$message.error("审核失败，请稍后重试");
        }
      });
    },

    // 查看图片
    viewImages(images) {
      this.currentImages = this.parseImages(images);
      this.imageDialogVisible = true;
    },

    // 解析图片字符串
    parseImages(imageStr) {
      if (!imageStr) return [];
      return imageStr.split(",").map(image => formatImgUrl(image));
    },

    // 预览图片
    previewImage(image) {
      // 这里可以集成图片预览组件
      window.open(image, "_blank");
    },

    // 查看详情
    viewDetail(row) {
      this.currentRecord = row;
      this.detailDialogVisible = true;
    },

    // 导出数据
    async exportData() {
      try {
        // 使用共用方法构建导出请求参数
        const requestData = this.buildRequestParams();

        const response = await exportOwnerVerifyRecord(requestData);

        if (response.d && response.d.bizCode === 1) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              console.log(gourl);
              window.open(gourl);
            })
            .catch(() => { });
          // 这里可以处理文件下载逻辑
        } else {
          this.$message.error(response.d?.msg || "导出失败");
        }
      } catch (error) {
        console.error("导出失败:", error);
        this.$message.error("导出失败，请稍后重试");
      }
    },

    // 获取状态类型
    getStatusType(status) {
      const statusTypes = {
        0: "warning", // 待审核
        2: "success", // 已通过
        1: "danger" // 已拒绝
      };
      return statusTypes[status] || "info";
    },

    // 删除记录
    deleteRecord(row) {
      this.$confirm(`确定要删除申请人"${row.UserName}"的认证记录吗？`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(async () => {
          try {
            const response = await delOwnerVerifyRecord({
              id: row.Id
            });

            if (response.d && response.d.bizCode === 1) {
              this.$message.success("删除成功");
              // 刷新列表
              this.$refs.customTab.getList();
            } else {
              this.$message.error(response.d?.msg || "删除失败");
            }
          } catch (error) {
            console.error("删除失败:", error);
            this.$message.error("删除失败，请稍后重试");
          }
        })
        .catch(() => {
          // 用户取消删除
        });
    }
  }
};
</script>

<style scoped>
.auth-record-list {
  padding: 20px;
}

.image-container {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
}

.property-image {
  width: 200px;
  height: 150px;
  object-fit: cover;
  border-radius: 4px;
  cursor: pointer;
  border: 1px solid #dcdfe6;
}

.property-image:hover {
  border-color: #409eff;
}

.property-image-small {
  width: 80px;
  height: 60px;
  object-fit: cover;
  border-radius: 4px;
  cursor: pointer;
  border: 1px solid #dcdfe6;
  margin-right: 8px;
  margin-bottom: 8px;
}

.property-image-small:hover {
  border-color: #409eff;
}

.no-image {
  text-align: center;
  color: #909399;
  padding: 40px;
}

.no-image-text {
  color: #909399;
  font-size: 14px;
}

.dialog-footer {
  text-align: right;
}
</style>
