// 测试脚本：验证在 Node.js 环境中插件可以正常工作
// 这个脚本应该在 Node.js 环境中运行

console.log("测试 Node.js 环境...");

try {
  // 导入插件
  const { qiankun } = await import("./dist/index.es.js");

  // 调用插件函数 - 在 Node.js 环境中应该不会抛出错误
  const plugin = qiankun("test-app");

  console.log("✅ 测试成功：在 Node.js 环境中插件正常工作");
  console.log("插件名称:", plugin.name);
} catch (error) {
  console.log("❌ 测试失败：在 Node.js 环境中抛出了错误");
  console.log("错误信息:", error.message);
}
