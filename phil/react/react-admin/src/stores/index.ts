/*
 * @Author: phil
 * @Date: 2025-06-23 18:43:47
 */
import { configureStore } from '@reduxjs/toolkit';
import rootReducer from './rootReducer'; // 替换为你的根 reducer 文件路径

const store = configureStore({
  reducer: rootReducer, // 替换为你的根 reducer
});

export default store; // 导出 store，以便在其他地方使用
