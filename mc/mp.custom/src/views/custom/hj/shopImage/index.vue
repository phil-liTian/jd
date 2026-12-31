<template>
  <customLayout>
    <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
      <template #SearchContent>
        <el-form ref="form" label-width="170px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="商户名称">
                <el-input placeholder="商户名称" v-model="searchData.MerchantName" clearable></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态">
                <el-select style="width: 100%;" v-model="searchData.Status" clearable placeholder="请选择">
                  <el-option v-for="item in statusList" :key="item.value" :label="item.label" :value="item.value">
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
      </template>

      <template #ActionBtn>
        <el-button plain size="small" @click="openAddDialog" type="primary">新增</el-button>
      </template>

      <template #TableContent>
        <el-table-column prop="id" label="ID" width="100"></el-table-column>
        <el-table-column prop="shopID" label="商户ID" width="120"></el-table-column>
        <el-table-column prop="shopName" label="商户名称"></el-table-column>
        <el-table-column prop="imageUrl" label="图片" width="120">
          <template slot-scope="{ row }">
            <el-image
              v-if="row.imageUrl"
              :src="formatImgUrl(row.imageUrl, 80, 80)"
              :preview-src-list="[formatImgUrl(row.imageUrl)]"
              style="width: 80px; height: 80px;"
              fit="cover"
            ></el-image>
          </template>
        </el-table-column>
        <el-table-column prop="statusDesc" label="状态" width="100">
          <template slot-scope="{ row }">
            <el-tag :type="statusTagType(row.status)">{{ row.statusDesc }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注"></el-table-column>
        <el-table-column prop="createTimeStr" label="创建时间" width="170"></el-table-column>
        <el-table-column prop="operation" label="操作" width="250">
          <template slot-scope="{ row }">
            <el-button v-if="row.status !== -1" type="text" size="small" @click="openEditDialog(row)">编辑</el-button>
            <el-button v-if="row.status === 1" type="text" size="small" @click="changeStatus(row, 0)">冻结</el-button>
            <el-button v-if="row.status === 0" type="text" size="small" @click="changeStatus(row, 1)">解冻</el-button>
            <el-button v-if="row.status !== -1" type="text" size="small" style="color:#F56C6C" @click="changeStatus(row, -1)">删除</el-button>
          </template>
        </el-table-column>
      </template>
    </customTable>

    <!-- 新增/编辑商户图片弹窗 -->
    <el-dialog :visible.sync="dialogAddVisible" :title="isEdit ? '编辑商户图片' : '新增商户图片'" width="600px" @close="resetAddForm">
      <el-form :model="addForm" ref="addForm" :rules="addRules" label-width="100px">
        <el-form-item label="商户" prop="MerchantID">
          <el-select
            v-model="addForm.MerchantID"
            filterable
            placeholder="请选择商户"
            style="width: 100%;"
            @change="onMerchantChange"
          >
            <el-option
              v-for="item in merchantList"
              :key="item.shopID"
              :label="item.shopName"
              :value="item.shopID"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="图片" prop="ImageUrl">
          <customUpload v-model="addForm" fKey="ImageUrl" :width="200" :height="200"
            :ShowSty="{ width: 100, height: 100 }" :check="false"></customUpload>
        </el-form-item>
        <el-form-item label="备注">
          <el-input type="textarea" :rows="3" placeholder="请输入备注" v-model="addForm.Remark"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogAddVisible = false">取 消</el-button>
        <el-button type="primary" :loading="addLoading" @click="submitAdd">确 定</el-button>
      </div>
    </el-dialog>
  </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import {
  getMerchantList,
  saveMerchantImage,
  getMerchantImagePageList,
  updateMerchantImageStatus
} from "@/api/hj-api";
import { mapGetters } from "vuex";

export default {
  components: {
    customTable,
    customLayout,
    customUpload
  },
  data() {
    return {
      searchData: {
        MerchantName: "",
        Status: null
      },
      statusList: [
        { value: 1, label: "正常" },
        { value: 0, label: "冻结" },
        { value: -1, label: "已删除" }
      ],
      dialogAddVisible: false,
      addLoading: false,
      isEdit: false,
      editId: 0,
      merchantList: [],
      addForm: {
        MerchantID: "",
        MerchantName: "",
        ImageUrl: "",
        Remark: ""
      },
      addRules: {
        MerchantID: [{ required: true, message: "请选择商户", trigger: "change" }],
        ImageUrl: [{ required: true, message: "请上传图片", trigger: "change" }]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    formatImgUrl,
    queryList: getMerchantImagePageList,
    statusTagType(status) {
      if (status === 1) return "success";
      if (status === 0) return "warning";
      if (status === -1) return "danger";
      return "info";
    },
    // 打开新增弹窗
    openAddDialog() {
      this.isEdit = false;
      this.editId = 0;
      this.dialogAddVisible = true;
      this.loadMerchantList();
    },
    // 打开编辑弹窗
    openEditDialog(row) {
      this.isEdit = true;
      this.editId = row.id;
      this.addForm = {
        MerchantID: row.merchantID || row.shopID || "",
        MerchantName: row.merchantName || row.shopName || "",
        ImageUrl: row.imageUrl || "",
        Remark: row.remark || ""
      };
      this.dialogAddVisible = true;
      this.loadMerchantList();
    },
    // 加载商户列表
    loadMerchantList() {
      if (this.merchantList.length > 0) return;
      getMerchantList({ MallID: this.mallId }).then(res => {
        if (res.m === 1 && res.d.bizCode === 1) {
          this.merchantList = res.d.data || [];
        }
      });
    },
    // 商户选择变化
    onMerchantChange(val) {
      const merchant = this.merchantList.find(x => x.shopID === val);
      if (merchant) {
        this.addForm.MerchantName = merchant.shopName;
      }
    },
    // 提交新增/编辑
    submitAdd() {
      this.$refs.addForm.validate(valid => {
        if (!valid) return;
        this.addLoading = true;
        const params = {
          MallID: this.mallId,
          shopID: this.addForm.MerchantID,
          shopName: this.addForm.MerchantName,
          ImageUrl: this.addForm.ImageUrl,
          Remark: this.addForm.Remark
        };
        if (this.isEdit) {
          params.ID = this.editId;
        }
        saveMerchantImage(params).then(res => {
          this.addLoading = false;
          if (res.m === 1 && res.d.bizCode === 1) {
            this.$message.success(this.isEdit ? "编辑成功" : "新增成功");
            this.dialogAddVisible = false;
            this.$refs.customTab.getList();
          } else {
            this.$message.error(res.d.msg || "操作失败");
          }
        }).catch(() => {
          this.addLoading = false;
        });
      });
    },
    // 重置表单
    resetAddForm() {
      this.isEdit = false;
      this.editId = 0;
      this.addForm = {
        MerchantID: "",
        MerchantName: "",
        ImageUrl: "",
        Remark: ""
      };
      this.$nextTick(() => {
        this.$refs.addForm && this.$refs.addForm.clearValidate();
      });
    },
    // 更新状态
    changeStatus(row, status) {
      const statusText = { 0: "冻结", 1: "解冻", "-1": "删除" };
      const confirmMsg = `确定${statusText[status]}该商户图片吗？`;
      this.$confirm(confirmMsg, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: status === -1 ? "warning" : "info"
      }).then(() => {
        updateMerchantImageStatus({
          MallID: this.mallId,
          ID: row.id,
          Status: status
        }).then(res => {
          if (res.m === 1 && res.d.bizCode === 1) {
            this.$message.success("操作成功");
            this.$refs.customTab.getList();
          } else {
            this.$message.error(res.d.msg || "操作失败");
          }
        });
      }).catch(() => {});
    }
  }
};
</script>

<style scoped>
.upload-demo {
  display: inline-block;
  margin: 0 10px;
}
</style>