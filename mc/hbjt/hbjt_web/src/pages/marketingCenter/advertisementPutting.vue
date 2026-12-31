<template>
  <div class="lz-pane">
    <el-row :gutter="20">
      <el-col :span="6" :xs="24">
        <el-card>
          <!--          <div class="tree-filter-line">
            <el-input
              v-clearEmoij
              v-model.trim="serviceArea"
              placeholder="请输入服务区/门店名称"
              clearable
              maxlength="30"
              prefix-icon="Search"
            />
            <div style="width: 20px" />
            <el-button @click="resetInput">重置</el-button>
          </div>-->
          <el-scrollbar max-height="500px" wrap-class="tree-layout">
            <el-tree
              v-loading="treeLoading"
              ref="serviceTreeRef"
              :data="serviceOptions"
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              :filter-node-method="filterNode"
              highlight-current
              accordion
              node-key="code"
              @nodeClick="handleNodeClick"
            />
          </el-scrollbar>
        </el-card>
      </el-col>
      <el-col :span="18" :xs="24">
        <el-scrollbar class="list-show-body" v-loading="allDataLoading" v-show="!showNoneData">
          <div class="list-show-body-row" :style="{ boxShadow: `var(--el-box-shadow-lighter)` }" v-for="item in putInList">
            <div class="show-body-row-font">{{item[0].putTargetName}}</div>
            <div class="body-row-list">
              <div
                v-for="(it, idx) in item"
                class="row-detail"
                :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                <el-image
                  style="width: 100%; max-height: 100%"
                  :src="it.advertisingImgUrl"
                  :zoom-rate="1.2"
                  :preview-src-list="[it.advertisingImgUrl]"
                  :initial-index="4"
                  fit="cover"
                />
                <el-button
                  size="small"
                  :icon="ArrowLeftBold"
                  @click="sortList(1, it)"
                  class="button-left button-style pst-abs"
                  :disabled="idx === 0"
                  v-debounce
                  circle />
                <el-button
                  size="small"
                  :icon="ArrowRightBold"
                  @click="sortList(2, it)"
                  class="button-right button-style pst-abs"
                  :disabled="idx + 1 === item.length"
                  v-debounce
                  circle />
                <div class="bottom-hint pst-abs">{{timeCalculate(it.effectiveEndTime)}}</div>
              </div>
              <div
                v-if="item.length < 6"
                @click="addAdvertising(item)"
                class="row-detail"
                :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                <Plus class="pst-abs icon-plus" style="width: 3em; height: 3em; margin-right: 8px" />
              </div>
            </div>
          </div>
        </el-scrollbar>
        <el-scrollbar class="list-show-body" v-loading="allDataLoading" v-show="showNoneData">
          <div class="list-show-body-row" :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
            <div class="show-body-row-font">{{serviceInfo.name}}</div>
            <div class="body-row-list">
              <div
                @click="addAdvertising([], serviceInfo.id)"
                class="row-detail"
                :style="{ boxShadow: `var(--el-box-shadow-lighter)` }">
                <Plus class="pst-abs icon-plus" style="width: 3em; height: 3em; margin-right: 8px" />
              </div>
            </div>
          </div>
        </el-scrollbar>
        <div style="display: flex;justify-content: flex-end;margin-top: 20px;padding-right:25px;box-sizing:border-box;width: 100%">
          <el-button @click="goBack">返回</el-button>
        </div>
      </el-col>
    </el-row>
    <lz-dialog style="width: 800px" title="选择广告" v-model="dialogFormTable">
      <el-table
        ref="multipleTableRef"
        :data="tableData"
        height="400"
        @selection-change="handleSelectionChange"
        v-loading="listLoading"
      >
        <el-table-column align="center" type="selection" :selectable="selectableIndex" width="30" />
        <el-table-column align="center" label="广告ID" width="120" prop="id" />
        <el-table-column align="center" label="广告标题" width="120" prop="advertisingTitle" />
        <el-table-column align="center" label="广告图片" width="120" prop="id">
          <template #default="scope">
            <el-image style="width: 50px; height: 50px" :src="scope.row.advertisingImgUrl" fit />
          </template>
        </el-table-column>
        <el-table-column align="center" label="生效状态" width="120" prop="id">
          <template #default="scope">{{ filterRow(scope.row.effectiveEndTime)}}</template>
        </el-table-column>
        <el-table-column align="center" property="name" label="链接" width="120" prop="advertisingSkipUrl" />
      </el-table>
      <pagination
        :total="queryParams.total"
        v-model:current-page="queryParams.pageNo"
        v-model:page-size="queryParams.pageSize"
        @pagination="getTableData" />
      <div class="dialog-footer">
        <slot name="footer" />
        <el-button type="primary" v-debounce @click="putIn">确认</el-button>
        <el-button @click="dialogFormTable = false">取消</el-button>
      </div>
    </lz-dialog>
  </div>
</template>
<script setup lang="ts">
import { ArrowLeftBold, ArrowRightBold, Bottom } from '@element-plus/icons-vue';
import { getList, saveOrUpdate, del, shopTreeList, saveAdvertisingPut, ortBy, getPutList, getALLDataList, getDiyPutList, savePutOne } from '@/api/advertisingManagement';
import { ElMessage } from 'element-plus';
import { closePage } from '@/components/tagNav';

import {
  SysDeptment,
} from '@/service/types';

import {
  getCurrentInstance,
  ComponentInternalInstance,
  ref,
  reactive,
  watch,
} from 'vue';
import { useRouter } from 'vue-router';
import { isArray } from 'lodash';

const serviceArea = ref('');
const params = reactive<any>({
  expresswayCode: '',
  cityCode: '',
  serviceArea: '',
});
const tableData = reactive([]);
const allDataLoading = ref(false);
const putInList = ref([]);
const { proxy } = getCurrentInstance() as ComponentInternalInstance;
const dialogFormTable = ref(false);
const treeLoading = ref(false);
const serviceInfo = ref<any>({});
const departEditRef = ref(null);
const deptName = ref('');
const serviceOptions = ref<any>([]);
const listLoading = ref(false);
const queryParams = reactive({
  pageNo: 1,
  pageSize: 20,
  advertisingTitle: '',
  status: 1,
  total: 0,
});
const checkList = reactive<any>([]);
const putInRow = ref<any>({});
const query = ref<any>({
  putType: '',
  putTargetId: '',
  putTargetName: '',
});
const serviceTreeRef = ref<InstanceType<typeof ElTree>>();
const showNoneData = ref(false);
const tempRow = reactive([]);

const filterRow = (val:any) => {
  const newDate = new Date().getTime();
  const selectDate = new Date(val).getTime();
  if (newDate > selectDate) {
    return '已过期';
  }
  return '已生效';
};
/** 通过条件过滤节点  */
const filterNode = (value: any, data: any) => {
  if (!value) return true;
  return data.searchStr.indexOf(value) !== -1;
};
const getElderName = (list:[], str:string) => {
  if (list.length > 0) {
    list.forEach((item:any) => {
      item.searchStr = str + item.name;
      if (isArray(item.childNode) && item.childNode.length > 0) {
        getElderName(item.childNode, item.searchStr);
      }
    });
  }
};

/** 查询服务区下拉树结构 */
function getServiceList() {
  treeLoading.value = true;
  shopTreeList(params).then((res:any) => {
    if (res.data.errno === 0) {
      serviceOptions.value = res.data.data;
      serviceOptions.value.unshift({
        id: 'all',
        name: '全部广告',
        type: 'all',
        childNode: null,
      });
      serviceOptions.value.forEach((item:any, index:number) => {
        if (item.type === 3) {
          serviceOptions.value.splice(index, 1);
        }
      });
      /* getDiyPutList({}).then((res1) => {
        if (res1.data.errno === 0) {
          serviceOptions.value.push(
            ...res1.data.data.map((item:any) => ({
              id: item.id,
              name: item.pageName,
              type: 5,
              childNode: null,
            })),
          );
          console.log('serviceOptions.value1', serviceOptions.value);
          getElderName(serviceOptions.value, '');
          console.log('serviceOptions.value2', serviceOptions.value);
        }
      }); */
      serviceInfo.value = {};
    }
  }).finally(() => {
    treeLoading.value = false;
  });
}

/** 添加子部门按钮操作 */
const handleAdd = (deptment: SysDeptment) => {
  (departEditRef as any).value.init(deptment, 'create');
};
const getALLData = () => {
  allDataLoading.value = true;
  getALLDataList(query.value).then((res) => {
    if (res.data.errno === 0) {
      putInList.value = res.data.data;
      showNoneData.value = Object.keys(putInList.value).length <= 0;
    }
  }).finally(() => {
    allDataLoading.value = false;
  });
};
const reset = (e:any) => {
  params.expresswayCode = '';
  params.cityCode = '';
  params.serviceArea = '';
};
const getTableData = () => {
  listLoading.value = true;
  getList(queryParams)
    .then((response:any) => {
      tableData.length = 0;
      tableData.push(...response.data.data.records);
      queryParams.total = response.data.data.total;
      listLoading.value = false;
    })
    .catch(() => {
      tableData.length = 0;
      queryParams.total = 0;
      listLoading.value = false;
    });
};
const handleSelectionChange = (row:any) => {
  checkList.length = 0;
  checkList.push(...row);
};
const selectableIndex = (row: any, index: number) => {
  if (!tempRow.some((item:any) => item.advertisingId === row.id)) {
    return checkList.length < 1 || checkList[0].id === row.id;
  }
  return false;
};
const addAdvertising = (row:any) => {
  tableData.length = 0;
  checkList.length = 0;
  dialogFormTable.value = true;
  tempRow.length = 0;
  if (row.length === 0) {
    putInRow.value = {
      putType: serviceInfo.value.type,
      putTargetId: serviceInfo.value.id,
      putTargetName: serviceInfo.value.name,
    };
  } else {
    putInRow.value = row[0];
    tempRow.push(...row);
  }
  getTableData();
};
const putIn = () => {
  if (checkList.length === 0) {
    ElMessage.warning('请选择广告');
  } else {
    savePutOne({
      advertisingId: checkList[0].id, // 广告id
      putType: putInRow.value.putType, // 投放类型(1：小程序首页，2：小程序商城页，3：服务区，4：门店，5：自定义页面)
      putTargetId: putInRow.value.putTargetId, // 投放目标id
      putTargetName: putInRow.value.putTargetName, // 投放目标名称
    }).then((res) => {
      if (res.data.errno === 0) {
        dialogFormTable.value = false;
        getALLData();
        ElMessage.success('投放成功!');
      }
    }).catch((res) => {
      ElMessage.error(res.data.errmsg);
    });
  }
};
const sortList = (sortType:any, item:any) => {
  ortBy({
    sortType,
    putType: item.putType,
    putTargetId: item.putTargetId,
    advertisingId: item.advertisingId,
  }).then((res) => {
    if (res.data.errno === 0) {
      getALLData();
    }
  });
};
/** 节点单击事件 */
const handleNodeClick = (node: any) => {
  if (!Object.hasOwn(node, 'childNode') || node.childNode === null) {
    serviceInfo.value = node;
    query.value.putTargetName = '';
    if (node.type === 'all' && node.id === 'all') {
      query.value.putType = '';
      query.value.putTargetId = '';
    } else {
      query.value.putType = node.type;
      query.value.putTargetId = node.id;
    }

    getALLData();
  }
};
const timeCalculate = (val:string) => {
  const reDate = /\d{4}-\d{1,2}-\d{1,2} /;
  const s1 = new Date();
  const s2 = new Date(val);
  const ms = s2.getTime() - s1.getTime();
  if (ms < 0) return 0;
  return Math.floor(ms / 1000 / 60 / 60) <= 72 ? `${Math.floor(ms / 1000 / 60 / 60)}小时后过期` : '';
};
const $router = useRouter();
const goBack = () => {
  closePage($router.push({ path: '/marketingCenter/advertisingManagement' }));
};
const resetInput = () => {
  serviceArea.value = '';
};

watch(serviceArea, (val) => {
  serviceTreeRef.value!.filter(val);
});
onMounted(() => {
  Object.keys(query.value).forEach((key:any) => {
    query.value[key] = '';
  });
  getServiceList();
  getALLData();
});
</script>

<style scoped lang="scss">
.lz-pane{
  height: 100%;
}
.tree-filter-line {
  margin-bottom: $gap;
  display: flex;
  align-items: center;
  .reset-btn{
    margin-left: 20rpx;
  }
}

.tree-layout {

  .el-tree-node__content {
    overflow: hidden;
  }

  .tree-item-line {
    overflow: hidden;
    flex-shrink: 1;
    flex-grow: 1;
    display: flex;
    flex-flow: row nowrap;
    padding: 4px 0;
    align-items: center;
    justify-content: space-between;

    .service-name-icon {
      display: inline-block;
      flex-shrink: 1;
      overflow: hidden;
      text-overflow: ellipsis;

      img {
        margin-right: 4px;
      }

    }
    .more-btn {
      flex-grow: 0;
      flex-shrink: 0;
    }
  }
}

.w50{
  width: 48%;
  min-width: 120px;
}

.list-show-body-row{
  width: auto;
  height: 280px;
  box-sizing: border-box;
  padding: 10px;

  .body-row-list{
    padding: 20px 20px;
    display: flex;
    overflow-x: scroll;
    display: -webkit-box;
    cursor: pointer;
    .row-detail{
      position: relative;
      margin-right: 20px;
      width: 200px;
      height: 180px;
      background-size: 100%;
      background-repeat: no-repeat;
      background-size: 100%;
      display: flex;
      align-items: center;
      justify-content: center;
      .pst-abs{
        position: absolute;
      }
      .button-style{
        top: calc(50% - 15px);
        width: 30px;
        height: 30px;
        background: rgba(255,255,255,0.6);
        color: #24292f;
        border:none;
      }
      .button-left{
        left: 10px;
      }
      .button-right{
        right: 10px;
      }
      .bottom-hint{
        bottom: 10px;
        color: #F56C6C;
        right: 10px;
      }
    }
    .icon-plus{
      top: 50%;
      left: 50%;
      transform: translate(-50%,-50%);
    }

  }
  .body-row-list::-webkit-scrollbar{
    height: 8px;
  }
  .body-row-list::-webkit-scrollbar-thumb{
    background-color: #DDDEE0;
    border-radius: 3px;
    cursor: pointer;
  }
  margin-bottom: 30px;
  .show-body-row-font{
    font-size: 20px;
    font-weight: 700;
  }
}
.list-show-body{
  height: calc(100vh - 205px);
  padding: 0 20px;
  :deep(.el-scrollbar__view) {
    padding: 10px;
  }
}
:deep(.el-table__header-wrapper .cell .el-checkbox__inner){ display: none; }
</style>
