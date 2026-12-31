<template>
  <div class="common-selector-container">
    <!-- 面包屑导航 开始 -->
    <div class="breadcrumb" v-if="breadcrumb.length > 0">
      <span v-for="(item, index) in breadcrumb" :key="item.id"
            class="breadcrumb-item"
            @click="handleBreadcrumbClick(item, index)">
        {{ item.name }}
        <span v-if="index < breadcrumb.length - 1" class="breadcrumb-separator">/</span>
      </span>
    </div>
    <!-- 面包屑导航 结束 -->

    <!-- 组织项目列表 开始 -->
    <ul v-show="organizationList.length > 0" class="organization-list">
      <li v-for="item in organizationList" :key="item.id" class="organization-item">
              <!-- 集团项（顶级节点，点击进入下级） -->
              <div v-if="item.type === 1" class="organization-node" :class="{ 'node-not-drillable': !item.hasChild }" @click="handleOrganizationClick(item)">

                <div class="common-checkbox" v-if="!isSingleSelectMode">
                  <el-checkbox
                    :model-value="selectedProjectIds.map(String).includes(String(item[valueField]))"
                    @click.stop
                    @change="(checked) => handleCheckboxChange(item[valueField], checked)"
                    :value="item[valueField]"
                  >
                    <!-- <el-icon class="project-icon"><Document /></el-icon> -->

                  </el-checkbox>

                  <img :src="item.logo || 'https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png'" alt="" srcset="" />
                  <span class="project-name">{{ item.name }}</span>

                  <el-icon v-if="item.hasChild" class="arrow-icon"><ArrowRightBold /></el-icon>
                </div>

                <div class="common-radio" v-else>
                  <el-radio
                    v-if="isSingleSelectMode"
                    v-model="selectedProjectId"
                    @click.stop
                    :value="item[valueField]"
                    class="project-radio"
                  >
                    <!-- <el-icon class="project-icon"><Document /></el-icon> -->

                  </el-radio>

                  <img :src="item.logo || 'https://i1.mallcoo.cn/sp_mall/8966y800-2282-497e-8d1a-bdf1ba8190d9.png'" alt="" srcset="">
                  <span class="project-name">{{ item.name }}</span>
                  <el-icon v-if="item.hasChild" class="arrow-icon"><ArrowRightBold /></el-icon>
                </div>
              </div>

              <!-- 项目组（type === 2）：不可选中，点击仅可下钻查看下级 -->
              <div v-else-if="item.type === 2" class="organization-node" :class="{ 'node-not-drillable': !item.hasChild }" @click="handleOrganizationClick(item)">

                <div class="common-checkbox">
                  <img src="https://i1.mallcoo.cn/sp_mall/8d6eyd8f-d6f4-4ff0-9989-5cdaa528dfed.png" alt="" srcset="" />
                  <span class="project-name">{{ item.name }}</span>

                  <el-icon v-if="item.hasChild" class="arrow-icon"><ArrowRightBold /></el-icon>
                </div>
              </div>

              <!-- 项目项 -->
              <div v-else-if="item.type === 3" class="project-node" @click="handleProjectSelect(item)">
                <el-radio
                  v-if="isSingleSelectMode"
                  v-model="selectedProjectId"
                  :value="item[valueField]"
                  class="project-radio"
                >
                  <!-- <el-icon class="project-icon"><Document /></el-icon> -->
                  <img src="https://i1.mallcoo.cn/sp_mall/8966y800-2282-497e-8d1a-bdf1ba8190d9.png" alt="" srcset="">
                  <span class="project-name">{{ item.name }}</span>
                </el-radio>

                <el-checkbox
                  v-else
                  :model-value="selectedProjectIds.map(String).includes(String(item[valueField]))"
                  @change="(checked) => handleCheckboxChange(item[valueField], checked)"
                  :value="item[valueField]"
                  class="project-checkbox"
                >
                  <!-- <el-icon class="project-icon"><Document /></el-icon> -->
                   <img src="https://i1.mallcoo.cn/sp_mall/8966y800-2282-497e-8d1a-bdf1ba8190d9.png" alt="" srcset="">
                  <span class="project-name">{{ item.name }}</span>
                  <!-- {{ item[valueField] }} -->
                </el-checkbox>
              </div>

      </li>
    </ul>
    <!-- 组织项目列表 结束 -->

    <!-- 暂无数据提示 开始 -->
    <div v-if="hasListLoaded && !listLoading && organizationList.length === 0" class="empty-data">
      <el-empty description="暂无数据" :image-size="100" />
    </div>
    <!-- 暂无数据提示 结束 -->
  </div>
</template>

<script setup lang="ts">
import crmOrganizationApi, { requestGetAllNormalMallGroup, requestGetNamesByIds } from '@/api/crm/index';
import { ArrowRightBold } from '@element-plus/icons-vue'
import { onMounted, ref, computed, watch } from 'vue';
import { debounce } from '@/utils/debounce';
import type { SelectorType } from './jd-project-selector.vue';

// 项目数据类型定义
interface Project {
  id: number | string;
  name: string;
  businessId: number;
  logo?: string;
}

// 定义组件属性
const props = defineProps({
  // 初始选中的项目ID（单选模式）
  modelValue: {
    type: [Number, String],
    default: 0
  },
  // 初始选中的项目ID列表（多选模式）
  modelValueList: {
    type: Array as () => (number | string)[],
    default: () => []
  },
  // 选择模式：single 单选，multiple 多选
  selectMode: {
    type: String as () => 'single' | 'multiple',
    default: 'single'
  },
  // 是否强制多选模式（如组织架构）
  forceMultiple: {
    type: Boolean,
    default: false
  },
  selectorType: {
    type: String as () => SelectorType,
    default: 'projectGroup'
  },
  keyword: {
    type: String,
    default: ''
  },
  // 组织ID：传入时直接以该集团为根加载其下级项目组，不传时默认展示全部集团
  organizationId: {
    type: Number as () => number | undefined,
    default: undefined
  },
  // 只可选集团：仅展示全部集团列表且不允许继续下钻
  onlyGroup: {
    type: Boolean,
    default: false
  },
  // 项目ID：传入时以该项目为根加载其下级商户
  projectId: {
    type: Number as () => number | undefined,
    default: undefined
  },
  queryProject: {
    type: Boolean,
    default: false
  },
  // 绑定值使用的字段：'id' 或 'businessId'，由父组件 resolvedValueField 传入
  valueField: {
    type: String as () => 'id' | 'businessId',
    required: true
  }
});

// 定义组件事件
const emit = defineEmits([
  'update:modelValue',
  'update:modelValueList',
  'change'
]);

const organizationList = ref<any>([]);
const allOrganizationList = ref<any>([]);
// 顶层集团列表（多集团模式下作为默认展示），与面包屑的"集团"项共用
const mallGroupList = ref<any[]>([]);
// 标记是否处于"全部集团"列表态：true 时面包屑显示"全部集团"，点击下级集团进入其子节点
const isAllMallGroupMode = ref<boolean>(true);

const breadcrumb = ref<{ id: string, name: string }[]>([]);
const selectedProjectId = ref<number | string>(props.modelValue);
const selectedProjectIds = ref<(number | string)[]>(props.modelValueList.map(v => String(v)));

// 列表加载状态（用于控制暂无数据提示的展示时机）
const listLoading = ref<boolean>(false);
// 是否已完成过至少一次列表请求
const hasListLoaded = ref<boolean>(false);

// 搜索相关状态
const isSearching = ref<boolean>(false);
const searchResults = ref<any[]>([]);

// 监听单选选中项目变化
watch(
  () => selectedProjectId.value,
  (newVal) => {
    console.log('newVal', newVal);

    emit('update:modelValue', newVal);
    emit('change', newVal);
  }
);

// 监听多选选中项目变化
watch(
  () => selectedProjectIds.value,
  (newVal) => {
    emit('update:modelValueList', newVal);
    emit('change', newVal);
  }
);

// 监听外部 modelValueList 变化（编辑回显 / 父组件同步预选项）
// 弹窗打开后父组件会先调用 getProjectListByIds 再触发 fetchConfirmedItemsByNames，
// 此处把外部最新值同步到内部，避免复选框未勾选。
watch(
  () => props.modelValueList,
  (newVal) => {
    const incoming = Array.isArray(newVal) ? newVal.map(v => String(v)) : [];
    const incomingKey = incoming.sort().join('|');
    const currentKey = selectedProjectIds.value.map(v => String(v)).sort().join('|');
    if (incomingKey === currentKey) return;
    selectedProjectIds.value = incoming;
  },
  { deep: true }
);

// 监听外部 modelValue 变化（单选）
watch(
  () => props.modelValue,
  (newVal) => {
    selectedProjectId.value = newVal;
  }
);

// 计算属性：是否指定了根节点（指定后直接展示该节点的下级列表，不再展示"全部集团"）
const isFixedOrganizationMode = computed<boolean>(
  () => !!props.organizationId || !!props.projectId
);

// 固定根节点模式下，面包屑顶部常驻的「全部」哨兵项：
// 点击后回到根节点（项目/集团）的完整下级列表，便于下钻后返回上级
const ROOT_BREADCRUMB_ITEM = { id: '__root__', name: '全部' };

// 固定根模式下根节点自身的完整名称路径（如 "天下客1"）与主键 ID 链，
// 下钻场景下面包屑只包含下钻节点，需要用该前缀补全节点相对路径（如 天下客1/测试节点111/东鼓道）
const rootNamePathPrefix = ref<string>('');
const rootIdPathPrefix = ref<string>('');

/**
 * 查询固定根节点（organizationId / projectId 为业务 ID）自身的完整路径，
 * 作为列表拼接 organizationStr / relatedId 时的前缀
 */
async function fetchRootNodePath() {
  if (!isFixedOrganizationMode.value || !rootNodeId.value) return;
  try {
    const res: any = await requestGetNamesByIds({ businessIds: [Number(rootNodeId.value)] });
    const list: any[] = Array.isArray(res?.data) ? res.data : [];
    const rootNode = list[0];
    if (rootNode) {
      rootNamePathPrefix.value = rootNode.organizationStr || rootNode.name || '';
      rootIdPathPrefix.value = rootNode.id ? String(rootNode.id) : '';
    }
  } catch (error) {
    console.error('获取根节点路径失败:', error);
  }
}

// 计算属性：根节点 ID（organizationId 优先，其次 projectId）
const rootNodeId = computed<number | undefined>(
  () => props.organizationId || props.projectId
);

// 计算属性：当前场景下任意层级节点均可选（onlyGroup 选集团、projectId 选商户）
const isAnyTypeSelectable = computed<boolean>(
  // 组织架构模式下集团/项目节点均可勾选，不做 type === 3 限制；
  // 但项目组（type === 2）仅支持下钻查看，不可选中（见下方 selectedProject / selectedItems 的过滤）
  () => props.onlyGroup || !!props.projectId || props.selectorType === 'organization'
);

// 计算属性：是否为单选模式
const isSingleSelectMode = computed<boolean>(() => {
  // 强制多选模式或组织架构强制多选
  if (props.forceMultiple) {
    return false;
  }
  return props.selectMode === 'single';
});

// 计算属性：当前选中的项目（单选）
const selectedProject = computed<Project | undefined>(() => {
  return organizationList.value.find(
    item =>
      item[props.valueField] === selectedProjectId.value &&
      // 项目组（type === 2）不可选中，仅可在任意可选场景下匹配其余类型
      (isAnyTypeSelectable.value || item.type === 3) &&
      item.type !== 2
  );
});

// 计算属性：当前选中的项目列表（多选）
const selectedItems = computed<Project[]>(() => {
  if (isSingleSelectMode.value) {
    return selectedProject.value ? [selectedProject.value] : [];
  }
  return organizationList.value.filter(item =>
    // 项目组（type === 2）不可选中，仅可在任意可选场景下匹配其余类型
    (isAnyTypeSelectable.value || item.type === 3) &&
    item.type !== 2 &&
    selectedProjectIds.value.map(String).includes(String(item[props.valueField]))
  );
});

// 计算属性：是否有选中项
const hasSelection = computed<boolean>(() => {
  if (isSingleSelectMode.value) {
    return !!selectedProjectId.value;
  }
  return selectedProjectIds.value.length > 0;
});

/**
 * 规范化 ID：将 string 类型的 id 尽量转为 number，便于后续接口调用
 */
function normalizeId(id: any): number | string {
  if (id === null || id === undefined || id === '') return id;
  if (typeof id === 'string') {
    const num = Number(id);
    return isNaN(num) ? id : num;
  }
  return id;
}

/**
 * 获取全部正常状态的集团，作为默认展示列表
 */
async function getAllNormalMallGroup() {
  listLoading.value = true;
  try {
    const res: any = await requestGetAllNormalMallGroup();
    if (res) {
      const list = (res || []).map((item: any) => {
        const id = normalizeId(item.id);
        return {
          ...item,
          id,
          // 集团接口可能不返回 businessId，兜底使用 id，
          // 保证 valueField 为 businessId 时左侧勾选与右侧已选能正确匹配
          businessId: item.businessId ?? id,
          name: item.name,
          logo: item.logo || '',
          type: 1, // 集团
          // onlyGroup 模式下集团为叶子节点，不允许继续下钻
          hasChild: !props.onlyGroup,
          organizationStr: item.name,
          relatedId: String(item.id)
        };
      });
      mallGroupList.value = list;
      organizationList.value = list;
      // 合并到累计列表并按 businessId 去重，供父组件读取已选项的完整数据
      const combinedData = allOrganizationList.value.concat(list);
      allOrganizationList.value = combinedData.filter((item, index, self) =>
        index === self.findIndex(t => t.businessId === item.businessId)
      );
      isAllMallGroupMode.value = true;
      // 面包屑默认仅展示"全部集团"
      breadcrumb.value = [{ id: '__all__', name: '全部集团' }];
    }
  } catch (error) {
    console.error('获取全部集团列表失败:', error);
    organizationList.value = [];
  } finally {
    listLoading.value = false;
    hasListLoaded.value = true;
  }
}

async function getOrganizationList(parentId: number | string, keyword: string = '', idType: 'id' | 'businessId' = 'id') {
  listLoading.value = true;
  try {
    const res: any = await crmOrganizationApi.requestGetOrganizationListByParentId(parentId as number, keyword, props.queryProject, idType);
    if ( res.data ) {
      const list = res.data.map((item: any) => {
        const id = normalizeId(item.id);
        // 拼接路径时跳过 "全部集团"/"全部" 哨兵项，避免在选中区域展示
        const breadcrumbPath = breadcrumb.value
          .filter(b => b.id !== '__all__' && b.id !== '__root__')
          .map(breadcrumbItem => breadcrumbItem.name)
          .join('/');
        const breadcrumbIds = breadcrumb.value
          .filter(b => b.id !== '__all__' && b.id !== '__root__')
          .map(breadcrumbItem => breadcrumbItem.id)
          .join('/');
        return {
          ...item,
          id,
          // 固定根模式下前置根节点自身的完整路径，补齐如 "天下客1/测试节点111/东鼓道"
          organizationStr: [rootNamePathPrefix.value, breadcrumbPath, item.name]
            .filter(Boolean)
            .join('/'),
          relatedId: [rootIdPathPrefix.value, breadcrumbIds, item.id]
            .filter(Boolean)
            .join('/')
        };
      });
      organizationList.value = list;

      // 合并新数据并进行ID去重
      const combinedData = allOrganizationList.value.concat(list);
      const uniqueData = combinedData.filter((item, index, self) =>
        index === self.findIndex(t => t.businessId === item.businessId)
      );
      allOrganizationList.value = uniqueData;
    }
  } catch (error) {
    console.error('获取组织架构列表失败:', error);
    organizationList.value = [];
  } finally {
    listLoading.value = false;
    hasListLoaded.value = true;
  }
}

const handleBreadcrumbClick = (item, index: number) => {
  breadcrumb.value = breadcrumb.value.slice(0, index + 1);

  // 点击"全部集团"面包屑，回到多集团列表
  if (item.id === '__all__') {
    isAllMallGroupMode.value = true;
    organizationList.value = mallGroupList.value;
    return;
  }

  // 点击固定根模式下的「全部」面包屑，回到根节点的完整下级列表
  if (item.id === '__root__') {
    isAllMallGroupMode.value = false;
    if (rootNodeId.value !== undefined) {
      getOrganizationList(rootNodeId.value, '', 'businessId');
    }
    return;
  }

  isAllMallGroupMode.value = false;
  getOrganizationList(item.id);
}

const handleOrganizationClick = (item: any) => {
  // 只可选集团场景：禁止下钻
  if (props.onlyGroup) return;

  if ( !item.hasChild ) return

  // 集团节点：标记进入该集团的下级
  if (item.type === 1) {
    isAllMallGroupMode.value = false;
    breadcrumb.value = isFixedOrganizationMode.value
      ? [
          { ...ROOT_BREADCRUMB_ITEM },
          { id: String(item.id), name: item.name }
        ]
      : [
          { id: '__all__', name: '全部集团' },
          { id: String(item.id), name: item.name }
        ];
  } else {
    breadcrumb.value.push({ id: String(item.id), name: item.name });
  }

  getOrganizationList(item.id);
}

const handleProjectSelect = (item: any) => {
  // 项目选择事件处理
  console.log('项目被选中:', item);
}

// 处理复选框变化
const handleCheckboxChange = (projectId: number | string, checked: boolean) => {
  const strId = String(projectId);
  if (checked) {
    // 选中时添加到数组
    if (!selectedProjectIds.value.includes(strId)) {
      selectedProjectIds.value = [...selectedProjectIds.value, strId];
    }
    emit('update:modelValueList', selectedProjectIds.value);
  } else {
    // 取消选中时从数组移除
    selectedProjectIds.value = selectedProjectIds.value.filter(id => String(id) !== strId);
    emit('update:modelValueList', selectedProjectIds.value);
  }
}

// 方法：清空选中项
const clearSelection = () => {
  if (isSingleSelectMode.value) {
    selectedProjectId.value = 0;
  } else {
    selectedProjectIds.value = [];
  }
};

// 方法：移除单个选中项（多选模式）
const removeItem = (projectId: number | string) => {

  if (isSingleSelectMode.value) {
    selectedProjectId.value = 0;
    emit('update:modelValue', 0);

  } else {
    const strId = String(projectId);
    const hasItem = selectedProjectIds.value.some(id => String(id) === strId);
    if (hasItem) {
      selectedProjectIds.value = selectedProjectIds.value.filter(id => String(id) !== strId);
      emit('update:modelValueList', selectedProjectIds.value);
    }
  }
};

const setAllOrganizationList = (list: any[]) => {

  const combinedData = allOrganizationList.value.concat(list);
  const uniqueData = combinedData.filter((item, index, self) =>
    index === self.findIndex(t => t.businessId === item.businessId)
  );

  allOrganizationList.value = uniqueData
}

/**
 * 仅替换 organizationList（不修改面包屑），用于编辑回显但无 path 的场景
 * 同时合并到 allOrganizationList，保持数据一致性
 */
const setOrganizationListOnly = (list: any[]) => {
  if (!Array.isArray(list)) return;
  organizationList.value = list;
  const combinedData = allOrganizationList.value.concat(list);
  allOrganizationList.value = combinedData.filter((item, index, self) =>
    index === self.findIndex(t => t.businessId === item.businessId)
  );
};

/**
 * 编辑回显：根据预选项的归属路径直接定位面包屑并加载该层级子节点
 * breadcrumbList: [{id, name}]，不含 "__all__" 哨兵
 * parentId: 该层级的父节点 ID，用于调用 getOrganizationList 加载子节点列表
 * list: 直接渲染的子节点数据（若已加载可传，避免重复请求）
 */
const setBreadcrumbAndList = (breadcrumbList: { id: string | number, name: string }[], parentId: string | number, list?: any[]) => {
  breadcrumb.value = [
    // 固定根模式下展示「全部」哨兵项，非固定模式展示"全部集团"哨兵项
    ...(isFixedOrganizationMode.value
      ? [{ ...ROOT_BREADCRUMB_ITEM }]
      : [{ id: '__all__', name: '全部集团' }]),
    ...breadcrumbList.map(b => ({ id: String(b.id), name: b.name }))
  ];
  isAllMallGroupMode.value = false;
  if (Array.isArray(list)) {
    organizationList.value = list;
    // 合并到 allOrganizationList，保持去重
    const combinedData = allOrganizationList.value.concat(list);
    allOrganizationList.value = combinedData.filter((item, index, self) =>
      index === self.findIndex(t => t.businessId === item.businessId)
    );
  } else if (parentId !== undefined && parentId !== null && parentId !== '') {
    // 异步加载子节点
    getOrganizationList(parentId as number);
  }
};

// 暴露方法给父组件
defineExpose({
  clearSelection,
  removeItem,
  hasSelection,
  selectedProject,
  selectedItems,
  organizationList: allOrganizationList,
  setAllOrganizationList,
  // 暴露供父组件触发按 parentId 加载子节点 & 同步面包屑
  getOrganizationList,
  setBreadcrumbAndList,
  setOrganizationListOnly,
});

// 监听搜索关键词变化，实现防抖搜索
const debouncedSearch = debounce(async (keyword: string) => {
  try {
    isSearching.value = true;

    // 在所有已加载的组织中进行本地搜索
    if (isAllMallGroupMode.value) {
      // 全部集团态：在 mallGroupList 内本地过滤
      const kw = keyword.toLowerCase();
      organizationList.value = mallGroupList.value.filter(g =>
        (g.name || '').toLowerCase().includes(kw)
      );
    } else {
      // 优先用面包屑末级节点 ID（组织主键 ID）；
      // 「全部」哨兵或面包屑为空时，回退到父组件 organizationId / projectId（业务 ID，按 businessId 查询）
      const lastBreadcrumbId = breadcrumb.value[breadcrumb.value.length - 1]?.id;
      const effectiveParentId =
        lastBreadcrumbId && lastBreadcrumbId !== '__root__'
          ? lastBreadcrumbId
          : rootNodeId.value;
      getOrganizationList(
        effectiveParentId as number,
        keyword,
        lastBreadcrumbId && lastBreadcrumbId !== '__root__' ? 'id' : 'businessId'
      );
    }

  } catch (error) {
    console.error('搜索组织架构失败:', error);
    searchResults.value = [];
    organizationList.value = [];
  } finally {
    isSearching.value = false;
  }
}, 500);

// 监听搜索关键词变化
watch(
  () => props.keyword,
  (newKeyword) => {
    debouncedSearch(newKeyword);
  }
);

onMounted(async () => {
  if (props.organizationId) {
    // 指定了根集团：直接调用 /organization/v2/getListByParentId 加载该集团下的项目组
    // 父组件传入的 organizationId 为业务 ID（如路径中的 groupId），需按 businessId 查询
    isAllMallGroupMode.value = false;
    // 顶部常驻「全部」入口，便于下钻后返回当前集团的完整下级列表
    breadcrumb.value = [{ ...ROOT_BREADCRUMB_ITEM }];
    // 先获取根集团自身的完整路径作为前缀，再加载下级列表
    await fetchRootNodePath();
    getOrganizationList(props.organizationId, '', 'businessId');
    return;
  }
  if (props.projectId) {
    // 指定了根项目：加载该项目下的商户列表（projectId 同样为业务 ID）
    isAllMallGroupMode.value = false;
    // 顶部常驻「全部」入口，便于点击项目组下钻后返回当前项目的所有商户
    breadcrumb.value = [{ ...ROOT_BREADCRUMB_ITEM }];
    // 先获取根项目自身的完整路径作为前缀，再加载商户列表
    await fetchRootNodePath();
    getOrganizationList(props.projectId, '', 'businessId');
    return;
  }
  // 默认进入多集团模式：调用 /mallGroup/getAllNormal 获取全部集团并展示
  // onlyGroup 场景同样展示全部集团，只是集团节点不可下钻
  getAllNormalMallGroup();
})
</script>

<style scoped lang='less'>

</style>

<style lang='less'>
/* ==========================================================================
   面包屑导航样式
   ========================================================================== */
.breadcrumb {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  padding-left: 10px;
  margin-bottom: 4px;
  font-size: 12px;
  color: #606266;
  row-gap: 4px;

  .breadcrumb-item {
    display: flex;
    align-items: center;
    cursor: pointer;
    transition: color 0.2s;

    &:hover {
      color: #409eff;
    }

    &:last-child {
      color: #303133;
      font-weight: 500;
      cursor: default;
    }
  }

  .breadcrumb-separator {
    margin: 0 8px;
    color: #c0c4cc;
  }
}

/* ==========================================================================
   通用选择器容器样式
   ========================================================================== */
.common-selector-container {
  display: flex;
  flex-direction: column;
  height: calc(100% - 100px);
  overflow: hidden;
}

/* ==========================================================================
   暂无数据提示样式
   ========================================================================== */
.empty-data {
  display: flex;
  flex: 1;
  align-items: center;
  justify-content: center;
  min-height: 0;
}

/* ==========================================================================
   组织项目列表样式
   ========================================================================== */
.organization-list {
  margin: 0;
  padding: 0;
  list-style: none;
  flex: 1;
  min-height: 0;
  overflow-y: auto;
  overflow-x: hidden;
  max-width: 300px;


  .el-checkbox__label {
    display: flex;
    align-items: center;

    img {
      display: inline-block;
      width: 20px;
      height: 20px;
      margin-right: 10px;
    }
  }

  .organization-item {
    margin-bottom: 4px;
    border-radius: 4px;
    padding: 0 10px;
    transition: background-color 0.2s;

    &:hover {
      background-color: #f5f7fa;
    }
  }

  /* 组织节点样式 */
  .organization-node {
    display: flex;
    align-items: center;
    justify-content: space-between;
    cursor: pointer;
    // height: 28px;
    width: 100%;

    /* 不可下钻节点（如只可选集团场景）：去掉点击态指针 */
    &.node-not-drillable {
      cursor: default;
    }

    .node-name {
      font-size: 14px;
      color: #303133;
    }

    .arrow-icon {
      margin-left: auto;
      color: #c0c4cc;
      transition: transform 0.2s;
      font-size: 16px;
    }

    .common-checkbox, .common-radio {
      display: flex;
      align-items: center;
      width: 100%;
      min-width: 0;

      .project-radio {
        display: flex;
      }

      .el-checkbox__label {
        display: flex;
        align-items: center;
        flex: 1;
        min-width: 0;

        .arrow-icon {
          margin-left: auto;
        }
      }

      img {
        width: 20px;
        height: 20px;
        margin-right: 10px;
        flex-shrink: 0;
      }

      .project-name {
        flex: 1;
        min-width: 0;
        // 直接换行展示，不再溢出隐藏
        word-break: break-all;
      }

    }

  }

  /* 项目节点样式 */
  .project-node,
  .organization-node {
    display: flex;
    align-items: center;
    min-height: 28px;
    cursor: pointer;

    .project-radio {
      margin-right: 0px;
      &:hover {
        background: transparent;
      }
      .el-radio__label {
        display: flex;
        align-items: center;
        width: 100%;
        min-width: 0;

        img {
          display: inline-block;
          width: 20px;
          height: 20px;
          margin-right: 10px;
          flex-shrink: 0;
        }

        .project-name {
          flex: 1;
          min-width: 0;
          // 直接换行展示
          word-break: break-all;
        }
      }
    }

    .project-checkbox {
      width: 100%;
      min-width: 0;
      &:hover {
        background-color: transparent;
      }

      .el-checkbox__label {
        width: 100%;
        min-width: 0;
      }

      .project-name {
        // 直接换行展示
        word-break: break-all;
        // display: inline-block;
        // vertical-align: middle;
      }
    }

    .project-icon {
      margin-right: 8px;
      color: #409eff;
      font-size: 16px;
    }

    .project-name {
      font-size: 14px;
      // color: #303133;
      // 直接换行展示
      word-break: break-all;
    }
  }
}
</style>