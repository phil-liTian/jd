<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable
        ref="customTab"
        v-model="searchData"
        :SearchFun="loadExchangeSettingList"
        :ResetFun="resetFun"
      >
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="权益配置编号">
                  <el-input
                    placeholder="请输入权益配置编号"
                    v-model="searchData.settingNo"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="权益配置名称">
                  <el-input
                    placeholder="请输入权益配置名称"
                    v-model="searchData.settingNameLike"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="兑券分类">
                  <el-cascader
                    v-model="searchData.categorys"
                    :options="categoryList"
                    :props="{ checkStrictly: true, value: 'id', label: 'label' }"
                    clearable
                  >
                  </el-cascader>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="兑换有效期">
                  <custom-date-time
                    ref="exchangeTimeEnd"
                    v-model="searchData"
                    beginKey="exchangeStartTime"
                    endKey="exchangeEndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="展示有效期">
                  <custom-date-time
                    ref="showTimeEnd"
                    v-model="searchData"
                    beginKey="showStartTime"
                    endKey="showEndTime"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="前端展示">
                  <el-select v-model="searchData.show" placeholder="请选择" clearable>
                    <el-option label="展示" :value="1"></el-option>
                    <el-option label="隐藏" :value="0"></el-option>
                  </el-select> </el-form-item
              ></el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="addExchangeSetting(0)" type="primary"
            >新增</el-button
          >
          <el-button plain size="small" @click="openGroupSettingDialog" type="primary"
            >新增分组</el-button
          >
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="90" label="权益配置id"></el-table-column>
          <el-table-column prop="settingNo" width="120" label="权益配置编号"></el-table-column>
          <el-table-column prop="settingName" width="160" label="权益配置名称"></el-table-column>
          <el-table-column prop="stockCount" width="100" label="库存">
            <template slot-scope="{ row }">
              <el-link
                type="primary"
                icon="el-icon-edit-outline"
                @click="
                  changeStockCountDialog = true;
                  changeRow = row;
                "
                >{{ row.stockCount }}</el-link
              >
            </template>
          </el-table-column>
          <el-table-column prop="exLimit" width="100" label="限购量">
            <template slot-scope="{ row }">
              {{ row.exLimit == 0 ? "不限购" : row.exLimit }}
            </template>
          </el-table-column>
          <el-table-column prop="categoryName" width="120" label="一级分类"></el-table-column>
          <el-table-column prop="subCategoryName" width="120" label="二级分类"></el-table-column>
          <el-table-column label="积分兑券有效期" width="160">
            <template slot-scope="{ row }">
              {{ row.exchangeStartTime }}<br />{{ row.exchangeEndTime }}
            </template>
          </el-table-column>
          <el-table-column prop="mobile" label="前端展示" width="80">
            <template slot-scope="{ row }">
              {{ row.show ? "展示" : "隐藏" }}
            </template>
          </el-table-column>
          <el-table-column label="前端展示时间" width="160">
            <template slot-scope="{ row }">
              {{ row.showStartTime }}<br />{{ row.showEndTime }}
            </template>
          </el-table-column>
          <el-table-column prop="groupCode" label="分组编码" width="110"></el-table-column>
          <el-table-column prop="weight" label="权重" width="60"></el-table-column>
          <el-table-column label="创建人/创建时间" width="160">
            <template slot-scope="{ row }">
              {{ row.creator }}<br />
              {{ row.createTime }}
            </template>
          </el-table-column>
          <el-table-column label="修改人/修改时间" width="160">
            <template slot-scope="{ row }">
              {{ row.updator }}<br />
              {{ row.updateTime }}
            </template>
          </el-table-column>
          <el-table-column prop="status" width="70" label="状态">
            <template slot-scope="{ row }">
              <el-tag :type="orderStatusCssInit(row.bizStatus)">{{
                orderStatusStrInit(row.bizStatus)
              }}</el-tag>
            </template>
          </el-table-column>

          <el-table-column prop="operation" width="180" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                size="small"
                @click="changeStatus(row, row.bizStatus == 2 ? 1 : 0)"
                >{{ row.bizStatus == 2 ? "启用" : "禁用" }}</el-button
              >
              <div v-if="row.bizStatus == 2">
                <el-button type="text" size="small" @click="addExchangeSetting(row.id)"
                  >编辑</el-button
                >
                <el-button type="text" size="small" @click="changeStatus(row, -1)">删除</el-button>
              </div>
              <el-button type="text" size="small" @click="addExchangeSetting(row.id, 1)"
                >复制</el-button
              >
              <el-button type="text" size="small" @click="viewOrders(row.settingNo)"
                >查看订单</el-button
              >
              <el-button
                type="text"
                v-if="row.groupCode"
                size="small"
                @click="viewGroupSettingDialog(row.id)"
                >查看分组</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
    <el-dialog
      width="400px"
      title="调整库存"
      :visible.sync="changeStockCountDialog"
      center
      append-to-body
    >
      <div style="text-align:center;">
        <el-input-number 
          v-model="changeCount" 
          :step="1" 
          :precision="0"
          @change="handleChangeCount"
        ></el-input-number>
        <br />
        <span class="el-upload__tip" style="color: #f56c6c;  margin-top: 10px; border-radius: 4px"
          >正数为增加库存,负数为减少库存</span
        >
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button
          size="small"
          @click="
            changeStockCountDialog = false;
            changeRow = null;
          "
          >取 消</el-button
        >
        <el-button size="small" type="primary" @click="changeStockCountClick">确 定</el-button>
      </span>
    </el-dialog>

    <!-- 设置分组对话框 -->
    <el-dialog
      width="750px"
      title="设置分组"
      :visible.sync="groupSettingDialog"
      center
      append-to-body
    >
      <el-form ref="groupForm" :model="groupForm" label-width="100px" size="small">
        <el-form-item
          label="分组编码"
          prop="groupCode"
          :rules="[{ required: true, message: '请输入分组编码', trigger: 'blur' }]"
        >
          <el-input v-model="groupForm.groupCode" placeholder="请输入分组编码" />
        </el-form-item>

        <el-form-item label="关联礼品">
          <div style="margin-bottom: 10px;">
            <el-button size="small" type="primary" @click="addGiftRow">添加礼品</el-button>
          </div>

          <el-table :data="groupForm.gifts" border style="width: 100%">
            <!-- <el-table-column label="礼品ID" width="100">
              <template slot-scope="scope">
                <el-input v-model="scope.row.value" disabled />
              </template>
            </el-table-column> -->
            <el-table-column label="礼品名称" width="270">
              <template slot-scope="scope">
                <el-select
                  v-model="scope.row.value"
                  filterable
                  remote
                  reserve-keyword
                  placeholder="请选择礼品"
                  :remote-method="remoteSearchGifts"
                  :loading="giftLoading"
                  style="width: 100%"
                >
                  <el-option
                    v-for="item in giftList"
                    :key="item.id"
                    :label="`【${item.id}】${item.settingName}`"
                    :value="String(item.id)"
                  />
                </el-select>
              </template>
            </el-table-column>
            <el-table-column label="分组展示名称">
              <template slot-scope="scope">
                <el-input v-model="scope.row.label" placeholder="请输入分组展示名称" />
              </template>
            </el-table-column>
            <el-table-column label="操作" width="80">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="removeGiftRow(scope.$index)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button size="small" @click="groupSettingDialog = false">取 消</el-button>
        <el-button size="small" type="primary" @click="saveGroupSetting">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
  ExchangeSettingList,
  CategoryList,
  ChangeStatus,
  ChangeStock,
  SaveGiftGroupSetting,
  GetGiftGroupSetting
} from "@/api/taikoo-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      formData: {},
      categoryList: [],
      searchData: {
        categorys: []
      },
      changeStockCountDialog: false,
      changeRow: null,
      changeCount: 1,
      prevChangeCount: 1,
      // 设置分组相关数据
      groupSettingDialog: false,
      groupForm: {
        groupCode: "",
        gifts: []
      },
      giftList: [],
      giftLoading: false,
      giftSearchQuery: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  async mounted() {
    let category_res = await CategoryList({});
    this.categoryList = category_res.d.data;
  },
  methods: {
    loadExchangeSettingList: ExchangeSettingList,
    handleChangeCount(currentValue) {
      // 如果当前是1，点击减号按钮后值变为0，此时自动设置为-1
      if (currentValue === 0 && this.prevChangeCount === 1) {
        this.changeCount = -1;
      }
      // 如果当前是-1，点击加号按钮后值变为0，此时自动设置为1
      else if (currentValue === 0 && this.prevChangeCount === -1) {
        this.changeCount = 1;
      }
      
      // 记录当前值，用于下次比较
      this.prevChangeCount = this.changeCount;
    },
    Export() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/Taikoo/DownloadRecord?${parm}`;
    },
    orderStatusCssInit(status) {
      if (status == 1) return "success";
      else return "danger";
    },
    orderStatusStrInit(status) {
      if (status == 1) return "启用";
      else return "禁用";
    },
    addExchangeSetting(id, flag) {
      this.$router.push(`ExchangeCouponSettingEdit?mallID=${this.mallId}&id=${id}&flag=${flag}`);
    },
    viewOrders(settingNo) {
      this.$router.push(`ExchangeCouponOrderList?mallID=${this.mallId}&settingNo=${settingNo}`);
    },
    resetFun() {
      this.searchData = {};
    },
    changeStockCountClick() {
      if (!this.changeCount) {
        this.$message.error("请输入调整库存数量");
        return;
      }
      // 调整库存
      ChangeStock({ id: this.changeRow.id, stock: this.changeCount }).then(res => {
        this.changeStockCountDialog = false;
        if (res.m == 1) {
          this.$message.success("调整成功");
          this.$refs.customTab.getList();
        } else {
          this.$message.error("调整失败," + res.e);
        }
      });
    },
    changeStatus(row, status) {
      var tips = "确定要" + (status == 1 ? "启用" : "禁用") + "吗?";
      if (status == -1) tips = "确定要删除吗?";
      this.$confirm(tips, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        ChangeStatus({ id: row.id, status: status }).then(res => {
          if (res.m == 1) {
            this.$refs.customTab.getList();
          }
        });
      });
    },
    // 打开设置分组对话框
    openGroupSettingDialog() {
      this.groupSettingDialog = true;
      this.groupForm = {
        groupCode: "",
        gifts: []
      };
      this.giftList = [];
    },
    viewGroupSettingDialog(id) {
      GetGiftGroupSetting({ id: id }).then(res => {
        if (res.m === 1) {
          this.giftList = res.d.data.selectedGifts;
          this.groupForm = res.d.data;
        }
        this.groupSettingDialog = true;
      });
    },
    // 添加礼品行
    addGiftRow() {
      this.groupForm.gifts.push({
        value: "",
        label: ""
      });
      this.remoteSearchGifts("");
    },
    // 删除礼品行
    removeGiftRow(index) {
      this.groupForm.gifts.splice(index, 1);
    },
    // 保存分组设置
    saveGroupSetting() {
      this.$refs.groupForm.validate(valid => {
        if (valid) {
          // if (this.groupForm.gifts.length === 0) {
          //   this.$message.warning("请至少添加一个礼品");
          //   return;
          // }

          // 检查礼品是否都已选择，以及自定义标题是否已填写
          const hasEmptyFields = this.groupForm.gifts.some(item => !item.value || !item.label);
          if (hasEmptyFields) {
            this.$message.warning("请选择所有礼品并填写自定义标题");
            return;
          }
          console.log(this.groupForm);

          // 这里应该调用API保存分组设置
          SaveGiftGroupSetting(this.groupForm).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
              this.$message.success("保存成功");
              this.groupSettingDialog = false;
              this.$refs.customTab.getList();
            } else {
              this.$message.error("保存失败：" + res.d.msg);
            }
          });
        }
      });
    },
    // 远程搜索礼品
    remoteSearchGifts(query) {
      this.giftLoading = true;
      ExchangeSettingList({
        settingNameLike: query,
        pageIndex: 1,
        pageSize: 20,
        haveGroupCode: false
      })
        .then(response => {
          this.giftList = response.d.data.data;
          this.giftLoading = false;
        })
        .catch(error => {
          console.error("搜索礼品失败:", error);
          this.giftLoading = false;
        });
    }
  }
};
</script>
<style lang="scss" scoped></style>
