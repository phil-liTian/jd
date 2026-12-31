<template>
  <el-dialog
    v-model="visible"
    title="日志对比"
    width="1200px"
    :close-on-click-modal="false"
    :append-to-body="true"
    :destroy-on-close="true"
    @close="handleClose"
    class="el-dialog-compare"
  >
    <el-form v-if="currentRow">
      <el-row class="mg-b-20">
        <el-col :span="12">
          <span class="el-coltitle">操作人：</span>
          <span>{{ currentRow.operator }}</span>
        </el-col>
        <el-col :span="12">
          <span class="el-coltitle">IP地址：</span>
          <span>{{ currentRow.ipAddress }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="12">
          <span class="el-coltitle">操作类型：</span>
          <span>{{ operationTypeMap[currentRow.operationType] }}</span>
        </el-col>
        <el-col :span="12">
          <span class="el-coltitle">操作模块：</span>
          <span>{{ operationModuleMap[currentRow.operationModule] }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">操作对象ID：</span>
          <span>{{ currentRow.targetId }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">操作描述：</span>
          <span>{{ currentRow.operationDesc }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24">
          <span class="el-coltitle">创建时间：</span>
          <span>{{ currentRow.createTime }}</span>
        </el-col>
      </el-row>
      <div class="split-line"></div>
      <el-row class="mg-b-20">
        <el-tabs v-model="activeTabName" class="my-tab" style="width: 100%;">
          <el-tab-pane label="对比结果" name="first">
            <el-col :span="24" class="box-shadow">
              <CodeDiff
                v-if="currentLog && currentLog !== previousLog"
                :old-string="JSON.stringify(JSON.parse(previousLog || '{}'), null, 4)"
                :new-string="JSON.stringify(JSON.parse(currentLog || '{}'), null, 4)"
                language="json"
                :context="1000"
                :render-nothing-when-empty="false"
                :is-show-no-change="false"
                output-format="side-by-side"
                theme="light"
                filename="oldValue.json"
                new-filename="newValue.json"
              />
              <pre v-else>暂无数据</pre>
            </el-col>
          </el-tab-pane>
          <el-tab-pane label="【新】" name="second">
            <el-col :span="24">
              <div>
                <pre
                  v-if="currentLog"
                  class="line-numbers"
                ><code class="language-json">{{ JSON.stringify(JSON.parse(currentLog || '{}'), null, 4) }}</code></pre>
                <template v-else>暂无数据</template>
              </div>
            </el-col>
          </el-tab-pane>
          <el-tab-pane label="【旧】" name="third">
            <el-col :span="24">
              <div>
                <pre
                  v-if="previousLog"
                  class="line-numbers"
                ><code class="language-json">{{ JSON.stringify(JSON.parse(previousLog || '{}'), null, 4) }}</code></pre>
                <template v-else>暂无数据</template>
              </div>
            </el-col>
          </el-tab-pane>
        </el-tabs>
      </el-row>
    </el-form>

    <template #footer>
      <el-button round @click="handleClose">关闭</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
  import { ref, nextTick } from 'vue';
  import { CodeDiff } from 'v-code-diff';
  import Prism from 'prismjs';

  // 操作类型映射
  const operationTypeMap: Record<string, string> = {
    CREATE: '创建',
    UPDATE: '更新',
    DELETE: '删除',
    EXPORT: '导出',
  };

  // 操作模块映射
  const operationModuleMap: Record<string, string> = {
    STRATEGY: '策略',
    RULE_GROUP: '规则组',
    PROJECT_CONFIG: '项目配置',
    EXTERNAL_CALL_RULE: '外部调用规则',
    DISPOSITION_RESULT: '处置结果',
    USER_PROFILE: '用户画像',
  };

  defineOptions({
    name: 'OplogDiffDetail',
    components: { CodeDiff },
  });

  // 弹窗显示状态
  const visible = ref(false);

  // 加载状态
  const currentRow = ref({});

  // 当前日志
  const currentLog = ref(null);

  // 上一次日志
  const previousLog = ref(null);

  // 当前激活的标签页
  const activeTabName = ref<string>('first');

  // 显示弹窗
  const show = async (row: any) => {
    currentRow.value = row;
    currentLog.value = row.newValue || null;
    previousLog.value = row.oldValue || null;
    visible.value = true;

    nextTick(() => {
      Prism.highlightAll();
    });
  };

  // 关闭弹窗
  const handleClose = () => {
    visible.value = false;
    currentLog.value = null;
    previousLog.value = null;
  };

  // 暴露方法
  defineExpose({
    show,
  });
</script>

<style lang="scss">
  .el-dialog {
    &.el-dialog-compare {
      .el-dialog__body {
        max-height: 70vh;
        overflow-y: auto;
      }
    }
  }
</style>

<style scoped lang="scss">
  .el-coltitle {
    color: #666;
    font-size: 14px;
    font-weight: 700;
    text-align: left;
    line-height: 20px;
  }

  .split-line {
    margin: 0px 0px 5px 0px;
    padding-top: 20px;
    border-top: 1px solid #e4e7ed;
  }

  .mg-b-20 {
    margin-bottom: 20px;
  }
</style>
