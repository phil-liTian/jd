/*
 * @Author: phil
 * @Date: 2025-06-19 18:35:02
 */
import { configureStore } from "@reduxjs/toolkit";
import { counterSlice } from "./reducer";

const store = configureStore({
  reducer: {
    counter: counterSlice.reducer,
  },
});

export default store;
