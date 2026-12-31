<template>
  <div class="function-permission" v-loading="loading">
    <div class="function-permission__title">功能权限</div>

    <div class="function-permission__table">
      <!-- 表头 -->
      <div class="function-permission__header">
        <div class="function-permission__th">
          <el-checkbox
            :model-value="allChecked"
            :indeterminate="allIndeterminate"
            @change="onToggleAll"
          />
          <span class="function-permission__th-text">功能分类</span>
        </div>
        <div class="function-permission__th">一级分类</div>
        <div class="function-permission__th">二级分类及以上</div>
      </div>

      <!-- 分组（平台/系统） -->
      <div
        v-for="platform in data"
        :key="platform.id"
        class="function-permission__group"
      >
        <div class="function-permission__grid">
          <!-- 第一列：功能分类（合并行） -->
          <div
            class="function-permission__cell function-permission__col1"
            :style="{ gridRow: 'span ' + getRowSpan(platform) }"
          >
            <el-checkbox
              :model-value="isChecked(platform.id)"
              :indeterminate="isIndeterminate(platform)"
              @change="val => onToggle(platform, val)"
            />
            <span class="function-permission__label">{{ platform.label }}</span>
          </div>

          <!-- 第二列 & 第三列 -->
          <template v-if="platform.children && platform.children.length">
            <template v-for="module in platform.children" :key="module.id">
              <!-- 二列：一级分类 -->
              <div class="function-permission__cell function-permission__col2">
                <el-checkbox
                  :model-value="isChecked(module.id)"
                  :indeterminate="isIndeterminate(module)"
                  @change="val => onToggle(module, val)"
                />
                <span class="function-permission__label">{{ module.label }}</span>
              </div>

              <!-- 三列：二级及以上（递归渲染） -->
              <div class="function-permission__cell function-permission__col3">
                <div class="function-permission__inline-list">
                  <template v-for="child in module.children || []" :key="child.id">
                    <div class="function-permission__inline-item w100">
                      <el-checkbox
                        :model-value="isChecked(child.id)"
                        :indeterminate="isIndeterminate(child)"
                        @change="val => onToggle(child, val)"
                      />
                      <span
                        class="function-permission__label"
                        :class="{ 'is-disabled': child?.disabled }"
                      >
                        {{ child.label }}
                      </span>
                    </div>
                    <!-- 递归渲染子节点 -->
                    <template v-if="child.permissions && child.permissions.length">
                      <template v-for="grandchild in child.permissions" :key="grandchild.id">
                        <div
                          :class="['function-permission__inline-item', grandchild.children?.length ? 'w100' : ''] "
                          style="margin-left: 24px;"
                        >
                          <el-checkbox
                            :model-value="isChecked(grandchild.id)"
                            :indeterminate="isIndeterminate(grandchild)"
                            @change="val => onToggle(grandchild, val)"
                          />
                          <span
                            class="function-permission__label"
                            :class="{ 'is-disabled': grandchild?.disabled }"
                          >
                            {{ grandchild.label }}
                          </span>
                          <el-tooltip
                            v-if="grandchild?.menuPath"
                            :content="grandchild.menuPath"
                            placement="top"
                          >
                            <span class="function-permission__chip">
                              联动勾选
                            </span>
                          </el-tooltip>
                        </div>
                        <!-- 继续递归更深层级 -->
                        <div style="display: flex; flex-wrap: wrap;" v-if="grandchild.children && grandchild.children.length">
                          <template v-for="item in grandchild.children" :key="item.id">
                            <div
                              class="function-permission__inline-item"
                              style="margin-left: 48px;"
                            >
                              <el-checkbox
                                :model-value="isChecked(item.id)"
                                :indeterminate="isIndeterminate(item)"
                                @change="val => onToggle(item, val)"
                              />
                              <span
                                class="function-permission__label"
                                :class="{ 'is-disabled': item?.disabled }"
                              >
                                {{ item.label }}
                              </span>
                              <el-tooltip
                                v-if="item?.menuPath"
                                :content="item.menuPath"
                                placement="top"
                              >
                                <span class="function-permission__chip">
                                  联动勾选
                                </span>
                              </el-tooltip>
                            </div>
                          </template>
                        </div>
                      </template>
                    </template>
                  </template>
                </div>
              </div>
            </template>
          </template>

          <!-- 无子项兜底 -->
          <template v-else>
            <div class="function-permission__cell function-permission__col2"></div>
            <div class="function-permission__cell function-permission__col3"></div>
          </template>
        </div>
      </div>
    </div>

    
    <!-- 保存按钮 -->
    <div class="function-permission__footer">
      <el-button type="primary" @click="handleSave" :loading="saving">
        保存
      </el-button>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { ElMessage } from 'element-plus';
import { requestGetMenuPermissionTree, requestSaveFunctionPermission, requestGetPermissionsByRoleId } from '@/apis/role/function';
import { fetchAndTransformMenuPermissions } from './function-permission.utils';

// 加载状态
const loading = ref(false);

// 接收父组件传递的属性
const props = defineProps({
  roleId: {
    type: Number,
    required: true
  }
});

// 原始静态数据作为后备
import { treeData as staticTreeData } from './function-permission.config';

const data = ref([]);
const saving = ref(false);

// 加载菜单权限数据
const loadMenuPermissions = async () => {
  loading.value = true;
  try {
    // 优先使用接口数据
    const apiData = await fetchAndTransformMenuPermissions(requestGetMenuPermissionTree);
    if (apiData && apiData.length > 0) {
      console.log('apiData', apiData);
      
      data.value = apiData;
    } else {
      // 接口无数据时使用静态数据
      console.warn('接口未返回有效数据');
      // data.value = staticTreeData;
    }
  } catch (error) {
    console.error('加载菜单权限数据失败:', error);
    // 出错时使用静态数据
    data.value = staticTreeData;
  } finally {
    loading.value = false;
  }
};

// 加载角色已有权限
const loadRolePermissions = async () => {
  try {
    const res = await requestGetPermissionsByRoleId(props.roleId);
    
    // 将返回的权限ID添加到选中集合
    if (res.data) {
      const { permissionIds = [], appIds = [], menuIds = [] } = res.data;
      
      // 合并所有ID到 checkedIds
      permissionIds.forEach(id => checkedIds.value.add(id));
      appIds.forEach(id => checkedIds.value.add(`${id}`));
      menuIds.forEach(id => checkedIds.value.add(`${id}`));
      
      console.log('已加载角色权限:', { permissionIds, appIds, menuIds });
    }
  } catch (error) {
    console.error('加载角色权限失败:', error);
  }
};

// 组件挂载时加载数据
onMounted(async () => {
  // 先加载菜单权限树
  await loadMenuPermissions();
  
  // 重新构建节点映射（因为数据已经加载）
  buildMaps(data.value);
  
  // 再加载角色已有权限
  await loadRolePermissions();
});

// 选中集合（存储所有被选中的节点id）
const checkedIds = ref(new Set());

// 建立节点与父子关系索引
const nodeMap = new Map();
const parentMap = new Map();

const buildMaps = (nodes, parent = null) => {
  if (!Array.isArray(nodes)) return;
  nodes.forEach((n) => {
    nodeMap.set(n.id, n);
    if (parent) parentMap.set(n.id, parent.id);
    if (n.children && n.children.length) {
      buildMaps(n.children, n);
    }
  });
};
buildMaps(data.value);

// 获取节点含自身的所有后代id
const getDescendantIds = (node) => {
  const ids = [node.id];
  if (node.children && node.children.length) {
    node.children.forEach((c) => {
      ids.push(...getDescendantIds(c));
    });
  }
  return ids;
};

// 获取节点（不含自身）的所有后代id
const getDescendantIdsExcludingSelf = (node) => {
  const ids = [];
  if (node.children && node.children.length) {
    node.children.forEach((c) => {
      ids.push(...getDescendantIds(c));
    });
  }
  return ids;
};

const isChecked = (id) => checkedIds.value.has(id);

// 父级半选态
const isIndeterminate = (node) => {
  const descIds = getDescendantIdsExcludingSelf(node);
  if (!descIds.length) return false;
  const checkedCount = descIds.filter((i) => checkedIds.value.has(i)).length;
  return checkedCount > 0 && checkedCount < descIds.length;
};

// 切换节点选中（联动全量后代，并向上更新父级状态）
const onToggle = (node, val) => {
  const ids = getDescendantIds(node);
  if (val) {
    ids.forEach((i) => checkedIds.value.add(i));
  } else {
    ids.forEach((i) => checkedIds.value.delete(i));
  }

  // 向上更新父级的选中与半选态（通过是否全选/全不选驱动）
  let pId = parentMap.get(node.id);
  while (pId) {
    const pNode = nodeMap.get(pId);
    const desc = getDescendantIdsExcludingSelf(pNode);
    const any = desc.some((i) => checkedIds.value.has(i));
    const all = desc.length > 0 && desc.every((i) => checkedIds.value.has(i));

    if (all) {
      checkedIds.value.add(pId);
    } else if (!any) {
      checkedIds.value.delete(pId);
    } else {
      // 半选由 isIndeterminate 计算，不写入集合
      checkedIds.value.delete(pId);
    }
    pId = parentMap.get(pId);
  }
};

// 全选/全不选
const allIds = computed(() => {
  const ids = [];
  data.value.forEach((n) => ids.push(...getDescendantIds(n)));
  return ids;
});
const allChecked = computed(() =>
  allIds.value.length > 0 && allIds.value.every((i) => checkedIds.value.has(i))
);
const allIndeterminate = computed(() => {
  const count = allIds.value.filter((i) => checkedIds.value.has(i)).length;
  return count > 0 && count < allIds.value.length;
});
const onToggleAll = (val) => {
  if (val) {
    allIds.value.forEach((i) => checkedIds.value.add(i));
  } else {
    checkedIds.value.clear();
  }
};

// 计算首列需要"合并"的行数
const getRowSpan = (node) => {
  if (!node || !node.children || !node.children.length) return 1;
  return node.children.length;
};

// 保存功能权限
const handleSave = async () => {
  try {
    saving.value = true;
    
    // 将选中的ID按前缀分类
    const appIds = [];
    const menuIds = [];
    const permissionIds = [];
    console.log('checkedIds', checkedIds);
    
    
    checkedIds.value.forEach(id => {
      const idStr = String(id);
      if (idStr.startsWith('app')) {
        appIds.push(idStr);
      } else if (idStr.startsWith('m')) {
        menuIds.push(idStr);
      } else {
        permissionIds.push(Number(idStr));
      }
    });
    
    // 调用保存接口
    await requestSaveFunctionPermission({
      roleId: props.roleId,
      appIds,
      menuIds,
      permissionIds
    });
    
    ElMessage.success('保存成功');
  } catch (error) {
    console.error('保存失败:', error);
  } finally {
    saving.value = false;
  }
};
</script>

<style lang="less" scoped>
.function-permission {
  margin: 20px;
  min-width: calc(100% - 40px);

  &__title {
    margin-bottom: 20px;
    color: #303133;
    font-size: 18px;
    font-weight: 500;
  }

  &__table {
    height: calc(100vh - 280px);
    border: 1px solid #dcdfe6;
    border-bottom: none;
    border-radius: 4px;
    overflow-y: auto;
  }

  &__header {
    display: grid;
    grid-template-columns: 240px 240px 1fr;
    align-items: center;
    height: 47px;
    color: #444;
    border-bottom: 1px solid #dcdfe6;
    background: #fff;

    > .function-permission__th:nth-child(1),
    > .function-permission__th:nth-child(2) {
      border-right: 1px solid #dcdfe6;
      height: 100%;
    }
  }

  &__th {
    display: flex;
    align-items: center;
    padding-left: 20px;

    .el-checkbox {
      margin-right: 8px;
    }
  }

  &__group {
    /* 分组之间以网格容器划分 */
    &:not(:last-child) {
      /* 留给每行的下边框统一由cell绘制 */
    // border-bottom: 1px solid #dcdfe6;

    }
  }

  &__grid {
    display: grid;
    grid-template-columns: 240px 240px 1fr;
    grid-auto-rows: minmax(48px, auto);
    align-items: center;
  }

  &__cell {
    display: flex;
    align-items: center;
    min-height: 48px;
    height: 100%;
    padding-left: 20px;

    .el-checkbox {
      margin-right: 8px;
    }
  }

  &__col1 {
    background: #fff;
    border-right: 1px solid #dcdfe6;
    border-bottom: 1px solid #dcdfe6;
  }
  &__col2 {
    border-bottom: 1px solid #dcdfe6;
  }

  &__col3 {
    border-left: 1px solid #dcdfe6;
    border-bottom: 1px solid #dcdfe6;
  }

  &__label {
    color: #303133;
    user-select: none;

    &:hover {
      color: #409eff;
    }

    &.is-disabled {
      color: #f59e0b;
    }
  }

  &__inline-list {
    display: flex;
    // flex-direction: column;
    gap: 8px;
    flex-wrap: wrap;
    padding: 6px 0;
  }

  &__inline-item {
    display: flex;
    align-items: center;
    min-height: 32px;

    &.w100 {
      width: 100%;
    }
  }

  &__chip {
    display: inline-flex;
    align-items: center;
    height: 22px;
    padding: 0 8px;
    margin-left: 8px;
    font-size: 12px;
    color: #909399;
    background: #f5f7fa;
    border: 1px solid #ebeef5;
    border-radius: 12px;
    line-height: 22px;
    white-space: nowrap;
  }

  &__footer {
    position: fixed;
    right: 0;
    bottom: 0;
    left: 292px;
    padding: 16px 24px;
    background: #fff;
    border-top: 1px solid #dcdfe6;
    text-align: right;
    z-index: 100;
  }
}
</style>
