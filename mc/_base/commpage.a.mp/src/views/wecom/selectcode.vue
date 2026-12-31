<template>
  <div>
    <el-form :model="searchForm" ref="searchForm" label-width="130px" size="large">
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="二维码种类：" prop="openType">
            <el-select class="wd-320" style="max-width:100%;" v-model="searchForm.openType" placeholder="请选择"
              @change="handleChangeType" :disabled="openTypeDisabled">
              <el-option v-for="item in typeData" :key="item.type" :label="item.name" :value="item.type" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="二维码类型：" prop="qrCodeType">
            <el-select class="wd-320" style="max-width:100%;" v-model="searchForm.qrCodeType" clearable filterable
              placeholder="请选择" :disabled="qrCodeTypeDisabled">
              <el-option v-for="item in qrCodeTypeData" :key="item.qrCodeType" :label="item.qrCodeName"
                :value="item.qrCodeType" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="二维码名称：" prop="name">
            <el-input class="wd-320" style="max-width:100%;" v-model="searchForm.name" clearable placeholder="请输入" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-row :gutter="24">
        <el-col :span="8">
          <el-form-item label="二维码ID：" prop="qrCodeId">
            <el-input class="wd-320" style="max-width:100%;" v-model="searchForm.id" clearable placeholder="请输入" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button size="default" plain type="primary" style="margin-right: 15px" @click="handleSearch"
          icon="el-icon-search">查询</el-button>
      </el-form-item>
    </el-form>
    <div class="mg-operation-box">
      <el-button type="primary" plain @click="handleCreateNew">新增创建二维码</el-button>
    </div>
    <div class="mg-result-box">
      <el-table v-loading="tableData.loading" :data="tableData.data" stripe style="width: 100%;">
        <el-table-column label="" min-width="100">
          <template slot-scope="scope">
            <el-radio v-model="qrCodeId" :label="scope.row.id" @change="handleChangeQrCodeId($event, scope.row)">{{ ""
              }}</el-radio>
          </template>
        </el-table-column>
        <el-table-column prop="id" label="二维码ID" min-width="180"></el-table-column>
        <el-table-column prop="name" label="二维码名称" min-width="180"></el-table-column>
        <el-table-column label="二维码种类" min-width="180">
          <template slot-scope="scope">
            <span v-if="scope.row.openType === 1">联系人二维码</span>
            <span v-if="scope.row.openType === 2">群二维码</span>
          </template>
        </el-table-column>
        <el-table-column label="二维码类型" min-width="180">
          <template slot-scope="scope">
            <span v-if="scope.row.openType === 1">{{
              qrCodeTypeName(scope.row.qrCodeType, 1)
            }}</span>
            <span v-if="scope.row.openType === 2">{{
              qrCodeTypeName(scope.row.qrCodeType, 2)
            }}</span>
          </template>
        </el-table-column>
        <el-table-column label="客户联系人/群主" min-width="180">
          <template slot-scope="scope">
            <span v-if="scope.row.openType === 1">{{ scope.row.corpUserName }}</span>
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <pagination v-show="tableData.totalCount > 0" :total="tableData.totalCount" :page.sync="tableData.pageIndex"
        :limit.sync="tableData.pageSize" @pagination="paginationFunc" />
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import config from "@/utils/config";
import {
  getBizEnterConfigApi,
  updateEnterConfigApi,
  getCorpGroupQrcodeListApi,
  getContactQrcodeListApi
} from "@/api/wecom";

export default {
  components: { Pagination },
  data () {
    return {
      searchForm: {
        openType: 2,
        qrCodeType: "",
        id: "",
        name: "",
        filterUsed: false
      },
      openTypeDisabled: false,
      qrCodeTypeDisabled: false,
      qrCodeTypeData: [],
      typeData: [
        {
          type: 1,
          name: "联系人二维码"
        },
        {
          type: 2,
          name: "群二维码"
        }
      ],
      codeType: {
        1: [
          {
            qrCodeType: 1,
            qrCodeName: "普通二维码"
          },
          {
            qrCodeType: 2,
            qrCodeName: "企微活码"
          },
          {
            qrCodeType: 3,
            qrCodeName: "标签引流码"
          }
        ],
        2: [
          {
            qrCodeType: 1,
            qrCodeName: "普通二维码"
          },
          {
            qrCodeType: 2,
            qrCodeName: "自动拉群码"
          },
          {
            qrCodeType: 3,
            qrCodeName: "群活码"
          },
          {
            qrCodeType: 4,
            qrCodeName: "标签引流码"
          }
        ]
      },
      tableData: {
        data: [],
        pageIndex: 1,
        pageSize: 10,
        loading: true,
        totalCount: 0
      },
      qrCodeId: "",
      openType: 2,
      o_qrCodeId: "",
      o_openType: 2,
      businessCode: "",
      isSaving: false,
      params: [],
      filterByBusinessCode: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted () {
    this.getMessage();
  },
  methods: {
    getMessage () {
      window.addEventListener("message", e => {
        const { type, data } = e.data;
        if (type === "mp-wecom-open-message") {
          const {
            businessCode,
            businessConfigId,
            openType,
            qrCodeType,
            params,
            filterUsed,
            filterByBusinessCode
          } = data;

          // 业务自定义参数
          if (params !== undefined) {
            this.params = params;
          } else {
            this.params = [];
          }

          // 是否按照businessCode筛选企微二维码列表
          if (filterByBusinessCode !== undefined) {
            this.filterByBusinessCode = filterByBusinessCode;
          } else {
            this.filterByBusinessCode = false;
          }

          // 是否过滤已选择过的二维码
          if (filterUsed !== undefined) {
            this.searchForm.filterUsed = filterUsed;
          } else {
            this.searchForm.filterUsed = false;
          }

          // 限定二维码种类
          if (openType !== undefined) {
            this.searchForm.openType = Number(openType);
            this.openTypeDisabled = true;
          } else {
            this.openTypeDisabled = false;
          }

          // 限定二维码类型
          if (qrCodeType !== undefined) {
            this.searchForm.qrCodeType = Number(qrCodeType);
            this.qrCodeTypeDisabled = true;
          } else {
            this.searchForm.qrCodeType = "";
            this.qrCodeTypeDisabled = false;
          }

          this.businessCode = businessCode;
          if (businessConfigId && businessConfigId != 0) {
            this.getData(businessConfigId);
          } else {
            this.getQrCodeTypeData(this.searchForm.openType);
            this.getList();
          }
        } else if (type === "mp-wecom-confirm-message") {
          if (!this.qrCodeId) {
            this.$message.error("请选择二维码");
          } else if (
            this.o_openType &&
            this.o_qrCodeId &&
            this.o_openType === this.openType &&
            this.o_qrCodeId === this.qrCodeId
          ) {
            this.$message({
              message: "选择的二维码和已有的相同，请重新选择",
              type: "error"
            });
          } else {
            this.saveData();
          }
        }
      });
    },
    handleSearch () {
      this.getList();
    },
    paginationFunc (e) {
      this.tableData.pageIndex = e.page;
      this.tableData.pageSize = e.limit;
      this.getList(false);
    },
    handleChangeQrCodeId (e, row) {
      this.openType = row.openType;
    },
    getQrCodeTypeData (value) {
      this.qrCodeTypeData = this.codeType[value];
    },
    handleChangeType (value) {
      this.getQrCodeTypeData(value);
      this.searchForm.qrCodeType = "";
    },
    qrCodeTypeName (qrCodeType, openType) {
      const result = this.codeType[openType];
      const item = result.find(item => item.qrCodeType === qrCodeType);
      return item ? item.qrCodeName : "";
    },
    async getData (businessConfigId) {
      this.searchForm.qrCodeType = "";
      this.searchForm.id = "";
      this.searchForm.name = "";
      try {
        const res = await getBizEnterConfigApi({
          mallId: this.mallId,
          businessConfigId
        });
        if (res.m === 1 && res.d?.bizCode === 1) {
          if (res.d.data && res.d.data.qrCodeId !== null) {
            const { qrCodeType, qrCodeId, params } = res.d.data;
            const openType = qrCodeType;
            this.openType = openType;
            this.qrCodeId = qrCodeId;
            this.o_openType = openType;
            this.o_qrCodeId = qrCodeId;
            this.searchForm.openType = openType;
            this.searchForm.id = qrCodeId;
            this.params = params || [];
          }
        }
      } catch (e) { }
      this.getQrCodeTypeData(this.searchForm.openType);
      this.getList();
    },
    // 查询列表
    async getList (isFirst = true) {
      if (isFirst) {
        this.tableData = {
          data: [],
          pageIndex: 1,
          pageSize: 10,
          loading: true,
          totalCount: 0
        };
      }

      const params = {
        mallID: this.mallId,
        name: this.searchForm.name,
        qrCodeType: this.searchForm.qrCodeType,
        id: this.searchForm.id,
        filterUsed: this.searchForm.filterUsed,
        pageIndex: this.tableData.pageIndex,
        pageSize: this.tableData.pageSize,
        businessCode: this.filterByBusinessCode ? this.businessCode : 0
      };

      try {
        let res = null;
        if (this.searchForm.openType === 1) {
          // 客户联系人二维码列表
          res = await getContactQrcodeListApi(params);
        } else if (this.searchForm.openType === 2) {
          // 客户群二维码列表
          res = await getCorpGroupQrcodeListApi(params);
        }
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d?.data?.data ? res.d.data.data : [];
          const totalCount = res.d?.data?.totalCount ? res.d.data.totalCount : 0;
          result.forEach(item => {
            item.openType = this.searchForm.openType;
          });
          this.tableData.data = result;
          this.tableData.totalCount = totalCount;

          // 标记选中元素
          if (this.o_qrCodeId && this.o_openType) {
            if (this.o_openType === this.searchForm.openType) {
              if (this.qrCodeId === "") {
                this.qrCodeId = this.o_qrCodeId;
              } else if (this.qrCodeId !== this.o_qrCodeId) {
                this.qrCodeId = "";
              }
            } else {
              this.qrCodeId = "";
            }
          } else {
            if (this.openType !== this.searchForm.openType) {
              this.qrCodeId = "";
              this.openType = this.searchForm.openType;
            }
          }
        } else {
          this.tableData.data = [];
          this.tableData.totalCount = 0;
        }
      } catch { }

      this.tableData.loading = false;
    },
    async saveData () {
      if (this.isSaving) return;
      this.isSaving = true;
      try {
        const res = await updateEnterConfigApi({
          mallId: this.mallId,
          qrCodeId: this.qrCodeId,
          qrCodeType: this.openType,
          businessCode: this.businessCode,
          params: this.params,
          channelIdList: []
        });
        if (res.m === 1 && res.d?.bizCode === 1) {
          this.$message({
            message: "保存成功",
            type: "success"
          });
          // 每次保存都重新生成一个businessConfigId
          window.parent.postMessage(
            {
              type: "mp-wecom-close-message",
              data: {
                businessConfigId: res.d.data,
                qrCodeId: this.qrCodeId
              }
            },
            "*"
          );
        } else {
          this.$message({
            message: "保存失败",
            type: "error"
          });
        }
      } catch { }
      this.isSaving = false;
    },
    handleCreateNew () {
      window.open(`${config.local}a/wecom/community/code/list?mallID=${this.mallId}`, '_blank')
    }
  }
};
</script>
