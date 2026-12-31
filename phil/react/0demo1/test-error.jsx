import React from "react";

// 测试函数：在组件外部调用 Hook，这应该触发错误
function testInvalidHookCall() {
  try {
    // 这会触发 resolveDispatcher 的错误路径
    const [test] = React.useState(0);
    console.log("这不应该执行");
  } catch (error) {
    console.log("捕获到错误:", error.message);
  }
}

function TestError() {
  React.useEffect(() => {
    console.log("=== 测试无效 Hook 调用 ===");
    testInvalidHookCall();
  }, []);

  return (
    <div>
      <h2>错误测试</h2>
      <p>查看控制台是否有错误信息</p>
    </div>
  );
}

export default TestError;
