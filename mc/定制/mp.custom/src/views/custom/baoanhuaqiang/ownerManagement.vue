<template>
  <div class="mg-box">
    <div class="mg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
    </div>
    <div class="mg-con-box">
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="getOwnerList"
        :hasSearchBtn="true"
        :PageSize="30"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="120px" size="large">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="业主姓名：">
                  <el-input
                    v-model="searchData.UserName"
                    placeholder="请输入业主姓名"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业主手机号：">
                  <el-input
                    v-model="searchData.Mobile"
                    placeholder="请输入业主手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="小区名称：">
                  <el-input
                    v-model="searchData.CommunityName"
                    placeholder="请输入小区名称"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="楼栋号：">
                  <el-input
                    v-model="searchData.BuildingNo"
                    placeholder="请输入楼栋号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="房号：">
                  <el-input
                    v-model="searchData.RoomNo"
                    placeholder="请输入房号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="认证时间：">
                  <el-date-picker
                    v-model="searchData.AuthTimeRange"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    format="yyyy-MM-dd"
                    value-format="yyyy-MM-dd"
                    style="width: 100%"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #TableContent>
          <el-table-column type="selection" width="55"></el-table-column>
          <el-table-column prop="UserName" label="业主姓名" width="120"></el-table-column>
          <el-table-column prop="Mobile" label="业主手机号" width="130"></el-table-column>
          <el-table-column prop="IdCard" label="身份证号码" width="180"></el-table-column>
          <el-table-column prop="CommunityName" label="小区名称" width="150"></el-table-column>
          <el-table-column prop="BuildingNo" label="楼栋" width="80"></el-table-column>
          <el-table-column prop="FloorNo" label="楼层" width="80"></el-table-column>
          <el-table-column prop="RoomNo" label="房间号" width="100"></el-table-column>
          <el-table-column prop="AuthTime" label="认证通过时间" width="150"></el-table-column>
          <el-table-column prop="AuditorName" label="审核人" width="120"></el-table-column>
          <el-table-column prop="MemberLevel" label="会员等级" width="100">
            <template slot-scope="{ row }">
              <el-tag :type="getLevelType(row.MemberLevel)">{{ row.MemberLevelName }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="viewDetail(row)"> 详情 </el-button>
              <el-button type="danger" size="small" @click="confirmDeleteOwner(row)">
                删除业主
              </el-button>
            </template>
          </el-table-column>
        </template>

        <template #ButtonContent>
          <el-button type="primary" @click="batchExportData" :disabled="!selectedRows.length">
            批量导出 ({{ selectedRows.length }})
          </el-button>
          <el-button type="success" @click="exportAllData">导出全部</el-button>
        </template>
      </customTable>
    </div>

    <!-- 删除确认对话框 -->
    <el-dialog title="删除业主确认" :visible.sync="deleteDialogVisible" width="40%">
      <div class="delete-warning">
        <i class="el-icon-warning" style="color: #e6a23c; font-size: 24px; margin-right: 10px"></i>
        <div>
          <p>
            <strong>确定要删除业主 "{{ currentOwner.UserName }}" 吗？</strong>
          </p>
          <p style="color: #909399; font-size: 14px; margin-top: 10px">删除后将执行以下操作：</p>
          <ul style="color: #909399; font-size: 14px; margin: 10px 0; padding-left: 20px">
            <li>删除业主勋章</li>
            <li>删除业主身份，但不变更会员等级</li>
            <li>当前升降级进度不受影响</li>
            <li>新产生的消费积分比例变更为同等级普通会员规则</li>
            <li>删除前已产生的积分不变更</li>
            <li>删除后，用户可再次提交认证</li>
          </ul>
        </div>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="deleteDialogVisible = false">取消</el-button>
        <el-button type="danger" @click="deleteOwner">确定删除</el-button>
      </div>
    </el-dialog>

    <!-- 详情对话框 -->
    <el-dialog title="业主认证详情" :visible.sync="detailDialogVisible" width="60%">
      <el-descriptions :column="2" border v-if="currentOwner">
        <el-descriptions-item label="业主姓名">{{ currentOwner.UserName }}</el-descriptions-item>
        <el-descriptions-item label="业主手机号">{{ currentOwner.Mobile }}</el-descriptions-item>
        <el-descriptions-item label="身份证号">{{ currentOwner.IdCard }}</el-descriptions-item>
        <el-descriptions-item label="小区名称">{{
          currentOwner.CommunityName
        }}</el-descriptions-item>
        <el-descriptions-item label="楼栋">{{ currentOwner.BuildingNo }}</el-descriptions-item>
        <el-descriptions-item label="楼层">{{ currentOwner.FloorNo }}</el-descriptions-item>
        <el-descriptions-item label="房间号">{{ currentOwner.RoomNo }}</el-descriptions-item>
        <el-descriptions-item label="会员等级">
          <el-tag :type="getLevelType(currentOwner.MemberLevel)">{{
            currentOwner.MemberLevelName
          }}</el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="申请时间">{{ currentOwner.CreateTime }}</el-descriptions-item>
        <el-descriptions-item label="认证通过时间">{{
          currentOwner.AuthTime
        }}</el-descriptions-item>
        <el-descriptions-item label="审核人账号">{{
          currentOwner.AuditorAccount
        }}</el-descriptions-item>
        <el-descriptions-item label="审核人姓名">{{
          currentOwner.AuditorName
        }}</el-descriptions-item>
        <el-descriptions-item label="审核备注" v-if="currentOwner.AuditRemark" :span="2">
          {{ currentOwner.AuditRemark }}
        </el-descriptions-item>
        <el-descriptions-item label="房产证明图片" v-if="currentOwner.PropertyImages" :span="2">
          <div class="image-container">
            <img
              v-for="(image, index) in parseImages(currentOwner.PropertyImages)"
              :key="index"
              :src="image"
              alt="房产证明"
              class="property-image-small"
              @click="previewImage(image)"
            />
          </div>
          <div v-if="!parseImages(currentOwner.PropertyImages).length" class="no-image-text">
            暂无图片
          </div>
        </el-descriptions-item>
      </el-descriptions>
    </el-dialog>

    <!-- 导出进度对话框 -->
    <el-dialog
      title="导出进度"
      :visible.sync="exportDialogVisible"
      width="40%"
      :close-on-click-modal="false"
    >
      <div class="export-progress">
        <el-progress :percentage="exportProgress" :status="exportStatus"></el-progress>
        <p style="margin-top: 10px; color: #606266">{{ exportMessage }}</p>
      </div>
      <div slot="footer" class="dialog-footer" v-if="exportProgress === 100">
        <el-button type="primary" @click="downloadExportFile">下载文件</el-button>
        <el-button @click="exportDialogVisible = false">关闭</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import { mapGetters } from "vuex";
import {
  queryOwnerVerifyRecord,
  delOwnerVerifyRecord,
  exportOwnerVerifyRecord
} from "@/api/baoanhuaqiang-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      searchData: {
        Mobile: "",
        UserName: "",
        CommunityName: "",
        BuildingNo: "",
        RoomNo: "",
        AuthTimeRange: []
      },
      deleteDialogVisible: false,
      detailDialogVisible: false,
      exportDialogVisible: false,
      currentOwner: {},
      selectedRows: [],
      exportProgress: 0,
      exportStatus: "",
      exportMessage: "",
      exportFileUrl: ""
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
    }
  },
  methods: {
    // 获取业主列表
    async getOwnerList(params) {
      try {
        // 构建请求参数 - 只查询已通过审核的记录
        const requestData = {
          MallID: this.mallId,
          pageIndex: params.pageIndex || 1,
          pageSize: params.pageSize || 30,
          prePageIndex: params.prePageIndex || params.pageIndex || 1,
          needPage: true,
          lastId: params.lastId || 0,
          reviewStatus: 2, // 只查询已通过审核的记录
          queryType: 1 // 有效认证的业主
        };

        // 添加搜索条件
        if (this.searchData.UserName) {
          requestData.ownerName = this.searchData.UserName;
        }
        if (this.searchData.Mobile) {
          requestData.ownerUsername = this.searchData.Mobile;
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
        if (this.searchData.AuthTimeRange && this.searchData.AuthTimeRange.length === 2) {
          requestData.approveTimeStart = this.searchData.AuthTimeRange[0] + " 00:00:00";
          requestData.approveTimeEnd = this.searchData.AuthTimeRange[1] + " 23:59:59";
        }

        const response = await queryOwnerVerifyRecord(requestData);

        if (response.d && response.d.bizCode === 1) {
          // 数据转换，将API字段映射到页面字段
          const records = response.d.data.data.map(item => ({
            Id: item.id,
            UserName: item.ownerName,
            Mobile: item.ownerUsername || "***********",
            IdCard: item.ownerIDNumber,
            CommunityName: item.communityName,
            BuildingNo: item.buildingName,
            FloorNo: item.floor,
            RoomNo: item.roomNo,
            CreateTime: item.createTime,
            AuthTime: item.reviewTime,
            AuditorAccount: item.reviewerId,
            AuditorName: item.reviewerName,
            AuditRemark: item.reviewDesc || "",
            MemberLevel: 2, // 默认银卡会员
            MemberLevelName: "银卡会员",
            PropertyImages: item.affixes ? item.affixes.join(",") : ""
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
        console.error("获取业主列表失败:", error);
        this.$message.error("获取数据失败，请稍后重试");
        return {
          m: 0,
          d: { data: { data: [], totalCount: 0 } }
        };
      }

      // 保留模拟数据作为备用
      const mockData = [
        {
          Id: 1,
          UserName: "张三",
          Mobile: "138****8888",
          IdCard: "440301199001011234",
          CommunityName: "宝安华强城",
          BuildingNo: "A栋",
          FloorNo: "15楼",
          RoomNo: "1502",
          CreateTime: "2024-01-10 14:30:00",
          AuthTime: "2024-01-15 09:15:00",
          AuditorAccount: "admin001",
          AuditorName: "管理员张某",
          AuditRemark: "材料齐全，审核通过",
          MemberLevel: 2,
          MemberLevelName: "银卡会员",
          PropertyImages: "https://example.com/image1.jpg,https://example.com/image2.jpg"
        },
        {
          Id: 2,
          UserName: "李四",
          Mobile: "139****9999",
          IdCard: "440301199002021234",
          CommunityName: "宝安华强城",
          BuildingNo: "B栋",
          FloorNo: "8楼",
          RoomNo: "803",
          CreateTime: "2024-01-12 10:15:00",
          AuthTime: "2024-01-16 14:20:00",
          AuditorAccount: "admin002",
          AuditorName: "管理员李某",
          AuditRemark: "审核通过",
          MemberLevel: 3,
          MemberLevelName: "金卡会员",
          PropertyImages: "https://example.com/image3.jpg"
        },
        {
          Id: 3,
          UserName: "王五",
          Mobile: "137****7777",
          IdCard: "440301199003031234",
          CommunityName: "宝安华强城",
          BuildingNo: "C栋",
          FloorNo: "22楼",
          RoomNo: "2201",
          CreateTime: "2024-01-13 16:45:00",
          AuthTime: "2024-01-17 10:45:00",
          AuditorAccount: "admin001",
          AuditorName: "管理员张某",
          AuditRemark: "材料完整，审核通过",
          MemberLevel: 1,
          MemberLevelName: "普通会员",
          PropertyImages: ""
        },
        {
          Id: 4,
          UserName: "赵六",
          Mobile: "136****6666",
          IdCard: "440301199004041234",
          CommunityName: "宝安华强城",
          BuildingNo: "A栋",
          FloorNo: "6楼",
          RoomNo: "601",
          CreateTime: "2024-01-14 11:20:00",
          AuthTime: "2024-01-18 16:30:00",
          AuditorAccount: "admin003",
          AuditorName: "管理员王某",
          AuditRemark: "审核通过",
          MemberLevel: 2,
          MemberLevelName: "银卡会员",
          PropertyImages:
            "https://example.com/image4.jpg,https://example.com/image5.jpg,https://example.com/image6.jpg"
        },
        {
          Id: 5,
          UserName: "孙七",
          Mobile: "135****5555",
          IdCard: "440301199005051234",
          CommunityName: "宝安华强城",
          BuildingNo: "D栋",
          FloorNo: "12楼",
          RoomNo: "1205",
          CreateTime: "2024-01-15 09:30:00",
          AuthTime: "2024-01-19 11:15:00",
          AuditorAccount: "admin002",
          AuditorName: "管理员李某",
          AuditRemark: "材料齐全，审核通过",
          MemberLevel: 4,
          MemberLevelName: "钻石会员",
          PropertyImages: "https://example.com/image7.jpg"
        }
      ];

      // 模拟搜索过滤
      let filteredData = mockData;
      if (params.UserName) {
        filteredData = filteredData.filter(item => item.UserName.includes(params.UserName));
      }
      if (params.Mobile) {
        filteredData = filteredData.filter(item => item.Mobile.includes(params.Mobile));
      }
      if (params.BuildingNo) {
        filteredData = filteredData.filter(item => item.BuildingNo.includes(params.BuildingNo));
      }
      if (params.RoomNo) {
        filteredData = filteredData.filter(item => item.RoomNo.includes(params.RoomNo));
      }

      return new Promise(resolve => {
        setTimeout(() => {
          resolve({
            m: 1,
            d: {
              data: {
                data: filteredData,
                totalCount: filteredData.length
              }
            }
          });
        }, 300);
      });
    },

    // 确认删除业主
    confirmDeleteOwner(row) {
      this.currentOwner = row;
      this.deleteDialogVisible = true;
    },

    // 删除业主
    async deleteOwner() {
      try {
        const requestData = {
          id: this.currentOwner.Id
        };

        const response = await delOwnerVerifyRecord(requestData);

        if (response.d && response.d.bizCode === 1) {
          this.$message.success(`已删除业主 "${this.currentOwner.UserName}"`);
          this.deleteDialogVisible = false;
          this.$refs.customTab.getTableData();
        } else {
          this.$message.error(response.d?.msg || "删除失败");
        }
      } catch (error) {
        console.error("删除业主失败:", error);
        this.$message.error("删除失败，请稍后重试");
      }
    },

    // 查看详情
    viewDetail(row) {
      this.currentOwner = row;
      this.detailDialogVisible = true;
    },

    // 批量导出数据
    batchExportData() {
      if (!this.selectedRows.length) {
        this.$message.warning("请先选择要导出的数据");
        return;
      }
      this.startExport(this.selectedRows);
    },

    // 导出全部数据
    async exportAllData() {
      try {
        // 构建导出请求参数
        const requestData = {
          MallID: this.mallId,
          reviewStatus: 2, // 只导出已通过审核的记录
          queryType: 1 // 有效认证的业主
        };

        // 添加搜索条件
        if (this.searchData.UserName) {
          requestData.ownerName = this.searchData.UserName;
        }
        if (this.searchData.Mobile) {
          requestData.ownerUsername = this.searchData.Mobile;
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
        if (this.searchData.AuthTimeRange && this.searchData.AuthTimeRange.length === 2) {
          requestData.approveTimeStart = this.searchData.AuthTimeRange[0] + " 00:00:00";
          requestData.approveTimeEnd = this.searchData.AuthTimeRange[1] + " 23:59:59";
        }

        const response = await exportOwnerVerifyRecord(requestData);

        if (response.d && response.d.bizCode === 1) {
          this.$message.success("导出成功");
          // 这里可以处理文件下载逻辑
        } else {
          this.$message.error(response.d?.msg || "导出失败");
        }
      } catch (error) {
        console.error("导出失败:", error);
        this.$message.error("导出失败，请稍后重试");
      }
    },

    // 开始导出
    startExport(data) {
      this.exportDialogVisible = true;
      this.exportProgress = 0;
      this.exportStatus = "";
      this.exportMessage = "正在准备导出数据...";

      // 模拟导出进度
      const progressInterval = setInterval(() => {
        this.exportProgress += 10;

        if (this.exportProgress === 30) {
          this.exportMessage = "正在处理业主基本信息...";
        } else if (this.exportProgress === 60) {
          this.exportMessage = "正在下载图片附件...";
        } else if (this.exportProgress === 90) {
          this.exportMessage = "正在生成导出文件...";
        } else if (this.exportProgress === 100) {
          this.exportMessage = "导出完成！";
          this.exportStatus = "success";
          this.exportFileUrl = "/download/owner_export_" + Date.now() + ".zip";
          clearInterval(progressInterval);
        }
      }, 500);
    },

    // 下载导出文件
    downloadExportFile() {
      // TODO: 实现文件下载
      this.$message.success("文件下载开始");
      console.log("下载文件:", this.exportFileUrl);
    },

    // 解析图片字符串
    parseImages(imageStr) {
      if (!imageStr) return [];
      return imageStr.split(",").filter(img => img.trim());
    },

    // 预览图片
    previewImage(image) {
      window.open(image, "_blank");
    },

    // 获取会员等级类型
    getLevelType(level) {
      const levelTypes = {
        1: "info", // 普通会员
        2: "warning", // 银卡会员
        3: "success", // 金卡会员
        4: "danger" // 钻石会员
      };
      return levelTypes[level] || "info";
    },

    // 处理表格选择
    handleSelectionChange(selection) {
      this.selectedRows = selection;
    }
  },
  mounted() {
    // 监听表格选择变化
    this.$refs.customTab.$on("selection-change", this.handleSelectionChange);
  }
};
</script>

<style scoped>
.owner-management {
  padding: 20px;
}

.delete-warning {
  display: flex;
  align-items: flex-start;
}

.delete-warning p {
  margin: 0 0 5px 0;
}

.delete-warning ul {
  list-style-type: disc;
}

.image-container {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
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

.no-image-text {
  color: #909399;
  font-size: 14px;
}

.export-progress {
  text-align: center;
  padding: 20px 0;
}

.dialog-footer {
  text-align: right;
}
</style>