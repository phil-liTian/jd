<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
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
                  <p v-for="item in scope.row" :key="item.prodName">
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
            v-if="orderInfo.orderType == 2 && orderInfo.feeType == 1"
            prop="contractDays"
            label="赠送时长"
          >
            <span>{{ orderInfo.giveStartTime }} 至 {{ orderInfo.giveEndTime }}</span>
            <span>，共{{ orderInfo.contractDays }}天</span>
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
          <el-form-item v-if="orderInfo.orderType == 2 && orderInfo.feeType == 0" label="附件">
            <div>
              <p
                v-for="item in orderInfo.fileList"
                :key="item.id"
                @click="downHandle(item)"
                class="download-btn"
              >
                {{ item.name }}
              </p>
            </div>
          </el-form-item>
          <el-form-item
            v-if="orderInfo.orderType == 2 && orderInfo.signType == 1 && orderInfo.feeType == 0"
            prop="contractNo"
            label="合同编号"
          >
            <span>{{ orderInfo.contractNo }}</span>
          </el-form-item>
          <el-form-item>
            <el-button @click="$router.go(-1)">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { getOrderInfo, getOrderItemList, updateApproveStatus } from "@/api/order";
import { addAuditHistory } from "@/api/audit";
import { DownLoad } from "@/api/upload";
export default {
  components: { System },
  data() {
    return {
      form: {},
      rules: {},
      orderId: 0,
      orderInfo: {},
      groupOrderItemTable: [],
      mallOrderItemTable: [],
      projectOrderItemTable: []
    };
  },
  created() {
    this.orderId = this.$route.query.orderId;
  },
  mounted() {
    this.getOrder();
    this.getOrdrItem();
  },
  methods: {
    getOrder() {
      getOrderInfo({ id: this.orderId }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.orderInfo = res.d.data;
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
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>