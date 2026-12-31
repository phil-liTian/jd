/*
 * @Author: phil
 * @Date: 2025-06-19 18:35:02
 */
import { configureStore } from "@reduxjs/toolkit";
import counterReducer from "./reducer";

const store = configureStore({
  reducer: counterReducer,
});

export default store;
