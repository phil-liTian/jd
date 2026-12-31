<template>
  <div class="lz-pane">
    <el-row :gutter="20">
      <!--部门数据-->
      <el-col :span="6" :xs="24">
        <el-card>
          <div class="tree-filter-line">
            <el-input
              v-clearEmoij
              v-model.trim="params.serviceArea"
              placeholder="请输入部门名称"
              clearable
              maxlength="30"
              prefix-icon="Search"
            />
          </div>
          <!--          <div style="display: flex;justify-content: right;margin-bottom: 8px">-->
          <!--            <el-button @click="reset">重置</el-button>-->
          <!--            <el-button type="primary" @click="getServiceList">搜索</el-button>-->
          <!--          </div>-->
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
              @nodeClick="handleNodeClick"
            />
          </el-scrollbar>
        </el-card>
      </el-col>

      <el-col :span="18" :xs="24">
        <el-card class="dept-card">
          <template #header>
            <div class="card-header" v-if="serviceInfo.code !== '' && serviceInfo.code !== undefined">
              <div class="service-name">{{ serviceInfo.name }}</div>
              <div>{{serviceInfo.address}}</div>
            </div>
          </template>

          <el-tabs v-model="active">
            <el-tab-pane name="0" label="基本信息">
              <basic-info v-if="active === '0'" :serviceInfo="serviceInfo" />
            </el-tab-pane>

            <!--            <el-tab-pane name="1" label="服务信息">-->
            <!--              <service-area-list v-if="active === '1'" :id="serviceInfo.code" />-->
            <!--            </el-tab-pane>-->

            <!--            <el-tab-pane name="2" label="门店信息">-->
            <!--              <shop-info v-if="active === '2'" :id="serviceInfo.code" />-->
            <!--            </el-tab-pane>-->
          </el-tabs>
        </el-card>
      </el-col>
    </el-row>
  </div>
</template>
<script setup lang="ts">
import BasicInfo from './components/BasicInfo.vue';
import { treeList } from '@/api/department';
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

const params = reactive({
  serviceArea: '',
  expresswayCode: '',
  cityCode: '',
});
const { proxy } = getCurrentInstance() as ComponentInternalInstance;
const treeLoading = ref(false);
const serviceInfo = ref<any>({});
const departEditRef = ref(null);
const deptName = ref('');
const serviceOptions = ref<SysDeptment[]>([]);
const active = ref('7');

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
  return data.name.includes(value) || data.code === value;
};
/** 节点单击事件 */
function handleNodeClick(node: SysDeptment) {
  console.log('serviceInfo.value', serviceInfo.value);
  serviceInfo.value = node;
  resetTab();
}
/** 查询服务区下拉树结构 */
function getServiceList() {
  treeLoading.value = true;
  treeList(params).then((res:any) => {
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
const reset = (e:any) => {
  params.expresswayCode = '';
  params.cityCode = '';
  params.serviceArea = '';
};
const serviceTreeRef = ref<InstanceType<typeof ElTree>>();

watch(params, (val) => {
  serviceTreeRef.value!.filter(val.serviceArea);
});
onMounted(() => {
  getServiceList();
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
