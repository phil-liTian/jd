// 测试脚本：模拟浏览器环境中使用插件
// 这个脚本应该在 Node.js 环境中运行，但会模拟浏览器环境

// 模拟浏览器环境
global.window = {};
global.document = {};

console.log("测试浏览器环境检测...");

try {
  // 尝试导入插件（这会触发浏览器环境检测）
  const { qiankun } = await import("./dist/index.es.js");

  // 尝试调用插件函数
  qiankun("test-app");
  console.log("❌ 测试失败：应该抛出错误但没有抛出");
} catch (error) {
  if (
    error.message.includes("cannot be used directly in browser environments")
  ) {
    console.log("✅ 测试成功：正确检测到浏览器环境并抛出错误");
    console.log("错误信息:", error.message);
  } else {
    console.log("❌ 测试失败：抛出了错误，但不是预期的错误类型");
    console.log("错误信息:", error.message);
  }
}

// 清理模拟环境
delete global.window;
delete global.document;
