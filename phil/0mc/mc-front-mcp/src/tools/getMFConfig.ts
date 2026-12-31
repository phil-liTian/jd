import { z } from "zod";
import { MFConfig } from "../data/MF.data.js";
import fs from "fs";
import path from "path";

/**
 * 读取MF文件夹中的组件配置文件
 */
async function readMFComponentFiles(): Promise<Record<string, any>> {
  const mfDir = path.join(process.cwd(), "src", "tools", "MF");
  const components: Record<string, any> = {};

  try {
    // 确保MF目录存在
    if (!fs.existsSync(mfDir)) {
      return components;
    }

    // 读取MF目录下的所有文件
    const files = fs.readdirSync(mfDir);

    for (const file of files) {
      const filePath = path.join(mfDir, file);
      const stat = fs.statSync(filePath);

      // 只处理文件，不处理子目录
      if (stat.isFile()) {
        const ext = path.extname(file);
        const basename = path.basename(file, ext);

        try {
          if (ext === ".json") {
            // JSON配置文件
            const content = fs.readFileSync(filePath, "utf-8");
            components[basename] = JSON.parse(content);
          } else if (ext === ".md") {
            // Markdown文档文件
            const content = fs.readFileSync(filePath, "utf-8");
            components[basename] = {
              type: "documentation",
              content: content,
              format: "markdown",
            };
          }
        } catch (error) {
          console.error(`解析文件 ${file} 失败:`, error);
        }
      }
    }
  } catch (error) {
    console.error("读取MF文件夹失败:", error);
  }

  return components;
}

/**
 * 智能匹配组件配置
 */
function findComponentConfig(
  components: Record<string, any>,
  name: string
): any {
  // 精确匹配
  if (components[name]) {
    return components[name];
  }

  // 模糊匹配 - 基于关键词
  const keywords = name.toLowerCase().split(/[\s-_]/);
  const candidates: Array<{ name: string; config: any; score: number }> = [];

  for (const [componentName, config] of Object.entries(components)) {
    const componentNameLower = componentName.toLowerCase();
    let score = 0;

    // 关键词匹配
    for (const keyword of keywords) {
      if (componentNameLower.includes(keyword)) {
        score += 1;
      }
    }

    // 类型匹配
    if (
      config.type &&
      keywords.some((k) => config.type.toLowerCase().includes(k))
    ) {
      score += 2;
    }

    if (score > 0) {
      candidates.push({ name: componentName, config, score });
    }
  }

  // 返回最高分的匹配
  if (candidates.length > 0) {
    candidates.sort((a, b) => b.score - a.score);
    return candidates[0].config;
  }

  return null;
}

export function registerMFTools(server) {
  server.registerTool(
    "MFTools",
    {
      title: "MFTools",
      description:
        "查询MF组件配置、生成组件代码、提供组件使用指导。支持动态读取MF文件夹中的配置文件，智能匹配组件类型，生成对应的Vue组件代码和使用文档。",
      inputSchema: {
        name: z
          .string()
          .describe("组件名称或关键词，例如: table, form, searchTable"),
        action: z
          .enum(["config", "guide", "code"])
          .default("code")
          .describe(
            "操作类型: config-获取配置, guide-生成使用指导, code-生成完整代码"
          ),
      },
    },
    async ({ name, action, framework }) => {
      try {
        // 读取MF文件夹中的组件配置
        const fileComponents = await readMFComponentFiles();

        // 合并硬编码配置和文件配置
        const allComponents = {
          ...MFConfig,
          ...fileComponents,
        };

        // 智能匹配组件
        const matchedConfig = findComponentConfig(allComponents, name);

        if (!matchedConfig) {
          return {
            content: [
              {
                type: "text",
                text: `❌ 未找到组件 "${name}" 的配置\n\n可用组件: ${Object.keys(
                  allComponents
                ).join(", ")}`,
              },
            ],
          };
        }

        let result = "";

        switch (action) {
          case "config":
            result = `✅ 组件配置: ${name}\n\n\`\`\`json\n${JSON.stringify(
              matchedConfig,
              null,
              2
            )}\n\`\`\``;
            break;

          case "code":
            result = generateCompleteCode(matchedConfig, name);
            break;

          default:
            result = JSON.stringify(matchedConfig, null, 2);
        }

        return {
          content: [
            {
              type: "text",
              text: result,
            },
          ],
        };
      } catch (error) {
        return {
          content: [
            {
              type: "text",
              text: `❌ 处理失败: ${error}`,
            },
          ],
        };
      }
    }
  );
}

/**
 * 生成完整的组件代码
 */
function generateCompleteCode(config: any, name: string): string {
  let code = "";

  if (config.type === "table" || name.includes("table")) {
    code = generateTableComponent(config);
  } else if (config.type === "form" || name.includes("form")) {
    code = generateFormComponent(config);
  } else {
    code = `// 组件: ${name}\n// 配置: ${JSON.stringify(config, null, 2)}`;
  }

  return code;
}

/**
 * 生成表格组件代码
 */
function generateTableComponent(config: any): string {
  const columns = config.columns || config.tableColumns || [];
  const formConfig = config.formConfig || {};

  // 默认的列配置
  const defaultColumns = [
    { prop: "id", label: "ID", width: 80 },
    { prop: "name", label: "名称", width: 120 },
    { prop: "email", label: "邮箱" },
    { prop: "status", label: "状态", width: 100 },
    {
      prop: "action",
      label: "操作",
      width: 150,
      list: [
        { label: "查看", type: "primary", key: "view" },
        { label: "编辑", type: "success", key: "edit" },
        { label: "删除", type: "danger", key: "delete" },
      ],
    },
  ];

  // 默认的搜索表单配置
  const defaultFormConfig = {
    type: "search",
    schemas: [
      {
        label: "名称",
        prop: "name",
        component: "input",
        componentProps: {
          placeholder: "请输入名称",
        },
      },
      {
        label: "状态",
        prop: "status",
        component: "select",
        componentProps: {
          options: [
            { label: "全部", value: "" },
            { label: "活跃", value: "活跃" },
            { label: "禁用", value: "禁用" },
          ],
        },
      },
    ],
  };

  const finalColumns = columns.length > 0 ? columns : defaultColumns;
  const finalFormConfig =
    Object.keys(formConfig).length > 0 ? formConfig : defaultFormConfig;

  const code = `<template>
  <div class="table-container">
    <JDTable
      :columns="columns"
      :data="tableData"
      :form-config="formConfig"
      @register="handleRegister"
      @view="handleView"
      @edit="handleEdit"
      @delete="handleDelete"
    />
  </div>
</template>

<script setup>
import { ref } from "vue";
import { JDTable, useTable } from "@/components/jd-table";

// 表格列配置
const columns = ref(${JSON.stringify(finalColumns, null, 2)});

// 表格数据
const tableData = ref([
  { id: 1, name: "张三", email: "zhang@example.com", status: "活跃" },
  { id: 2, name: "李四", email: "li@example.com", status: "禁用" },
  { id: 3, name: "王五", email: "wang@example.com", status: "活跃" },
  { id: 4, name: "赵六", email: "zhao@example.com", status: "活跃" }
]);

// 搜索表单配置
const formConfig = ref(${JSON.stringify(finalFormConfig, null, 2)});

// 注册表格实例
const [register, { reload }] = useTable();

// 表格实例注册处理
const handleRegister = (tableInstance) => {
  register(tableInstance);
  console.log("表格实例已注册:", tableInstance);
};

// 操作按钮事件处理
const handleView = (row) => {
  console.log("查看行数据:", row);
  // TODO: 实现查看逻辑
};

const handleEdit = (row) => {
  console.log("编辑行数据:", row);
  // TODO: 实现编辑逻辑
};

const handleDelete = (row) => {
  console.log("删除行数据:", row);
  // TODO: 实现删除逻辑
  // 示例：删除确认
  if (confirm(\`确认删除 \${row.name} 吗？\`)) {
    console.log("执行删除操作");
    // 重新加载表格数据
    reload();
  }
};

// 示例：使用API获取数据
const fetchData = async (params) => {
  try {
    const response = await fetch("/api/users/list", {
      method: "POST",
      headers: {
        "Content-Type": "application/json"
      },
      body: JSON.stringify(params)
    });
    const result = await response.json();
    return result;
  } catch (error) {
    console.error("获取数据失败:", error);
    return { list: [], total: 0 };
  }
};

// 示例：搜索前处理
const handleBeforeFetch = (params) => {
  console.log("搜索参数:", params);
  // 可以在这里对参数进行处理
  return params;
};

// 示例：数据后处理
const handleAfterFetch = (data) => {
  console.log("获取到的数据:", data);
  // 可以在这里对数据进行处理
  return data;
};

// 重新加载表格数据的方法
const reloadTable = () => {
  reload();
};

</script>

<style scoped>

</style>

<!--
使用说明：
1. 这是一个基于 JDTable 组件的完整使用示例
2. 包含了表格列配置、搜索表单配置、数据绑定和事件处理
3. 支持查看、编辑、删除等操作
4. 可以通过修改 columns 和 formConfig 来定制表格功能
5. 支持使用 API 获取数据（示例中的 fetchData 方法）

组件特性：
- 🔍 内置搜索表单
- 📊 自动分页处理
- ⚡ 配置驱动开发
- 🎯 操作按钮支持
- 📱 响应式设计

更多配置选项请参考 JDTable 组件文档。
-->`;

  return code;
}

/**
 * 生成表单组件代码
 */
function generateFormComponent(config: any) {
  const schemas = config.schemas || config.formFields || [];

  let code = "";

  code = `TODO`;

  return code;
}
