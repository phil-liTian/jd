<template>
  <div class="lz-pane">
    <el-row :gutter="20">
      <!--部门数据-->
      <el-col :span="6" :xs="24">
        <el-card>
          <div>
            <el-select v-model="params.cityCode" clearable class="w50" placeholder="请选择城市" style="margin:0 4% 20px 0">
              <el-option
                v-for="item in optionsCity"
                :key="item.cityCode"
                :label="item.cityName"
                :value="item.cityCode"
              />
            </el-select>
            <el-select v-model="params.expresswayCode" clearable class="w50" placeholder="请选择道路" style="margin-bottom:20px">
              <el-option
                v-for="item in optionsRoad"
                :key="item.expresswayCode"
                :label="item.expresswayName"
                :value="item.expresswayCode"
              />
            </el-select>
          </div>
          <div class="tree-filter-line">
            <el-input
              v-model.trim="params.serviceArea"
              placeholder="请输入服务区名称"
              clearable
              v-clearEmoij
              maxlength="30"
              prefix-icon="Search"
            />
          </div>
          <div style="display: flex;justify-content: right;margin-bottom: 8px">
            <el-button type="primary" @click="getServiceList">查询</el-button>
            <el-button @click="reset">重置</el-button>
          </div>
          <el-scrollbar :max-height="treeMaxHeight" wrap-class="tree-layout">
            <el-tree
              v-loading="treeLoading"
              ref="serviceTreeRef"
              :data="serviceOptions"
              :props="{ label: 'name', children: 'childNode' }"
              :expand-on-click-node="true"
              :filter-node-method="filterNode"
              highlight-current
              node-key="code"
              @nodeClick="handleNodeClick"
            />
          </el-scrollbar>
        </el-card>
      </el-col>

      <el-col :span="18" :xs="24">
        <el-card class="dept-card">
          <template #header>
            <div class="card-header" v-if="serviceInfo.code !== '' && serviceInfo.code !== undefined">
              <div class="service-name">{{ `${serviceInfo.name }（${serviceInfo.serviceAreaDirection === '1' ? '上行' : '下行' }）`}}</div>
              <div>{{serviceInfo.address}}</div>
            </div>
          </template>

          <el-tabs v-model="active">
            <el-tab-pane name="0" label="基础信息">
              <basic-info v-if="active === '0'" :id="serviceInfo.code" />
            </el-tab-pane>

            <el-tab-pane name="1" label="服务信息">
              <service-area-list v-if="active === '1'" :id="serviceInfo.code" />
            </el-tab-pane>

            <el-tab-pane name="2" label="门店信息">
              <shop-info v-if="active === '2'" :id="serviceInfo.code" />
            </el-tab-pane>
          </el-tabs>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>
<script setup lang="ts">
import BasicInfo from './components/BasicInfo.vue';
import ServiceAreaList from './components/ServiceAreaList.vue';
import DepartEdit from './components/DepartEdit.vue';
import ShopInfo from './components/ShopInfo.vue';

import { getTreeList, allCityList, allExpresswayList } from '@/api/service';

import {
  SysDeptment,
  RListSysDeptment,
  RCrmDepartMentGetOneRespDto,
  CrmDepartMentDeleteReqDto,
} from '@/service/types';

import {
  getCurrentInstance,
  ComponentInternalInstance,
  ref,
  reactive,
  watch,
} from 'vue';

const params = reactive({
  serviceArea: '',
  expresswayCode: '',
  cityCode: '',
});

const optionsCity = ref([]);
const optionsRoad = ref([]);
const { proxy } = getCurrentInstance() as ComponentInternalInstance;

const EMPTY_DEPT = {
  id: '',
  deptType: '0',
  deptId: '',
  deptName: '',
  parentId: '',
};

const treeLoading = ref(false);

const serviceInfo = ref<any>({});
const departEditRef = ref(null);
const deptName = ref('');
const serviceOptions = ref<SysDeptment[]>([]);
const active = ref('7');

const treeMaxHeight = ref('');

onMounted(() => {
  // pageHeight - tree.top - el-card-paddingBottom(20px) lz-pane-paddingBottom(16px) - otherHeight
  treeMaxHeight.value = `calc(100vh - ${50 + (proxy?.$refs.serviceTreeRef as any).$el.getBoundingClientRect().top}px)`;
});

const setTabActive = (pane: {index: string}) => {
  active.value = pane.index;
};

const resetTab = () => {
  if (active.value === '0') { // reload
    active.value = '';
    nextTick(() => {
      active.value = '0';
    });
  } else {
    active.value = '0';
  }
};

/** 通过条件过滤节点  */
const filterNode = (value: any, data: any) => {
  if (!value) return true;
  return data.deptName.indexOf(value) !== -1 || data.deptId.indexOf(value) !== -1;
};

/** 根据名称筛选部门树 */
watch(deptName, (val) => {
  (proxy?.$refs.serviceTreeRef as any).filter(val);
});

/** 节点单击事件 */
function handleNodeClick(node: SysDeptment) {
  console.log('serviceInfo.value', serviceInfo.value);
  if (!Object.hasOwn(node, 'childNode')) {
    serviceInfo.value = node;
    resetTab();
  }
}

/** 查询服务区下拉树结构 */
function getServiceList() {
  treeLoading.value = true;
  getTreeList(params).then((res:any) => {
    if (res.data.errno === 0) {
      serviceOptions.value = res.data.data;
      serviceInfo.value = {};
      active.value = '0';
    }
  }).finally(() => {
    treeLoading.value = false;
  });
}

/** 添加子部门按钮操作 */
const handleAdd = (deptment: SysDeptment) => {
  (departEditRef as any).value.init(deptment, 'create');
};

/** 编辑部门按钮操作 */
const handleDeptUpdate = (deptment: SysDeptment) => {
  (departEditRef as any).value.init(deptment, 'edit');
};

const deptChange = () => {
  getServiceList();
  resetTab();
};

const getCityList = () => {
  allCityList({}).then((res) => {
    if (res.data.errno === 0) {
      optionsCity.value = res.data.data;
    }
  });
};
const getRoadList = () => {
  allExpresswayList({}).then((res) => {
    if (res.data.errno === 0) {
      optionsRoad.value = res.data.data;
    }
  });
};

const reset = (e:any) => {
  params.expresswayCode = '';
  params.cityCode = '';
  params.serviceArea = '';
  getServiceList();
};

onMounted(() => {
  getServiceList();
  getCityList();
  getRoadList();
});
</script>
<style scoped lang="scss">

.tree-filter-line {
  margin-bottom: $gap;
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

.dept-card {

  .card-header {
    .service-name {
      font-weight: bold;
      font-size: 25px;
      margin-bottom: 8px;
    }
  }

  .oper-line {
    margin-bottom: 20px;
  }
}

.dialog-form {
  .form-item-content {
    width: 400px;
  }

  .address-layout {
    width: 100%;
    display: flex;
    flex-direction: column;
    .map-wrap {
      position: relative;
      .map-container {
        width: 400px;
        height: 400px;
      }
    }
  }
}

.w50{
  width: 48%;
  min-width: 120px;
}
</style>
