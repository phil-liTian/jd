/*
 * @Author: phil
 * @Date: 2025-06-19 18:38:05
 */
import { createSlice } from "@reduxjs/toolkit";
const initState = {
  count: 0,
};

export default function counterReducer(state = initState, action) {
  switch (action.type) {
    case "increment":
      return { count: state.count + 1 };
    case "decrement":
      return { count: state.count - 1 };
    case "incrementByAmount":
      return { count: state.count + action.payload };
    default:
      throw new Error();
  }
}

export const counterSlice = createSlice({
  name: "counter",
  initialState: initState,
  reducers: {
    increment: (state) => {
      state.count += 1;
    },
  },
});
