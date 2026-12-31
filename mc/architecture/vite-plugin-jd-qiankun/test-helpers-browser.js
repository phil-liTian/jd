// 测试脚本：验证 helpers 函数可以在浏览器环境中使用
// 这个脚本应该在 Node.js 环境中运行，但会模拟浏览器环境

// 模拟浏览器环境和 Qiankun 环境
global.window = {
  proxy: {
    __POWERED_BY_QIANKUN__: true,
    qiankunName: "test-app",
  },
};

console.log("测试 helpers 在浏览器环境中的使用...");

try {
  // 导入 helpers 函数
  const { renderWithQiankun, qiankunWindow } = await import(
    "./dist/index.es.js"
  );

  console.log("qiankunWindow:", qiankunWindow);

  // 调用 renderWithQiankun 函数
  renderWithQiankun({
    bootstrap: () => console.log("bootstrap called"),
    mount: (props) => console.log("mount called with", props),
    unmount: (props) => console.log("unmount called with", props),
    update: (props) => console.log("update called with", props),
  });

  console.log("✅ 测试成功：helpers 函数在浏览器环境中正常工作");
  console.log("全局生命周期对象:", global.window.moudleQiankunAppLifeCycles);
} catch (error) {
  console.log("❌ 测试失败：helpers 函数在浏览器环境中抛出了错误");
  console.log("错误信息:", error.message);
}

// 清理模拟环境
delete global.window;
