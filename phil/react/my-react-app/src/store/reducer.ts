/*
 * @Author: phil
 * @Date: 2025-06-19 18:38:05
 */
import { createSlice } from "@reduxjs/toolkit";
const initState = {
  count: 0,
};

export const counterSlice = createSlice({
  name: "counter",
  initialState: initState,
  reducers: {
    increment: (state) => {
      state.count += 1;
    },
    decrement: (state) => {
      state.count -= 1;
    },
  },
});
