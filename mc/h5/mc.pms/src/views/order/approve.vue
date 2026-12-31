<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="1" finish-status="success" simple style="margin-top: 20px">
        <el-step title="创建工单" icon="el-icon-edit"></el-step>
        <el-step title="销管审核" icon="el-icon-user-solid"></el-step>
        <el-step title="完成" icon="el-icon-success"></el-step>
      </el-steps>
      <div class="mg-edit-box wd-1000">
        <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
          <el-form-item prop="orderType" label="使用状态">
            <span v-if="orderInfo.orderType == 1">试用</span>
            <span v-else>付费</span>
          </el-form-item>
          <el-form-item v-if="orderInfo.orderType == 2" prop="feeType" label="合同外产品赠送">
            <span v-if="orderInfo.feeType == 0">默认</span>
            <span v-else>赠送</span>
          </el-form-item>
          <el-form-item label="开通的产品">
            <strong v-if="groupOrderItemTable.length > 0" style="font-size: 18px">应用产品</strong>
            <el-table v-if="groupOrderItemTable.length > 0" :data="groupOrderItemTable" border>
              <el-table-column prop="groupId" label="集团ID">
                <template slot-scope="scope">
                  {{ scope.row[0].groupId }}
                </template>
              </el-table-column>
              <el-table-column prop="groupName" label="集团名称">
                <template slot-scope="scope">
                  {{ scope.row[0].groupName }}
                </template>
              </el-table-column>
              <el-table-column prop="prodName" label="产品名称" class-name="product-cell">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.prodName" class="product-name">
                    {{ item.prodName }}
                  </p>
                </template>
              </el-table-column>
              <el-table-column prop="onlineStatus" label="开通状态">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.onlineStatus">
                    <span v-if="item.onlineStatus == 0" style="color: #f56c6c">未开通</span>
                    <span v-if="item.onlineStatus == 1" style="color: #67c23a">已开通</span>
                    <span v-if="item.onlineStatus == 2">重复开通</span>
                  </p>
                </template>
              </el-table-column>
            </el-table>
            <strong v-if="mallOrderItemTable.length > 0" style="font-size: 18px">应用产品</strong>
            <el-table v-if="mallOrderItemTable.length > 0" :data="mallOrderItemTable" border>
              <el-table-column prop="mallId" label="项目ID">
                <template slot-scope="scope">
                  {{ scope.row[0].mallId }}
                </template>
              </el-table-column>
              <el-table-column prop="mallName" label="项目名称">
                <template slot-scope="scope">
                  {{ scope.row[0].mallName }}
                </template>
              </el-table-column>
              <el-table-column prop="prodName" label="产品名称" class-name="product-cell">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.prodName" class="product-name">
                    {{ item.prodName }}
                  </p>
                </template>
              </el-table-column>
              <el-table-column prop="onlineStatus" label="开通状态">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.prodName">
                    <span v-if="item.onlineStatus == 0" style="color: #f56c6c">未开通</span>
                    <span v-if="item.onlineStatus == 1" style="color: #67c23a">已开通</span>
                    <span v-if="item.onlineStatus == 2">重复开通</span>
                  </p>
                </template>
              </el-table-column>
            </el-table>
            <strong v-if="projectOrderItemTable.length > 0" style="font-size: 18px"
              >数据产品</strong
            >
            <el-table v-if="projectOrderItemTable.length > 0" :data="projectOrderItemTable" border>
              <el-table-column prop="projectId" label="BI项目组ID">
                <template slot-scope="scope">
                  {{ scope.row[0].projectId }}
                </template>
              </el-table-column>
              <el-table-column prop="projectName" label="BI项目组名称">
                <template slot-scope="scope">
                  {{ scope.row[0].projectName }}
                </template>
              </el-table-column>
              <el-table-column prop="prodName" label="产品名称" class-name="product-cell">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.prodName" class="product-name">
                    {{ item.prodName }}
                  </p>
                </template>
              </el-table-column>
              <el-table-column prop="onlineStatus" label="开通状态">
                <template slot-scope="scope">
                  <p v-for="item in scope.row" :key="item.prodName">
                    <span v-if="item.onlineStatus == 0" style="color: #f56c6c">未开通</span>
                    <span v-if="item.onlineStatus == 1" style="color: #67c23a">已开通</span>
                    <span v-if="item.onlineStatus == 2">重复开通</span>
                  </p>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item v-if="orderInfo.orderType == 1" label="试用开始时间">
            <span>{{ orderInfo.startTime }}</span>
          </el-form-item>
          <el-form-item
            v-if="orderInfo.orderType == 2 && orderInfo.feeType == 0"
            prop="signType"
            label="签约类型"
          >
            <span v-if="orderInfo.signType == 1">双签</span>
            <span v-if="orderInfo.signType == 2">无合同</span>
            <span v-if="orderInfo.signType == 3">无收入</span>
          </el-form-item>

          <el-form-item
            v-if="orderInfo.orderType == 2 && orderInfo.feeType == 1"
            prop="contractDays"
            label="赠送时长"
          >
            <span>{{ orderInfo.giveStartTime }} 至 {{ orderInfo.giveEndTime }}</span>
            <span>，共{{ orderInfo.contractDays }}天</span>
          </el-form-item>
          <el-form-item v-if="orderInfo.orderType == 2 && orderInfo.feeType == 0" label="附件">
            <div>
              <p v-for="(item) in orderInfo.fileList" :key="item.id" @click="downHandle(item)" class="download-btn">{{ item.name }}</p>
            </div>
          </el-form-item>
          <el-form-item
            v-if="orderInfo.orderType == 2 && orderInfo.feeType == 0 && orderInfo.signType == 1"
            prop="contractNo"
            label="合同编号"
          >
            <span>{{ orderInfo.contractNo }}</span>
          </el-form-item>
          <el-form-item prop="remark" label="审核意见">
            <el-input
              type="textarea"
              v-model="form.remark"
              :rows="3"
              maxlength="100"
              show-word-limit
            >
            </el-input>
          </el-form-item>
          <el-form-item>
            <el-button :disabled="approveStatus != 1" type="primary" @click="approve(2)">通过</el-button>
            <el-button :disabled="approveStatus != 1" @click="approve(3)">驳回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <el-dialog
      title="产品开通审核校验"
      :visible.sync="dialogVisible"
      @close="dialogVisible = false"
      width="70%"
    >
      <div style="margin-left: 10px; margin-bottom: 20px">
        <span>以下产品因已存在开通订单，无法再次开通</span>
      </div>
      <el-table title="重复开通" ref="checkRepeatTable" :data="checkRepeatTable.pageData">
        <el-table-column prop="orderItemNo" label="订单编号" width="200" />
        <el-table-column prop="prodName" label="产品" width="200" />
        <el-table-column label="项目" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.mallId > 0 ? '[' + scope.row.mallId + ']' + scope.row.mallName : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column label="集团" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.groupId > 0 ? '[' + scope.row.groupId + ']' + scope.row.groupName : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column label="项目" width="200">
          <template slot-scope="scope">
            <div
              v-html="
                scope.row.projectId > 0
                  ? '[' + scope.row.projectId + ']' + scope.row.projectName
                  : '-'
              "
            />
          </template>
        </el-table-column>
        <el-table-column prop="orderType" label="订单类型" width="150">
          <template slot-scope="scope">
            <div v-html="showEnumData.prodOrderType[scope.row.orderType]" />
          </template>
        </el-table-column>
        <el-table-column prop="approveStatus" label="审核状态" width="150">
          <template slot-scope="scope">
            <div v-html="showEnumData.prodOrderApproveStatus[scope.row.approveStatus]" />
          </template>
        </el-table-column>
        <el-table-column prop="onlineTime" label="上线时间" width="200" />
      </el-table>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="dialogVisible = false">关闭</el-button>
      </div>
      <div class="mg-pagination-box">
        <Pagination
          v-show="checkRepeatTable.total > 0"
          :total="checkRepeatTable.total"
          :autoScroll="false"
          :page.sync="checkRepeatTable.pageIndex"
          :limit.sync="checkRepeatTable.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getOrderInfo,
  getOrderItemList,
  updateApproveStatus,
  updateOnLineStatus
} from "@/api/order";
import { addAuditHistory } from "@/api/audit";
import { DownLoad } from "@/api/upload";
import enumData from "@/utils/enum";
import Pagination from "@/components/Pagination";
export default {
  components: { System, Pagination },
  data() {
    return {
      form: {},
      rules: {},
      orderId: 0,
      orderInfo: {},
      approveStatus:1,
      groupOrderItemTable: [],
      mallOrderItemTable: [],
      projectOrderItemTable: [],
      checkRepeatTable: {
        pageIndex: 1,
        pageSize: 5,
        total: 0,
        totalData: [],
        pageData: [],
        listLoading: false
      },
      dialogVisible: false,
      showEnumData: {}
    };
  },
  created() {
    this.orderId = this.$route.query.orderId;
    this.showEnumData = enumData;
  },
  mounted() {
    this.getOrder();
    this.getOrdrItem();
  },
  methods: {
    downHandle({ url, name }) {
      DownLoad({
        url: url,
        params: { AuthType: 3 },
        responseType: "blob"
      }).then(res => {
        let url = window.URL.createObjectURL(new Blob([res.data]));
        let link = document.createElement("a");
        link.style.display = "none";
        link.href = url;
        link.download = name;
        document.body.appendChild(link);
        link.click();
      });
    },
    getOrder() {
      getOrderInfo({ id: this.orderId }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.orderInfo = res.d.data;
          this.approveStatus = res.d.data.approveStatus;
        }
      });
    },
    async getOrdrItem() {
      await getOrderItemList({ prodOrderId: this.orderId }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          var itemList = res.d.data;
          var groupProdOrders = itemList.filter(obj => {
            return obj.groupId > 0;
          });
          var mallProdOrders = itemList.filter(obj => {
            return obj.mallId > 0;
          });
          var projectProdOrders = itemList.filter(obj => {
            return obj.projectId > 0;
          });
          let groupProdOrdersGroup = _.groupBy(groupProdOrders, "groupId");
          let mallProdOrdersGroup = _.groupBy(mallProdOrders, "mallId");
          let projectProdOrdersGroup = _.groupBy(projectProdOrders, "projectId");
          this.groupOrderItemTable = Object.values(groupProdOrdersGroup);
          this.mallOrderItemTable = Object.values(mallProdOrdersGroup);
          this.projectOrderItemTable = Object.values(projectProdOrdersGroup);
        }
      });
    },
    //翻页
    paginationFunc(e) {
      debugger;
      if (e) {
        debugger;
        var start = (e.page - 1) * e.limit;
        var end = start + e.limit;
        this.checkRepeatTable.pageData = this.checkRepeatTable.totalData.slice(start, end);
      } else {
        var start = (this.checkRepeatTable.pageIndex - 1) * this.checkRepeatTable.pageSize;
        var end = start + this.checkRepeatTable.pageSize;
        this.checkRepeatTable.pageData = this.checkRepeatTable.totalData.slice(start, end);
      }
    },
    approve(approveStatus) {
      this.approveStatus = approveStatus;
      var that = this;
      this.$refs.form.validate(async val => {
        if (!val) return;
        var request = {
          bizType: 1, //产品开通
          refId: this.orderId,
          refName: this.orderInfo.orderNo,
          remark: this.form.remark,
          approveStatus: approveStatus
        };

        var option = approveStatus == 2 ? "通过" : "驳回";

        this.$confirm("确认" + option + "吗?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
          center: true
        }).then(async () => {
            var res2 = await updateApproveStatus({
              orderId: this.orderId,
              approveStatus: approveStatus
            });
            if (res2.m != 1 || res2.d.bizCode != 1) {
              if (res2.m == 1 && res2.d.bizCode == 501) {
                this.dialogVisible = true;
                this.checkRepeatTable.totalData = res2.d.data;
                this.checkRepeatTable.total = res2.d.data.length;
                this.paginationFunc();
              } else {
                this.$message({
                  type: "error",
                  message: "审核失败!"
                });
                console.log(message);
              }
              return;
            }
            //创建审核日志
            await addAuditHistory(request);

            setTimeout(function () {
              that.$router.push({ name: "orderList" });
            }, 300);
          })
          .catch(e => {
            this.approveStatus = this.orderInfo.approveStatus;
            console.log(e);
          });
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.download-btn {
  color: #409eff;
  cursor: pointer;
  &:hover {
    text-decoration: underline;
  }
}
</style>